import React, { useState, useEffect } from 'react';
import {
  Stack,
  Title,
  Button,
  Table,
  Group,
  Text,
  Paper,
  ActionIcon,
  Modal,
  TextInput,
  Loader,
  Alert,
  Badge,
} from '@mantine/core';
import { useDisclosure } from '@mantine/hooks';
import { notifications } from '@mantine/notifications';
import { modals } from '@mantine/modals';
import { IconPlus, IconEdit, IconTrash, IconUser, IconBuilding } from '@tabler/icons-react';
import { Participant, ParticipantCreate, ParticipantUpdate } from '../types/types';
import AdminApiService from '../services/api';

const ParticipantManagement: React.FC = () => {
  const [participants, setParticipants] = useState<Participant[]>([]);
  const [loading, setLoading] = useState(true);
  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [editingParticipant, setEditingParticipant] = useState<Participant | null>(null);
  const [formData, setFormData] = useState<ParticipantCreate>({
    firstName: '',
    lastName: '',
    email: '',
    companyName: '',
  });

  useEffect(() => {
    loadParticipants();
  }, []);

  const loadParticipants = async () => {
    try {
      setLoading(true);
      const data = await AdminApiService.getParticipants();
      setParticipants(data);
    } catch (error) {
      notifications.show({
        title: 'Erreur',
        message: 'Impossible de charger les participants',
        color: 'red',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingParticipant(null);
    setFormData({
      firstName: '',
      lastName: '',
      email: '',
      companyName: '',
    });
    openModal();
  };

  const handleEdit = (participant: Participant) => {
    setEditingParticipant(participant);
    setFormData({
      firstName: participant.firstName,
      lastName: participant.lastName,
      email: participant.email,
      companyName: participant.companyName,
    });
    openModal();
  };

  const handleDelete = (participant: Participant) => {
    modals.openConfirmModal({
      title: 'Supprimer le participant',
      children: (
        <Text>
          Êtes-vous sûr de vouloir supprimer {participant.firstName} {participant.lastName} ?
          Cette action est irréversible.
        </Text>
      ),
      labels: { confirm: 'Supprimer', cancel: 'Annuler' },
      confirmProps: { color: 'red' },
      onConfirm: async () => {
        try {
          await AdminApiService.deleteParticipant(participant.id);
          await loadParticipants();
          notifications.show({
            title: 'Succès',
            message: 'Participant supprimé avec succès',
            color: 'green',
          });
        } catch (error) {
          notifications.show({
            title: 'Erreur',
            message: 'Impossible de supprimer le participant',
            color: 'red',
          });
        }
      },
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    try {
      if (editingParticipant) {
        const updateData: ParticipantUpdate = {
          id: editingParticipant.id,
          ...formData,
        };
        await AdminApiService.updateParticipant(updateData);
        notifications.show({
          title: 'Succès',
          message: 'Participant modifié avec succès',
          color: 'green',
        });
      } else {
        await AdminApiService.createParticipant(formData);
        notifications.show({
          title: 'Succès',
          message: 'Participant créé avec succès',
          color: 'green',
        });
      }
      
      closeModal();
      await loadParticipants();
    } catch (error) {
      notifications.show({
        title: 'Erreur',
        message: editingParticipant ? 'Impossible de modifier le participant' : 'Impossible de créer le participant',
        color: 'red',
      });
    }
  };

  if (loading) {
    return <Loader size="lg" style={{ display: 'block', margin: '2rem auto' }} />;
  }

  return (
    <Stack gap="md">
      <Group justify="space-between">
        <Title order={2}>Gestion des Participants</Title>
        <Button leftSection={<IconPlus size={16} />} onClick={handleCreate}>
          Nouveau Participant
        </Button>
      </Group>

      <Paper withBorder>
        <Table>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Nom</Table.Th>
              <Table.Th>Email</Table.Th>
              <Table.Th>Entreprise</Table.Th>
              <Table.Th>Sessions</Table.Th>
              <Table.Th>Actions</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {participants.length === 0 ? (
              <Table.Tr>
                <Table.Td colSpan={5}>
                  <Text ta="center" c="dimmed" py="xl">
                    Aucun participant trouvé
                  </Text>
                </Table.Td>
              </Table.Tr>
            ) : (
              participants.map((participant) => (
                <Table.Tr key={participant.id}>
                  <Table.Td>
                    <Group gap="xs">
                      <IconUser size={16} color="gray" />
                      <Text>
                        {participant.firstName} {participant.lastName}
                      </Text>
                    </Group>
                  </Table.Td>
                  <Table.Td>{participant.email}</Table.Td>
                  <Table.Td>
                    <Group gap="xs">
                      <IconBuilding size={16} color="gray" />
                      <Text>{participant.companyName}</Text>
                    </Group>
                  </Table.Td>
                  <Table.Td>
                    <Badge variant="light">
                      {participant.sessions?.length || 0} sessions
                    </Badge>
                  </Table.Td>
                  <Table.Td>
                    <Group gap="xs">
                      <ActionIcon
                        variant="subtle"
                        color="blue"
                        onClick={() => handleEdit(participant)}
                      >
                        <IconEdit size={16} />
                      </ActionIcon>
                      <ActionIcon
                        variant="subtle"
                        color="red"
                        onClick={() => handleDelete(participant)}
                      >
                        <IconTrash size={16} />
                      </ActionIcon>
                    </Group>
                  </Table.Td>
                </Table.Tr>
              ))
            )}
          </Table.Tbody>
        </Table>
      </Paper>

      <Modal
        opened={modalOpened}
        onClose={closeModal}
        title={editingParticipant ? 'Modifier le participant' : 'Nouveau participant'}
        size="md"
      >
        <form onSubmit={handleSubmit}>
          <Stack gap="md">
            <TextInput
              label="Prénom"
              required
              value={formData.firstName}
              onChange={(e) => setFormData({ ...formData, firstName: e.target.value })}
            />
            <TextInput
              label="Nom"
              required
              value={formData.lastName}
              onChange={(e) => setFormData({ ...formData, lastName: e.target.value })}
            />
            <TextInput
              label="Email"
              type="email"
              required
              value={formData.email}
              onChange={(e) => setFormData({ ...formData, email: e.target.value })}
            />
            <TextInput
              label="Entreprise"
              required
              value={formData.companyName}
              onChange={(e) => setFormData({ ...formData, companyName: e.target.value })}
            />
            
            <Group justify="flex-end" gap="sm">
              <Button variant="subtle" onClick={closeModal}>
                Annuler
              </Button>
              <Button type="submit">
                {editingParticipant ? 'Modifier' : 'Créer'}
              </Button>
            </Group>
          </Stack>
        </form>
      </Modal>
    </Stack>
  );
};

export default ParticipantManagement;
