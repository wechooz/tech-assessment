import { useState, useMemo } from 'react';
import type { Session } from '../types';
interface UseSessionFiltersReturn {
  searchQuery: string;
  setSearchQuery: (query: string) => void;
  deliveryModeFilter: string;
  setDeliveryModeFilter: (mode: string) => void;
  sortBy: 'date' | 'course' | 'capacity' | 'participants';
  setSortBy: (sort: 'date' | 'course' | 'capacity' | 'participants') => void;
  filteredSessions: Session[];
  deliveryModes: string[];
}
export const useSessionFilters = (sessions: Session[]): UseSessionFiltersReturn => {
  const [searchQuery, setSearchQuery] = useState('');
  const [deliveryModeFilter, setDeliveryModeFilter] = useState('');
  const [sortBy, setSortBy] = useState<'date' | 'course' | 'capacity' | 'participants'>('date');

  const deliveryModes = useMemo(() => {
    const modes = Array.from(new Set(sessions.map(s => s.deliveryMode)));
    return modes.sort();
  }, [sessions]);
  const filteredSessions = useMemo(() => {
    let filtered = sessions;

    if (searchQuery.trim()) {
      const query = searchQuery.toLowerCase();
      filtered = filtered.filter(session =>
        session.courseName?.toLowerCase().includes(query) ||
        session.deliveryMode.toLowerCase().includes(query) ||
        new Date(session.startDate).toLocaleDateString('fr-FR').includes(query)
      );
    }

    if (deliveryModeFilter) {
      filtered = filtered.filter(session => session.deliveryMode === deliveryModeFilter);
    }

    filtered.sort((a, b) => {
      switch (sortBy) {
        case 'date':
          return new Date(a.startDate).getTime() - new Date(b.startDate).getTime();
        case 'course':
          return (a.courseName || '').localeCompare(b.courseName || '');
        case 'capacity':
          return (b.remainingCapacity ?? b.availableSpots ?? 0) - (a.remainingCapacity ?? a.availableSpots ?? 0);
        case 'participants':
          return (b.participantCount ?? b.participants?.length ?? 0) - (a.participantCount ?? a.participants?.length ?? 0);
        default:
          return 0;
      }
    });
    return filtered;
  }, [sessions, searchQuery, deliveryModeFilter, sortBy]);
  return {
    searchQuery,
    setSearchQuery,
    deliveryModeFilter,
    setDeliveryModeFilter,
    sortBy,
    setSortBy,
    filteredSessions,
    deliveryModes,
  };
};