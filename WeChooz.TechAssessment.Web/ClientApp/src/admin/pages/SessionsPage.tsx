import {
  ActionIcon,
  Badge,
  Button,
  Group,
  Loader,
  Modal,
  Pagination,
  Select,
  Stack,
  Table,
  Text,
  TextInput,
  Title,
  Tooltip,
} from "@mantine/core";
import { useDisclosure } from "@mantine/hooks";
import { notifications } from "@mantine/notifications";
import { IconEdit, IconEye, IconPlus, IconTrash } from "@tabler/icons-react";
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { createSession, deleteSession, listAllCourses, listSessions, updateSession } from "../api";
import { useIsFormation } from "../auth";
import ConfirmModal from "../components/ConfirmModal";
import type { CourseListItem, DeliveryMode, SessionFormValues, SessionListItem } from "../types";

const DELIVERY_MODE_OPTIONS = [
  { value: "InPerson", label: "Présentiel" },
  { value: "Remote", label: "Distanciel" },
];

const EMPTY_FORM: SessionFormValues = {
  courseId: "",
  startDate: "",
  deliveryMode: "InPerson",
};

function deliveryModeLabel(m: DeliveryMode) {
  return m === "InPerson" ? "Présentiel" : "Distanciel";
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString("fr-FR", { day: "2-digit", month: "short", year: "numeric" });
}

const PAGE_SIZE = 20;

export default function SessionsPage() {
  const navigate = useNavigate();
  const isFormation = useIsFormation();
  const [sessions, setSessions] = useState<SessionListItem[]>([]);
  const [courses, setCourses] = useState<CourseListItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [form, setForm] = useState<SessionFormValues>(EMPTY_FORM);
  const [saving, setSaving] = useState(false);

  const [deleteTarget, setDeleteTarget] = useState<SessionListItem | null>(null);
  const [deleting, setDeleting] = useState(false);

  async function load(p = page) {
    setLoading(true);
    setLoadError(null);
    try {
      const [result, c] = await Promise.all([
        listSessions(p, PAGE_SIZE),
        isFormation ? listAllCourses() : Promise.resolve([] as CourseListItem[]),
      ]);
      setSessions(result.items);
      setTotal(result.total);
      setCourses(c);
    } catch (e: unknown) {
      setLoadError(e instanceof Error ? e.message : "Erreur de chargement");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { void load(page); }, [page]);

  function openCreate() {
    setEditingId(null);
    setForm(EMPTY_FORM);
    openModal();
  }

  function openEdit(s: SessionListItem) {
    setEditingId(s.id);
    setForm({
      courseId: s.courseId,
      startDate: s.startDate.slice(0, 10),
      deliveryMode: s.deliveryMode,
    });
    openModal();
  }

  async function handleSave() {
    if (!form.courseId) {
      notifications.show({ color: "red", title: "Champ requis", message: "Veuillez sélectionner une formation." });
      return;
    }
    if (!form.startDate) {
      notifications.show({ color: "red", title: "Champ requis", message: "La date de début est requise." });
      return;
    }
    setSaving(true);
    try {
      if (editingId) {
        await updateSession(editingId, form);
        notifications.show({ color: "green", title: "Succès", message: "Session modifiée." });
      } else {
        await createSession(form);
        notifications.show({ color: "green", title: "Succès", message: "Session créée." });
      }
      closeModal();
      void load(page);
    } catch (e: unknown) {
      notifications.show({ color: "red", title: "Erreur", message: e instanceof Error ? e.message : "Erreur lors de l'enregistrement" });
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    setDeleting(true);
    try {
      await deleteSession(deleteTarget.id);
      notifications.show({ color: "green", title: "Succès", message: "Session supprimée." });
      setDeleteTarget(null);
      const newPage = sessions.length === 1 && page > 1 ? page - 1 : page;
      setPage(newPage);
      void load(newPage);
    } catch (e: unknown) {
      notifications.show({ color: "red", title: "Erreur", message: e instanceof Error ? e.message : "Erreur lors de la suppression" });
      setDeleteTarget(null);
    } finally {
      setDeleting(false);
    }
  }

  const courseOptions = courses.map((c) => ({ value: c.id, label: c.name }));

  return (
    <Stack gap="md">
      <Group justify="space-between">
        <Title order={2}>Sessions</Title>
        {isFormation && (
          <Button leftSection={<IconPlus size={16} />} onClick={openCreate}>
            Nouvelle session
          </Button>
        )}
      </Group>

      {loading && <Loader />}
      {loadError && <Text c="red">{loadError}</Text>}

      {!loading && !loadError && (
        <Table striped highlightOnHover withTableBorder withColumnBorders>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Formation</Table.Th>
              <Table.Th>Date de début</Table.Th>
              <Table.Th>Mode</Table.Th>
              <Table.Th>Capacité</Table.Th>
              <Table.Th>Places rest.</Table.Th>
              <Table.Th style={{ width: 110 }}>Actions</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {sessions.length === 0 ? (
              <Table.Tr>
                <Table.Td colSpan={6}>
                  <Text ta="center" c="dimmed" py="md">Aucune session</Text>
                </Table.Td>
              </Table.Tr>
            ) : sessions.map((s) => {
              const isFull = s.remainingCapacity === 0;
              return (
                <Table.Tr key={s.id}>
                  <Table.Td fw={500}>{s.courseName}</Table.Td>
                  <Table.Td>{formatDate(s.startDate)}</Table.Td>
                  <Table.Td>
                    <Badge variant="light" color={s.deliveryMode === "Remote" ? "violet" : "teal"}>
                      {deliveryModeLabel(s.deliveryMode)}
                    </Badge>
                  </Table.Td>
                  <Table.Td>{s.maxCapacity}</Table.Td>
                  <Table.Td>
                    <Badge color={isFull ? "red" : "green"} variant="light">
                      {isFull ? "Complet" : s.remainingCapacity}
                    </Badge>
                  </Table.Td>
                  <Table.Td>
                    <Group gap={4}>
                      <Tooltip label="Participants">
                        <ActionIcon variant="subtle" color="blue" onClick={() => navigate(`/sessions/${s.id}/participants`)}>
                          <IconEye size={16} />
                        </ActionIcon>
                      </Tooltip>
                      {isFormation && (
                        <>
                          <Tooltip label="Modifier">
                            <ActionIcon variant="subtle" onClick={() => openEdit(s)}>
                              <IconEdit size={16} />
                            </ActionIcon>
                          </Tooltip>
                          <Tooltip label="Supprimer">
                            <ActionIcon variant="subtle" color="red" onClick={() => setDeleteTarget(s)}>
                              <IconTrash size={16} />
                            </ActionIcon>
                          </Tooltip>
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

      {!loading && !loadError && total > PAGE_SIZE && (
        <Group justify="center">
          <Pagination
            total={Math.ceil(total / PAGE_SIZE)}
            value={page}
            onChange={setPage}
          />
        </Group>
      )}

      {/* Create / Edit modal */}
      <Modal
        opened={modalOpened}
        onClose={closeModal}
        title={editingId ? "Modifier la session" : "Nouvelle session"}
        size="md"
      >
        <Stack gap="sm">
          <Select
            label="Formation"
            required
            searchable
            data={courseOptions}
            value={form.courseId || null}
            onChange={(v) => setForm((f) => ({ ...f, courseId: v ?? "" }))}
            placeholder="Sélectionner une formation"
          />
          <TextInput
            label="Date de début"
            required
            type="date"
            value={form.startDate}
            onChange={(e) => setForm((f) => ({ ...f, startDate: e.target.value }))}
          />
          <Select
            label="Mode de délivrance"
            required
            data={DELIVERY_MODE_OPTIONS}
            value={form.deliveryMode}
            onChange={(v) => setForm((f) => ({ ...f, deliveryMode: (v as DeliveryMode) ?? "InPerson" }))}
          />
          <Group justify="flex-end" mt="sm" gap="sm">
            <Button variant="subtle" onClick={closeModal} disabled={saving}>Annuler</Button>
            <Button loading={saving} onClick={handleSave}>
              {editingId ? "Enregistrer" : "Créer"}
            </Button>
          </Group>
        </Stack>
      </Modal>

      {/* Delete confirm */}
      <ConfirmModal
        opened={!!deleteTarget}
        title="Supprimer la session"
        message={`Voulez-vous supprimer la session "${deleteTarget?.courseName}" du ${deleteTarget ? formatDate(deleteTarget.startDate) : ""} ? Cette action est irréversible.`}
        loading={deleting}
        onConfirm={handleDelete}
        onClose={() => setDeleteTarget(null)}
      />
    </Stack>
  );
}
