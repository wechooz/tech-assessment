import React, { useState } from 'react';
import {
  Modal,
  ScrollArea,
  Stack,
  Text,
  Group,
  Divider,
  Box,
  Badge,
  Grid,
  Card,
  Avatar,
  Progress,
  Title,
  Button,
  ActionIcon,
  Tooltip,
  Alert,
  LoadingOverlay,
} from '@mantine/core';
import {
  IconCalendar,
  IconMapPin,
  IconWifi,
  IconUsers,
  IconMail,
  IconBuilding,
  IconUserPlus,
  IconTrash,
  IconAlertCircle,
  IconRefresh,
} from '@tabler/icons-react';
import { useSessionParticipants } from '../../hooks';
import { WeChoozColors } from '../../theme/colors';
import { ParticipantSelectionModal } from './ParticipantSelectionModal';
import type { Session } from '../../types';
interface SessionDetailModalProps {
  session: Session | null;
  opened: boolean;
  onClose: () => void;
  onParticipantsChanged?: () => void;
}

const styles = {
  gradientPrimary: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
  gradientPrimaryLight: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`,
  gradientPrimary25: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, white 100%)`,
  gradientSecondary25: `linear-gradient(135deg, ${WeChoozColors.secondary[50]} 0%, white 100%)`,
  gradientHeaderLight: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, white 100%)`,
  iconBox: { padding: '8px', borderRadius: '8px', color: 'white' },
  borderPrimary: `1px solid ${WeChoozColors.primary[200]}`,
  borderPrimary100: `1px solid ${WeChoozColors.primary[100]}`,
  borderSecondary: `1px solid ${WeChoozColors.secondary[100]}`,
  borderSecondary200: `1px solid ${WeChoozColors.secondary[200]}`,
  transition: 'all 0.2s ease',
};
const DetailRow: React.FC<{
  icon: React.ComponentType<any>;
  label: string;
  value: string;
  color?: string;
}> = ({ icon: Icon, label, value, color }) => (
  <Card
    padding='md'
    radius='lg'
    style={{
      background: styles.gradientPrimaryLight,
      border: styles.borderPrimary,
      transition: styles.transition,
    }}
  >
    <Group gap='sm'>
      <Box
        style={{
          ...styles.iconBox,
          background: `linear-gradient(135deg, ${color || WeChoozColors.primary[500]} 0%, ${color || WeChoozColors.primary[600]} 100%)`,
        }}
      >
        <Icon size={16} />
      </Box>
      <Stack gap={0}>
        <Text size='xs' c='dimmed' tt='uppercase' fw={700}>
          {label}
        </Text>
        <Text size='sm' fw={600} style={{ color: WeChoozColors.primary[700] }}>
          {value}
        </Text>
      </Stack>
    </Group>
  </Card>
);
export const SessionDetailModal: React.FC<SessionDetailModalProps> = ({
  session,
  opened,
  onClose,
  onParticipantsChanged,
}) => {
  const [showParticipantSelection, setShowParticipantSelection] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const {
    participants: sessionParticipants,
    loading: participantsLoading,
    error: participantsError,
    unenrollParticipant,
    bulkEnrollParticipants,
    refetch: refetchParticipants,
  } = useSessionParticipants(session?.id || null);
  if (!session) return null;
  const participantCount = sessionParticipants.length;
  const availableSpots = session.remainingCapacity ?? session.availableSpots ?? 0;
  const totalCapacity = participantCount + availableSpots;
  const occupancyRate = totalCapacity > 0 ? (participantCount / totalCapacity) * 100 : 0;
  const isPlural = participantCount !== 1;
  const formatDate = (date: string) =>
    new Date(date).toLocaleDateString('fr-FR', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  const deliveryInfo =
    session.deliveryMode === 'présentiel'
      ? { icon: IconMapPin, label: 'Présentiel', color: WeChoozColors.supporting[500] }
      : { icon: IconWifi, label: 'Distance', color: WeChoozColors.primary[500] };
  const getOccupancyColor = (rate: number) =>
    rate >= 80 ? 'red' : rate >= 60 ? 'orange' : rate >= 40 ? 'yellow' : 'green';
  const occupancyColor = getOccupancyColor(occupancyRate);
  const handleAddParticipants = async (participantIds: string[]) => {
    try {
      setActionError(null);
      await bulkEnrollParticipants(participantIds);
      setShowParticipantSelection(false);

      onParticipantsChanged?.();
    } catch (error) {}
  };
  const handleRemoveParticipant = async (participantId: string) => {
    try {
      setActionError(null);
      await unenrollParticipant(participantId);

      onParticipantsChanged?.();
    } catch (error) {}
  };
  const getStatusColor = (status: string) => {
    switch (status) {
      case 'enrolled':
        return 'blue';
      case 'completed':
        return 'green';
      case 'cancelled':
        return 'red';
      case 'no_show':
        return 'orange';
      default:
        return 'gray';
    }
  };
  const getStatusLabel = (status: string) => {
    switch (status) {
      case 'enrolled':
        return 'Inscrit';
      case 'completed':
        return 'Terminé';
      case 'cancelled':
        return 'Annulé';
      case 'no_show':
        return 'Absent';
      default:
        return status;
    }
  };
  return (
    <Modal
      opened={opened}
      onClose={onClose}
      size='xl'
      centered
      radius='xl'
      title={
        <Group gap='sm'>
          <Box style={{ ...styles.iconBox, background: styles.gradientPrimary }}>
            <IconCalendar size={20} />
          </Box>
          <Stack gap={0}>
            <Text size='lg' fw={700} style={{ color: WeChoozColors.primary[700] }}>
              Détails de la session
            </Text>
            <Text size='sm' c='dimmed'>
              {session.courseName || 'Formation inconnue'}
            </Text>
          </Stack>
        </Group>
      }
      styles={{
        title: { width: '100%' },
        header: { background: styles.gradientHeaderLight, borderBottom: styles.borderPrimary, paddingBottom: '16px' },
        body: { padding: '24px' },
        content: { borderRadius: '16px', overflow: 'hidden', boxShadow: `0 20px 40px ${WeChoozColors.primary[300]}` },
      }}
    >
      <ScrollArea h={600}>
        <Stack gap='lg'>
          <Grid>
            <Grid.Col span={6}>
              <DetailRow
                icon={IconCalendar}
                label='Date de début'
                value={formatDate(session.startDate)}
                color={WeChoozColors.primary[500]}
              />
            </Grid.Col>
            <Grid.Col span={6}>
              <DetailRow
                icon={deliveryInfo.icon}
                label='Mode de livraison'
                value={deliveryInfo.label}
                color={deliveryInfo.color}
              />
            </Grid.Col>
            <Grid.Col span={6}>
              <DetailRow
                icon={IconUsers}
                label='Participants inscrits'
                value={`${participantCount} / ${totalCapacity}`}
                color={WeChoozColors.secondary[500]}
              />
            </Grid.Col>
            <Grid.Col span={6}>
              <DetailRow
                icon={IconUsers}
                label='Places disponibles'
                value={`${availableSpots}`}
                color={WeChoozColors.supporting[500]}
              />
            </Grid.Col>
          </Grid>
          <Card
            padding='lg'
            radius='lg'
            style={{ background: styles.gradientPrimary25, border: styles.borderPrimary100 }}
          >
            <Stack gap='md'>
              <Group justify='space-between'>
                <Text fw={600} style={{ color: WeChoozColors.primary[700] }}>
                  Taux d'occupation
                </Text>
                <Badge color={occupancyColor} variant='filled' size='lg' radius='xl'>
                  {Math.round(occupancyRate)}%
                </Badge>
              </Group>
              <Progress value={occupancyRate} color={occupancyColor} size='xl' radius='xl' />
            </Stack>
          </Card>
          <Divider
            label='Participants inscrits'
            labelPosition='center'
            styles={{
              label: { color: WeChoozColors.primary[600], fontWeight: 600 },
            }}
          />
          {actionError && (
            <Alert
              icon={<IconAlertCircle size={16} />}
              title='Erreur'
              color='red'
              variant='light'
              onClose={() => setActionError(null)}
              withCloseButton
            >
              {actionError}
            </Alert>
          )}
          {participantsError && (
            <Alert
              icon={<IconAlertCircle size={16} />}
              title='Erreur de chargement'
              color='red'
              variant='light'
            >
              {participantsError}
            </Alert>
          )}
          <Card
            padding='lg'
            radius='lg'
            style={{ background: styles.gradientSecondary25, border: styles.borderSecondary }}
          >
            <Stack gap='md'>
              <Group justify='space-between'>
                <Title order={4} style={{ color: WeChoozColors.secondary[700] }}>
                  Liste des participants
                </Title>
                <Group gap='sm'>
                  <Badge variant='light' color='blue' size='lg'>
                    {participantCount} participant{isPlural ? 's' : ''}
                  </Badge>
                  <Button
                    size='xs'
                    variant='light'
                    leftSection={<IconRefresh size={14} />}
                    onClick={refetchParticipants}
                    loading={participantsLoading}
                  >
                    Actualiser
                  </Button>
                  <Button
                    size='xs'
                    leftSection={<IconUserPlus size={14} />}
                    onClick={() => setShowParticipantSelection(true)}
                  >
                    Ajouter
                  </Button>
                </Group>
              </Group>
              <Box style={{ position: 'relative' }}>
                <LoadingOverlay visible={participantsLoading} />
                {participantCount > 0 ? (
                  <Grid>
                    {sessionParticipants.map(participant => (
                      <Grid.Col key={participant.id} span={{ base: 12, md: 6 }}>
                        <Card
                          padding='md'
                          radius='md'
                          style={{
                            background: 'white',
                            border: styles.borderSecondary200,
                            transition: styles.transition,
                          }}
                          onMouseEnter={e => {
                            e.currentTarget.style.transform = 'translateY(-2px)';
                            e.currentTarget.style.boxShadow = `0 4px 12px ${WeChoozColors.secondary[100]}`;
                          }}
                          onMouseLeave={e => {
                            e.currentTarget.style.transform = 'translateY(0)';
                            e.currentTarget.style.boxShadow = 'none';
                          }}
                        >
                          <Group gap='md'>
                            <Avatar color={WeChoozColors.secondary[500]} radius='xl' size='lg'>
                              {participant.participantFirstName?.charAt(0) || '?'}
                              {participant.participantLastName?.charAt(0) || '?'}
                            </Avatar>
                            <Stack gap='xs' style={{ flex: 1 }}>
                              <Group justify='space-between'>
                                <Text fw={600} style={{ color: WeChoozColors.secondary[700] }}>
                                  {participant.participantFirstName}{' '}
                                  {participant.participantLastName}
                                </Text>
                                <Tooltip label='Retirer du participant'>
                                  <ActionIcon
                                    color='red'
                                    variant='light'
                                    size='sm'
                                    onClick={() =>
                                      handleRemoveParticipant(
                                        participant.participantId || participant.id
                                      )
                                    }
                                  >
                                    <IconTrash size={14} />
                                  </ActionIcon>
                                </Tooltip>
                              </Group>
                              <Group gap='xs'>
                                <IconMail size={14} color={WeChoozColors.secondary[400]} />
                                <Text size='sm' c='dimmed'>
                                  {participant.participantEmail}
                                </Text>
                              </Group>
                              <Group gap='xs'>
                                <IconBuilding size={14} color={WeChoozColors.secondary[400]} />
                                <Text size='sm' c='dimmed'>
                                  {participant.participantCompany}
                                </Text>
                              </Group>
                              <Badge
                                size='sm'
                                color={getStatusColor(participant.status)}
                                variant='light'
                              >
                                {getStatusLabel(participant.status)}
                              </Badge>
                            </Stack>
                          </Group>
                        </Card>
                      </Grid.Col>
                    ))}
                  </Grid>
                ) : (
                  <Card
                    padding='xl'
                    style={{
                      background: styles.gradientPrimary25,
                      border: styles.borderPrimary100,
                      textAlign: 'center',
                    }}
                  >
                    <Stack align='center' gap='md'>
                      <Box
                        style={{
                          padding: '16px',
                          borderRadius: '50%',
                          background: styles.gradientPrimary,
                          color: 'white',
                        }}
                      >
                        <IconUsers size={24} />
                      </Box>
                      <Stack gap='xs' align='center'>
                        <Text fw={600} style={{ color: WeChoozColors.primary[700] }}>
                          Aucun participant inscrit
                        </Text>
                        <Text size='sm' c='dimmed'>
                          Cette session n'a pas encore de participants inscrits
                        </Text>
                        <Button
                          size='sm'
                          leftSection={<IconUserPlus size={16} />}
                          onClick={() => setShowParticipantSelection(true)}
                        >
                          Ajouter des participants
                        </Button>
                      </Stack>
                    </Stack>
                  </Card>
                )}
              </Box>
            </Stack>
          </Card>
        </Stack>
      </ScrollArea>
      <ParticipantSelectionModal
        sessionId={session.id}
        opened={showParticipantSelection}
        onClose={() => setShowParticipantSelection(false)}
        onParticipantsSelected={handleAddParticipants}
      />
    </Modal>
  );
};
