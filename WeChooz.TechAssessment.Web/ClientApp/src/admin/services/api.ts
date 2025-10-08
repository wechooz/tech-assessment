import {
  User,
  LoginRequest,
  Course,
  CourseCreate,
  CourseUpdate,
  Session,
  SessionCreate,
  SessionUpdate,
  Participant,
  ParticipantCreate,
  ParticipantUpdate,
  Trainer,
  TrainerCreate,
  TrainerUpdate,
  UserRole,
} from '../types/types';

const BASE_URL = '/api';
const AUTH_URL = '/_api/admin';

class AdminApiService {
  private static async fetchJson<T>(url: string, options?: RequestInit): Promise<T> {
    const response = await fetch(url, {
      headers: {
        'Content-Type': 'application/json',
        ...options?.headers,
      },
      credentials: 'include',
      ...options,
    });

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(`HTTP ${response.status}: ${errorText}`);
    }

    return response.json();
  }

      static async login(request: LoginRequest): Promise<User> {
        const response = await this.fetchJson<{ role: string; name: string }>(
          `${AUTH_URL}/login`,
          {
            method: 'POST',
            body: JSON.stringify(request),
          }
        );

        console.log('Backend login response:', response); // Debug logging

        if (!response.role || !response.name) {
          throw new Error('Invalid login response from server');
        }

        const role = response.role as UserRole;
        if (role !== 'formation' && role !== 'sales') {
          throw new Error(`Invalid role received: ${response.role}`);
        }

        return {
          login: response.name,
          role: role,
        };
      }

  static async logout(): Promise<void> {
    await fetch(`${AUTH_URL}/logout`, {
      method: 'POST',
      credentials: 'include'
    });
  }

  static async getCourses(): Promise<Course[]> {
    return this.fetchJson<Course[]>(`${BASE_URL}/courses`);
  }

  static async getCourseById(id: number): Promise<Course> {
    return this.fetchJson<Course>(`${BASE_URL}/courses/${id}`);
  }

  static async createCourse(course: CourseCreate): Promise<Course> {
    return this.fetchJson<Course>(`${BASE_URL}/courses`, {
      method: 'POST',
      body: JSON.stringify(course),
    });
  }

  static async updateCourse(course: CourseUpdate): Promise<void> {
    await fetch(`${BASE_URL}/courses/${course.id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(course),
      credentials: 'include',
    });
  }

  static async deleteCourse(id: number): Promise<void> {
    await fetch(`${BASE_URL}/courses/${id}`, {
      method: 'DELETE',
      credentials: 'include',
    });
  }

  static async getSessions(): Promise<Session[]> {
    return this.fetchJson<Session[]>(`${BASE_URL}/sessions`);
  }

  static async getSessionById(id: number): Promise<Session> {
    return this.fetchJson<Session>(`${BASE_URL}/sessions/${id}`);
  }

  static async createSession(session: SessionCreate): Promise<Session> {
    return this.fetchJson<Session>(`${BASE_URL}/sessions`, {
      method: 'POST',
      body: JSON.stringify(session),
    });
  }

  static async updateSession(session: SessionUpdate): Promise<void> {
    await fetch(`${BASE_URL}/sessions/${session.id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(session),
      credentials: 'include',
    });
  }

  static async deleteSession(id: number): Promise<void> {
    await fetch(`${BASE_URL}/sessions/${id}`, {
      method: 'DELETE',
      credentials: 'include',
    });
  }

  static async enrollParticipant(sessionId: number, participantId: number): Promise<void> {
    await this.fetchJson(`${BASE_URL}/sessions/${sessionId}/enroll`, {
      method: 'POST',
      body: JSON.stringify(participantId),
    });
  }

  static async removeParticipant(sessionId: number, participantId: number): Promise<void> {
    await fetch(`${BASE_URL}/sessions/${sessionId}/remove`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(participantId),
      credentials: 'include',
    });
  }

  static async getParticipants(): Promise<Participant[]> {
    return this.fetchJson<Participant[]>(`${BASE_URL}/participants`);
  }

  static async getParticipantById(id: number): Promise<Participant> {
    return this.fetchJson<Participant>(`${BASE_URL}/participants/${id}`);
  }

  static async createParticipant(participant: ParticipantCreate): Promise<Participant> {
    return this.fetchJson<Participant>(`${BASE_URL}/participants`, {
      method: 'POST',
      body: JSON.stringify(participant),
    });
  }

  static async updateParticipant(participant: ParticipantUpdate): Promise<void> {
    await fetch(`${BASE_URL}/participants/${participant.id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(participant),
      credentials: 'include',
    });
  }

  static async deleteParticipant(id: number): Promise<void> {
    await fetch(`${BASE_URL}/participants/${id}`, {
      method: 'DELETE',
      credentials: 'include',
    });
  }

  static async getTrainers(): Promise<Trainer[]> {
    return this.fetchJson<Trainer[]>(`${BASE_URL}/trainers`);
  }

  static async getTrainerById(id: number): Promise<Trainer> {
    return this.fetchJson<Trainer>(`${BASE_URL}/trainers/${id}`);
  }

  static async createTrainer(trainer: TrainerCreate): Promise<Trainer> {
    return this.fetchJson<Trainer>(`${BASE_URL}/trainers`, {
      method: 'POST',
      body: JSON.stringify(trainer),
    });
  }

  static async updateTrainer(trainer: TrainerUpdate): Promise<void> {
    await fetch(`${BASE_URL}/trainers/${trainer.id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(trainer),
      credentials: 'include',
    });
  }

  static async deleteTrainer(id: number): Promise<void> {
    await fetch(`${BASE_URL}/trainers/${id}`, {
      method: 'DELETE',
      credentials: 'include',
    });
  }
}

export default AdminApiService;
