import type {
  AuthUser,
  CourseDetail,
  CourseFormValues,
  CourseListItem,
  PagedResult,
  Participant,
  ParticipantFormValues,
  SessionDetail,
  SessionFormValues,
  SessionListItem,
} from "./types";

const BASE = "/_api/admin";

/** Typed error thrown by the request wrapper for any non-2xx response. */
export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
    /** Per-field validation errors from a 400 ProblemDetails response. */
    public readonly errors?: Record<string, string[]>,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

/** Centralised fetch wrapper: throws ApiError on non-2xx, redirects to /admin/login on 401. */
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
    // Let AuthProvider handle the redirect via React Router (no hard page reload).
    window.dispatchEvent(new CustomEvent("auth:session-expired"));
    throw new ApiError("Session expirée", 401);
  }
  if (!res.ok) {
    const body = await res.json().catch(() => null) as { title?: string; detail?: string; errors?: Record<string, string[]> } | null;
    const message = body?.detail ?? body?.title ?? `HTTP ${res.status}`;
    throw new ApiError(message, res.status, body?.errors);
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

/** Returns the current user from the active HttpOnly cookie session, or null if unauthenticated. */
export async function me(): Promise<AuthUser | null> {
  const res = await fetch(`${BASE}/me`, { credentials: "include" });
  if (res.status === 401 || res.status === 403) return null;
  if (!res.ok) return null;
  return res.json() as Promise<AuthUser>;
}

export async function logout(): Promise<void> {
  await fetch(`${BASE}/logout`, { method: "POST", credentials: "include" });
}

// ── Courses ───────────────────────────────────────────────────────────────────

export function listCourses(page = 1, pageSize = 20): Promise<PagedResult<CourseListItem>> {
  return request<PagedResult<CourseListItem>>(`${BASE}/courses?page=${page}&pageSize=${pageSize}`);
}

/** Fetches all courses for use in dropdowns (bypasses pagination with a large page size). */
export async function listAllCourses(): Promise<CourseListItem[]> {
  const result = await listCourses(1, 1000);
  return result.items;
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

export function listSessions(page = 1, pageSize = 20): Promise<PagedResult<SessionListItem>> {
  return request<PagedResult<SessionListItem>>(`${BASE}/sessions?page=${page}&pageSize=${pageSize}`);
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
