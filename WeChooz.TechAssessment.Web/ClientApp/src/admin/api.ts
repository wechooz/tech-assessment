import type { Cours, Session, Participant, CurrentUser } from "./types";

const BASE = "/_api";

async function apiFetch<T>(url: string, options?: RequestInit): Promise<T> {
  const res = await fetch(url, {
    credentials: "include",
    headers: { "Content-Type": "application/json", ...options?.headers },
    ...options,
  });
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(text || `HTTP ${res.status}`);
  }
  const text = await res.text();
  if (!text) return undefined as T;
  return JSON.parse(text) as T;
}

// Auth
export const login = (login: string) =>
  apiFetch(`${BASE}/admin/login`, { method: "POST", body: JSON.stringify({ login }) });

export const getMe = () => apiFetch<CurrentUser>(`${BASE}/admin/me`);

// Cours
export const getCoursList = () => apiFetch<Cours[]>(`${BASE}/cours`);
export const getCoursById = (id: string) => apiFetch<Cours>(`${BASE}/cours/${id}`);
export const createCours = (data: Omit<Cours, "id">) =>
  apiFetch<Cours>(`${BASE}/cours`, { method: "POST", body: JSON.stringify(data) });
export const updateCours = (id: string, data: Omit<Cours, "id">) =>
  apiFetch<void>(`${BASE}/cours/${id}`, { method: "PUT", body: JSON.stringify(data) });
export const deleteCours = (id: string) =>
  apiFetch<void>(`${BASE}/cours/${id}`, { method: "DELETE" });

// Sessions
export const getSessionsList = () => apiFetch<Session[]>(`${BASE}/sessions`);
export const getSessionById = (id: string) => apiFetch<Session>(`${BASE}/sessions/${id}`);
export const createSession = (data: { coursId: string; dateDebut: string; modeDelivrance: number }) =>
  apiFetch<Session>(`${BASE}/sessions`, { method: "POST", body: JSON.stringify(data) });
export const updateSession = (id: string, data: { coursId: string; dateDebut: string; modeDelivrance: number }) =>
  apiFetch<void>(`${BASE}/sessions/${id}`, { method: "PUT", body: JSON.stringify(data) });
export const deleteSession = (id: string) =>
  apiFetch<void>(`${BASE}/sessions/${id}`, { method: "DELETE" });

// Participants
export const getParticipants = (sessionId: string) =>
  apiFetch<Participant[]>(`${BASE}/sessions/${sessionId}/participants`);
export const addParticipant = (
  sessionId: string,
  data: Omit<Participant, "id" | "sessionId">
) =>
  apiFetch<Participant>(`${BASE}/sessions/${sessionId}/participants`, {
    method: "POST",
    body: JSON.stringify(data),
  });
export const updateParticipant = (
  sessionId: string,
  id: string,
  data: Omit<Participant, "id" | "sessionId">
) =>
  apiFetch<void>(`${BASE}/sessions/${sessionId}/participants/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
export const removeParticipant = (sessionId: string, id: string) =>
  apiFetch<void>(`${BASE}/sessions/${sessionId}/participants/${id}`, { method: "DELETE" });
