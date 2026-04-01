import React from "react";
import { Navigate, Route, Routes } from "react-router-dom";
import { useAuth } from "./AuthContext";
import { AdminShell } from "./AdminShell";
import { LoginPage } from "./pages/LoginPage";
import { CoursListPage } from "./pages/CoursListPage";
import { CoursDetailPage } from "./pages/CoursDetailPage";
import { SessionListPage } from "./pages/SessionListPage";
import { SessionDetailPage } from "./pages/SessionDetailPage";
import { Loader, Center } from "@mantine/core";

function ProtectedRoutes() {
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <Center h="100vh">
        <Loader />
      </Center>
    );
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  return (
    <AdminShell>
      <Routes>
        <Route path="cours" element={<CoursListPage />} />
        <Route path="cours/:id" element={<CoursDetailPage />} />
        <Route path="sessions" element={<SessionListPage />} />
        <Route path="sessions/:id" element={<SessionDetailPage />} />
        <Route path="*" element={<Navigate to="cours" replace />} />
      </Routes>
    </AdminShell>
  );
}

export function App() {
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <Center h="100vh">
        <Loader />
      </Center>
    );
  }

  return (
    <Routes>
      <Route
        path="login"
        element={user ? <Navigate to="/" replace /> : <LoginPage />}
      />
      <Route path="/*" element={<ProtectedRoutes />} />
    </Routes>
  );
}
