import type {
  AuthUser,
  CourseDetail,
  CourseFormValues,
  CourseListItem,
  Participant,
  ParticipantFormValues,
  SessionDetail,
  SessionFormValues,
  SessionListItem,
} from "./types";

const BASE = "/_api/admin";

/** Centralised fetch wrapper: throws on non-2xx, redirects to /admin/login on 401. */
async function request<T>(url: string, init?: RequestInit): Promise<T> {
  const res = await fetch(url, {
    ...init,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {}),
    },
  });
  if (res.status === 401) {
    window.location.href = "/admin/login";
    throw new Error("Unauthorized");
  }
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(text || `HTTP ${res.status}`);
  }
  if (res.status === 204) return undefined as unknown as T;
  return res.json() as Promise<T>;
}

// ── Auth ──────────────────────────────────────────────────────────────────────

export async function login(loginValue: string): Promise<AuthUser> {
  return request<AuthUser>(`${BASE}/login`, {
    method: "POST",
    body: JSON.stringify({ login: loginValue }),
  });
}

export async function logout(): Promise<void> {
  await fetch(`${BASE}/logout`, { method: "POST", credentials: "include" });
}

// ── Courses ───────────────────────────────────────────────────────────────────

export function listCourses(): Promise<CourseListItem[]> {
  return request<CourseListItem[]>(`${BASE}/courses`);
}

export function getCourse(id: string): Promise<CourseDetail> {
  return request<CourseDetail>(`${BASE}/courses/${id}`);
}

export function createCourse(values: CourseFormValues): Promise<CourseDetail> {
  return request<CourseDetail>(`${BASE}/courses`, {
    method: "POST",
    body: JSON.stringify(values),
  });
}

export function updateCourse(id: string, values: CourseFormValues): Promise<CourseDetail> {
  return request<CourseDetail>(`${BASE}/courses/${id}`, {
    method: "PUT",
    body: JSON.stringify(values),
  });
}

export function deleteCourse(id: string): Promise<void> {
  return request<void>(`${BASE}/courses/${id}`, { method: "DELETE" });
}

// ── Sessions ──────────────────────────────────────────────────────────────────

export function listSessions(): Promise<SessionListItem[]> {
  return request<SessionListItem[]>(`${BASE}/sessions`);
}

export function getSession(id: string): Promise<SessionDetail> {
  return request<SessionDetail>(`${BASE}/sessions/${id}`);
}

export function createSession(values: SessionFormValues): Promise<SessionDetail> {
  return request<SessionDetail>(`${BASE}/sessions`, {
    method: "POST",
    body: JSON.stringify(values),
  });
}

export function updateSession(id: string, values: SessionFormValues): Promise<SessionDetail> {
  return request<SessionDetail>(`${BASE}/sessions/${id}`, {
    method: "PUT",
    body: JSON.stringify(values),
  });
}

export function deleteSession(id: string): Promise<void> {
  return request<void>(`${BASE}/sessions/${id}`, { method: "DELETE" });
}

// ── Participants ──────────────────────────────────────────────────────────────

export function listParticipants(sessionId: string): Promise<Participant[]> {
  return request<Participant[]>(`${BASE}/sessions/${sessionId}/participants`);
}

export function createParticipant(sessionId: string, values: ParticipantFormValues): Promise<Participant> {
  return request<Participant>(`${BASE}/sessions/${sessionId}/participants`, {
    method: "POST",
    body: JSON.stringify({ sessionId, ...values }),
  });
}

export function deleteParticipant(sessionId: string, id: string): Promise<void> {
  return request<void>(`${BASE}/sessions/${sessionId}/participants/${id}`, { method: "DELETE" });
}
