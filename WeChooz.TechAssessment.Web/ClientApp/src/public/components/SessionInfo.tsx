import { Badge, Group } from "@mantine/core";
import type { PublicSession } from "../types";
import { modeLabel, populationLabel } from "../utils";

interface SessionInfoProps {
  session: PublicSession;
}

export function SessionInfo({ session }: SessionInfoProps) {
  return (
    <Group gap="sm" wrap="wrap">
      <Badge color="yellow" variant="light">{populationLabel(session.coursPopulationCible)}</Badge>
      <Badge color="green" variant="light">{modeLabel(session.modeDelivrance)}</Badge>
      <Badge color={session.placesRestantes > 3 ? "teal" : "red"} variant="light">
        {session.placesRestantes} places restantes
      </Badge>
      <Badge color="gray" variant="outline">{session.coursDuree} jour(s)</Badge>
    </Group>
  );
}
