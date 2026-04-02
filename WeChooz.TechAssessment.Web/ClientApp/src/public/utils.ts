import dayjs from "dayjs";
import type { ModeDelivrance, PopulationCible, SessionFilters } from "./types";

export function formatDate(value: string) {
  return dayjs(value).format("DD MMMM YYYY");
}

export function populationLabel(population: PopulationCible) {
  return population === "EluCSE" ? "Elu CSE" : "President CSE";
}

export function modeLabel(mode: ModeDelivrance) {
  return mode === "Presentiel" ? "Presentiel" : "A distance";
}

export function buildFilters(
  population: PopulationCible | null,
  mode: ModeDelivrance | null,
  startFrom: Date | null,
  startTo: Date | null,
): SessionFilters {
  const filters: SessionFilters = {};

  if (population) filters.populationCible = population;
  if (mode) filters.modeDelivrance = mode;
  if (startFrom) filters.startFrom = dayjs(startFrom).format("YYYY-MM-DD");
  if (startTo) filters.startTo = dayjs(startTo).format("YYYY-MM-DD");

  return filters;
}
