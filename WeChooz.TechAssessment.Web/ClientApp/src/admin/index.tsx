import React from "react";
import ReactDOM, { Container } from "react-dom/client";
import { MantineProvider } from "@mantine/core";
import { BrowserRouter, Routes, Route } from "react-router-dom";
import AdminLogin from "../pages/AdminLogin";
import AdminDashboard from "../pages/AdminDashboard";
import { AuthProvider } from "./AuthContext";
import ProtectedRoute from "../components/ProtectedRoute";
import UnauthorizedPage from "../pages/UnauthorizedPage";

const root = ReactDOM.createRoot(document.getElementById("react-app") as Container);
root.render(
    <React.StrictMode>
        <MantineProvider withGlobalStyles withNormalizeCSS>
            <BrowserRouter basename="/admin">
                <AuthProvider>
                    <Routes>
                        <Route path="/" element={<AdminLogin />} />
                        <Route
                            path="dashboard/*"
                            element={
                                <ProtectedRoute allowedRoles={["formation", "sales"]}>
                                    <AdminDashboard />
                                </ProtectedRoute>
                            }
                        />
                        <Route path="/unauthorized" element={<UnauthorizedPage />} />
                    </Routes>
                </AuthProvider>
            </BrowserRouter>
        </MantineProvider>
    </React.StrictMode>
);
