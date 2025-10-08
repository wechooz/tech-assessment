import React, { useState, useEffect } from 'react';
import {
  Stack, Title, Button, Group, TextInput, Table, Badge, ActionIcon, Modal, Paper, Text,
  Select, LoadingOverlay, Card, Grid, ThemeIcon, MultiSelect, Alert
} from '@mantine/core';
import { DateInput } from '@mantine/dates';
import { useDisclosure } from '@mantine/hooks';
import { notifications } from '@mantine/notifications';
import {
  IconPlus, IconPencil, IconTrash, IconSearch, IconCalendar, IconUsers, IconUserPlus, IconUserMinus
} from '@tabler/icons-react';
import { Session, SessionCreate, SessionUpdate, Course, Participant, SessionMode } from '../types/types';
import AdminApiService from '../services/api';

const SessionManagement: React.FC = () => {
  const [sessions, setSessions] = useState<Session[]>([]);
  const [courses, setCourses] = useState<Course[]>([]);
  const [participants, setParticipants] = useState<Participant[]>([]);
  const [filteredSessions, setFilteredSessions] = useState<Session[]>([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedSession, setSelectedSession] = useState<Session | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [deleteModalOpened, { open: openDeleteModal, close: closeDeleteModal }] = useDisclosure(false);
  const [enrollModalOpened, { open: openEnrollModal, close: closeEnrollModal }] = useDisclosure(false);

  const [formData, setFormData] = useState<SessionCreate>({
    courseId: 0, startDate: new Date().toISOString().split('T')[0], mode: SessionMode.InPerson,
  });
  const [selectedParticipantIds, setSelectedParticipantIds] = useState<string[]>([]);

  useEffect(() => { loadData(); }, []);
  useEffect(() => { filterSessions(); }, [sessions, searchTerm]);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [sessionsData, coursesData, participantsData] = await Promise.all([
        AdminApiService.getSessions(), AdminApiService.getCourses(), AdminApiService.getParticipants()
      ]);
      setSessions(sessionsData); setCourses(coursesData); setParticipants(participantsData);
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Impossible de charger les données', color: 'red' });
    } finally { setIsLoading(false); }
  };

  const filterSessions = () => {
    const filtered = !searchTerm.trim() ? sessions : sessions.filter(session =>
      session.course?.name.toLowerCase().includes(searchTerm.toLowerCase())
    );
    setFilteredSessions(filtered);
  };

  const handleSubmit = async () => {
    setIsSubmitting(true);
    try {
      if (selectedSession) {
        await AdminApiService.updateSession({ ...formData, id: selectedSession.id });
        notifications.show({ title: 'Succès', message: 'Session modifiée', color: 'green' });
      } else {
        await AdminApiService.createSession(formData);
        notifications.show({ title: 'Succès', message: 'Session créée', color: 'green' });
      }
      closeModal(); resetForm(); await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Erreur lors de l\'opération', color: 'red' });
    } finally { setIsSubmitting(false); }
  };

  const handleDelete = async () => {
    if (!selectedSession) return;
    setIsSubmitting(true);
    try {
      await AdminApiService.deleteSession(selectedSession.id);
      notifications.show({ title: 'Succès', message: 'Session supprimée', color: 'green' });
      closeDeleteModal(); setSelectedSession(null); await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Erreur lors de la suppression', color: 'red' });
    } finally { setIsSubmitting(false); }
  };

  const handleEnrollParticipants = async () => {
    if (!selectedSession || selectedParticipantIds.length === 0) return;
    setIsSubmitting(true);
    try {
      for (const participantId of selectedParticipantIds) {
        await AdminApiService.enrollParticipant(selectedSession.id, Number(participantId));
      }
      notifications.show({ title: 'Succès', message: `${selectedParticipantIds.length} participant(s) inscrit(s)`, color: 'green' });
      closeEnrollModal(); setSelectedParticipantIds([]); await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Erreur lors de l\'inscription', color: 'red' });
    } finally { setIsSubmitting(false); }
  };

  const handleRemoveParticipant = async (sessionId: number, participantId: number) => {
    try {
      await AdminApiService.removeParticipant(sessionId, participantId);
      notifications.show({ title: 'Succès', message: 'Participant retiré', color: 'green' });
      await loadData();
    } catch (error) {
      notifications.show({ title: 'Erreur', message: 'Erreur', color: 'red' });
    }
  };

  const resetForm = () => {
    setFormData({ 
      courseId: 0, 
      startDate: new Date().toISOString().split('T')[0], 
      mode: SessionMode.InPerson 
    });
    setSelectedSession(null);
  };

  const handleEdit = (session: Session) => {
    setSelectedSession(session);
    setFormData({ 
      courseId: session.courseId, 
      startDate: session.startDate.split('T')[0], 
      mode: session.mode 
    });
    openModal();
  };

  const getModeLabel = (mode: SessionMode) => {
    switch (mode) {
      case SessionMode.InPerson: return 'Présentiel';
      case SessionMode.Online: return 'À distance';
      case SessionMode.Hybrid: return 'Hybride';
      default: return 'Inconnu';
    }
  };

  const getModeColor = (mode: SessionMode) => {
    switch (mode) {
      case SessionMode.InPerson: return 'blue';
      case SessionMode.Online: return 'green';
      case SessionMode.Hybrid: return 'orange';
      default: return 'gray';
    }
  };

  const courseOptions = courses.map(c => ({ value: c.id.toString(), label: c.name }));
  const modeOptions = [
    { value: SessionMode.InPerson.toString(), label: 'Présentiel' },
    { value: SessionMode.Online.toString(), label: 'À distance' },
    { value: SessionMode.Hybrid.toString(), label: 'Hybride' }
  ];

  const availableParticipants = participants.filter(p =>
    !selectedSession?.participants.some(sp => sp.id === p.id)
  ).map(p => ({ value: p.id.toString(), label: `${p.firstName} ${p.lastName} (${p.companyName})` }));

  return (
    <div style={{ position: 'relative' }}>
      <LoadingOverlay visible={isLoading} />
      <Stack gap="md">
        <Group justify="space-between">
          <Title order={2}>Gestion des Sessions</Title>
          <Button leftSection={<IconPlus size={16} />} onClick={() => { resetForm(); openModal(); }}>Nouvelle session</Button>
        </Group>

        <Grid>
          <Grid.Col span={4}>
            <Card withBorder p="md">
              <Group gap="sm">
                <ThemeIcon size="lg" color="blue" variant="light"><IconCalendar size={20} /></ThemeIcon>
                <div><Text size="sm" c="dimmed" fw={500}>Sessions</Text><Text size="xl" fw={700}>{sessions.length}</Text></div>
              </Group>
            </Card>
          </Grid.Col>
          <Grid.Col span={4}>
            <Card withBorder p="md">
              <Group gap="sm">
                <ThemeIcon size="lg" color="green" variant="light"><IconUsers size={20} /></ThemeIcon>
                <div><Text size="sm" c="dimmed" fw={500}>Inscrits</Text><Text size="xl" fw={700}>{sessions.reduce((sum, s) => sum + s.participants.length, 0)}</Text></div>
              </Group>
            </Card>
          </Grid.Col>
        </Grid>

        <TextInput placeholder="Rechercher par cours..." leftSection={<IconSearch size={16} />} value={searchTerm} onChange={(e) => setSearchTerm(e.currentTarget.value)} />

        <Paper withBorder>
          <Table>
            <Table.Thead>
              <Table.Tr><Table.Th>Cours</Table.Th><Table.Th>Date</Table.Th><Table.Th>Mode</Table.Th><Table.Th>Participants</Table.Th><Table.Th>Actions</Table.Th></Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {filteredSessions.map((session) => (
                <Table.Tr key={session.id}>
                  <Table.Td><Text fw={500}>{session.course?.name || 'N/A'}</Text></Table.Td>
                  <Table.Td><Text size="sm">{new Date(session.startDate).toLocaleDateString('fr-FR')}</Text></Table.Td>
                  <Table.Td><Badge color={getModeColor(session.mode)}>{getModeLabel(session.mode)}</Badge></Table.Td>
                  <Table.Td>
                    <Group gap="xs">
                      <Text size="sm" fw={session.isFull ? 700 : 400} c={session.isFull ? 'red' : undefined}>
                        {session.participants.length}/{session.course?.maxCapacity || 0}
                      </Text>
                      {session.isFull && <Badge size="xs" color="red">Complet</Badge>}
                    </Group>
                  </Table.Td>
                  <Table.Td>
                    <Group gap="xs">
                      <ActionIcon variant="light" color="green" onClick={() => { setSelectedSession(session); openEnrollModal(); }}><IconUserPlus size={16} /></ActionIcon>
                      <ActionIcon variant="light" color="blue" onClick={() => handleEdit(session)}><IconPencil size={16} /></ActionIcon>
                      <ActionIcon variant="light" color="red" onClick={() => { setSelectedSession(session); openDeleteModal(); }}><IconTrash size={16} /></ActionIcon>
                    </Group>
                  </Table.Td>
                </Table.Tr>
              ))}
            </Table.Tbody>
          </Table>
        </Paper>

        <Modal opened={modalOpened} onClose={closeModal} title="Session">
          <Stack gap="md">
            <Select label="Cours" data={courseOptions} value={formData.courseId.toString()} onChange={(v) => setFormData({ ...formData, courseId: Number(v) || 0 })} searchable />
            <DateInput label="Date de début" value={new Date(formData.startDate)} onChange={(date) => setFormData({ ...formData, startDate: (date || new Date()).toISOString().split('T')[0] })} />
            <Select label="Mode" data={modeOptions} value={formData.mode.toString()} onChange={(v) => setFormData({ ...formData, mode: Number(v) as SessionMode })} />
            <Group justify="flex-end">
              <Button variant="subtle" onClick={closeModal}>Annuler</Button>
              <Button onClick={handleSubmit} loading={isSubmitting}>Enregistrer</Button>
            </Group>
          </Stack>
        </Modal>

        <Modal opened={enrollModalOpened} onClose={closeEnrollModal} title="Gestion des participants" size="lg">
          <Stack gap="md">
            {selectedSession && (
              <>
                <Alert color="blue">
                  <Text size="sm">Capacité: {selectedSession.participants.length}/{selectedSession.course?.maxCapacity || 0}</Text>
                </Alert>

                {selectedSession.participants.length > 0 && (
                  <div>
                    <Text fw={500} mb="xs">Participants actuels:</Text>
                    <Stack gap="xs">
                      {selectedSession.participants.map(p => (
                        <Group key={p.id} justify="space-between" p="xs" style={{ backgroundColor: '#f8f9fa', borderRadius: 4 }}>
                          <Text size="sm">{p.firstName} {p.lastName} - {p.companyName}</Text>
                          <ActionIcon size="sm" color="red" variant="subtle" onClick={() => handleRemoveParticipant(selectedSession.id, p.id)}>
                            <IconUserMinus size={14} />
                          </ActionIcon>
                        </Group>
                      ))}
                    </Stack>
                  </div>
                )}

                <MultiSelect label="Ajouter des participants" data={availableParticipants} value={selectedParticipantIds} onChange={setSelectedParticipantIds} searchable />

                <Group justify="flex-end">
                  <Button variant="subtle" onClick={closeEnrollModal}>Fermer</Button>
                  <Button onClick={handleEnrollParticipants} loading={isSubmitting} disabled={selectedParticipantIds.length === 0}>
                    Inscrire ({selectedParticipantIds.length})
                  </Button>
                </Group>
              </>
            )}
          </Stack>
        </Modal>

        <Modal opened={deleteModalOpened} onClose={closeDeleteModal} title="Supprimer" centered>
          <Stack gap="md">
            <Text>Supprimer cette session ?</Text>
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

export default SessionManagement;