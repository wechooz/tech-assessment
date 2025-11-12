import { apiFetch } from "./api";
import { Participant } from "../types/Participant";

const BASE = "/api/participants";

export const ParticipantService = {
    getAll: (): Promise<Participant[]> => apiFetch(BASE),
    get: (id: number): Promise<Participant> => apiFetch(`${BASE}/${id}`),
    create: (data: Participant) => apiFetch(BASE, { method: "POST", body: JSON.stringify(data) }),
    update: (id: number, data: Participant) => apiFetch(`${BASE}/${id}`, { method: "PUT", body: JSON.stringify(data) }),
    delete: (id: number) => apiFetch(`${BASE}/${id}`, { method: "DELETE" }),
};
