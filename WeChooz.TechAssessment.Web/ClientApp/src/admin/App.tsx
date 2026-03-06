import { Loader, MantineProvider } from "@mantine/core";
import "@mantine/core/styles.css";
import { Notifications } from "@mantine/notifications";
import "@mantine/notifications/styles.css";
import type { ReactNode } from "react";
import { Navigate, Route, BrowserRouter as Router, Routes } from "react-router-dom";
import { AuthProvider, useAuth } from "./auth";
import AdminLayout from "./components/AdminLayout";
import CoursesPage from "./pages/CoursesPage";
import LoginPage from "./pages/LoginPage";
import SessionParticipantsPage from "./pages/SessionParticipantsPage";
import SessionsPage from "./pages/SessionsPage";

function ProtectedRoute({ children, requiredRole }: { children: ReactNode; requiredRole?: string }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  if (requiredRole && user.role !== requiredRole) return <Navigate to="/sessions" replace />;
  return <AdminLayout>{children}</AdminLayout>;
}

function AppRoutes() {
  const { user, loading } = useAuth();
  const defaultRoute = !user ? "/login" : user.role === "formation" ? "/courses" : "/sessions";

  // Suspend routing until the /me session check completes to avoid
  // a flash-redirect to /login on a valid session refresh.
  if (loading) {
    return (
      <div style={{ display: "flex", justifyContent: "center", alignItems: "center", height: "100vh" }}>
        <Loader />
      </div>
    );
  }

  return (
    <Routes>
      <Route path="/login" element={user ? <Navigate to={defaultRoute} replace /> : <LoginPage />} />
      <Route
        path="/courses"
        element={
          <ProtectedRoute requiredRole="formation">
            <CoursesPage />
          </ProtectedRoute>
        }
      />
      <Route
        path="/sessions"
        element={
          <ProtectedRoute>
            <SessionsPage />
          </ProtectedRoute>
        }
      />
      <Route
        path="/sessions/:id/participants"
        element={
          <ProtectedRoute>
            <SessionParticipantsPage />
          </ProtectedRoute>
        }
      />
      <Route path="*" element={<Navigate to={defaultRoute} replace />} />
    </Routes>
  );
}

export default function App() {
  return (
    <MantineProvider>
      <Notifications position="top-right" />
      <Router basename="/admin">
        <AuthProvider>
          <AppRoutes />
        </AuthProvider>
      </Router>
    </MantineProvider>
  );
}
