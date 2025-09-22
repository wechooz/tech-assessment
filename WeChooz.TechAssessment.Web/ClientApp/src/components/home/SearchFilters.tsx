import {
  Card,
  Text,
  Stack,
  Box,
  Group,
  ThemeIcon,
  Grid,
  Select,
  TextInput,
  ActionIcon,
  Button,
} from '@mantine/core';
import { DateInput } from '@mantine/dates';
import { IconFilter, IconSearch } from '@tabler/icons-react';

interface SearchFiltersProps {
  searchQuery: string;
  setSearchQuery: (query: string) => void;
  targetAudienceFilter: string | null;
  setTargetAudienceFilter: (value: string | null) => void;
  deliveryModeFilter: string | null;
  setDeliveryModeFilter: (value: string | null) => void;
  dateFilter: 'before' | 'after' | 'between' | null;
  setDateFilter: (value: 'before' | 'after' | 'between' | null) => void;
  dateValue: Date | null;
  setDateValue: (value: Date | null) => void;
  startDate: Date | null;
  setStartDate: (value: Date | null) => void;
  endDate: Date | null;
  setEndDate: (value: Date | null) => void;
  onReset: () => void;
  colors: { primary: any; neutral: any };
}

export function SearchFilters({
  searchQuery,
  setSearchQuery,
  targetAudienceFilter,
  setTargetAudienceFilter,
  deliveryModeFilter,
  setDeliveryModeFilter,
  dateFilter,
  setDateFilter,
  dateValue,
  setDateValue,
  startDate,
  setStartDate,
  endDate,
  setEndDate,
  onReset,
  colors,
}: SearchFiltersProps) {
  const { primary: p } = colors;

  const searchCardStyle = {
    background: 'white',
    border: `1px solid ${p[200]}`,
    borderRadius: '16px',
    boxShadow: `0 4px 20px ${p[100]}`,
    padding: '32px',
  };

  const searchSectionStyle = {
    marginBottom: '24px',
  };

  const searchTitleStyle = {
    fontSize: '1.25rem',
    fontWeight: 700,
    color: p[700],
    marginBottom: '16px',
  };

  const searchInputStyle = {
    input: {
      borderColor: p[300],
      '&:focus': {
        borderColor: p[500],
        boxShadow: `0 0 0 1px ${p[500]}`,
      },
    },
  };

  const filtersSectionStyle = {
    borderTop: `1px solid ${p[200]}`,
    paddingTop: '24px',
  };

  const filtersHeaderStyle = {
    marginBottom: '20px',
  };

  const filterIconStyle = {
    boxShadow: `0 2px 8px ${p[200]}`,
  };

  const filtersTitleStyle = {
    fontSize: '1.1rem',
    fontWeight: 600,
    color: p[700],
  };

  const filtersGridStyle = {
    marginBottom: '20px',
  };

  const filterFieldStyle = {
    height: '100%',
  };

  const fieldInputStyle = {
    input: {
      borderColor: p[300],
      '&:focus': {
        borderColor: p[500],
        boxShadow: `0 0 0 1px ${p[500]}`,
      },
    },
  };

  const resetButtonStyle = {
    display: 'flex',
    alignItems: 'end',
    height: '100%',
  };

  const dateFiltersStyle = {
    marginTop: '20px',
    padding: '20px',
    background: p[50],
    borderRadius: '12px',
    border: `1px solid ${p[200]}`,
  };

  const singleDateFilterStyle = {
    maxWidth: '300px',
  };

  const dateRangeFilterStyle = {
    gap: '16px',
  };

  const dateInputStyle = {
    input: {
      borderColor: p[300],
      '&:focus': {
        borderColor: p[500],
        boxShadow: `0 0 0 1px ${p[500]}`,
      },
    },
  };

  return (
    <Card style={searchCardStyle}>
      <Stack gap='xl'>
        <Box style={searchSectionStyle}>
          <Text style={searchTitleStyle}>Rechercher une formation</Text>
          <TextInput
            placeholder='Rechercher par nom, description, formateur...'
            value={searchQuery}
            onChange={e => setSearchQuery(e.currentTarget.value)}
            leftSection={<IconSearch size={20} color={p[500]} />}
            rightSection={
              searchQuery && (
                <ActionIcon variant='subtle' color={p[500]} onClick={() => setSearchQuery('')}>
                  ×
                </ActionIcon>
              )
            }
            size='lg'
            radius='lg'
            styles={searchInputStyle}
          />
        </Box>
        <Box style={filtersSectionStyle}>
          <Group style={filtersHeaderStyle}>
            <ThemeIcon
              size={32}
              radius='lg'
              variant='gradient'
              gradient={{ from: p[500], to: p[600] }}
              style={filterIconStyle}
            >
              <IconFilter size={18} />
            </ThemeIcon>
            <Text style={filtersTitleStyle}>Filtrer les sessions</Text>
          </Group>
          <Grid style={filtersGridStyle}>
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <Box style={filterFieldStyle}>
                <Select
                  label='Population cible'
                  placeholder='Tous les publics'
                  data={[
                    { value: 'élu du CSE', label: 'Élu du CSE' },
                    { value: 'président du CSE', label: 'Président du CSE' },
                  ]}
                  value={targetAudienceFilter}
                  onChange={setTargetAudienceFilter}
                  clearable
                  size='md'
                  radius='lg'
                  styles={fieldInputStyle}
                />
              </Box>
            </Grid.Col>
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <Box style={filterFieldStyle}>
                <Select
                  label='Mode de délivrance'
                  placeholder='Tous les modes'
                  data={[
                    { value: 'présentiel', label: 'Présentiel' },
                    { value: 'à distance', label: 'À distance' },
                  ]}
                  value={deliveryModeFilter}
                  onChange={setDeliveryModeFilter}
                  clearable
                  size='md'
                  radius='lg'
                  styles={fieldInputStyle}
                />
              </Box>
            </Grid.Col>
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <Box style={filterFieldStyle}>
                <Select
                  label='Filtre par date'
                  placeholder='Toutes les dates'
                  data={[
                    { value: 'before', label: 'Avant une date' },
                    { value: 'after', label: 'Après une date' },
                    { value: 'between', label: 'Entre deux dates' },
                  ]}
                  value={dateFilter}
                  onChange={value => setDateFilter(value as 'before' | 'after' | 'between' | null)}
                  clearable
                  size='md'
                  radius='lg'
                  styles={fieldInputStyle}
                />
              </Box>
            </Grid.Col>
            <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
              <Box style={resetButtonStyle}>
                <Button
                  variant='outline'
                  color={p[600]}
                  onClick={onReset}
                  fullWidth
                  size='md'
                  radius='lg'
                >
                  Réinitialiser
                </Button>
              </Box>
            </Grid.Col>
          </Grid>
          {(dateFilter === 'before' || dateFilter === 'after') && (
            <Box style={dateFiltersStyle}>
              <Box style={singleDateFilterStyle}>
                <DateInput
                  label={dateFilter === 'before' ? 'Avant le' : 'Après le'}
                  value={dateValue}
                  onChange={setDateValue}
                  clearable
                  size='md'
                  radius='lg'
                  styles={dateInputStyle}
                />
              </Box>
            </Box>
          )}
          {dateFilter === 'between' && (
            <Box style={dateFiltersStyle}>
              <Grid style={dateRangeFilterStyle}>
                <Grid.Col span={6}>
                  <DateInput
                    label='Date de début'
                    value={startDate}
                    onChange={setStartDate}
                    clearable
                    size='md'
                    radius='lg'
                    styles={dateInputStyle}
                  />
                </Grid.Col>
                <Grid.Col span={6}>
                  <DateInput
                    label='Date de fin'
                    value={endDate}
                    onChange={setEndDate}
                    clearable
                    size='md'
                    radius='lg'
                    styles={dateInputStyle}
                  />
                </Grid.Col>
              </Grid>
            </Box>
          )}
        </Box>
      </Stack>
    </Card>
  );
}