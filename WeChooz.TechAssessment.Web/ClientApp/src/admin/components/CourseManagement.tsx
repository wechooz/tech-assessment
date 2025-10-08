import React, { useState, useEffect } from 'react';
import {
  Stack, Title, Button, Group, TextInput, Table, Badge, ActionIcon, Modal, Paper, Text,
  Select, Textarea, NumberInput, LoadingOverlay, Card, Grid, ThemeIcon
} from '@mantine/core';
import { useDisclosure } from '@mantine/hooks';
import { notifications } from '@mantine/notifications';
import { IconPlus, IconPencil, IconTrash, IconSearch, IconBook, IconUsers, IconClock } from '@tabler/icons-react';
import { Course, CourseCreate, CourseUpdate, Trainer, Audience } from '../types/types';
import AdminApiService from '../services/api';

const CourseManagement: React.FC = () => {
  const [courses, setCourses] = useState<Course[]>([]);
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [filteredCourses, setFilteredCourses] = useState<Course[]>([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedCourse, setSelectedCourse] = useState<Course | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [deleteModalOpened, { open: openDeleteModal, close: closeDeleteModal }] = useDisclosure(false);

  const [formData, setFormData] = useState<CourseCreate>({
    name: '', shortDescription: '', longDescriptionMarkdown: '', durationDays: 1,
    targetAudience: Audience.Elected, maxCapacity: 12, trainerId: 0,
  });

  useEffect(() => { loadData(); }, []);
  useEffect(() => { filterCourses(); }, [courses, searchTerm]);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [coursesData, trainersData] = await Promise.all([
        AdminApiService.getCourses(), AdminApiService.getTrainers()
      ]);
      setCourses(coursesData); setTrainers(trainersData);
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Impossible de charger les données', color: 'red' });
    } finally { setIsLoading(false); }
  };

  const filterCourses = () => {
    const filtered = !searchTerm.trim() ? courses : courses.filter(course =>
      course.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
      course.shortDescription.toLowerCase().includes(searchTerm.toLowerCase())
    );
    setFilteredCourses(filtered);
  };

  const handleSubmit = async () => {
    setIsSubmitting(true);
    try {
      if (selectedCourse) {
        await AdminApiService.updateCourse({ ...formData, id: selectedCourse.id });
        notifications.show({ title: 'Succès', message: 'Cours modifié avec succès', color: 'green' });
      } else {
        await AdminApiService.createCourse(formData);
        notifications.show({ title: 'Succès', message: 'Cours créé avec succès', color: 'green' });
      }
      closeModal(); resetForm(); await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Erreur lors de l\'opération', color: 'red' });
    } finally { setIsSubmitting(false); }
  };

  const handleDelete = async () => {
    if (!selectedCourse) return;
    setIsSubmitting(true);
    try {
      await AdminApiService.deleteCourse(selectedCourse.id);
      notifications.show({ title: 'Succès', message: 'Cours supprimé avec succès', color: 'green' });
      closeDeleteModal(); setSelectedCourse(null); await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Erreur lors de la suppression', color: 'red' });
    } finally { setIsSubmitting(false); }
  };

  const resetForm = () => {
    setFormData({ name: '', shortDescription: '', longDescriptionMarkdown: '', durationDays: 1, targetAudience: Audience.Elected, maxCapacity: 12, trainerId: 0 });
    setSelectedCourse(null);
  };

  const handleEdit = (course: Course) => {
    setSelectedCourse(course);
    setFormData({ ...course, trainerId: course.trainerId });
    openModal();
  };

  const trainerOptions = trainers.map(t => ({ value: t.id.toString(), label: `${t.firstName} ${t.lastName}` }));
  const audienceOptions = [{ value: Audience.Presidents.toString(), label: 'Présidents' }, { value: Audience.Elected.toString(), label: 'Élus' }];

  return (
    <div style={{ position: 'relative' }}>
      <LoadingOverlay visible={isLoading} />
      <Stack gap="md">
        <Group justify="space-between">
          <Title order={2}>Gestion des Cours</Title>
          <Button leftSection={<IconPlus size={16} />} onClick={() => { resetForm(); openModal(); }}>Nouveau cours</Button>
        </Group>

        <Grid>
          <Grid.Col span={4}>
            <Card withBorder p="md">
              <Group gap="sm">
                <ThemeIcon size="lg" color="blue" variant="light"><IconBook size={20} /></ThemeIcon>
                <div><Text size="sm" c="dimmed" fw={500}>Total</Text><Text size="xl" fw={700}>{courses.length}</Text></div>
              </Group>
            </Card>
          </Grid.Col>
        </Grid>

        <TextInput placeholder="Rechercher..." leftSection={<IconSearch size={16} />} value={searchTerm} onChange={(e) => setSearchTerm(e.currentTarget.value)} />

        <Paper withBorder>
          <Table>
            <Table.Thead>
              <Table.Tr><Table.Th>Nom</Table.Th><Table.Th>Description</Table.Th><Table.Th>Public</Table.Th><Table.Th>Durée</Table.Th><Table.Th>Capacité</Table.Th><Table.Th>Actions</Table.Th></Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {filteredCourses.map((course) => (
                <Table.Tr key={course.id}>
                  <Table.Td><Text fw={500}>{course.name}</Text></Table.Td>
                  <Table.Td><Text size="sm" lineClamp={2}>{course.shortDescription}</Text></Table.Td>
                  <Table.Td><Badge color={course.targetAudience === Audience.Presidents ? 'orange' : 'blue'}>{course.targetAudience === Audience.Presidents ? 'Présidents' : 'Élus'}</Badge></Table.Td>
                  <Table.Td><Text size="sm">{course.durationDays}j</Text></Table.Td>
                  <Table.Td><Text size="sm">{course.maxCapacity}</Text></Table.Td>
                  <Table.Td>
                    <Group gap="xs">
                      <ActionIcon variant="light" color="blue" onClick={() => handleEdit(course)}><IconPencil size={16} /></ActionIcon>
                      <ActionIcon variant="light" color="red" onClick={() => { setSelectedCourse(course); openDeleteModal(); }}><IconTrash size={16} /></ActionIcon>
                    </Group>
                  </Table.Td>
                </Table.Tr>
              ))}
            </Table.Tbody>
          </Table>
        </Paper>

        <Modal opened={modalOpened} onClose={closeModal} title="Cours" size="lg">
          <Stack gap="md">
            <TextInput label="Nom" value={formData.name} onChange={(e) => setFormData({ ...formData, name: e.currentTarget.value })} required />
            <TextInput label="Description courte" value={formData.shortDescription} onChange={(e) => setFormData({ ...formData, shortDescription: e.currentTarget.value })} required />
            <Textarea label="Description (Markdown)" rows={4} value={formData.longDescriptionMarkdown} onChange={(e) => setFormData({ ...formData, longDescriptionMarkdown: e.currentTarget.value })} required />
            <Group grow>
              <NumberInput label="Durée (jours)" min={1} max={30} value={formData.durationDays} onChange={(v) => setFormData({ ...formData, durationDays: Number(v) || 1 })} />
              <NumberInput label="Capacité" min={1} max={50} value={formData.maxCapacity} onChange={(v) => setFormData({ ...formData, maxCapacity: Number(v) || 12 })} />
            </Group>
            <Group grow>
              <Select label="Public" data={audienceOptions} value={formData.targetAudience.toString()} onChange={(v) => setFormData({ ...formData, targetAudience: Number(v) as Audience })} />
              <Select label="Formateur" data={trainerOptions} value={formData.trainerId.toString()} onChange={(v) => setFormData({ ...formData, trainerId: Number(v) || 0 })} searchable />
            </Group>
            <Group justify="flex-end">
              <Button variant="subtle" onClick={closeModal}>Annuler</Button>
              <Button onClick={handleSubmit} loading={isSubmitting}>Enregistrer</Button>
            </Group>
          </Stack>
        </Modal>

        <Modal opened={deleteModalOpened} onClose={closeDeleteModal} title="Supprimer" centered>
          <Stack gap="md">
            <Text>Supprimer "<strong>{selectedCourse?.name}</strong>" ?</Text>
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

export default CourseManagement;