import {
  Alert,
  Badge,
  Button,
  Card,
  Container,
  Grid,
  Group,
  Loader,
  Pagination,
  Select,
  Stack,
  Text,
  TextInput,
  Title,
} from "@mantine/core";
import { IconAlertCircle, IconWifi } from "@tabler/icons-react";
import { useEffect, useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { fetchSessions, PAGE_SIZE, PublicApiError } from "../api";
import type { DeliveryMode, SessionFilters, SessionListItem, TargetAudience } from "../types";

const TARGET_AUDIENCE_OPTIONS = [
  { value: "Elu", label: "Élu" },
  { value: "PresidentCSE", label: "Président CSE" },
];

const DELIVERY_MODE_OPTIONS = [
  { value: "InPerson", label: "Présentiel" },
  { value: "Remote", label: "Distanciel" },
];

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

export default function SessionListPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const navigate = useNavigate();

  const [filters, setFilters] = useState<SessionFilters>({
    targetAudience: (searchParams.get("targetAudience") as TargetAudience) ?? undefined,
    deliveryMode: (searchParams.get("deliveryMode") as DeliveryMode) ?? undefined,
    fromDate: searchParams.get("fromDate") ?? undefined,
    toDate: searchParams.get("toDate") ?? undefined,
  });

  const [sessions, setSessions] = useState<SessionListItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<Error | null>(null);
  const [retryCount, setRetryCount] = useState(0);

  useEffect(() => {
    setLoading(true);
    setError(null);
    fetchSessions(filters, page, PAGE_SIZE)
      .then((result) => {
        setSessions(result.items);
        setTotal(result.total);
      })
      .catch((e: unknown) => setError(e instanceof Error ? e : new Error("Erreur inconnue")))
      .finally(() => setLoading(false));
  }, [filters, page, retryCount]);

  function applyFilter(patch: Partial<SessionFilters>) {
    const next = { ...filters, ...patch };
    setFilters(next);
    setPage(1); // reset to first page on filter change
    const params: Record<string, string> = {};
    if (next.targetAudience) params.targetAudience = next.targetAudience;
    if (next.deliveryMode) params.deliveryMode = next.deliveryMode;
    if (next.fromDate) params.fromDate = next.fromDate;
    if (next.toDate) params.toDate = next.toDate;
    setSearchParams(params);
  }

  function resetFilters() {
    setFilters({});
    setPage(1);
    setSearchParams({});
  }

  const hasFilters = Object.values(filters).some(Boolean);

  return (
    <Container size="lg" py="xl">
      <Stack gap="xl">
        <Title order={1}>Sessions de formation</Title>

        {/* Filters */}
        <Card withBorder radius="md" p="md">
          <Grid gutter="md" align="flex-end">
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <Select
                label="Public cible"
                placeholder="Tous"
                data={TARGET_AUDIENCE_OPTIONS}
                value={filters.targetAudience ?? null}
                onChange={(v) => applyFilter({ targetAudience: (v as TargetAudience) ?? undefined })}
                clearable
              />
            </Grid.Col>
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <Select
                label="Mode de délivrance"
                placeholder="Tous"
                data={DELIVERY_MODE_OPTIONS}
                value={filters.deliveryMode ?? null}
                onChange={(v) => applyFilter({ deliveryMode: (v as DeliveryMode) ?? undefined })}
                clearable
              />
            </Grid.Col>
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <TextInput
                label="À partir du"
                type="date"
                value={filters.fromDate ?? ""}
                onChange={(e) => applyFilter({ fromDate: e.target.value || undefined })}
              />
            </Grid.Col>
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <TextInput
                label="Jusqu'au"
                type="date"
                value={filters.toDate ?? ""}
                onChange={(e) => applyFilter({ toDate: e.target.value || undefined })}
              />
            </Grid.Col>
          </Grid>
          {hasFilters && (
            <Group mt="sm" justify="flex-end">
              <Button variant="subtle" size="xs" onClick={resetFilters}>
                Réinitialiser les filtres
              </Button>
            </Group>
          )}
        </Card>

        {/* Results */}
        {loading && (
          <Group justify="center" py="xl">
            <Loader />
          </Group>
        )}

        {error && !loading && (
          <Alert
            color={error instanceof PublicApiError && error.status === 0 ? "gray" : "red"}
            title={
              error instanceof PublicApiError && error.status === 0
                ? "Connexion impossible"
                : error instanceof PublicApiError && error.status >= 500
                  ? "Erreur serveur"
                  : "Erreur"
            }
            icon={
              error instanceof PublicApiError && error.status === 0
                ? <IconWifi size={16} />
                : <IconAlertCircle size={16} />
            }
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

        {!loading && !error && sessions.length === 0 && (
          <Text c="dimmed" ta="center" py="xl">
            Aucune session ne correspond à vos critères.
          </Text>
        )}

        {!loading && !error && sessions.length > 0 && (
          <Stack gap="md">
            <Group justify="space-between">
              <Text size="sm" c="dimmed">
                {total} session{total > 1 ? "s" : ""} trouvée{total > 1 ? "s" : ""}
              </Text>
            </Group>
            {sessions.map((session) => (
              <SessionCard key={session.id} session={session} onClick={() => navigate(`/sessions/${session.id}`)} />
            ))}
            {total > PAGE_SIZE && (
              <Group justify="center" mt="sm">
                <Pagination
                  total={Math.ceil(total / PAGE_SIZE)}
                  value={page}
                  onChange={setPage}
                />
              </Group>
            )}
          </Stack>
        )}
      </Stack>
    </Container>
  );
}

interface SessionCardProps {
  session: SessionListItem;
  onClick: () => void;
}

function SessionCard({ session, onClick }: SessionCardProps) {
  const isFull = session.remainingCapacity === 0;

  return (
    <Card
      withBorder
      radius="md"
      p="lg"
      style={{ cursor: "pointer" }}
      onClick={onClick}
    >
      <Grid gutter="md">
        <Grid.Col span={{ base: 12, md: 8 }}>
          <Stack gap="xs">
            <Group gap="xs" wrap="nowrap">
              <Title order={3} style={{ flex: 1 }}>
                {session.courseName}
              </Title>
            </Group>
            <Text size="sm" c="dimmed">
              {session.shortDescription}
            </Text>
            <Group gap="xs" mt="xs">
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
          </Stack>
        </Grid.Col>

        <Grid.Col span={{ base: 12, md: 4 }}>
          <Stack gap="xs" align="flex-start">
            <InfoLine label="Date" value={formatDate(session.startDate)} />
            <InfoLine label="Durée" value={`${session.durationInDays} jour${session.durationInDays > 1 ? "s" : ""}`} />
            <InfoLine
              label="Formateur"
              value={`${session.trainerFirstName} ${session.trainerLastName}`}
            />
            <InfoLine
              label="Places restantes"
              value={isFull ? "Aucune" : `${session.remainingCapacity} / ${session.maxCapacity}`}
            />
          </Stack>
        </Grid.Col>
      </Grid>
    </Card>
  );
}

function InfoLine({ label, value }: { label: string; value: string }) {
  return (
    <Group gap="xs">
      <Text size="sm" fw={600} c="dimmed" style={{ minWidth: 110 }}>
        {label}
      </Text>
      <Text size="sm">{value}</Text>
    </Group>
  );
}
