import { useState, useMemo } from 'react';
import type { Participant } from '../types';
interface UseParticipantFiltersReturn {
  searchQuery: string;
  setSearchQuery: (query: string) => void;
  companyFilter: string;
  setCompanyFilter: (company: string) => void;
  sortBy: 'name' | 'email' | 'company' | 'recent';
  setSortBy: (sort: 'name' | 'email' | 'company' | 'recent') => void;
  filteredParticipants: Participant[];
  companies: string[];
}
export const useParticipantFilters = (participants: Participant[]): UseParticipantFiltersReturn => {
  const [searchQuery, setSearchQuery] = useState('');
  const [companyFilter, setCompanyFilter] = useState('');
  const [sortBy, setSortBy] = useState<'name' | 'email' | 'company' | 'recent'>('name');

  const companies = useMemo(() => {
    const uniqueCompanies = Array.from(new Set(participants.map(p => p.companyName).filter(Boolean)));
    return uniqueCompanies.sort();
  }, [participants]);
  const filteredParticipants = useMemo(() => {
    let filtered = participants;

    if (searchQuery.trim()) {
      const query = searchQuery.toLowerCase();
      filtered = filtered.filter(participant =>
        participant.firstName.toLowerCase().includes(query) ||
        participant.lastName.toLowerCase().includes(query) ||
        participant.email.toLowerCase().includes(query) ||
        participant.companyName.toLowerCase().includes(query)
      );
    }

    if (companyFilter) {
      filtered = filtered.filter(participant => participant.companyName === companyFilter);
    }

    filtered.sort((a, b) => {
      switch (sortBy) {
        case 'name':
          return `${a.lastName} ${a.firstName}`.localeCompare(`${b.lastName} ${b.firstName}`);
        case 'email':
          return a.email.localeCompare(b.email);
        case 'company':
          return a.companyName.localeCompare(b.companyName);
        case 'recent':
        default:

          return 0;
      }
    });
    return filtered;
  }, [participants, searchQuery, companyFilter, sortBy]);
  return {
    searchQuery,
    setSearchQuery,
    companyFilter,
    setCompanyFilter,
    sortBy,
    setSortBy,
    filteredParticipants,
    companies,
  };
};