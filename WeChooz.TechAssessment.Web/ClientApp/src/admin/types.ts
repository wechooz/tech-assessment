export enum PopulationCible {
  EluCSE = 1,
  PresidentCSE = 2,
}

export enum ModeDelivrance {
  Presentiel = 1,
  ADistance = 2,
}

export interface Cours {
  id: string;
  nom: string;
  chapo: string;
  description: string;
  duree: number;
  populationCible: PopulationCible;
  capaciteMaximale: number;
  formateurNom: string;
  formateurPrenom: string;
}

export interface Session {
  id: string;
  coursId: string;
  coursNom: string;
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

export interface Participant {
  id: string;
  sessionId: string;
  nom: string;
  prenom: string;
  email: string;
  nomEntreprise: string;
}

export interface CurrentUser {
  name: string;
  role: string;
}

export const labelPopulationCible: Record<PopulationCible, string> = {
  [PopulationCible.EluCSE]: "Élu CSE",
  [PopulationCible.PresidentCSE]: "Président CSE",
};

export const labelModeDelivrance: Record<ModeDelivrance, string> = {
  [ModeDelivrance.Presentiel]: "Présentiel",
  [ModeDelivrance.ADistance]: "À distance",
};
