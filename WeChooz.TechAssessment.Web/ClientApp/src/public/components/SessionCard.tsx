import { Button, Card, Divider, Flex, Stack, Text, Title } from "@mantine/core";
import { IconCalendar, IconMapPin, IconUsers } from "@tabler/icons-react";
import type { PublicSession } from "../types";
import { formatDate } from "../utils";
import { SessionInfo } from "./SessionInfo";

interface SessionCardProps {
  session: PublicSession;
  index: number;
  onOpenDetails: (sessionId: string) => void;
}

export function SessionCard({ session, index, onOpenDetails }: SessionCardProps) {
  return (
    <Card
      radius="xl"
      padding="lg"
      className="session-card"
      style={{ animationDelay: `${Math.min(index * 45, 400)}ms` }}
    >
      <Stack gap="sm">
        <Text className="session-kicker">Formation CSE</Text>
        <Title order={3} className="session-title">{session.coursNom}</Title>
        <Text className="session-chapo">{session.coursChapo}</Text>
        <SessionInfo session={session} />
        <Divider />
        <Flex gap="sm" align="center">
          <IconCalendar size={18} />
          <Text>{formatDate(session.dateDebut)}</Text>
        </Flex>
        <Flex gap="sm" align="center">
          <IconUsers size={18} />
          <Text>{session.nombreParticipants} inscrit(s)</Text>
        </Flex>
        <Flex gap="sm" align="center">
          <IconMapPin size={18} />
          <Text>
            Formateur: {session.coursFormateurPrenom} {session.coursFormateurNom}
          </Text>
        </Flex>
        <Button mt="xs" onClick={() => onOpenDetails(session.id)}>Voir les details</Button>
      </Stack>
    </Card>
  );
}
