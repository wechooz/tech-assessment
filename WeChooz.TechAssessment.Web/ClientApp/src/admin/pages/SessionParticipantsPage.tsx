import {
  ActionIcon,
  Badge,
  Button,
  Group,
  Loader,
  Modal,
  Stack,
  Table,
  Text,
  TextInput,
  Title,
  Tooltip,
} from "@mantine/core";
import { useDisclosure } from "@mantine/hooks";
import { IconArrowLeft, IconPlus, IconTrash } from "@tabler/icons-react";
import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { createParticipant, deleteParticipant, getSession, listParticipants } from "../api";
import ConfirmModal from "../components/ConfirmModal";
import type { Participant, ParticipantFormValues, SessionDetail } from "../types";

const EMPTY_FORM: ParticipantFormValues = {
  lastName: "",
  firstName: "",
  email: "",
  companyName: "",
};

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString("fr-FR", { day: "2-digit", month: "short", year: "numeric" });
}

export default function SessionParticipantsPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [session, setSession] = useState<SessionDetail | null>(null);
  const [participants, setParticipants] = useState<Participant[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [form, setForm] = useState<ParticipantFormValues>(EMPTY_FORM);
  const [saving, setSaving] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);

  const [deleteTarget, setDeleteTarget] = useState<Participant | null>(null);
  const [deleting, setDeleting] = useState(false);

  async function load() {
    if (!id) return;
    setLoading(true);
    setError(null);
    try {
      const [s, p] = await Promise.all([getSession(id), listParticipants(id)]);
      setSession(s);
      setParticipants(p);
    } catch (e: unknown) {
      setError(e instanceof Error ? e.message : "Erreur de chargement");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { void load(); }, [id]);

  function openAdd() {
    setForm(EMPTY_FORM);
    setFormError(null);
    openModal();
  }

  async function handleSave() {
    if (!id) return;
    if (!form.lastName.trim() || !form.firstName.trim()) {
      setFormError("Le prénom et le nom sont requis.");
      return;
    }
    if (!form.email.trim()) {
      setFormError("L'email est requis.");
      return;
    }
    setSaving(true);
    setFormError(null);
    try {
      await createParticipant(id, form);
      closeModal();
      void load();
    } catch (e: unknown) {
      setFormError(e instanceof Error ? e.message : "Erreur lors de l'enregistrement");
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete() {
    if (!id || !deleteTarget) return;
    setDeleting(true);
    try {
      await deleteParticipant(id, deleteTarget.id);
      setDeleteTarget(null);
      void load();
    } catch (e: unknown) {
      setError(e instanceof Error ? e.message : "Erreur lors de la suppression");
      setDeleteTarget(null);
    } finally {
      setDeleting(false);
    }
  }

  const isFull = session ? session.remainingCapacity === 0 : false;

  return (
    <Stack gap="md">
      {/* Header */}
      <Group>
        <ActionIcon variant="subtle" onClick={() => navigate("/sessions")}>
          <IconArrowLeft size={18} />
        </ActionIcon>
        <Stack gap={2}>
          <Title order={2}>
            Participants {session ? `— ${session.courseName}` : ""}
          </Title>
          {session && (
            <Text size="sm" c="dimmed">
              {formatDate(session.startDate)} ·{" "}
              <Badge
                size="sm"
                color={isFull ? "red" : "green"}
                variant="light"
              >
                {isFull
                  ? "Complet"
                  : `${session.remainingCapacity} place${session.remainingCapacity > 1 ? "s" : ""} restante${session.remainingCapacity > 1 ? "s" : ""}`}
              </Badge>
            </Text>
          )}
        </Stack>
      </Group>

      <Group justify="flex-end">
        <Button
          leftSection={<IconPlus size={16} />}
          onClick={openAdd}
          disabled={isFull}
        >
          Ajouter un participant
        </Button>
      </Group>

      {loading && <Loader />}
      {error && <Text c="red">{error}</Text>}

      {!loading && !error && (
        <Table striped highlightOnHover withTableBorder withColumnBorders>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Nom</Table.Th>
              <Table.Th>Prénom</Table.Th>
              <Table.Th>Email</Table.Th>
              <Table.Th>Entreprise</Table.Th>
              <Table.Th>Inscrit le</Table.Th>
              <Table.Th style={{ width: 60 }}>Actions</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {participants.length === 0 ? (
              <Table.Tr>
                <Table.Td colSpan={6}>
                  <Text ta="center" c="dimmed" py="md">Aucun participant inscrit</Text>
                </Table.Td>
              </Table.Tr>
            ) : participants.map((p) => (
              <Table.Tr key={p.id}>
                <Table.Td fw={500}>{p.lastName}</Table.Td>
                <Table.Td>{p.firstName}</Table.Td>
                <Table.Td>{p.email}</Table.Td>
                <Table.Td>{p.companyName || "—"}</Table.Td>
                <Table.Td>{formatDate(p.createdAt)}</Table.Td>
                <Table.Td>
                  <Tooltip label="Supprimer">
                    <ActionIcon variant="subtle" color="red" onClick={() => setDeleteTarget(p)}>
                      <IconTrash size={16} />
                    </ActionIcon>
                  </Tooltip>
                </Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      )}

      {/* Add participant modal */}
      <Modal opened={modalOpened} onClose={closeModal} title="Ajouter un participant" size="md">
        <Stack gap="sm">
          {formError && <Text c="red" size="sm">{formError}</Text>}
          <Group grow>
            <TextInput
              label="Nom"
              required
              value={form.lastName}
              onChange={(e) => setForm((f) => ({ ...f, lastName: e.target.value }))}
            />
            <TextInput
              label="Prénom"
              required
              value={form.firstName}
              onChange={(e) => setForm((f) => ({ ...f, firstName: e.target.value }))}
            />
          </Group>
          <TextInput
            label="Email"
            required
            type="email"
            value={form.email}
            onChange={(e) => setForm((f) => ({ ...f, email: e.target.value }))}
          />
          <TextInput
            label="Entreprise"
            value={form.companyName}
            onChange={(e) => setForm((f) => ({ ...f, companyName: e.target.value }))}
          />
          <Group justify="flex-end" mt="sm" gap="sm">
            <Button variant="subtle" onClick={closeModal} disabled={saving}>Annuler</Button>
            <Button loading={saving} onClick={handleSave}>Ajouter</Button>
          </Group>
        </Stack>
      </Modal>

      {/* Delete confirm */}
      <ConfirmModal
        opened={!!deleteTarget}
        title="Retirer le participant"
        message={`Voulez-vous retirer ${deleteTarget?.firstName} ${deleteTarget?.lastName} de cette session ?`}
        confirmLabel="Retirer"
        loading={deleting}
        onConfirm={handleDelete}
        onClose={() => setDeleteTarget(null)}
      />
    </Stack>
  );
}
