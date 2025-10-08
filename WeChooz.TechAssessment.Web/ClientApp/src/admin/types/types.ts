export enum Audience {
  Presidents = 1,
  Elected = 2,
}

export enum SessionMode {
  InPerson = 1,
  Online = 2,
  Hybrid = 3,
}

export type UserRole = 'formation' | 'sales';

export interface User {
  login: string;
  role: UserRole;
}

export interface Trainer {
  id: number;
  firstName: string;
  lastName: string;
  courses?: Course[];
}

export interface TrainerCreate {
  firstName: string;
  lastName: string;
}

export interface TrainerUpdate {
  id: number;
  firstName: string;
  lastName: string;
}

export interface Course {
  id: number;
  name: string;
  shortDescription: string;
  longDescriptionMarkdown: string;
  durationDays: number;
  targetAudience: Audience;
  maxCapacity: number;
  trainerId: number;
  trainer?: Trainer;
  sessions?: Session[];
}

export interface CourseCreate {
  name: string;
  shortDescription: string;
  longDescriptionMarkdown: string;
  durationDays: number;
  targetAudience: Audience;
  maxCapacity: number;
  trainerId: number;
}

export interface CourseUpdate {
  id: number;
  name: string;
  shortDescription: string;
  longDescriptionMarkdown: string;
  durationDays: number;
  targetAudience: Audience;
  maxCapacity: number;
  trainerId: number;
}

export interface Participant {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  companyName: string;
  sessions?: Session[];
}

export interface ParticipantCreate {
  firstName: string;
  lastName: string;
  email: string;
  companyName: string;
}

export interface ParticipantUpdate {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  companyName: string;
}

export interface Session {
  id: number;
  courseId: number;
  course?: Course;
  startDate: string;
  mode: SessionMode;
  participants: Participant[];
  availableSpots: number;
  isFull: boolean;
}

export interface SessionCreate {
  courseId: number;
  startDate: string;
  mode: SessionMode;
}

export interface SessionUpdate {
  id: number;
  courseId: number;
  startDate: string;
  mode: SessionMode;
}

export interface LoginRequest {
  login: string;
}
