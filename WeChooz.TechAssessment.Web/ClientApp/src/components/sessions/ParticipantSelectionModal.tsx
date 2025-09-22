import React, { useState, useMemo } from 'react';
import {
  Modal,
  ScrollArea,
  Stack,
  Text,
  Group,
  Button,
  Checkbox,
  TextInput,
  Card,
  Avatar,
  Badge,
  Box,
  Divider,
  Alert,
  LoadingOverlay,
} from '@mantine/core';
import {
  IconSearch,
  IconUserPlus,
  IconMail,
  IconBuilding,
  IconCheck,
  IconAlertCircle,
} from '@tabler/icons-react';
import { useAvailableParticipants, useSessionParticipants } from '../../hooks';
import { WeChoozColors } from '../../theme/colors';
import type { Participant } from '../../types';
interface ParticipantSelectionModalProps {
  sessionId: string;
  opened: boolean;
  onClose: () => void;
  onParticipantsSelected: (participantIds: string[]) => Promise<void>;
}
const ParticipantCard: React.FC<{
  participant: Participant;
  isSelected: boolean;
  isAlreadyEnrolled: boolean;
  onToggle: () => void;
}> = ({ participant, isSelected, isAlreadyEnrolled, onToggle }) => {
  const canSelect = !isAlreadyEnrolled;
  return (
    <Card
      padding='md'
      radius='md'
      style={{
        background: isAlreadyEnrolled
          ? WeChoozColors.neutral[50]
          : isSelected
            ? WeChoozColors.primary[50]
            : 'white',
        border: isSelected
          ? `2px solid ${WeChoozColors.primary[500]}`
          : `1px solid ${WeChoozColors.neutral[200]}`,
        opacity: isAlreadyEnrolled ? 0.6 : 1,
        cursor: canSelect ? 'pointer' : 'not-allowed',
        transition: 'all 0.2s ease',
      }}
      onClick={canSelect ? onToggle : undefined}
    >
      <Group gap='md'>
        <Checkbox
          checked={isSelected}
          disabled={!canSelect}
          onChange={() => {}}
          color={WeChoozColors.primary[500]}
          style={{ pointerEvents: 'none' }}
        />
        <Avatar color={WeChoozColors.primary[500]} radius='xl' size='md'>
          {participant.firstName.charAt(0)}
          {participant.lastName.charAt(0)}
        </Avatar>
        <Stack gap='xs' style={{ flex: 1 }}>
          <Group justify='space-between'>
            <Text fw={600} size='sm'>
              {participant.firstName} {participant.lastName}
            </Text>
            {isAlreadyEnrolled && (
              <Badge color='green' variant='light' size='sm'>
                Déjà inscrit
              </Badge>
            )}
          </Group>
          <Group gap='xs'>
            <IconMail size={14} color={WeChoozColors.neutral[500]} />
            <Text size='xs' c='dimmed'>
              {participant.email}
            </Text>
          </Group>
          <Group gap='xs'>
            <IconBuilding size={14} color={WeChoozColors.neutral[500]} />
            <Text size='xs' c='dimmed'>
              {participant.companyName}
            </Text>
          </Group>
        </Stack>
      </Group>
    </Card>
  );
};
export const ParticipantSelectionModal: React.FC<ParticipantSelectionModalProps> = ({
  sessionId,
  opened,
  onClose,
  onParticipantsSelected,
}) => {
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedParticipantIds, setSelectedParticipantIds] = useState<string[]>([]);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [submitError, setSubmitError] = useState<string | null>(null);
  const { participants: availableParticipants, loading: loadingAvailable } =
    useAvailableParticipants({ enabled: opened });
  const { participants: enrolledParticipants } = useSessionParticipants(sessionId, {
    enabled: opened,
  });
  const enrolledParticipantIds = useMemo(
    () => new Set(enrolledParticipants.map(p => p.participantId || p.id)),
    [enrolledParticipants]
  );
  const filteredParticipants = useMemo(() => {
    if (!searchTerm.trim()) return availableParticipants;
    const term = searchTerm.toLowerCase();
    return availableParticipants.filter(
      participant =>
        participant.firstName.toLowerCase().includes(term) ||
        participant.lastName.toLowerCase().includes(term) ||
        participant.email.toLowerCase().includes(term) ||
        participant.companyName.toLowerCase().includes(term)
    );
  }, [availableParticipants, searchTerm]);

  const allParticipants = filteredParticipants;
  const handleParticipantToggle = (participantId: string) => {
    setSelectedParticipantIds(prev =>
      prev.includes(participantId)
        ? prev.filter(id => id !== participantId)
        : [...prev, participantId]
    );
  };
  const handleSelectAll = () => {
    const allParticipantIds = allParticipants.map(p => p.id);
    setSelectedParticipantIds(allParticipantIds);
  };
  const handleDeselectAll = () => {
    setSelectedParticipantIds([]);
  };
  const handleSubmit = async () => {
    if (selectedParticipantIds.length === 0) return;
    setIsSubmitting(true);
    setSubmitError(null);
    try {
      await onParticipantsSelected(selectedParticipantIds);
      setSelectedParticipantIds([]);
      onClose();
    } catch (error) {
      setSubmitError(error instanceof Error ? error.message : 'Failed to enroll participants');
    } finally {
      setIsSubmitting(false);
    }
  };
  const handleClose = () => {
    setSelectedParticipantIds([]);
    setSearchTerm('');
    setSubmitError(null);
    onClose();
  };
  return (
    <Modal
      opened={opened}
      onClose={handleClose}
      size='xl'
      centered
      radius='xl'
      title={
        <Group gap='sm'>
          <Box
            style={{
              padding: '8px',
              borderRadius: '8px',
              background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
              color: 'white',
            }}
          >
            <IconUserPlus size={20} />
          </Box>
          <Stack gap={0}>
            <Text size='lg' fw={700} style={{ color: WeChoozColors.primary[700] }}>
              Gérer les participants
            </Text>
            <Text size='sm' c='dimmed'>
              Sélectionnez ou désélectionnez les participants pour cette session
            </Text>
          </Stack>
        </Group>
      }
      styles={{
        title: { width: '100%' },
        header: {
          background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, white 100%)`,
          borderBottom: `2px solid ${WeChoozColors.primary[100]}`,
          paddingBottom: '16px',
        },
        body: { padding: '24px' },
        content: { borderRadius: '16px', overflow: 'hidden', boxShadow: `0 20px 40px ${WeChoozColors.primary[300]}` },
      }}
    >
      <Stack gap='md'>
        {submitError && (
          <Alert icon={<IconAlertCircle size={16} />} title='Erreur' color='red' variant='light'>
            {submitError}
          </Alert>
        )}
        <TextInput
          placeholder='Rechercher par nom, email ou entreprise...'
          leftSection={<IconSearch size={16} />}
          value={searchTerm}
          onChange={e => setSearchTerm(e.target.value)}
        />
        <Group justify='space-between'>
          <Group gap='sm'>
            <Button
              variant='light'
              size='xs'
              onClick={handleSelectAll}
              disabled={allParticipants.length === 0}
            >
              Tout sélectionner
            </Button>
            <Button
              variant='light'
              size='xs'
              onClick={handleDeselectAll}
              disabled={selectedParticipantIds.length === 0}
            >
              Tout désélectionner
            </Button>
          </Group>
          <Text size='sm' c='dimmed'>
            {selectedParticipantIds.length} participant
            {selectedParticipantIds.length !== 1 ? 's' : ''} sélectionné
            {selectedParticipantIds.length !== 1 ? 's' : ''}
          </Text>
        </Group>
        <Divider />
        <Box style={{ position: 'relative' }}>
          <LoadingOverlay visible={loadingAvailable} />
          <ScrollArea h={400}>
            <Stack gap='sm'>
              {allParticipants.length === 0 ? (
                <Card padding='xl' style={{ textAlign: 'center' }}>
                  <Stack align='center' gap='md'>
                    <Box
                      style={{
                        padding: '16px',
                        borderRadius: '50%',
                        background: WeChoozColors.neutral[100],
                        color: WeChoozColors.neutral[500],
                      }}
                    >
                      <IconUserPlus size={24} />
                    </Box>
                    <Text c='dimmed'>
                      {searchTerm ? 'Aucun participant trouvé' : 'Aucun participant disponible'}
                    </Text>
                  </Stack>
                </Card>
              ) : (
                allParticipants.map(participant => (
                  <ParticipantCard
                    key={participant.id}
                    participant={participant}
                    isSelected={selectedParticipantIds.includes(participant.id)}
                    isAlreadyEnrolled={enrolledParticipantIds.has(participant.id)}
                    onToggle={() => handleParticipantToggle(participant.id)}
                  />
                ))
              )}
            </Stack>
          </ScrollArea>
        </Box>
        <Group justify='flex-end' gap='sm'>
          <Button variant='light' onClick={handleClose}>
            Annuler
          </Button>
          <Button
            onClick={handleSubmit}
            disabled={selectedParticipantIds.length === 0 || isSubmitting}
            loading={isSubmitting}
            leftSection={<IconCheck size={16} />}
          >
            Inscrire {selectedParticipantIds.length} participant
            {selectedParticipantIds.length !== 1 ? 's' : ''}
          </Button>
        </Group>
      </Stack>
    </Modal>
  );
};