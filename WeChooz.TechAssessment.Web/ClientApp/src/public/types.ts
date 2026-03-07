export type TargetAudience = "Elu" | "PresidentCSE";
export type DeliveryMode = "InPerson" | "Remote";

export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface SessionListItem {
  id: string;
  courseId: string;
  courseName: string;
  shortDescription: string;
  targetAudience: TargetAudience;
  startDate: string;
  durationInDays: number;
  deliveryMode: DeliveryMode;
  maxCapacity: number;
  remainingCapacity: number;
  trainerFirstName: string;
  trainerLastName: string;
}

export interface SessionDetail extends SessionListItem {
  longDescription: string;
  createdAt: string;
  updatedAt: string;
}

export interface SessionFilters {
  targetAudience?: TargetAudience;
  deliveryMode?: DeliveryMode;
  fromDate?: string;
  toDate?: string;
}
