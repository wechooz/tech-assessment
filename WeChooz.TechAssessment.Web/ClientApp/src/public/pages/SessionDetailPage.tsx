import {
  Alert,
  Badge,
  Box,
  Button,
  Card,
  Container,
  Divider,
  Group,
  Loader,
  SimpleGrid,
  Stack,
  Text,
  Title,
} from "@mantine/core";
import { IconAlertCircle, IconWifi } from "@tabler/icons-react";
import { useEffect, useState } from "react";
import Markdown from "react-markdown";
import { useNavigate, useParams } from "react-router-dom";
import { fetchSession, PublicApiError } from "../api";
import type { DeliveryMode, SessionDetail, TargetAudience } from "../types";

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString("fr-FR", {
    day: "2-digit",
    month: "long",
    year: "numeric",
  });
}

function deliveryModeLabel(mode: DeliveryMode): string {
  return mode === "InPerson" ? "Présentiel" : "Distanciel";
}

function audienceLabel(audience: TargetAudience): string {
  return audience === "Elu" ? "Élu" : "Président CSE";
}

export default function SessionDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [session, setSession] = useState<SessionDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<Error | null>(null);
  const [retryCount, setRetryCount] = useState(0);

  useEffect(() => {
    if (!id) return;
    setLoading(true);
    setError(null);
    fetchSession(id)
      .then(setSession)
      .catch((e: unknown) => setError(e instanceof Error ? e : new Error("Erreur inconnue")))
      .finally(() => setLoading(false));
  }, [id, retryCount]);

  if (loading) {
    return (
      <Container size="lg" py="xl">
        <Group justify="center" py="xl">
          <Loader />
        </Group>
      </Container>
    );
  }

  const is404 = error instanceof PublicApiError && error.status === 404;
  const isNetwork = error instanceof PublicApiError && error.status === 0;

  if (error) {
    return (
      <Container size="lg" py="xl">
        <Stack gap="md" py="xl" maw={480} mx="auto">
          {is404 ? (
            <Alert color="orange" title="Session introuvable" icon={<IconAlertCircle size={16} />}>
              Cette session n&apos;existe pas ou n&apos;est plus disponible.
            </Alert>
          ) : (
            <Alert
              color={isNetwork ? "gray" : "red"}
              title={isNetwork ? "Connexion impossible" : "Erreur serveur"}
              icon={isNetwork ? <IconWifi size={16} /> : <IconAlertCircle size={16} />}
            >
              <Stack gap="xs">
                <Text size="sm">{error.message}</Text>
                <Button
                  size="xs"
                  variant="subtle"
                  onClick={() => setRetryCount((c) => c + 1)}
                >
                  Réessayer
                </Button>
              </Stack>
            </Alert>
          )}
          <Button variant="subtle" size="sm" onClick={() => navigate("/")}>
            ← Retour aux sessions
          </Button>
        </Stack>
      </Container>
    );
  }

  if (!session) return null;

  const isFull = session.remainingCapacity === 0;

  return (
    <Container size="lg" py="xl">
      <Stack gap="xl">
        {/* Back link */}
        <Text
          size="sm"
          c="blue"
          style={{ cursor: "pointer", width: "fit-content" }}
          onClick={() => navigate("/")}
        >
          ← Retour aux sessions
        </Text>

        {/* Header */}
        <Stack gap="xs">
          <Group gap="xs" wrap="wrap">
            <Badge color="blue" variant="light">
              {audienceLabel(session.targetAudience)}
            </Badge>
            <Badge color={session.deliveryMode === "Remote" ? "violet" : "teal"} variant="light">
              {deliveryModeLabel(session.deliveryMode)}
            </Badge>
            {isFull && (
              <Badge color="red" variant="filled">
                Complet
              </Badge>
            )}
          </Group>
          <Title order={1}>{session.courseName}</Title>
          <Text size="lg" c="dimmed">
            {session.shortDescription}
          </Text>
        </Stack>

        {/* Key facts */}
        <Card withBorder radius="md" p="lg">
          <SimpleGrid cols={{ base: 2, sm: 4 }} spacing="md">
            <FactBlock label="Date de début" value={formatDate(session.startDate)} />
            <FactBlock
              label="Durée"
              value={`${session.durationInDays} jour${session.durationInDays > 1 ? "s" : ""}`}
            />
            <FactBlock
              label="Formateur"
              value={`${session.trainerFirstName} ${session.trainerLastName}`}
            />
            <FactBlock
              label="Places restantes"
              value={isFull ? "Aucune" : `${session.remainingCapacity} / ${session.maxCapacity}`}
              valueColor={isFull ? "red" : undefined}
            />
          </SimpleGrid>
        </Card>

        {/* Long description */}
        {session.longDescription && (
          <>
            <Divider />
            <Stack gap="sm">
              <Title order={2} size="h3">
                Description complète
              </Title>
              <Box
                style={{
                  lineHeight: 1.75,
                  "& h1, & h2, & h3": { marginTop: "1em", marginBottom: "0.4em" },
                  "& p": { marginBottom: "0.75em" },
                  "& ul, & ol": { paddingLeft: "1.5em" },
                }}
              >
                <Markdown>{session.longDescription}</Markdown>
              </Box>
            </Stack>
          </>
        )}
      </Stack>
    </Container>
  );
}

interface FactBlockProps {
  label: string;
  value: string;
  valueColor?: string;
}

function FactBlock({ label, value, valueColor }: FactBlockProps) {
  return (
    <Stack gap={2}>
      <Text size="xs" c="dimmed" fw={600} tt="uppercase">
        {label}
      </Text>
      <Text fw={500} c={valueColor}>
        {value}
      </Text>
    </Stack>
  );
}
