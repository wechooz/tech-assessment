import React from "react";
import { Navigate, useLocation } from "react-router-dom";
import { useAuth } from "../admin/AuthContext";

interface ProtectedRouteProps {
    children: React.ReactNode;
    allowedRoles?: string[];
}

const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children, allowedRoles }) => {
    const { role } = useAuth();
    const location = useLocation();

    if (!role) {
        return <Navigate to="/admin" state={{ from: location }} replace />;
    }

    if (allowedRoles && !allowedRoles.includes(role)) {
        return <Navigate to="/admin/unauthorized" replace />;
    }

    return <>{children}</>;
};

export default ProtectedRoute;

