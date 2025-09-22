import { useState, useEffect } from 'react';
import { participantsApi } from '../api';
import type { Participant } from '../types';
interface UseParticipantsReturn {
  participants: Participant[];
  loading: boolean;
  error: string | null;
  refetch: () => Promise<void>;
  removeParticipant: (participantId: string) => void;
  addParticipant: (participant: Participant) => void;
  updateParticipant: (participant: Participant) => void;
}
export const useParticipants = (): UseParticipantsReturn => {
  const [participants, setParticipants] = useState<Participant[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const fetchParticipants = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await participantsApi.getAll();
      setParticipants(data);
    } catch (err) {
      setError('Erreur lors du chargement des participants');
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    fetchParticipants();
  }, []);

  const removeParticipant = (participantId: string) => {
    setParticipants(prev => prev.filter(participant => participant.id !== participantId));
  };
  const addParticipant = (participant: Participant) => {
    setParticipants(prev => [participant, ...prev]);
  };
  const updateParticipant = (updatedParticipant: Participant) => {
    setParticipants(prev =>
      prev.map(participant =>
        participant.id === updatedParticipant.id ? updatedParticipant : participant
      )
    );
  };
  return {
    participants,
    loading,
    error,
    refetch: fetchParticipants,
    removeParticipant,
    addParticipant,
    updateParticipant,
  };
};