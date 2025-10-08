import { Session, Course, SessionFilter } from '../types/types';

const BASE_URL = '/api';

export class ApiService {
    private static async fetchJson<T>(url: string, options?: RequestInit): Promise<T> {
        const response = await fetch(url, {
            headers: {
                'Content-Type': 'application/json',
                ...options?.headers,
            },
            ...options,
        });

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        return response.json();
    }

    static async getSessions(filter?: SessionFilter): Promise<Session[]> {
        const url = new URL(`${BASE_URL}/sessions`, window.location.origin);

        if (filter) {
            if (filter.targetAudience) {
                url.searchParams.append('targetAudience', filter.targetAudience.toString());
            }
            if (filter.mode) {
                url.searchParams.append('mode', filter.mode.toString());
            }
            if (filter.startDateFrom) {
                url.searchParams.append('startDateFrom', filter.startDateFrom);
            }
            if (filter.startDateTo) {
                url.searchParams.append('startDateTo', filter.startDateTo);
            }
        }

        return this.fetchJson<Session[]>(url.toString());
    }

    static async getSessionById(id: number): Promise<Session> {
        return this.fetchJson<Session>(`${BASE_URL}/sessions/${id}`);
    }

    static async getCourses(): Promise<Course[]> {
        return this.fetchJson<Course[]>(`${BASE_URL}/courses`);
    }

    static async getCourseById(id: number): Promise<Course> {
        return this.fetchJson<Course>(`${BASE_URL}/courses/${id}`);
    }
}