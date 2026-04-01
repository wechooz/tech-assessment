import React, { useCallback, useEffect, useState } from "react";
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
  Title,
} from "@mantine/core";
import { IconEdit, IconPlus, IconTrash } from "@tabler/icons-react";
import { useNavigate } from "react-router-dom";
import { getCoursList, createCours, updateCours, deleteCours } from "../api";
import type { Cours } from "../types";
import {
  labelPopulationCible,
} from "../types";
import { CoursForm } from "../components/CoursForm";
import { useAuth } from "../AuthContext";
import { notifications } from "@mantine/notifications";

export function CoursListPage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [cours, setCours] = useState<Cours[]>([]);
  const [loading, setLoading] = useState(true);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState<Cours | null>(null);

  const canEdit = user?.role === "formation";

  const load = useCallback(async () => {
    setLoading(true);
    try {
      setCours(await getCoursList());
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

  const openEdit = (c: Cours) => {
    setEditing(c);
    setModalOpen(true);
  };

  const handleSubmit = async (values: Omit<Cours, "id">) => {
    if (editing) {
      await updateCours(editing.id, values);
      notifications.show({ message: "Cours mis à jour.", color: "green" });
    } else {
      await createCours(values);
      notifications.show({ message: "Cours créé.", color: "green" });
    }
    setModalOpen(false);
    await load();
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm("Supprimer ce cours et toutes ses sessions ?")) return;
    await deleteCours(id);
    notifications.show({ message: "Cours supprimé.", color: "orange" });
    await load();
  };

  if (loading) return <Loader />;

  return (
    <Stack>
      <Group justify="space-between">
        <Title order={2}>Cours</Title>
        {canEdit && (
          <Button leftSection={<IconPlus size={16} />} onClick={openCreate}>
            Nouveau cours
          </Button>
        )}
      </Group>

      {cours.length === 0 ? (
        <Text c="dimmed">Aucun cours enregistré.</Text>
      ) : (
        <Table striped highlightOnHover>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Nom</Table.Th>
              <Table.Th>Population</Table.Th>
              <Table.Th>Durée</Table.Th>
              <Table.Th>Capacité</Table.Th>
              <Table.Th>Formateur</Table.Th>
              {canEdit && <Table.Th />}
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {cours.map((c) => (
              <Table.Tr
                key={c.id}
                style={{ cursor: "pointer" }}
                onClick={() => navigate(`/cours/${c.id}`)}
              >
                <Table.Td>{c.nom}</Table.Td>
                <Table.Td>
                  <Badge variant="light">
                    {labelPopulationCible[c.populationCible]}
                  </Badge>
                </Table.Td>
                <Table.Td>{c.duree} j</Table.Td>
                <Table.Td>{c.capaciteMaximale}</Table.Td>
                <Table.Td>
                  {c.formateurPrenom} {c.formateurNom}
                </Table.Td>
                {canEdit && (
                  <Table.Td
                    onClick={(e) => e.stopPropagation()}
                  >
                    <Group gap="xs">
                      <ActionIcon
                        variant="subtle"
                        onClick={() => openEdit(c)}
                        aria-label="Modifier"
                      >
                        <IconEdit size={16} />
                      </ActionIcon>
                      <ActionIcon
                        variant="subtle"
                        color="red"
                        onClick={() => void handleDelete(c.id)}
                        aria-label="Supprimer"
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

      <Modal
        opened={modalOpen}
        onClose={() => setModalOpen(false)}
        title={editing ? "Modifier le cours" : "Nouveau cours"}
        size="lg"
      >
        <CoursForm
          initial={editing ?? undefined}
          onSubmit={handleSubmit}
          onCancel={() => setModalOpen(false)}
        />
      </Modal>
    </Stack>
  );
}
