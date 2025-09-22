import { useState, useEffect, useMemo } from 'react';
import { Container, Stack, Loader, Alert } from '@mantine/core';
import { IconAlertCircle } from '@tabler/icons-react';
import { SearchFilters } from './SearchFilters';
import { SessionsList } from './SessionsList';
import { useSessionSearch } from '../../hooks/useSessionSearch';
import { WeChoozColors } from '../../theme/colors';
import type { SessionSearchParams } from '../../types';

interface SessionSearchProps {
  colors?: typeof WeChoozColors;
}

export function SessionSearch({ colors = WeChoozColors }: SessionSearchProps) {

  const [searchQuery, setSearchQuery] = useState('');
  const [targetAudienceFilter, setTargetAudienceFilter] = useState<string | null>(null);
  const [deliveryModeFilter, setDeliveryModeFilter] = useState<string | null>(null);
  const [dateFilter, setDateFilter] = useState<'before' | 'after' | 'between' | null>(null);
  const [dateValue, setDateValue] = useState<Date | null>(null);
  const [startDate, setStartDate] = useState<Date | null>(null);
  const [endDate, setEndDate] = useState<Date | null>(null);
  const [selectedSession, setSelectedSession] = useState<any>(null);
  const [modalOpened, setModalOpened] = useState(false);

  const { searchResults, loading, error, searchSessions, resetSearch } = useSessionSearch();

  useEffect(() => {
    const searchParams: SessionSearchParams = {
      ...(searchQuery && { searchQuery }),
      ...(targetAudienceFilter && { targetAudience: targetAudienceFilter }),
      ...(deliveryModeFilter && { deliveryMode: deliveryModeFilter }),
      ...(dateFilter && { dateFilter }),
      ...(dateValue && { dateValue }),
      ...(startDate && { startDate }),
      ...(endDate && { endDate }),
      page: 1,
      pageSize: 20
    };

    const hasFilters = searchQuery || targetAudienceFilter || deliveryModeFilter || dateFilter;

    if (hasFilters) {
      searchSessions(searchParams);
    } else {
      resetSearch();
    }
  }, [searchQuery, targetAudienceFilter, deliveryModeFilter, dateFilter, dateValue, startDate, endDate, searchSessions, resetSearch]);

  const sessionCounts = useMemo(() => {
    const sessions = searchResults?.sessions || [];
    const presentiel = sessions.filter(s => s.deliveryMode === 'présentiel').length;
    const distance = sessions.filter(s => s.deliveryMode === 'à distance').length;
    return { presentiel, distance };
  }, [searchResults]);

  const handleResetFilters = () => {
    setSearchQuery('');
    setTargetAudienceFilter(null);
    setDeliveryModeFilter(null);
    setDateFilter(null);
    setDateValue(null);
    setStartDate(null);
    setEndDate(null);
    resetSearch();
  };

  const handleOpenSessionDetails = (session: any) => {
    setSelectedSession(session);
    setModalOpened(true);
  };

  const handleCloseModal = () => {
    setModalOpened(false);
    setSelectedSession(null);
  };

  return (
    <Container size="xl" py="xl">
      <Stack gap="xl">
        {}
        <SearchFilters
          searchQuery={searchQuery}
          setSearchQuery={setSearchQuery}
          targetAudienceFilter={targetAudienceFilter}
          setTargetAudienceFilter={setTargetAudienceFilter}
          deliveryModeFilter={deliveryModeFilter}
          setDeliveryModeFilter={setDeliveryModeFilter}
          dateFilter={dateFilter}
          setDateFilter={setDateFilter}
          dateValue={dateValue}
          setDateValue={setDateValue}
          startDate={startDate}
          setStartDate={setStartDate}
          endDate={endDate}
          setEndDate={setEndDate}
          onReset={handleResetFilters}
          colors={colors}
        />

        {}
        {loading && (
          <Stack align="center" py="xl">
            <Loader size="lg" color={colors.primary[500]} />
          </Stack>
        )}

        {}
        {error && (
          <Alert
            icon={<IconAlertCircle size={16} />}
            title="Erreur de recherche"
            color="red"
            radius="lg"
          >
            {error}
          </Alert>
        )}

        {}
        {!loading && !error && (
          <SessionsList
            searchResults={searchResults}
            searchQuery={searchQuery}
            presentielSessions={sessionCounts.presentiel}
            distanceSessions={sessionCounts.distance}
            selectedSession={selectedSession}
            opened={modalOpened}
            onOpenSessionDetails={handleOpenSessionDetails}
            onCloseModal={handleCloseModal}
            onResetFilters={handleResetFilters}
            colors={colors}
          />
        )}
      </Stack>
    </Container>
  );
}