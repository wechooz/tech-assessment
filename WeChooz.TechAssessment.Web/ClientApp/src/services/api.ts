function getUserRoleFromCookie(): string | null {
    const match = document.cookie.match(/user-role=([^;]+)/);
    return match ? match[1] : null;
}

export async function apiFetch(
    url: string,
    options: RequestInit = {}
): Promise<any> {
    const headers = new Headers(options.headers || {});
    headers.set("Content-Type", "application/json");

    const role = getUserRoleFromCookie();
    if (role) {
        headers.set("X-User-Role", role);
    }

    const res = await fetch(url, {
        credentials: "include",
        ...options,
        headers,
    });

    if (!res.ok) {
        if (res.status === 401 || res.status === 403) {
            window.location.href = "/admin/unauthorized";
            return Promise.reject(new Error("Unauthorized"));
        }

        const errText = await res.text();
        throw new Error(errText || `Erreur HTTP ${res.status}`);
    }

    if (res.status === 204) return null;
    return await res.json();
}
