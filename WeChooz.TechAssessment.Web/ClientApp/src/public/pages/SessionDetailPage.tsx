import { useEffect, useState } from "react";
import { Box, Breadcrumbs, Button, Card, Center, Container as MantineContainer, Divider, Group, Loader, Paper, Stack, Text, Title } from "@mantine/core";
import { IconArrowLeft } from "@tabler/icons-react";
import { Link, useParams } from "react-router-dom";
import Markdown from "react-markdown";
import { getPublicSessionById } from "../api";
import { SessionInfo } from "../components/SessionInfo";
import type { PublicSession } from "../types";
import { formatDate } from "../utils";

export function SessionDetailPage() {
  const { id } = useParams();
  const [session, setSession] = useState<PublicSession | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) {
      setError("Identifiant de session invalide.");
      setLoading(false);
      return;
    }

    setLoading(true);
    setError(null);

    getPublicSessionById(id)
      .then(setSession)
      .catch((e: Error) => setError(e.message || "Session introuvable."))
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) {
    return (
      <Center py={80}><Loader /></Center>
    );
  }

  if (error || !session) {
    return (
      <MantineContainer size="lg" py={48}>
        <Stack gap="lg">
          <Button component={Link} to="/" variant="subtle" leftSection={<IconArrowLeft size={16} />}>
            Retour a la liste
          </Button>
          <Paper withBorder p="lg" radius="lg">
            <Text c="red">{error ?? "Session introuvable."}</Text>
          </Paper>
        </Stack>
      </MantineContainer>
    );
  }

  return (
    <MantineContainer size="lg" py={48}>
      <Stack gap="lg">
        <Breadcrumbs>
          <Link to="/">Catalogue</Link>
          <Text>{session.coursNom}</Text>
        </Breadcrumbs>

        <Button component={Link} to="/" variant="subtle" leftSection={<IconArrowLeft size={16} />} w="fit-content">
          Retour a la liste
        </Button>

        <Paper className="panel-card" p={{ base: 18, md: 28 }} radius="xl">
          <Stack gap="md">
            <Title order={1} className="hero-title" fz={{ base: 32, md: 46 }}>{session.coursNom}</Title>
            <Text c="dimmed" fz="lg">{session.coursChapo}</Text>
            <SessionInfo session={session} />
            <Divider />
            <Group wrap="wrap" gap="lg">
              <Text><strong>Date:</strong> {formatDate(session.dateDebut)}</Text>
              <Text><strong>Formateur:</strong> {session.coursFormateurPrenom} {session.coursFormateurNom}</Text>
              <Text><strong>Inscrits:</strong> {session.nombreParticipants}</Text>
            </Group>
          </Stack>
        </Paper>

        <Card withBorder radius="xl" p={{ base: 18, md: 28 }}>
          <Title order={3} mb="md">Programme detaille</Title>
          <Box className="markdown-content">
            <Markdown>{session.coursDescription}</Markdown>
          </Box>
        </Card>
      </Stack>
    </MantineContainer>
  );
}
