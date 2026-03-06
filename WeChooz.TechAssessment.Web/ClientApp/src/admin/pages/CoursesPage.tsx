import {
  ActionIcon,
  Badge,
  Button,
  Group,
  Loader,
  Modal,
  NumberInput,
  Pagination,
  Select,
  Stack,
  Table,
  Text,
  Textarea,
  TextInput,
  Title,
  Tooltip,
} from "@mantine/core";
import { useDisclosure } from "@mantine/hooks";
import { notifications } from "@mantine/notifications";
import { IconEdit, IconPlus, IconTrash } from "@tabler/icons-react";
import { useEffect, useState } from "react";
import { createCourse, deleteCourse, listCourses, updateCourse } from "../api";
import ConfirmModal from "../components/ConfirmModal";
import type { CourseFormValues, CourseListItem, TargetAudience } from "../types";

const AUDIENCE_OPTIONS = [
  { value: "Elu", label: "Élu" },
  { value: "PresidentCSE", label: "Président CSE" },
];

const EMPTY_FORM: CourseFormValues = {
  name: "",
  shortDescription: "",
  longDescription: "",
  durationInDays: 1,
  targetAudience: "Elu",
  maxCapacity: 10,
  trainerFirstName: "",
  trainerLastName: "",
};

function audienceLabel(a: TargetAudience) {
  return a === "Elu" ? "Élu" : "Président CSE";
}

const PAGE_SIZE = 20;

export default function CoursesPage() {
  const [courses, setCourses] = useState<CourseListItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [form, setForm] = useState<CourseFormValues>(EMPTY_FORM);
  const [saving, setSaving] = useState(false);

  const [deleteTarget, setDeleteTarget] = useState<CourseListItem | null>(null);
  const [deleting, setDeleting] = useState(false);

  async function load(p = page) {
    setLoading(true);
    setLoadError(null);
    try {
      const result = await listCourses(p, PAGE_SIZE);
      setCourses(result.items);
      setTotal(result.total);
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

  function openEdit(c: CourseListItem) {
    setEditingId(c.id);
    setForm({
      name: c.name,
      shortDescription: c.shortDescription,
      longDescription: "",
      durationInDays: c.durationInDays,
      targetAudience: c.targetAudience,
      maxCapacity: c.maxCapacity,
      trainerFirstName: c.trainerFirstName,
      trainerLastName: c.trainerLastName,
    });
    openModal();
  }

  async function handleSave() {
    if (!form.name.trim()) {
      notifications.show({ color: "red", title: "Champ requis", message: "Le nom est requis." });
      return;
    }
    if (!form.trainerFirstName.trim() || !form.trainerLastName.trim()) {
      notifications.show({ color: "red", title: "Champ requis", message: "Le prénom et le nom du formateur sont requis." });
      return;
    }
    setSaving(true);
    try {
      if (editingId) {
        await updateCourse(editingId, form);
        notifications.show({ color: "green", title: "Succès", message: "Formation modifiée." });
      } else {
        await createCourse(form);
        notifications.show({ color: "green", title: "Succès", message: "Formation créée." });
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
      await deleteCourse(deleteTarget.id);
      setDeleteTarget(null);
      notifications.show({ color: "green", title: "Succès", message: `"${deleteTarget.name}" supprimée.` });
      // If we deleted the last item on a page > 1, go back one page
      const newPage = courses.length === 1 && page > 1 ? page - 1 : page;
      setPage(newPage);
      void load(newPage);
    } catch (e: unknown) {
      notifications.show({ color: "red", title: "Erreur", message: e instanceof Error ? e.message : "Erreur lors de la suppression" });
      setDeleteTarget(null);
    } finally {
      setDeleting(false);
    }
  }

  return (
    <Stack gap="md">
      <Group justify="space-between">
        <Title order={2}>Formations</Title>
        <Button leftSection={<IconPlus size={16} />} onClick={openCreate}>
          Nouvelle formation
        </Button>
      </Group>

      {loading && <Loader />}
      {loadError && <Text c="red">{loadError}</Text>}

      {!loading && !loadError && (
        <Table striped highlightOnHover withTableBorder withColumnBorders>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Nom</Table.Th>
              <Table.Th>Description courte</Table.Th>
              <Table.Th>Public</Table.Th>
              <Table.Th>Durée</Table.Th>
              <Table.Th>Capacité</Table.Th>
              <Table.Th>Formateur</Table.Th>
              <Table.Th style={{ width: 90 }}>Actions</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {courses.length === 0 ? (
              <Table.Tr>
                <Table.Td colSpan={7}>
                  <Text ta="center" c="dimmed" py="md">Aucune formation</Text>
                </Table.Td>
              </Table.Tr>
            ) : courses.map((c) => (
              <Table.Tr key={c.id}>
                <Table.Td fw={500}>{c.name}</Table.Td>
                <Table.Td>
                  <Text size="sm" lineClamp={2}>{c.shortDescription}</Text>
                </Table.Td>
                <Table.Td>
                  <Badge variant="light" color="blue">{audienceLabel(c.targetAudience)}</Badge>
                </Table.Td>
                <Table.Td>{c.durationInDays}j</Table.Td>
                <Table.Td>{c.maxCapacity}</Table.Td>
                <Table.Td>{c.trainerFirstName} {c.trainerLastName}</Table.Td>
                <Table.Td>
                  <Group gap={4}>
                    <Tooltip label="Modifier">
                      <ActionIcon variant="subtle" onClick={() => openEdit(c)}>
                        <IconEdit size={16} />
                      </ActionIcon>
                    </Tooltip>
                    <Tooltip label="Supprimer">
                      <ActionIcon variant="subtle" color="red" onClick={() => setDeleteTarget(c)}>
                        <IconTrash size={16} />
                      </ActionIcon>
                    </Tooltip>
                  </Group>
                </Table.Td>
              </Table.Tr>
            ))}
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
        title={editingId ? "Modifier la formation" : "Nouvelle formation"}
        size="lg"
      >
        <Stack gap="sm">
          <TextInput
            label="Nom"
            required
            value={form.name}
            onChange={(e) => setForm((f) => ({ ...f, name: e.target.value }))}
          />
          <Textarea
            label="Description courte"
            autosize
            minRows={2}
            value={form.shortDescription}
            onChange={(e) => setForm((f) => ({ ...f, shortDescription: e.target.value }))}
          />
          <Textarea
            label="Description longue (Markdown)"
            autosize
            minRows={4}
            value={form.longDescription}
            onChange={(e) => setForm((f) => ({ ...f, longDescription: e.target.value }))}
          />
          <Group grow>
            <NumberInput
              label="Durée (jours)"
              required
              min={1}
              value={form.durationInDays}
              onChange={(v) => setForm((f) => ({ ...f, durationInDays: Number(v) || 1 }))}
            />
            <NumberInput
              label="Capacité max"
              required
              min={1}
              value={form.maxCapacity}
              onChange={(v) => setForm((f) => ({ ...f, maxCapacity: Number(v) || 1 }))}
            />
          </Group>
          <Select
            label="Public cible"
            required
            data={AUDIENCE_OPTIONS}
            value={form.targetAudience}
            onChange={(v) => setForm((f) => ({ ...f, targetAudience: (v as TargetAudience) ?? "Elu" }))}
          />
          <Group grow>
            <TextInput
              label="Prénom du formateur"
              required
              value={form.trainerFirstName}
              onChange={(e) => setForm((f) => ({ ...f, trainerFirstName: e.target.value }))}
            />
            <TextInput
              label="Nom du formateur"
              required
              value={form.trainerLastName}
              onChange={(e) => setForm((f) => ({ ...f, trainerLastName: e.target.value }))}
            />
          </Group>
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
        title="Supprimer la formation"
        message={`Voulez-vous supprimer "${deleteTarget?.name}" ? Cette action est irréversible.`}
        loading={deleting}
        onConfirm={handleDelete}
        onClose={() => setDeleteTarget(null)}
      />
    </Stack>
  );
}
