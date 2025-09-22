import React from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import { useAuthStore } from '../../store/auth';
import { CoursesPage } from '../../pages/admin/CoursesPage';
import { ParticipantsPage } from '../../pages/admin/ParticipantsPage';
import { SessionsPage } from '../../pages/admin/SessionsPage';
import { AdminNotFoundPage } from '../../pages/admin/AdminNotFoundPage';
import { AppShellLayout } from '../layout/AppShell';
import { AdminNavigation } from '../layout/AdminNavigation';
import { ROUTES } from '../../utils/constants';
import { usePermissions } from '../../hooks/usePermissions';
function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { isAuthenticated, isLoading } = useAuthStore();

  if (isLoading) {
    return (
      <div
        style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100vh' }}
      >
        Loading...
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to='/admin/login' replace />;
  }
  return <>{children}</>;
}
function RoleProtectedRoute({
  children,
  requiredPermission,
}: {
  children: React.ReactNode;
  requiredPermission: keyof ReturnType<typeof usePermissions>;
}) {
  const permissions = usePermissions();
  const hasPermission = () => {
    switch (requiredPermission) {
      case 'canViewCourses':
        return permissions.canViewCourses();
      case 'canViewParticipants':
        return permissions.canViewParticipants();
      case 'canViewSessions':
        return permissions.canViewSessions();
      case 'canManageCourses':
        return permissions.canManageCourses();
      case 'canManageParticipants':
        return permissions.canManageParticipants();
      case 'canManageSessions':
        return permissions.canManageSessions();
      default:
        return false;
    }
  };
  if (!hasPermission()) {
    if (permissions.canViewParticipants()) {
      return <Navigate to={ROUTES.PARTICIPANTS} replace />;
    } else {
      return <Navigate to='/admin/login' replace />;
    }
  }
  return <>{children}</>;
}
function DefaultRedirect() {
  const permissions = usePermissions();

  if (permissions.canViewCourses()) {
    return <Navigate to='courses' replace />;
  } else if (permissions.canViewSessions()) {
    return <Navigate to='sessions' replace />;
  } else if (permissions.canViewParticipants()) {
    return <Navigate to='participants' replace />;
  } else {
    return <Navigate to='/admin/login' replace />;
  }
}
function AdminLayout({ children }: { children: React.ReactNode }) {
  return <AppShellLayout navbar={<AdminNavigation />}>{children}</AppShellLayout>;
}
export function AdminRouter() {
  return (
    <Routes>
      <Route
        path='courses'
        element={
          <ProtectedRoute>
            <RoleProtectedRoute requiredPermission='canViewCourses'>
              <AdminLayout>
                <CoursesPage />
              </AdminLayout>
            </RoleProtectedRoute>
          </ProtectedRoute>
        }
      />
      <Route
        path='participants'
        element={
          <ProtectedRoute>
            <RoleProtectedRoute requiredPermission='canViewParticipants'>
              <AdminLayout>
                <ParticipantsPage />
              </AdminLayout>
            </RoleProtectedRoute>
          </ProtectedRoute>
        }
      />
      <Route
        path='sessions'
        element={
          <ProtectedRoute>
            <RoleProtectedRoute requiredPermission='canViewSessions'>
              <AdminLayout>
                <SessionsPage />
              </AdminLayout>
            </RoleProtectedRoute>
          </ProtectedRoute>
        }
      />

      <Route path='/' element={<DefaultRedirect />} />

      {}
      <Route
        path='*'
        element={
          <ProtectedRoute>
            <AdminLayout>
              <AdminNotFoundPage />
            </AdminLayout>
          </ProtectedRoute>
        }
      />
    </Routes>
  );
}