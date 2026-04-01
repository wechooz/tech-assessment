import React, { useEffect, useState } from "react";
import {
  Badge,
  Button,
  Group,
  Loader,
  Modal,
  Stack,
  Text,
  Title,
} from "@mantine/core";
import { IconArrowLeft, IconEdit } from "@tabler/icons-react";
import { useNavigate, useParams } from "react-router-dom";
import ReactMarkdown from "react-markdown";
import { getCoursById, updateCours } from "../api";
import type { Cours } from "../types";
import { labelPopulationCible } from "../types";
import { CoursForm } from "../components/CoursForm";
import { useAuth } from "../AuthContext";
import { notifications } from "@mantine/notifications";

export function CoursDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();
  const [cours, setCours] = useState<Cours | null>(null);
  const [loading, setLoading] = useState(true);
  const [modalOpen, setModalOpen] = useState(false);

  const canEdit = user?.role === "formation";

  useEffect(() => {
    if (!id) return;
    setLoading(true);
    getCoursById(id)
      .then(setCours)
      .catch(() => navigate("/cours"))
      .finally(() => setLoading(false));
  }, [id, navigate]);

  const handleSubmit = async (values: Omit<Cours, "id">) => {
    if (!cours) return;
    await updateCours(cours.id, values);
    notifications.show({ message: "Cours mis à jour.", color: "green" });
    setCours({ ...cours, ...values });
    setModalOpen(false);
  };

  if (loading) return <Loader />;
  if (!cours) return null;

  return (
    <Stack>
      <Group>
        <Button
          variant="subtle"
          leftSection={<IconArrowLeft size={16} />}
          onClick={() => navigate("/cours")}
        >
          Retour
        </Button>
      </Group>
      <Group justify="space-between" align="flex-start">
        <Stack gap={4}>
          <Title order={2}>{cours.nom}</Title>
          <Text c="dimmed" size="sm">
            {cours.chapo}
          </Text>
        </Stack>
        {canEdit && (
          <Button
            leftSection={<IconEdit size={16} />}
            onClick={() => setModalOpen(true)}
          >
            Modifier
          </Button>
        )}
      </Group>
      <Group gap="md">
        <Badge variant="light">{labelPopulationCible[cours.populationCible]}</Badge>
        <Text size="sm">
          Durée : <strong>{cours.duree} jour(s)</strong>
        </Text>
        <Text size="sm">
          Capacité : <strong>{cours.capaciteMaximale} participants</strong>
        </Text>
        <Text size="sm">
          Formateur :{" "}
          <strong>
            {cours.formateurPrenom} {cours.formateurNom}
          </strong>
        </Text>
      </Group>
      <div
        style={{
          border: "1px solid var(--mantine-color-gray-3)",
          borderRadius: 8,
          padding: "1rem",
        }}
      >
        <ReactMarkdown>{cours.description}</ReactMarkdown>
      </div>

      <Modal
        opened={modalOpen}
        onClose={() => setModalOpen(false)}
        title="Modifier le cours"
        size="lg"
      >
        <CoursForm
          initial={cours}
          onSubmit={handleSubmit}
          onCancel={() => setModalOpen(false)}
        />
      </Modal>
    </Stack>
  );
}
