import type { PagedResult, SessionDetail, SessionFilters, SessionListItem } from "./types";

const BASE = "/_api/public";

export const PAGE_SIZE = 12;

/** Typed error for all public API failures. status=0 means a network-level error. */
export class PublicApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
  ) {
    super(message);
    this.name = "PublicApiError";
  }
}

/** Centralised fetch wrapper: parses RFC 7807 ProblemDetails and catches network failures. */
async function request<T>(url: string): Promise<T> {
  let res: Response;
  try {
    res = await fetch(url);
  } catch {
    throw new PublicApiError(
      "Impossible de se connecter au serveur. Vérifiez votre connexion.",
      0,
    );
  }

  if (!res.ok) {
    const body = await res
      .json()
      .catch(() => null) as { title?: string; detail?: string } | null;
    const message = body?.detail ?? body?.title ?? `Erreur ${res.status}`;
    throw new PublicApiError(message, res.status);
  }

  return res.json() as Promise<T>;
}

export function fetchSessions(
  filters: SessionFilters,
  page = 1,
  pageSize = PAGE_SIZE,
): Promise<PagedResult<SessionListItem>> {
  const params = new URLSearchParams();
  if (filters.targetAudience) params.set("targetAudience", filters.targetAudience);
  if (filters.deliveryMode) params.set("deliveryMode", filters.deliveryMode);
  if (filters.fromDate) params.set("fromDate", filters.fromDate);
  if (filters.toDate) params.set("toDate", filters.toDate);
  params.set("page", String(page));
  params.set("pageSize", String(pageSize));
  return request<PagedResult<SessionListItem>>(`${BASE}/sessions?${params.toString()}`);
}

export function fetchSession(id: string): Promise<SessionDetail> {
  return request<SessionDetail>(`${BASE}/sessions/${id}`);
}
