import React, { useCallback, useEffect, useState } from "react";
import {
  ActionIcon,
  Badge,
  Button,
  Group,
  Loader,
  Modal,
  Progress,
  Stack,
  Text,
  Title,
  Table,
} from "@mantine/core";
import { IconEdit, IconPlus, IconTrash, IconUsers } from "@tabler/icons-react";
import { useNavigate } from "react-router-dom";
import {
  getSessionsList,
  getCoursList,
  createSession,
  updateSession,
  deleteSession,
} from "../api";
import type { Cours, Session } from "../types";
import { labelModeDelivrance, labelPopulationCible } from "../types";
import { SessionForm } from "../components/SessionForm";
import { useAuth } from "../AuthContext";
import { notifications } from "@mantine/notifications";

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString("fr-FR", {
    year: "numeric",
    month: "long",
    day: "numeric",
  });
}

export function SessionListPage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [sessions, setSessions] = useState<Session[]>([]);
  const [coursList, setCoursList] = useState<Cours[]>([]);
  const [loading, setLoading] = useState(true);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState<Session | null>(null);

  const canEdit = user?.role === "formation";

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const [s, c] = await Promise.all([getSessionsList(), getCoursList()]);
      setSessions(s);
      setCoursList(c);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void load();
  }, [load]);

  const openCreate = () => {
    setEditing(null);
    setModalOpen(true);
  };

  const openEdit = (s: Session) => {
    setEditing(s);
    setModalOpen(true);
  };

  const handleSubmit = async (values: {
    coursId: string;
    dateDebut: string;
    modeDelivrance: number;
  }) => {
    if (editing) {
      await updateSession(editing.id, values);
      notifications.show({ message: "Session mise à jour.", color: "green" });
    } else {
      await createSession(values);
      notifications.show({ message: "Session créée.", color: "green" });
    }
    setModalOpen(false);
    await load();
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm("Supprimer cette session et ses participants ?")) return;
    await deleteSession(id);
    notifications.show({ message: "Session supprimée.", color: "orange" });
    await load();
  };

  if (loading) return <Loader />;

  return (
    <Stack>
      <Group justify="space-between">
        <Title order={2}>Sessions</Title>
        {canEdit && (
          <Button leftSection={<IconPlus size={16} />} onClick={openCreate}>
            Nouvelle session
          </Button>
        )}
      </Group>

      {sessions.length === 0 ? (
        <Text c="dimmed">Aucune session enregistrée.</Text>
      ) : (
        <Table striped highlightOnHover>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Cours</Table.Th>
              <Table.Th>Date</Table.Th>
              <Table.Th>Mode</Table.Th>
              <Table.Th>Population</Table.Th>
              <Table.Th>Participants</Table.Th>
              <Table.Th />
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {sessions.map((s) => {
              const fillPct = Math.round(
                (s.nombreParticipants / s.coursCapaciteMaximale) * 100
              );
              return (
                <Table.Tr
                  key={s.id}
                  style={{ cursor: "pointer" }}
                  onClick={() => navigate(`/sessions/${s.id}`)}
                >
                  <Table.Td>{s.coursNom}</Table.Td>
                  <Table.Td>{formatDate(s.dateDebut)}</Table.Td>
                  <Table.Td>
                    <Badge variant="outline">
                      {labelModeDelivrance[s.modeDelivrance]}
                    </Badge>
                  </Table.Td>
                  <Table.Td>
                    <Badge variant="light">
                      {labelPopulationCible[s.coursPopulationCible]}
                    </Badge>
                  </Table.Td>
                  <Table.Td w={160}>
                    <Text size="xs" mb={4}>
                      {s.nombreParticipants} / {s.coursCapaciteMaximale}
                    </Text>
                    <Progress value={fillPct} size="sm" />
                  </Table.Td>
                  <Table.Td onClick={(e) => e.stopPropagation()}>
                    <Group gap="xs">
                      <ActionIcon
                        variant="subtle"
                        onClick={() => navigate(`/sessions/${s.id}`)}
                        aria-label="Participants"
                      >
                        <IconUsers size={16} />
                      </ActionIcon>
                      {canEdit && (
                        <>
                          <ActionIcon
                            variant="subtle"
                            onClick={() => openEdit(s)}
                            aria-label="Modifier"
                          >
                            <IconEdit size={16} />
                          </ActionIcon>
                          <ActionIcon
                            variant="subtle"
                            color="red"
                            onClick={() => void handleDelete(s.id)}
                            aria-label="Supprimer"
                          >
                            <IconTrash size={16} />
                          </ActionIcon>
                        </>
                      )}
                    </Group>
                  </Table.Td>
                </Table.Tr>
              );
            })}
          </Table.Tbody>
        </Table>
      )}

      <Modal
        opened={modalOpen}
        onClose={() => setModalOpen(false)}
        title={editing ? "Modifier la session" : "Nouvelle session"}
        size="md"
      >
        <SessionForm
          initial={editing ?? undefined}
          coursList={coursList}
          onSubmit={handleSubmit}
          onCancel={() => setModalOpen(false)}
        />
      </Modal>
    </Stack>
  );
}
