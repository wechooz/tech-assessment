import { apiFetch } from "./api";
import { Course } from "../types/Course";

const BASE = "/api/courses";

export const CourseService = {
  getAll: (): Promise<Course[]> => apiFetch(BASE),
  get: (id: number): Promise<Course> => apiFetch(`${BASE}/${id}`),
  create: (data: Course) => apiFetch(BASE, { method: "POST", body: JSON.stringify(data) }),
  update: (id: number, data: Course) => apiFetch(`${BASE}/${id}`, { method: "PUT", body: JSON.stringify(data) }),
  delete: (id: number) => apiFetch(`${BASE}/${id}`, { method: "DELETE" }),
};
