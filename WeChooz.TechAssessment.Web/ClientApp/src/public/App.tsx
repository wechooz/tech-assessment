import { Box } from "@mantine/core";
import { Navigate, Route, Routes } from "react-router-dom";
import { HomePage } from "./pages/HomePage";
import { SessionDetailPage } from "./pages/SessionDetailPage";

export function PublicApp() {
  return (
    <Box className="public-shell">
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/sessions/:id" element={<SessionDetailPage />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </Box>
  );
}
