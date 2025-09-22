import { useState, useEffect } from 'react';
import { Container, Title, Text, Button, Box, Flex, Loader, Alert, Group } from '@mantine/core';
import { IconCalendar } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Session } from '../../types';
import { useSessions, useSessionFilters, useCourses } from '../../hooks';
import { sessionsApi } from '../../api';
import {
  SessionStats,
  SessionSearchFilters,
  SessionTable,
  SessionDetailModal,
  SessionEditModal,
  SessionDeleteModal,
} from '../../components/sessions';
export function SessionsPage() {
  const { sessions: rawSessions, loading, error, refetch, removeSession, addSession, updateSession } =
    useSessions();
  const { courses } = useCourses();
  const [enhancedSessions, setEnhancedSessions] = useState<Session[]>([]);
  const {
    searchQuery,
    setSearchQuery,
    deliveryModeFilter,
    setDeliveryModeFilter,
    sortBy,
    setSortBy,
    filteredSessions,
    deliveryModes,
  } = useSessionFilters(enhancedSessions);
  const [selectedSession, setSelectedSession] = useState<Session | null>(null);
  const [detailModalOpened, setDetailModalOpened] = useState(false);
  const [editModalOpened, setEditModalOpened] = useState(false);
  const [editingSession, setEditingSession] = useState<Session | null>(null);
  const [saveLoading, setSaveLoading] = useState(false);
  const [deleteModalOpened, setDeleteModalOpened] = useState(false);
  const [deletingSession, setDeletingSession] = useState<Session | null>(null);
  const [deleteLoading, setDeleteLoading] = useState(false);

  useEffect(() => {
    if (rawSessions.length > 0 && courses.length > 0) {
      const coursesMap = new Map(courses.map(course => [course.id, course]));
      const enhanced = rawSessions.map(session => {
        const course = coursesMap.get(session.courseId);
        return {
          ...session,
          courseName: course?.name || session.courseName || 'Formation inconnue',
          courseShortDescription: course?.shortDescription || session.courseShortDescription || '',
          courseLongDescription: course?.longDescription || session.courseLongDescription || '',
          courseTargetAudience: course?.targetAudience || session.courseTargetAudience || '',
          courseDurationInDays: course?.durationInDays || session.courseDurationInDays || 1,
          courseTrainerFirstName: course?.trainerFirstName || session.courseTrainerFirstName || '',
          courseTrainerLastName: course?.trainerLastName || session.courseTrainerLastName || '',
        };
      });
      setEnhancedSessions(enhanced);
    } else {
      setEnhancedSessions(rawSessions);
    }
  }, [rawSessions, courses]);

  const handleViewSession = (session: Session) => {
    setSelectedSession(session);
    setDetailModalOpened(true);
  };
  const handleEditSession = (session: Session) => {
    setEditingSession(session);
    setEditModalOpened(true);
  };
  const handleDeleteSession = (session: Session) => {
    setDeletingSession(session);
    setDeleteModalOpened(true);
  };
  const handleConfirmDelete = async (session: Session) => {
    setDeleteLoading(true);
    try {

      removeSession(session.id);

      await sessionsApi.delete(session.id);

      setDeleteModalOpened(false);
      setDeletingSession(null);
    } catch (error) {
      if (error instanceof Error) {
      }

      await refetch();
    } finally {
      setDeleteLoading(false);
    }
  };
  const handleCreateSession = () => {
    setEditingSession(null);
    setEditModalOpened(true);
  };
  const handleRefreshSession = async (sessionId: string) => {
    try {

      const [updatedSession, participantCount, maximumPlaces] = await Promise.all([
        sessionsApi.getById(sessionId),
        sessionsApi.getParticipantCount(sessionId),
        sessionsApi.getMaximumPlaces(sessionId),
      ]);

      const enhancedSession = {
        ...updatedSession,
        participantCount,
        remainingCapacity: Math.max(0, maximumPlaces - participantCount),
      };

      updateSession(enhancedSession);

      if (selectedSession?.id === sessionId) {
        setSelectedSession(enhancedSession);
      }
    } catch (error) {
    }
  };
  const handleSaveSession = async (sessionData: Partial<Session>) => {
    setSaveLoading(true);
    try {
      if (editingSession) {

        const updateData = {
          id: editingSession.id,
          ...sessionData,
        } as Session;

        await sessionsApi.update(editingSession.id, updateData);

        await handleRefreshSession(editingSession.id);
      } else {

        const newSession = await sessionsApi.create(
          sessionData as Omit<Session, 'id' | 'participants' | 'availableSpots'>
        );

        const [participantCount, maximumPlaces] = await Promise.all([
          sessionsApi.getParticipantCount(newSession.id),
          sessionsApi.getMaximumPlaces(newSession.id),
        ]);
        const enhancedSession = {
          ...newSession,
          participantCount,
          remainingCapacity: Math.max(0, maximumPlaces - participantCount),
        };

        addSession(enhancedSession);
      }
      setEditModalOpened(false);
      setEditingSession(null);
    } catch (error) {
      if (error instanceof Error) {
      }

      await refetch();
    } finally {
      setSaveLoading(false);
    }
  };
  if (loading) {
    return (
      <Container size='xl' py='xl'>
        <Flex justify='center' align='center' h={400}>
          <Loader size='xl' color={WeChoozColors.primary[500]} />
        </Flex>
      </Container>
    );
  }
  if (error) {
    return (
      <Container size='xl' py='xl'>
        <Alert color='red' title='Erreur'>
          {error}
        </Alert>
      </Container>
    );
  }
  return (
    <Container size='xl' py='xl'>

      <Box mb='xl'>
        <Group justify='space-between' align='flex-end' mb='lg'>
          <div>
            <Title
              order={1}
              size='2.5rem'
              fw={800}
              style={{
                background: `linear-gradient(135deg, ${WeChoozColors.primary[600]} 0%, ${WeChoozColors.primary[400]} 100%)`,
                WebkitBackgroundClip: 'text',
                WebkitTextFillColor: 'transparent',
                backgroundClip: 'text',
              }}
            >
              Gestion des Sessions
            </Title>
            <Text size='lg' c='dimmed' mt='xs'>
              Planifiez et gérez les sessions de formation WeChooz
            </Text>
          </div>
          <Button
            leftSection={<IconCalendar size={20} />}
            variant='gradient'
            gradient={{ from: WeChoozColors.primary[500], to: WeChoozColors.primary[600] }}
            size='lg'
            radius='lg'
            onClick={handleCreateSession}
            style={{
              boxShadow: `0 4px 12px ${WeChoozColors.primary[300]}`,
            }}
          >
            Nouvelle Session
          </Button>
        </Group>

        <SessionStats sessions={enhancedSessions} filteredCount={filteredSessions.length} />

        <SessionSearchFilters
          searchQuery={searchQuery}
          onSearchChange={setSearchQuery}
          deliveryModeFilter={deliveryModeFilter}
          onDeliveryModeChange={setDeliveryModeFilter}
          sortBy={sortBy}
          onSortChange={setSortBy}
          deliveryModes={deliveryModes}
          resultCount={filteredSessions.length}
        />
      </Box>

      <SessionTable
        sessions={filteredSessions}
        searchQuery={searchQuery}
        deliveryModeFilter={deliveryModeFilter}
        onCreateSession={handleCreateSession}
        onViewSession={handleViewSession}
        onEditSession={handleEditSession}
        onDeleteSession={handleDeleteSession}
      />

      <SessionDetailModal
        session={selectedSession}
        opened={detailModalOpened}
        onClose={() => setDetailModalOpened(false)}
        onParticipantsChanged={() => {

          if (selectedSession) {
            handleRefreshSession(selectedSession.id);
          }
        }}
      />

      <SessionEditModal
        session={editingSession}
        courses={courses}
        opened={editModalOpened}
        onClose={() => setEditModalOpened(false)}
        onSave={handleSaveSession}
        loading={saveLoading}
      />

      <SessionDeleteModal
        session={deletingSession}
        opened={deleteModalOpened}
        onClose={() => setDeleteModalOpened(false)}
        onConfirm={handleConfirmDelete}
        loading={deleteLoading}
      />
    </Container>
  );
}