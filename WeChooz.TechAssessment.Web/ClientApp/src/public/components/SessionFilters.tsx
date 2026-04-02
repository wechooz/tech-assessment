import { Button, Grid, Group, Paper, Select, Stack, Title } from "@mantine/core";
import { DateInput } from "@mantine/dates";
import { ModeDelivrance, PopulationCible } from "../types";
import { modeLabels, populationLabels } from "../utils";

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
                { value: String(PopulationCible.EluCSE), label: populationLabels[PopulationCible.EluCSE] },
                { value: String(PopulationCible.PresidentCSE), label: populationLabels[PopulationCible.PresidentCSE] },
              ]}
              value={population === null ? null : String(population)}
              onChange={(value) => {
                if (!value) {
                  onPopulationChange(null);
                  return;
                }

                const parsed = Number(value) as PopulationCible;
                onPopulationChange(parsed);
              }}
              clearable
            />
          </Grid.Col>
          <Grid.Col span={{ base: 12, md: 3 }}>
            <Select
              label="Mode de delivrance"
              placeholder="Tous"
              data={[
                { value: String(ModeDelivrance.Presentiel), label: modeLabels[ModeDelivrance.Presentiel] },
                { value: String(ModeDelivrance.ADistance), label: modeLabels[ModeDelivrance.ADistance] },
              ]}
              value={mode === null ? null : String(mode)}
              onChange={(value) => {
                if (!value) {
                  onModeChange(null);
                  return;
                }

                const parsed = Number(value) as ModeDelivrance;
                onModeChange(parsed);
              }}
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
