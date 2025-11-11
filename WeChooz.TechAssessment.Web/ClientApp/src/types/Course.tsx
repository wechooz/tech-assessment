export interface Course {
    id?: number;
    name: string;
    shortDescription: string;
    longDescription: string;
    durationDays: number;
    targetAudience: string;
    maxCapacity: number;
    trainerFullName: string;
}
