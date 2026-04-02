import { useEffect, useMemo, useState } from "react";
import { Badge, Center, Container as MantineContainer, Grid, Group, Loader, Paper, Stack, Text, Title } from "@mantine/core";
import { useNavigate } from "react-router-dom";
import { getPublicSessions } from "../api";
import { SessionCard } from "../components/SessionCard";
import { SessionFilters } from "../components/SessionFilters";
import type { ModeDelivrance, PopulationCible, PublicSession } from "../types";
import { buildFilters } from "../utils";

function normalizeDate(value: string | null): Date | null {
  if (!value) {
    return null;
  }

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return null;
  }

  date.setHours(0, 0, 0, 0);
  return date;
}

export function HomePage() {
  const navigate = useNavigate();
  const [sessions, setSessions] = useState<PublicSession[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [population, setPopulation] = useState<PopulationCible | null>(null);
  const [mode, setMode] = useState<ModeDelivrance | null>(null);
  const [startFrom, setStartFrom] = useState<Date | null>(null);
  const [startTo, setStartTo] = useState<Date | null>(null);

  const filters = useMemo(
    () => buildFilters(population, mode, startFrom, startTo),
    [population, mode, startFrom, startTo],
  );

  useEffect(() => {
    setLoading(true);
    setError(null);

    getPublicSessions(filters)
      .then(setSessions)
      .catch((e: Error) => setError(e.message || "Impossible de charger les sessions."))
      .finally(() => setLoading(false));
  }, [filters]);

  const clearFilters = () => {
    setPopulation(null);
    setMode(null);
    setStartFrom(null);
    setStartTo(null);
  };

  const handleStartFromChange = (value: string | null) => {
    const nextStartFrom = normalizeDate(value);

    setStartFrom(nextStartFrom);
    setStartTo((currentStartTo) => {
      if (!currentStartTo || !nextStartFrom) {
        return currentStartTo;
      }

      return currentStartTo <= nextStartFrom ? null : currentStartTo;
    });
  };

  const handleStartToChange = (value: string | null) => {
    const nextStartTo = normalizeDate(value);

    if (!nextStartTo) {
      setStartTo(null);
      return;
    }

    if (startFrom && nextStartTo <= startFrom) {
      return;
    }

    setStartTo(nextStartTo);
  };

  return (
    <MantineContainer size="lg" py={48}>
      <Stack gap={32}>
        <Stack gap={16}>
          <Badge variant="filled" color="yellow" w="fit-content" radius="sm">Catalogue Formations WeChooz</Badge>
          <Title order={1} className="hero-title" fz={{ base: 34, md: 54 }}>
            Formations CSE claires, concretes, et directement actionnables.
          </Title>
          <Text className="hero-subtitle" fz={{ base: "md", md: "xl" }}>
            Explorez les prochaines sessions disponibles en presentiel ou a distance. Filtrez rapidement selon votre profil,
            votre mode de formation et vos dates.
          </Text>
        </Stack>

        <SessionFilters
          population={population}
          mode={mode}
          startFrom={startFrom}
          startTo={startTo}
          onPopulationChange={setPopulation}
          onModeChange={setMode}
          onStartFromChange={handleStartFromChange}
          onStartToChange={handleStartToChange}
          onReset={clearFilters}
        />

        {loading && (
          <Center py={40}><Loader /></Center>
        )}

        {!loading && error && (
          <Paper withBorder p="lg" radius="md">
            <Text c="red">{error}</Text>
          </Paper>
        )}

        {!loading && !error && (
          <>
            <Group justify="space-between" align="end">
              <Title order={2}>Sessions disponibles</Title>
              <Text c="dimmed">{sessions.length} session(s)</Text>
            </Group>

            <Grid>
              {sessions.map((session, index) => (
                <Grid.Col key={session.id} span={{ base: 12, md: 6 }}>
                  <SessionCard
                    session={session}
                    index={index}
                    onOpenDetails={(sessionId) => navigate(`/sessions/${sessionId}`)}
                  />
                </Grid.Col>
              ))}
            </Grid>

            {sessions.length === 0 && (
              <Paper radius="lg" p="xl" withBorder>
                <Text fw={600}>Aucune session ne correspond a vos criteres.</Text>
                <Text c="dimmed">Essayez d'assouplir les filtres pour afficher plus de resultats.</Text>
              </Paper>
            )}
          </>
        )}
      </Stack>
    </MantineContainer>
  );
}
