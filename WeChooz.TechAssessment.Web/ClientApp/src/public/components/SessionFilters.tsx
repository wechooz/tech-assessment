import { Button, Grid, Group, Paper, Select, Stack, Title } from "@mantine/core";
import { DateInput } from "@mantine/dates";
import type { ModeDelivrance, PopulationCible } from "../types";

interface SessionFiltersProps {
  population: PopulationCible | null;
  mode: ModeDelivrance | null;
  startFrom: Date | null;
  startTo: Date | null;
  onPopulationChange: (value: PopulationCible | null) => void;
  onModeChange: (value: ModeDelivrance | null) => void;
  onStartFromChange: (value: string | null) => void;
  onStartToChange: (value: string | null) => void;
  onReset: () => void;
}

export function SessionFilters({
  population,
  mode,
  startFrom,
  startTo,
  onPopulationChange,
  onModeChange,
  onStartFromChange,
  onStartToChange,
  onReset,
}: SessionFiltersProps) {
  const minStartToDate = startFrom ? new Date(startFrom) : undefined;
  if (minStartToDate) {
    minStartToDate.setDate(minStartToDate.getDate() + 1);
  }

  return (
    <Paper radius="xl" p={{ base: 16, md: 24 }} className="panel-card">
      <Stack gap="md">
        <Group justify="space-between" wrap="wrap">
          <Title order={3}>Filtres</Title>
          <Button variant="subtle" color="dark" onClick={onReset}>Reinitialiser</Button>
        </Group>

        <Grid>
          <Grid.Col span={{ base: 12, md: 3 }}>
            <Select
              label="Population cible"
              placeholder="Toutes"
              data={[
                { value: "EluCSE", label: "Elu CSE" },
                { value: "PresidentCSE", label: "President CSE" },
              ]}
              value={population}
              onChange={(value) => onPopulationChange((value as PopulationCible | null) ?? null)}
              clearable
            />
          </Grid.Col>
          <Grid.Col span={{ base: 12, md: 3 }}>
            <Select
              label="Mode de delivrance"
              placeholder="Tous"
              data={[
                { value: "Presentiel", label: "Presentiel" },
                { value: "ADistance", label: "A distance" },
              ]}
              value={mode}
              onChange={(value) => onModeChange((value as ModeDelivrance | null) ?? null)}
              clearable
            />
          </Grid.Col>
          <Grid.Col span={{ base: 12, md: 3 }}>
            <DateInput
              label="A partir du"
              placeholder="jj/mm/aaaa"
              value={startFrom}
              onChange={onStartFromChange}
              valueFormat="DD/MM/YYYY"
              clearable
            />
          </Grid.Col>
          <Grid.Col span={{ base: 12, md: 3 }}>
            <DateInput
              label="Jusqu'au"
              placeholder="jj/mm/aaaa"
              value={startTo}
              onChange={onStartToChange}
              valueFormat="DD/MM/YYYY"
              minDate={minStartToDate}
              clearable
            />
          </Grid.Col>
        </Grid>
      </Stack>
    </Paper>
  );
}
