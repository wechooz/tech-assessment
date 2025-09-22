import { useState, useEffect, useCallback } from 'react';
import { participantsApi, sessionsApi } from '../api';
import { notify } from '../utils/notifications';
import type { SessionParticipant, Participant, BulkEnrollResult } from '../types';
export const useSessionParticipants = (sessionId: string | null, options?: { enabled?: boolean }) => {
  const enabled = options?.enabled ?? true;
  const [participants, setParticipants] = useState<SessionParticipant[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const fetchParticipants = useCallback(async () => {
    if (!sessionId) return;
    setLoading(true);
    setError(null);
    try {

      const sessionParticipantsData = await sessionsApi.getParticipants(sessionId);

      if (sessionParticipantsData.length > 0) {

        const allParticipants = await participantsApi.getAll();

        const participantMap = new Map(allParticipants.map(p => [p.id, p]));

        const enrichedParticipants = sessionParticipantsData.map(sp => {

          const possibleParticipantId = sp.participantId || sp.id;
          const participantDetails = participantMap.get(possibleParticipantId);
          return {
            ...sp,
            participantId: possibleParticipantId,
            participantFirstName: participantDetails?.firstName || '',
            participantLastName: participantDetails?.lastName || '',
            participantEmail: participantDetails?.email || '',
            participantCompany: participantDetails?.companyName || '',
          };
        });
        setParticipants(enrichedParticipants);
      } else {
        setParticipants(sessionParticipantsData);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to fetch participants');
    } finally {
      setLoading(false);
    }
  }, [sessionId]);
  useEffect(() => {
    if (!enabled || !sessionId) return;
    fetchParticipants();
  }, [enabled, sessionId, fetchParticipants]);
  const enrollParticipant = useCallback(async (participantId: string) => {
    if (!sessionId) return;
    try {

      await sessionsApi.enrollParticipant(sessionId, participantId);
      await fetchParticipants();
      notify.participants.enrolled(1);
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to enroll participant';
      setError(errorMessage);
      notify.participants.enrollError(errorMessage);
      throw err;
    }
  }, [sessionId, fetchParticipants]);
  const unenrollParticipant = useCallback(async (participantId: string) => {
    if (!sessionId) return;
    try {

      await sessionsApi.unenrollParticipant(sessionId, participantId);
      await fetchParticipants();
      notify.participants.removed();
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to unenroll participant';
      setError(errorMessage);
      notify.participants.removeError(errorMessage);
      throw err;
    }
  }, [sessionId, fetchParticipants]);
  const updateParticipantStatus = useCallback(async (
    _participantId: string,
    _status: 'enrolled' | 'completed' | 'cancelled' | 'no_show'
  ) => {
    if (!sessionId) return;

  }, [sessionId]);
  const bulkEnrollParticipants = useCallback(async (participantIds: string[]): Promise<BulkEnrollResult> => {
    if (!sessionId) throw new Error('Session ID is required');
    try {

      const result = await sessionsApi.bulkEnrollParticipants(sessionId, participantIds);
      await fetchParticipants();

      if (result.failedParticipants.length === 0) {
        notify.participants.enrolled(result.successCount);
      } else if (result.successCount > 0) {
        notify.bulk.partialSuccess(result.successCount, result.failedParticipants.length, 'inscription');
      } else {
        notify.participants.enrollError('Aucun participant n\'a pu être inscrit');
      }
      return result;
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to bulk enroll participants';
      setError(errorMessage);
      notify.participants.enrollError(errorMessage);
      throw err;
    }
  }, [sessionId, fetchParticipants]);
  return {
    participants,
    loading,
    error,
    refetch: fetchParticipants,
    enrollParticipant,
    unenrollParticipant,
    updateParticipantStatus,
    bulkEnrollParticipants,
  };
};
export const useAvailableParticipants = (options?: { enabled?: boolean }) => {
  const enabled = options?.enabled ?? true;
  const [participants, setParticipants] = useState<Participant[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const fetchParticipants = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await participantsApi.getAll();
      setParticipants(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to fetch participants');
    } finally {
      setLoading(false);
    }
  }, []);
  useEffect(() => {
    if (!enabled) return;
    fetchParticipants();
  }, [enabled, fetchParticipants]);
  return {
    participants,
    loading,
    error,
    refetch: fetchParticipants,
  };
};