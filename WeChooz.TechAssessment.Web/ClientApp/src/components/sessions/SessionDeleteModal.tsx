import React from 'react';
import { Modal, Stack, Text, Button, Group, Alert, Box, Badge, Card, Divider } from '@mantine/core';
import {
  IconTrash,
  IconAlertTriangle,
  IconCalendar,
  IconUsers,
  IconMapPin,
  IconWifi,
  IconExclamationMark,
} from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Session } from '../../types';
interface SessionDeleteModalProps {
  session: Session | null;
  opened: boolean;
  onClose: () => void;
  onConfirm: (session: Session) => void;
  loading?: boolean;
}

const styles = {
  gradientRed: 'linear-gradient(135deg, #ef4444 0%, #dc2626 100%)',
  gradientLight: 'linear-gradient(135deg, #fef2f2 0%, white 100%)',
  gradientGray: 'linear-gradient(135deg, #f9fafb 0%, white 100%)',
  borderRed: '1px solid #fecaca',
  borderGray: '1px solid #e5e7eb',
  iconBox: { padding: '8px', borderRadius: '8px', color: 'white' },
  redShadow: '0 4px 12px rgba(239, 68, 68, 0.3)',
};
export const SessionDeleteModal: React.FC<SessionDeleteModalProps> = ({
  session,
  opened,
  onClose,
  onConfirm,
  loading = false,
}) => {
  if (!session) return null;
  const participantCount = session.participantCount || 0;
  const hasParticipants = participantCount > 0;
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
      ? { icon: IconMapPin, label: 'Présentiel', color: 'orange' }
      : { icon: IconWifi, label: 'Distance', color: 'blue' };
  const participantText = `${participantCount} participant${isPlural ? 's' : ''}`;
  const impactText = `Les ${participantCount} participant${isPlural ? 's' : ''} inscrit${isPlural ? 's seront désinscrits' : ' sera désinscrit'} automatiquement. ${isPlural ? 'Ils' : 'Il'} ne recevront pas de notification automatique.`;
  return (
    <Modal
      opened={opened}
      onClose={onClose}
      size='md'
      centered
      radius='xl'
      title={
        <Group gap='sm'>
          <Box style={{ ...styles.iconBox, background: styles.gradientRed }}>
            <IconTrash size={20} />
          </Box>
          <Stack gap={0}>
            <Text size='lg' fw={700} c='red.7'>
              Supprimer la session
            </Text>
            <Text size='sm' c='dimmed'>
              Cette action est irréversible
            </Text>
          </Stack>
        </Group>
      }
      styles={{
        title: { width: '100%' },
        header: { background: styles.gradientLight, borderBottom: styles.borderRed, paddingBottom: '16px' },
        body: { padding: '24px' },
        content: { borderRadius: '16px', overflow: 'hidden', boxShadow: `0 20px 40px ${WeChoozColors.primary[300]}` },
      }}
    >
      <Stack gap='lg'>
        <Alert
          icon={<IconAlertTriangle size={16} />}
          title='Attention'
          color='red'
          variant='light'
          radius='lg'
        >
          <Text size='sm'>
            Vous êtes sur le point de supprimer définitivement cette session.
            {hasParticipants && (
              <Text fw={600} c='red.7' mt='xs'>
                ⚠️ Cette session a des participants inscrits qui seront automatiquement désinscrits.
              </Text>
            )}
          </Text>
        </Alert>
        <Card
          padding='lg'
          radius='lg'
          style={{ background: styles.gradientGray, border: styles.borderGray }}
        >
          <Stack gap='md'>
            <Group justify='space-between' align='flex-start'>
              <Stack gap='xs'>
                <Text fw={700} size='lg' style={{ color: WeChoozColors.primary[700] }}>
                  {session.courseName || 'Formation inconnue'}
                </Text>
                <Group gap='xs'>
                  <IconCalendar size={16} color={WeChoozColors.primary[500]} />
                  <Text size='sm' c='dimmed'>
                    {formatDate(session.startDate)}
                  </Text>
                </Group>
                <Badge
                  leftSection={<deliveryInfo.icon size={12} />}
                  color={deliveryInfo.color}
                  variant='light'
                  radius='md'
                >
                  {deliveryInfo.label}
                </Badge>
              </Stack>
              {hasParticipants && (
                <Badge
                  leftSection={<IconUsers size={12} />}
                  color='orange'
                  variant='filled'
                  size='lg'
                  radius='xl'
                >
                  {participantText}
                </Badge>
              )}
            </Group>
            {hasParticipants && (
              <>
                <Divider />
                <Box>
                  <Group gap='xs' mb='xs'>
                    <IconExclamationMark size={16} color='#f59e0b' />
                    <Text size='sm' fw={600} c='orange.7'>
                      Impact sur les participants :
                    </Text>
                  </Group>
                  <Text size='sm' c='dimmed' pl='md'>
                    {impactText}
                  </Text>
                </Box>
              </>
            )}
          </Stack>
        </Card>
        <Box
          p='lg'
          style={{
            background: styles.gradientLight,
            border: styles.borderRed,
            borderRadius: '12px',
          }}
        >
          <Group gap='sm'>
            <IconTrash size={20} color='#dc2626' />
            <Stack gap='xs' style={{ flex: 1 }}>
              <Text fw={600} c='red.7'>
                Confirmez-vous la suppression de cette session ?
              </Text>
              <Text size='sm' c='dimmed'>
                Cette action ne peut pas être annulée.
              </Text>
            </Stack>
          </Group>
        </Box>
        <Group justify='flex-end' gap='md' pt='md'>
          <Button variant='subtle' color='gray' onClick={onClose} disabled={loading}>
            Annuler
          </Button>
          <Button
            color='red'
            leftSection={<IconTrash size={16} />}
            loading={loading}
            onClick={() => onConfirm(session)}
            style={{ background: styles.gradientRed, boxShadow: styles.redShadow }}
          >
            Supprimer définitivement
          </Button>
        </Group>
      </Stack>
    </Modal>
  );
};
