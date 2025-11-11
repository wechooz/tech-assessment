import { apiFetch } from "./api";
import { Session } from "../types/Session";

const BASE = "/api/sessions";

export const SessionService = {
    getAll: (params: string | null): Promise<Session[]> => apiFetch(`${BASE}?${params}`),
    get: (id: number): Promise<Session> => apiFetch(`${BASE}/${id}`),
    create: (data: Session) => apiFetch(BASE, { method: "POST", body: JSON.stringify(data) }),
    update: (id: number, data: Session) => apiFetch(`${BASE}/${id}`, { method: "PUT", body: JSON.stringify(data) }),
    delete: (id: number) => apiFetch(`${BASE}/${id}`, { method: "DELETE" }),
};
