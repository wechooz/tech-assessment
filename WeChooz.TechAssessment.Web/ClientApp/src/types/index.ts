export interface User {
  id: string;
  userName: string;
  email: string;
  firstName?: string;
  lastName?: string;
  role: string;
}

export interface Course {
  id: string;
  name: string;
  shortDescription: string;
  longDescription: string;
  durationInDays: number;
  targetAudience: string;
  maxCapacity: number;
  trainerFirstName: string;
  trainerLastName: string;
}
export interface Participant {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  companyName: string;
  sessionId?: string;
}
export interface SessionParticipant {
  id: string;
  sessionId: string;
  participantId: string;
  status: 'enrolled' | 'completed' | 'cancelled' | 'no_show';
  sessionName?: string;
  sessionStartDate: string;
  participantFirstName?: string;
  participantLastName?: string;
  participantEmail?: string;
  participantCompany?: string;
}
export interface Session {
  id: string;
  courseId: string;
  courseName?: string;
  startDate: string;
  deliveryMode: 'présentiel' | 'à distance';
  participantCount: number;
  remainingCapacity: number;

  courseShortDescription?: string;
  courseLongDescription?: string;
  courseTargetAudience?: string;
  courseDurationInDays?: number;
  courseTrainerFirstName?: string;
  courseTrainerLastName?: string;

  participants?: Participant[];
  availableSpots?: number;
}

export interface EnrollParticipantRequest {
  sessionId: string;
  participantId: string;
}
export interface UnenrollParticipantRequest {
  sessionId: string;
  participantId: string;
}
export interface UpdateEnrollmentStatusRequest {
  sessionId: string;
  participantId: string;
  status: 'enrolled' | 'completed' | 'cancelled' | 'no_show';
}
export interface BulkEnrollParticipantsRequest {
  sessionId: string;
  participantIds: string[];
}
export interface BulkEnrollResult {
  successCount: number;
  failedParticipants: string[];
  errors: string[];
}
export interface PaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
  companyFilter?: string;
}
export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface SessionSearchParams {
  searchQuery?: string;
  targetAudience?: string;
  deliveryMode?: string;
  dateFilter?: 'before' | 'after' | 'between';
  dateValue?: Date;
  startDate?: Date;
  endDate?: Date;
  page: number;
  pageSize: number;
}

export interface SessionSearchResult {
  sessions: Session[];
  totalCount: number;
  totalPages: number;
  currentPage: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}