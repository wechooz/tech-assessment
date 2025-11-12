export interface Session {
    id?: number;
    startDate: string;
    mode: string;
    courseId: number;
    remainingSeats?: number;
    courseName?: string;
    course: {
        longDescription: string;
        trainerFullName: string;
    };
}
