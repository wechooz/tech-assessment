export enum Audience {
    Presidents = 1,
    Elected = 2,
}

export enum SessionMode {
    InPerson = 1,
    Online = 2,
    Hybrid = 3,
}

export interface Trainer {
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
}

export interface Participant {
    id: number;
    firstName: string;
    lastName: string;
    email: string;
    company: string;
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

export interface SessionFilter {
    targetAudience?: Audience;
    mode?: SessionMode;
    startDateFrom?: string;
    startDateTo?: string;
}