import { createContext, useContext, useEffect, useState, type ReactNode } from "react";
import { login as apiLogin, logout as apiLogout, me as apiMe } from "./api";
import type { AuthUser } from "./types";

interface AuthContextValue {
  user: AuthUser | null;
  /** True while the initial session check is in progress. */
  loading: boolean;
  login: (loginValue: string) => Promise<void>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  // Start in loading state so the UI waits for the /me check before rendering routes.
  const [loading, setLoading] = useState(true);

  // On mount: ask the backend if there is an active session (HttpOnly cookie).
  // This is the only source of truth — no localStorage.
  useEffect(() => {
    apiMe()
      .then(setUser)
      .catch(() => setUser(null))
      .finally(() => setLoading(false));

    // When any admin API call returns 401, the request() wrapper fires this event.
    // Setting user to null causes ProtectedRoute to redirect to /login via React Router
    // without a hard page reload.
    function onExpired() {
      setUser(null);
    }
    window.addEventListener("auth:session-expired", onExpired);
    return () => window.removeEventListener("auth:session-expired", onExpired);
  }, []);

  async function login(loginValue: string) {
    setLoading(true);
    try {
      const authUser = await apiLogin(loginValue);
      setUser(authUser);
    } finally {
      setLoading(false);
    }
  }

  async function logout() {
    await apiLogout().catch(() => undefined);
    setUser(null);
  }

  return (
    <AuthContext.Provider value={{ user, loading, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used inside <AuthProvider>");
  return ctx;
}

export function useIsFormation(): boolean {
  const { user } = useAuth();
  return user?.role === "formation";
}
