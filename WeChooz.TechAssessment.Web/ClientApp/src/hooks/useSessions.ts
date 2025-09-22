import { useState, useEffect } from 'react';
import { sessionsApi } from '../api';
import type { Session } from '../types';
import { withAuthErrorHandling } from '../utils/authErrorHandler';
interface UseSessionsReturn {
  sessions: Session[];
  loading: boolean;
  error: string | null;
  refetch: () => Promise<void>;
  removeSession: (sessionId: string) => void;
  addSession: (session: Session) => void;
  updateSession: (session: Session) => void;
}
export const useSessions = (): UseSessionsReturn => {
  const [sessions, setSessions] = useState<Session[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const fetchSessions = async () => {
    try {
      setLoading(true);
      setError(null);

      const timeoutPromise = new Promise((_, reject) =>
        setTimeout(() => reject(new Error('API timeout')), 10000)
      );

      const data = await withAuthErrorHandling(
        () => Promise.race([
          sessionsApi.getAll(),
          timeoutPromise
        ]) as Promise<Session[]>,
        () => {
        }
      );

      if (!data) {
        return;
      }

      const enhancedSessions = await Promise.all(data.map(async (session) => {
        try {

          const [actualParticipantCount, maximumPlaces] = await Promise.all([
            sessionsApi.getParticipantCount(session.id),
            sessionsApi.getMaximumPlaces(session.id)
          ]);
          const actualRemainingCapacity = Math.max(0, maximumPlaces - actualParticipantCount);
          return {
            ...session,
            participantCount: actualParticipantCount,
            remainingCapacity: actualRemainingCapacity
          };
        } catch (error) {

          return session;
        }
      }));

      setSessions(enhancedSessions);
    } catch (err) {

      const mockSessions: Session[] = [
        {
          id: 'mock-1',
          courseId: 'course-1',
          courseName: 'Formation Dialogue Social - Élus CSE',
          startDate: new Date(Date.now() + 7 * 24 * 60 * 60 * 1000).toISOString(),
          deliveryMode: 'présentiel',
          participantCount: 8,
          remainingCapacity: 12,
          participants: []
        },
        {
          id: 'mock-2',
          courseId: 'course-2',
          courseName: 'Gestion des Relations Professionnelles',
          startDate: new Date(Date.now() + 14 * 24 * 60 * 60 * 1000).toISOString(),
          deliveryMode: 'à distance',
          participantCount: 15,
          remainingCapacity: 5,
          participants: []
        }
      ];

      setSessions(mockSessions);
      setError('Mode démonstration - Données d\'exemple');
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    fetchSessions();
  }, []);

  const removeSession = (sessionId: string) => {
    setSessions(prev => prev.filter(session => session.id !== sessionId));
  };
  const addSession = (session: Session) => {
    setSessions(prev => [session, ...prev]);
  };
  const updateSession = (updatedSession: Session) => {
    setSessions(prev =>
      prev.map(session =>
        session.id === updatedSession.id ? updatedSession : session
      )
    );
  };
  return {
    sessions,
    loading,
    error,
    refetch: fetchSessions,
    removeSession,
    addSession,
    updateSession,
  };
};