import {
  ModeDelivrance,
  PopulationCible,
  type PublicSession,
  type SessionFilters,
} from "./types";

const BASE = "/_api/public/sessions";

async function apiFetch<T>(url: string): Promise<T> {
  const response = await fetch(url, { credentials: "include" });

  if (!response.ok) {
    const errorText = await response.text().catch(() => response.statusText);
    throw new Error(errorText || `HTTP ${response.status}`);
  }

  return (await response.json()) as T;
}

type RawPublicSession = Omit<PublicSession, "coursPopulationCible" | "modeDelivrance"> & {
  coursPopulationCible: number | string;
  modeDelivrance: number | string;
};

function toPopulationCible(value: number | string): PopulationCible {
  if (typeof value === "number") {
    if (value === PopulationCible.EluCSE || value === PopulationCible.PresidentCSE) {
      return value;
    }
  }

  if (value === "EluCSE") return PopulationCible.EluCSE;
  if (value === "PresidentCSE") return PopulationCible.PresidentCSE;

  throw new Error(`Unexpected population value: ${String(value)}`);
}

function toModeDelivrance(value: number | string): ModeDelivrance {
  if (typeof value === "number") {
    if (value === ModeDelivrance.Presentiel || value === ModeDelivrance.ADistance) {
      return value;
    }
  }

  if (value === "Presentiel") return ModeDelivrance.Presentiel;
  if (value === "ADistance") return ModeDelivrance.ADistance;

  throw new Error(`Unexpected mode value: ${String(value)}`);
}

function toPublicSession(raw: RawPublicSession): PublicSession {
  return {
    ...raw,
    coursPopulationCible: toPopulationCible(raw.coursPopulationCible),
    modeDelivrance: toModeDelivrance(raw.modeDelivrance),
  };
}

function buildQuery(filters: SessionFilters): string {
  const params = new URLSearchParams();

  if (filters.populationCible) params.set("populationCible", PopulationCible[filters.populationCible]);
  if (filters.modeDelivrance) params.set("modeDelivrance", ModeDelivrance[filters.modeDelivrance]);
  if (filters.startFrom) params.set("startFrom", filters.startFrom);
  if (filters.startTo) params.set("startTo", filters.startTo);

  const queryString = params.toString();
  return queryString ? `?${queryString}` : "";
}

export const getPublicSessions = (filters: SessionFilters) =>
  apiFetch<RawPublicSession[]>(`${BASE}${buildQuery(filters)}`).then((sessions) =>
    sessions.map(toPublicSession),
  );

export const getPublicSessionById = (id: string) =>
  apiFetch<RawPublicSession>(`${BASE}/${id}`).then(toPublicSession);
