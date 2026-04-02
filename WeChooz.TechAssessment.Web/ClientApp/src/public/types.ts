export enum PopulationCible {
  EluCSE = 1,
  PresidentCSE = 2,
}

export enum ModeDelivrance {
  Presentiel = 1,
  ADistance = 2,
}

export type DateFilterMode = "all" | "before" | "after" | "between";

export interface PublicSession {
  id: string;
  coursId: string;
  coursNom: string;
  coursChapo: string;
  coursDescription: string;
  coursDuree: number;
  coursPopulationCible: PopulationCible;
  coursCapaciteMaximale: number;
  coursFormateurNom: string;
  coursFormateurPrenom: string;
  dateDebut: string;
  modeDelivrance: ModeDelivrance;
  nombreParticipants: number;
  placesRestantes: number;
}

export interface SessionFilters {
  populationCible?: PopulationCible;
  modeDelivrance?: ModeDelivrance;
  startFrom?: string;
  startTo?: string;
}
