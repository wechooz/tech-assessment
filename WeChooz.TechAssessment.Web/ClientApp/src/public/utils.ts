import dayjs from "dayjs";
import type { ModeDelivrance, PopulationCible, SessionFilters } from "./types";
import { ModeDelivrance as ModeDelivranceEnum, PopulationCible as PopulationCibleEnum } from "./types";

export const modeLabels: Record<ModeDelivrance, string> = {
  [ModeDelivranceEnum.Presentiel]: "Présentiel",
  [ModeDelivranceEnum.ADistance]: "À distance",
};

export const populationLabels: Record<PopulationCible, string> = {
  [PopulationCibleEnum.EluCSE]: "Elu CSE",
  [PopulationCibleEnum.PresidentCSE]: "President CSE",
};

export function formatDate(value: string) {
  return dayjs(value).format("DD MMMM YYYY");
}

export function populationLabel(population: PopulationCible) {
  return populationLabels[population];
}

export function modeLabel(mode: ModeDelivrance) {
  return modeLabels[mode];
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
