import type { PublicSession, SessionFilters } from "./types";

const BASE = "/_api/public/sessions";

async function apiFetch<T>(url: string): Promise<T> {
  const response = await fetch(url, { credentials: "include" });

  if (!response.ok) {
    const errorText = await response.text().catch(() => response.statusText);
    throw new Error(errorText || `HTTP ${response.status}`);
  }

  return (await response.json()) as T;
}

function buildQuery(filters: SessionFilters): string {
  const params = new URLSearchParams();

  if (filters.populationCible) params.set("populationCible", filters.populationCible);
  if (filters.modeDelivrance) params.set("modeDelivrance", filters.modeDelivrance);
  if (filters.startFrom) params.set("startFrom", filters.startFrom);
  if (filters.startTo) params.set("startTo", filters.startTo);

  const queryString = params.toString();
  return queryString ? `?${queryString}` : "";
}

export const getPublicSessions = (filters: SessionFilters) =>
  apiFetch<PublicSession[]>(`${BASE}${buildQuery(filters)}`);

export const getPublicSessionById = (id: string) => apiFetch<PublicSession>(`${BASE}/${id}`);
