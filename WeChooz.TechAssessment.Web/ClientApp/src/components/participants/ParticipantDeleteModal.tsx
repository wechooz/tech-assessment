import React from 'react';
import { Modal, Stack, Text, Group, Button, Box, Alert } from '@mantine/core';
import { IconTrash, IconAlertTriangle } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Participant } from '../../types';
interface ParticipantDeleteModalProps {
  participant: Participant | null;
  opened: boolean;
  onClose: () => void;
  onConfirm: (participant: Participant) => Promise<void>;
  loading?: boolean;
  hasSessions?: boolean;
  checking?: boolean;
}
export const ParticipantDeleteModal: React.FC<ParticipantDeleteModalProps> = ({
  participant,
  opened,
  onClose,
  onConfirm,
  loading = false,
  hasSessions = false,
  checking = false,
}) => {
  if (!participant) return null;
  const confirm = async () => {
    try {
      await onConfirm(participant);
      onClose();
    } catch (error) {
    }
  };
  return (
    <Modal
      opened={opened}
      onClose={onClose}
      size='md'
      centered
      radius='xl'
      title={
        <Group gap='sm'>
          <Box
            style={{
              padding: '10px',
              borderRadius: '12px',
              background: 'linear-gradient(135deg, #ef4444 0%, #dc2626 100%)',
              color: 'white',
              boxShadow: '0 4px 12px rgba(239, 68, 68, 0.3)',
            }}
          >
            <IconTrash size={24} />
          </Box>
          <div>
            <Text size='lg' fw={700} style={{ color: '#dc2626' }}>
              Supprimer le participant
            </Text>
            <Text size='sm' c='dimmed'>
              Cette action est irréversible
            </Text>
          </div>
        </Group>
      }
      styles={{
        header: {
          background: 'linear-gradient(135deg, #fef2f2 0%, #fee2e2 100%)',
          borderBottom: '2px solid #fecaca',
          paddingBottom: '20px',
          borderRadius: '16px 16px 0 0',
        },
        body: { padding: '32px', background: 'linear-gradient(135deg, #fefefe 0%, #fef2f2 100%)' },
        content: {
          borderRadius: '16px',
          overflow: 'hidden',
          boxShadow: `0 20px 40px ${WeChoozColors.primary[300]}`,
        },
      }}
    >
      <Stack gap='lg'>
        {hasSessions && (
          <Alert
            icon={<IconAlertTriangle size={18} />}
            title='Impossible de supprimer'
            color='orange'
            variant='light'
            radius='md'
          >
            <Text size='sm'>
              Ce participant est inscrit à des sessions. Retirez-le d'abord de toutes les sessions.
            </Text>
          </Alert>
        )}
        <Box style={{
          textAlign: 'center',
          padding: '24px 16px',
          background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`,
          borderRadius: '12px',
          border: `1px solid ${WeChoozColors.primary[100]}`
        }}>
          <Text size='xl' fw={700} mb='xs' style={{ color: WeChoozColors.primary[800] }}>
            {participant.firstName} {participant.lastName}
          </Text>
          <Text size='md' c='dimmed' fw={500}>
            {participant.email}
          </Text>
        </Box>
        {!hasSessions && (
          <Text size='sm' c='dimmed' style={{ textAlign: 'center' }}>
            Cette action est irréversible.
          </Text>
        )}
        <Group justify='center' gap='md' mt='lg'>
          <Button
            variant='light'
            color='gray'
            onClick={onClose}
            disabled={loading}
            size='md'
            radius='lg'
            style={{ minWidth: '120px' }}
          >
            Annuler
          </Button>
          <Button
            color={hasSessions ? 'gray' : 'red'}
            onClick={confirm}
            loading={loading || checking}
            disabled={hasSessions || checking}
            variant={hasSessions ? 'light' : 'filled'}
            size='md'
            radius='lg'
            style={{
              minWidth: '120px',
              ...(hasSessions ? { opacity: 0.6 } : { boxShadow: '0 2px 8px rgba(239, 68, 68, 0.3)' })
            }}
          >
            {checking ? 'Vérification...' : 'Supprimer'}
          </Button>
        </Group>
      </Stack>
    </Modal>
  );
};