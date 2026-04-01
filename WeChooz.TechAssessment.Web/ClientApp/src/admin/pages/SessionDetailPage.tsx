import React, { useCallback, useEffect, useState } from "react";
import {
  ActionIcon,
  Badge,
  Button,
  Divider,
  Group,
  Loader,
  Modal,
  Progress,
  Stack,
  Table,
  Text,
  Title,
} from "@mantine/core";
import {
  IconArrowLeft,
  IconEdit,
  IconPlus,
  IconTrash,
} from "@tabler/icons-react";
import { useNavigate, useParams } from "react-router-dom";
import {
  getSessionById,
  updateSession,
  getCoursList,
  getParticipants,
  addParticipant,
  updateParticipant,
  removeParticipant,
} from "../api";
import type { Cours, Participant, Session } from "../types";
import {
  labelModeDelivrance,
  labelPopulationCible,
} from "../types";
import { SessionForm } from "../components/SessionForm";
import { ParticipantForm } from "../components/ParticipantForm";
import { useAuth } from "../AuthContext";
import { notifications } from "@mantine/notifications";

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString("fr-FR", {
    weekday: "long",
    year: "numeric",
    month: "long",
    day: "numeric",
  });
}

export function SessionDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();

  const [session, setSession] = useState<Session | null>(null);
  const [coursList, setCoursList] = useState<Cours[]>([]);
  const [participants, setParticipants] = useState<Participant[]>([]);
  const [loading, setLoading] = useState(true);

  const [sessionModalOpen, setSessionModalOpen] = useState(false);
  const [participantModalOpen, setParticipantModalOpen] = useState(false);
  const [editingParticipant, setEditingParticipant] =
    useState<Participant | null>(null);

  const canEditSession = user?.role === "formation";
  const canManageParticipants =
    user?.role === "formation" || user?.role === "sales";

  const load = useCallback(async () => {
    if (!id) return;
    setLoading(true);
    try {
      const [s, c, p] = await Promise.all([
        getSessionById(id),
        getCoursList(),
        getParticipants(id),
      ]);
      setSession(s);
      setCoursList(c);
      setParticipants(p);
    } catch {
      navigate("/sessions");
    } finally {
      setLoading(false);
    }
  }, [id, navigate]);

  useEffect(() => {
    void load();
  }, [load]);

  const handleUpdateSession = async (values: {
    coursId: string;
    dateDebut: string;
    modeDelivrance: number;
  }) => {
    if (!id) return;
    await updateSession(id, values);
    notifications.show({ message: "Session mise à jour.", color: "green" });
    setSessionModalOpen(false);
    await load();
  };

  const openAddParticipant = () => {
    setEditingParticipant(null);
    setParticipantModalOpen(true);
  };

  const openEditParticipant = (p: Participant) => {
    setEditingParticipant(p);
    setParticipantModalOpen(true);
  };

  const handleSubmitParticipant = async (values: {
    nom: string;
    prenom: string;
    email: string;
    nomEntreprise: string;
  }) => {
    if (!id) return;
    if (editingParticipant) {
      await updateParticipant(id, editingParticipant.id, values);
      notifications.show({ message: "Participant mis à jour.", color: "green" });
    } else {
      await addParticipant(id, values);
      notifications.show({ message: "Participant ajouté.", color: "green" });
    }
    setParticipantModalOpen(false);
    await load();
  };

  const handleRemoveParticipant = async (participantId: string) => {
    if (!id) return;
    if (!window.confirm("Retirer ce participant de la session ?")) return;
    await removeParticipant(id, participantId);
    notifications.show({ message: "Participant retiré.", color: "orange" });
    await load();
  };

  if (loading) return <Loader />;
  if (!session) return null;

  const fillPct = Math.round(
    (session.nombreParticipants / session.coursCapaciteMaximale) * 100
  );

  return (
    <Stack>
      <Group>
        <Button
          variant="subtle"
          leftSection={<IconArrowLeft size={16} />}
          onClick={() => navigate("/sessions")}
        >
          Retour
        </Button>
      </Group>

      {/* Session header */}
      <Group justify="space-between" align="flex-start">
        <Stack gap={4}>
          <Title order={2}>{session.coursNom}</Title>
          <Text c="dimmed">{formatDate(session.dateDebut)}</Text>
        </Stack>
        {canEditSession && (
          <Button
            leftSection={<IconEdit size={16} />}
            onClick={() => setSessionModalOpen(true)}
          >
            Modifier la session
          </Button>
        )}
      </Group>

      <Group gap="md">
        <Badge variant="outline">
          {labelModeDelivrance[session.modeDelivrance]}
        </Badge>
        <Badge variant="light">
          {labelPopulationCible[session.coursPopulationCible]}
        </Badge>
        <Text size="sm">
          Durée : <strong>{session.coursDuree} jour(s)</strong>
        </Text>
        <Text size="sm">
          Formateur :{" "}
          <strong>
            {session.coursFormateurPrenom} {session.coursFormateurNom}
          </strong>
        </Text>
      </Group>

      <Stack gap={4}>
        <Text size="sm">
          Participants : {session.nombreParticipants} /{" "}
          {session.coursCapaciteMaximale} (
          {session.placesRestantes} place(s) restante(s))
        </Text>
        <Progress value={fillPct} size="sm" w={200} />
      </Stack>

      <Divider />

      {/* Participants */}
      <Group justify="space-between">
        <Title order={3}>Participants</Title>
        {canManageParticipants && session.placesRestantes > 0 && (
          <Button
            size="sm"
            leftSection={<IconPlus size={16} />}
            onClick={openAddParticipant}
          >
            Ajouter un participant
          </Button>
        )}
      </Group>

      {participants.length === 0 ? (
        <Text c="dimmed">Aucun participant inscrit.</Text>
      ) : (
        <Table striped highlightOnHover>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Nom</Table.Th>
              <Table.Th>Prénom</Table.Th>
              <Table.Th>Email</Table.Th>
              <Table.Th>Entreprise</Table.Th>
              {canManageParticipants && <Table.Th />}
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {participants.map((p) => (
              <Table.Tr key={p.id}>
                <Table.Td>{p.nom}</Table.Td>
                <Table.Td>{p.prenom}</Table.Td>
                <Table.Td>{p.email}</Table.Td>
                <Table.Td>{p.nomEntreprise}</Table.Td>
                {canManageParticipants && (
                  <Table.Td>
                    <Group gap="xs">
                      <ActionIcon
                        variant="subtle"
                        onClick={() => openEditParticipant(p)}
                        aria-label="Modifier"
                      >
                        <IconEdit size={16} />
                      </ActionIcon>
                      <ActionIcon
                        variant="subtle"
                        color="red"
                        onClick={() => void handleRemoveParticipant(p.id)}
                        aria-label="Retirer"
                      >
                        <IconTrash size={16} />
                      </ActionIcon>
                    </Group>
                  </Table.Td>
                )}
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      )}

      {/* Session edit modal */}
      <Modal
        opened={sessionModalOpen}
        onClose={() => setSessionModalOpen(false)}
        title="Modifier la session"
        size="md"
      >
        <SessionForm
          initial={session}
          coursList={coursList}
          onSubmit={handleUpdateSession}
          onCancel={() => setSessionModalOpen(false)}
        />
      </Modal>

      {/* Participant modal */}
      <Modal
        opened={participantModalOpen}
        onClose={() => setParticipantModalOpen(false)}
        title={
          editingParticipant ? "Modifier le participant" : "Ajouter un participant"
        }
        size="sm"
      >
        <ParticipantForm
          initial={editingParticipant ?? undefined}
          onSubmit={handleSubmitParticipant}
          onCancel={() => setParticipantModalOpen(false)}
        />
      </Modal>
    </Stack>
  );
}
