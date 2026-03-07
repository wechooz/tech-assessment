import type { PagedResult, SessionDetail, SessionFilters, SessionListItem } from "./types";

const BASE = "/_api/public";

const PAGE_SIZE = 12;

function buildQuery(filters: SessionFilters, page: number, pageSize: number): string {
  const params = new URLSearchParams();
  if (filters.targetAudience) params.set("targetAudience", filters.targetAudience);
  if (filters.deliveryMode) params.set("deliveryMode", filters.deliveryMode);
  if (filters.fromDate) params.set("fromDate", filters.fromDate);
  if (filters.toDate) params.set("toDate", filters.toDate);
  params.set("page", String(page));
  params.set("pageSize", String(pageSize));
  return `?${params.toString()}`;
}

export async function fetchSessions(
  filters: SessionFilters,
  page = 1,
  pageSize = PAGE_SIZE,
): Promise<PagedResult<SessionListItem>> {
  const res = await fetch(`${BASE}/sessions${buildQuery(filters, page, pageSize)}`);
  if (!res.ok) throw new Error(`Failed to load sessions (${res.status})`);
  return res.json() as Promise<PagedResult<SessionListItem>>;
}

export async function fetchSession(id: string): Promise<SessionDetail> {
  const res = await fetch(`${BASE}/sessions/${id}`);
  if (!res.ok) throw new Error(`Session not found (${res.status})`);
  return res.json() as Promise<SessionDetail>;
}

export { PAGE_SIZE };
