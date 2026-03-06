export type TargetAudience = "Elu" | "PresidentCSE";
export type DeliveryMode = "InPerson" | "Remote";

export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

// ── Courses ──────────────────────────────────────────────────────────────────

export interface CourseListItem {
  id: string;
  name: string;
  shortDescription: string;
  durationInDays: number;
  targetAudience: TargetAudience;
  maxCapacity: number;
  trainerFirstName: string;
  trainerLastName: string;
}

export interface CourseDetail extends CourseListItem {
  longDescription: string;
  createdAt: string;
  updatedAt: string;
}

export interface CourseFormValues {
  name: string;
  shortDescription: string;
  longDescription: string;
  durationInDays: number;
  targetAudience: TargetAudience;
  maxCapacity: number;
  trainerFirstName: string;
  trainerLastName: string;
}

// ── Sessions ─────────────────────────────────────────────────────────────────

export interface SessionListItem {
  id: string;
  courseId: string;
  courseName: string;
  startDate: string;
  deliveryMode: DeliveryMode;
  maxCapacity: number;
  remainingCapacity: number;
  createdAt: string;
  updatedAt: string;
}

export interface SessionDetail extends SessionListItem {
  participantCount: number;
}

export interface SessionFormValues {
  courseId: string;
  startDate: string;
  deliveryMode: DeliveryMode;
}

// ── Participants ──────────────────────────────────────────────────────────────

export interface Participant {
  id: string;
  sessionId: string;
  lastName: string;
  firstName: string;
  email: string;
  companyName: string;
  createdAt: string;
}

export interface ParticipantFormValues {
  lastName: string;
  firstName: string;
  email: string;
  companyName: string;
}

// ── Auth ──────────────────────────────────────────────────────────────────────

export interface AuthUser {
  login: string;
  role: string;
}
