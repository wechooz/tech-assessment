import { MantineProvider } from "@mantine/core";
import "@mantine/core/styles.css";
import type { ReactNode } from "react";
import { Navigate, Route, BrowserRouter as Router, Routes } from "react-router-dom";
import { AuthProvider, useAuth } from "./auth";
import AdminLayout from "./components/AdminLayout";
import CoursesPage from "./pages/CoursesPage";
import LoginPage from "./pages/LoginPage";
import SessionParticipantsPage from "./pages/SessionParticipantsPage";
import SessionsPage from "./pages/SessionsPage";

function ProtectedRoute({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  return <AdminLayout>{children}</AdminLayout>;
}

function AppRoutes() {
  const { user } = useAuth();

  return (
    <Routes>
      <Route path="/login" element={user ? <Navigate to="/courses" replace /> : <LoginPage />} />
      <Route
        path="/courses"
        element={
          <ProtectedRoute>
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
      <Route path="*" element={<Navigate to={user ? "/courses" : "/login"} replace />} />
    </Routes>
  );
}

export default function App() {
  return (
    <MantineProvider>
      <Router basename="/admin">
        <AuthProvider>
          <AppRoutes />
        </AuthProvider>
      </Router>
    </MantineProvider>
  );
}
