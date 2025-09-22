import { useState, useCallback } from 'react';
import { sessionsApi } from '../api/client';
import type { SessionSearchParams, SessionSearchResult } from '../types';

export const useSessionSearch = () => {
  const [searchResults, setSearchResults] = useState<SessionSearchResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const searchSessions = useCallback(async (params: SessionSearchParams) => {
    setLoading(true);
    setError(null);

    try {
      const result = await sessionsApi.search(params);
      setSearchResults(result);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'An error occurred while searching sessions');
      setSearchResults(null);
    } finally {
      setLoading(false);
    }
  }, []);

  const resetSearch = useCallback(() => {
    setSearchResults(null);
    setError(null);
  }, []);

  return {
    searchResults,
    loading,
    error,
    searchSessions,
    resetSearch
  };
};