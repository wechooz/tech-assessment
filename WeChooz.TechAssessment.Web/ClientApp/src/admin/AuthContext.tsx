import React, { createContext, useContext, useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
interface AuthContextType {
    role: string | null;
    loginAs: (role: string) => void;
    logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [role, setRole] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const match = document.cookie.match(/user-role=([^;]+)/);
        if (match) {
            setRole(match[1]);
        }
    }, []);

    const loginAs = (newRole: string) => {
        setRole(newRole);
        document.cookie = `user-role=${newRole}; path=/; SameSite=Lax`;
        navigate("dashboard/", { replace: true });
    };

    const logout = () => {
        document.cookie = "user-role=; Max-Age=0; path=/; SameSite=Lax";
        setRole(null);
        //navigate("/admin/", { replace: true });
        window.location.href = "/admin/";
    };

    const value: AuthContextType = {
        role,
        loginAs,
        logout,
    };

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = (): AuthContextType => {
    const context = useContext(AuthContext);
    if (!context) throw new Error("useAuth must be used within an AuthProvider");
    return context;
};
