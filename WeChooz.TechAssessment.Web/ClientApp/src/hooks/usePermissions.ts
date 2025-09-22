import { useAuthStore } from '../store/auth';
export function usePermissions() {
  const { user } = useAuthStore();
  const isFormation = user?.role === 'formation';
  const isSales = user?.role === 'sales';
  const hasSessionParticipantAccess = isFormation || isSales;
  return {
    user,
    hasRole: (role: string) => user?.role === role,
    isFormation: () => isFormation,
    isSales: () => isSales,
    canManageCourses: () => isFormation,
    canManageSessions: () => isFormation,
    canManageParticipants: () => hasSessionParticipantAccess,
    canViewCourses: () => isFormation,
    canViewSessions: () => hasSessionParticipantAccess,
    canViewParticipants: () => isFormation,
  };
}