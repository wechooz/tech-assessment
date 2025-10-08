import React, { useState, useEffect } from 'react';
import {
  Stack, Title, Button, Group, TextInput, Table, ActionIcon, Modal, Paper, Text,
  LoadingOverlay, Card, Grid, ThemeIcon, Badge
} from '@mantine/core';
import { useDisclosure } from '@mantine/hooks';
import { notifications } from '@mantine/notifications';
import { IconPlus, IconPencil, IconTrash, IconSearch, IconChalkboard } from '@tabler/icons-react';
import { Trainer, TrainerCreate, TrainerUpdate } from '../types/types';
import AdminApiService from '../services/api';

const TrainerManagement: React.FC = () => {
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [filteredTrainers, setFilteredTrainers] = useState<Trainer[]>([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedTrainer, setSelectedTrainer] = useState<Trainer | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [deleteModalOpened, { open: openDeleteModal, close: closeDeleteModal }] = useDisclosure(false);

  const [formData, setFormData] = useState<TrainerCreate>({
    firstName: '', lastName: '',
  });

  useEffect(() => { loadData(); }, []);
  useEffect(() => { filterTrainers(); }, [trainers, searchTerm]);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const trainersData = await AdminApiService.getTrainers();
      setTrainers(trainersData);
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Impossible de charger les formateurs', color: 'red' });
    } finally { setIsLoading(false); }
  };

  const filterTrainers = () => {
    const filtered = !searchTerm.trim() ? trainers : trainers.filter(trainer =>
      trainer.firstName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      trainer.lastName.toLowerCase().includes(searchTerm.toLowerCase())
    );
    setFilteredTrainers(filtered);
  };

  const handleSubmit = async () => {
    if (!formData.firstName.trim() || !formData.lastName.trim()) {
      notifications.show({ title: 'Erreur', message: 'Prénom et nom sont requis', color: 'red' });
      return;
    }
    
    setIsSubmitting(true);
    try {
      if (selectedTrainer) {
        await AdminApiService.updateTrainer({ ...formData, id: selectedTrainer.id });
        notifications.show({ title: 'Succès', message: 'Formateur modifié avec succès', color: 'green' });
      } else {
        await AdminApiService.createTrainer(formData);
        notifications.show({ title: 'Succès', message: 'Formateur créé avec succès', color: 'green' });
      }
      closeModal(); resetForm(); await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Erreur lors de l\'opération', color: 'red' });
    } finally { setIsSubmitting(false); }
  };

  const handleDelete = async () => {
    if (!selectedTrainer) return;
    setIsSubmitting(true);
    try {
      await AdminApiService.deleteTrainer(selectedTrainer.id);
      notifications.show({ title: 'Succès', message: 'Formateur supprimé avec succès', color: 'green' });
      closeDeleteModal(); setSelectedTrainer(null); await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Impossible de supprimer (cours assignés)', color: 'red' });
    } finally { setIsSubmitting(false); }
  };

  const resetForm = () => {
    setFormData({ firstName: '', lastName: '' });
    setSelectedTrainer(null);
  };

  const handleEdit = (trainer: Trainer) => {
    setSelectedTrainer(trainer);
    setFormData({ firstName: trainer.firstName, lastName: trainer.lastName });
    openModal();
  };

  return (
    <div style={{ position: 'relative' }}>
      <LoadingOverlay visible={isLoading} />
      <Stack gap="md">
        <Group justify="space-between">
          <Title order={2}>Gestion des Formateurs</Title>
          <Button leftSection={<IconPlus size={16} />} onClick={() => { resetForm(); openModal(); }}>Nouveau formateur</Button>
        </Group>

        <Grid>
          <Grid.Col span={6}>
            <Card withBorder p="md">
              <Group gap="sm">
                <ThemeIcon size="lg" color="grape" variant="light"><IconChalkboard size={20} /></ThemeIcon>
                <div><Text size="sm" c="dimmed" fw={500}>Total Formateurs</Text><Text size="xl" fw={700}>{trainers.length}</Text></div>
              </Group>
            </Card>
          </Grid.Col>
        </Grid>

        <TextInput placeholder="Rechercher par nom ou prénom..." leftSection={<IconSearch size={16} />} value={searchTerm} onChange={(e) => setSearchTerm(e.currentTarget.value)} />

        <Paper withBorder>
          <Table>
            <Table.Thead>
              <Table.Tr><Table.Th>Prénom</Table.Th><Table.Th>Nom</Table.Th><Table.Th>Cours assignés</Table.Th><Table.Th>Actions</Table.Th></Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {filteredTrainers.map((trainer) => (
                <Table.Tr key={trainer.id}>
                  <Table.Td><Text fw={500}>{trainer.firstName}</Text></Table.Td>
                  <Table.Td><Text fw={500}>{trainer.lastName}</Text></Table.Td>
                  <Table.Td>
                    {trainer.courses && trainer.courses.length > 0 ? (
                      <Group gap="xs">
                        <Badge color="blue">{trainer.courses.length} cours</Badge>
                      </Group>
                    ) : (
                      <Text size="sm" c="dimmed">Aucun cours</Text>
                    )}
                  </Table.Td>
                  <Table.Td>
                    <Group gap="xs">
                      <ActionIcon variant="light" color="blue" onClick={() => handleEdit(trainer)}><IconPencil size={16} /></ActionIcon>
                      <ActionIcon variant="light" color="red" onClick={() => { setSelectedTrainer(trainer); openDeleteModal(); }}><IconTrash size={16} /></ActionIcon>
                    </Group>
                  </Table.Td>
                </Table.Tr>
              ))}
            </Table.Tbody>
          </Table>
          {filteredTrainers.length === 0 && <Text ta="center" c="dimmed" py="xl">Aucun formateur trouvé</Text>}
        </Paper>

        <Modal opened={modalOpened} onClose={closeModal} title={selectedTrainer ? 'Modifier le formateur' : 'Nouveau formateur'}>
          <Stack gap="md">
            <TextInput label="Prénom" placeholder="Prénom" value={formData.firstName} onChange={(e) => setFormData({ ...formData, firstName: e.currentTarget.value })} required />
            <TextInput label="Nom" placeholder="Nom de famille" value={formData.lastName} onChange={(e) => setFormData({ ...formData, lastName: e.currentTarget.value })} required />
            <Group justify="flex-end" mt="md">
              <Button variant="subtle" onClick={closeModal}>Annuler</Button>
              <Button onClick={handleSubmit} loading={isSubmitting}>{selectedTrainer ? 'Modifier' : 'Créer'}</Button>
            </Group>
          </Stack>
        </Modal>

        <Modal opened={deleteModalOpened} onClose={closeDeleteModal} title="Confirmer la suppression" centered>
          <Stack gap="md">
            <Text>Êtes-vous sûr de vouloir supprimer le formateur "<strong>{selectedTrainer?.firstName} {selectedTrainer?.lastName}</strong>" ?</Text>
            <Text size="sm" c="dimmed">Cette action ne sera possible que si le formateur n'a aucun cours assigné.</Text>
            <Group justify="flex-end">
              <Button variant="subtle" onClick={closeDeleteModal}>Annuler</Button>
              <Button color="red" onClick={handleDelete} loading={isSubmitting}>Supprimer</Button>
            </Group>
          </Stack>
        </Modal>
      </Stack>
    </div>
  );
};

export default TrainerManagement;