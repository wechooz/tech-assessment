import { useState, useEffect } from 'react';
import { Container, Stack, Box, Loader, Alert, Flex, Text } from '@mantine/core';
import { coursesApi } from '../../api';
import { useSessions } from '../../hooks';
import { useSessionSearch } from '../../hooks/useSessionSearch';
import { WeChoozColors } from '../../theme/colors';
import type { Session, SessionSearchParams } from '../../types';
import {
  HeroSection,
  StatsSection,
  SearchFilters,
  SessionsList,
  CTASection,
  Footer,
} from '../../components/home';

interface SessionWithCourse extends Session {
  courseName: string;
  courseShortDescription: string;
  courseLongDescription: string;
  courseTargetAudience: string;
  courseDurationInDays: number;
  courseTrainerFirstName: string;
  courseTrainerLastName: string;
}

export function HomePage() {
  const { sessions: sessionsData, loading, error } = useSessions();
  const { searchResults, searchSessions, resetSearch } = useSessionSearch();
  const [sessions, setSessions] = useState<SessionWithCourse[]>([]);
  const [selectedSession, setSelectedSession] = useState<SessionWithCourse | null>(null);
  const [opened, setOpened] = useState(false);
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [targetAudienceFilter, setTargetAudienceFilter] = useState<string | null>(null);
  const [deliveryModeFilter, setDeliveryModeFilter] = useState<string | null>(null);
  const [dateFilter, setDateFilter] = useState<'before' | 'after' | 'between' | null>(null);
  const [dateValue, setDateValue] = useState<Date | null>(null);
  const [startDate, setStartDate] = useState<Date | null>(null);
  const [endDate, setEndDate] = useState<Date | null>(null);

  useEffect(() => {
    const fetchSessionsWithCoursesAndParticipants = async () => {
      if (sessionsData.length === 0) return;
      try {
        const coursesData = await coursesApi.getAll();
        const coursesMap = new Map(coursesData.map(course => [course.id, course]));
        const transformedSessions: SessionWithCourse[] = sessionsData.map(session => {
          const course = coursesMap.get(session.courseId);

          const actualParticipantCount = session.participantCount || 0;
          const maxCapacity = course?.maxCapacity || 20;
          const calculatedRemainingCapacity = Math.max(0, maxCapacity - actualParticipantCount);
          return {
            ...session,
            courseName: course?.name || session.courseName || 'Formation WeChooz',
            courseShortDescription:
              course?.shortDescription || 'Formation spécialisée en dialogue social',
            courseLongDescription:
              course?.longDescription ||
              'Formation complète dédiée aux compétences en dialogue social et gestion des relations professionnelles.',
            courseTargetAudience: course?.targetAudience || 'élu',
            courseDurationInDays: course?.durationInDays || 2,
            courseTrainerFirstName: course?.trainerFirstName || 'Jean',
            courseTrainerLastName: course?.trainerLastName || 'Dupont',
            participantCount: actualParticipantCount,
            remainingCapacity: calculatedRemainingCapacity,
          };
        });
        setSessions(transformedSessions);

      } catch (err) {
      }
    };
    fetchSessionsWithCoursesAndParticipants();
  }, [sessionsData]);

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
      pageSize: 50
    };

    const hasFilters = searchQuery || targetAudienceFilter || deliveryModeFilter || dateFilter;

    if (hasFilters) {
      searchSessions(searchParams);
    } else {
      resetSearch();
    }
  }, [searchQuery, targetAudienceFilter, deliveryModeFilter, dateFilter, dateValue, startDate, endDate, searchSessions, resetSearch]);

  const openSessionDetails = (session: SessionWithCourse) => {
    setSelectedSession(session);
    setOpened(true);
  };
  const closeModal = () => {
    setSelectedSession(null);
    setOpened(false);
  };
  const resetFilters = () => {
    setSearchQuery('');
    setTargetAudienceFilter(null);
    setDeliveryModeFilter(null);
    setDateFilter(null);
    setDateValue(null);
    setStartDate(null);
    setEndDate(null);
    resetSearch();
  };

  const totalSessions = sessions.length;
  const totalParticipants = sessions.reduce(
    (sum, session) => sum + (session.participantCount || 0),
    0
  );
  const availableSpots = sessions.reduce(
    (sum, session) => sum + (session.remainingCapacity || 0),
    0
  );
  const presentielSessions = sessions.filter(
    session => session.deliveryMode === 'présentiel'
  ).length;
  const distanceSessions = sessions.filter(session => session.deliveryMode === 'à distance').length;
  const { primary: p, neutral: n, secondary: s, supporting: sp } = WeChoozColors;

  if (loading)
    return (
      <Container size='xl' py='xl'>
        <Flex justify='center' align='center' h={400}>
          <Loader size='xl' color={p[500]} />
        </Flex>
      </Container>
    );
  if (error && sessions.length === 0)
    return (
      <Container size='xl' py='xl'>
        <Alert color='orange' title='Mode Démonstration'>
          {error}
        </Alert>
      </Container>
    );

  return (
    <Box>
      {error && (
        <Box
          style={{
            background: `linear-gradient(135deg, #FF8C42 0%, #FF6B35 100%)`,
            color: 'white',
            padding: '12px 0',
            textAlign: 'center',
          }}
        >
          <Container size='xl'>
            <Text size='sm' fw={600}>
              🚀 Mode Démonstration - Données d'exemple affichées
            </Text>
          </Container>
        </Box>
      )}
      <HeroSection colors={{ primary: p, secondary: s, supporting: sp }} />
      <Container size='xl' py='xl'>
        <Stack gap='xl'>
          <StatsSection
            totalSessions={totalSessions}
            totalParticipants={totalParticipants}
            availableSpots={availableSpots}
            colors={{ primary: p, secondary: s, supporting: sp, neutral: n }}
          />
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
            onReset={resetFilters}
            colors={{ primary: p, neutral: n }}
          />
          <SessionsList
            searchResults={searchResults}
            filteredSessions={searchResults ? [] : sessions}
            searchQuery={searchQuery}
            presentielSessions={presentielSessions}
            distanceSessions={distanceSessions}
            selectedSession={selectedSession}
            opened={opened}
            onOpenSessionDetails={openSessionDetails}
            onCloseModal={closeModal}
            onResetFilters={resetFilters}
            colors={{ primary: p, secondary: s, supporting: sp, neutral: n }}
          />
          <CTASection colors={{ primary: p }} />
        </Stack>
      </Container>
      <Footer colors={{ primary: p, neutral: n }} />
    </Box>
  );
}