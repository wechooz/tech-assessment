import React from 'react';
import { Grid, Card, TextInput, Select, Group, Text, Badge } from '@mantine/core';
import { IconSearch, IconFilter, IconMapPin, IconWifi } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
interface SessionSearchFiltersProps {
  searchQuery: string;
  onSearchChange: (query: string) => void;
  deliveryModeFilter: string;
  onDeliveryModeChange: (mode: string) => void;
  sortBy: 'date' | 'course' | 'capacity' | 'participants';
  onSortChange: (sort: 'date' | 'course' | 'capacity' | 'participants') => void;
  deliveryModes: string[];
  resultCount?: number;
}

const sortOptions = [
  { value: 'date', label: 'Date de début' },
  { value: 'course', label: 'Formation' },
  { value: 'capacity', label: 'Places disponibles' },
  { value: 'participants', label: 'Nombre de participants' },
];
const styles = {
  cardBg: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, white 100%)`,
  cardBorder: `1px solid ${WeChoozColors.primary[100]}`,
  cardShadow: `0 4px 12px ${WeChoozColors.primary[50]}`,
  badgeGradient: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
  badgeShadow: `0 2px 8px ${WeChoozColors.primary[200]}`,
  inputStyle: {
    border: `1px solid ${WeChoozColors.primary[200]}`,
    '&:focus': {
      borderColor: WeChoozColors.primary[400],
      boxShadow: `0 0 0 2px ${WeChoozColors.primary[100]}`,
    },
  },
  removeBtn: { cursor: 'pointer', marginLeft: 4 },
};
export const SessionSearchFilters: React.FC<SessionSearchFiltersProps> = ({
  searchQuery,
  onSearchChange,
  deliveryModeFilter,
  onDeliveryModeChange,
  sortBy,
  onSortChange,
  deliveryModes,
  resultCount,
}) => {
  const deliveryModeOptions = [
    { value: '', label: 'Tous les modes' },
    ...deliveryModes.map(mode => ({
      value: mode,
      label: mode === 'presentiel' ? 'Présentiel' : 'Distance',
    })),
  ];
  const DeliveryIcon = deliveryModeFilter === 'presentiel' ? IconMapPin : IconWifi;
  const deliveryColor = deliveryModeFilter === 'presentiel' ? 'orange' : 'blue';
  const deliveryLabel = deliveryModeFilter === 'presentiel' ? 'Présentiel' : 'Distance';
  const hasActiveFilters = searchQuery || deliveryModeFilter;
  return (
    <Card
      padding='lg'
      radius='lg'
      mb='xl'
      style={{ background: styles.cardBg, border: styles.cardBorder, boxShadow: styles.cardShadow }}
    >
      <Grid align='end'>
        <Grid.Col span={{ base: 12, md: 4 }}>
          <TextInput
            placeholder='Rechercher une session...'
            value={searchQuery}
            onChange={e => onSearchChange(e.currentTarget.value)}
            leftSection={<IconSearch size={16} color={WeChoozColors.primary[400]} />}
            radius='lg'
            size='md'
            styles={{ input: styles.inputStyle }}
          />
        </Grid.Col>
        <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
          <Select
            placeholder='Mode de livraison'
            data={deliveryModeOptions}
            value={deliveryModeFilter}
            onChange={value => onDeliveryModeChange(value || '')}
            leftSection={<IconFilter size={16} color={WeChoozColors.primary[400]} />}
            radius='lg'
            size='md'
            clearable
            styles={{ input: styles.inputStyle }}
          />
        </Grid.Col>
        <Grid.Col span={{ base: 12, sm: 6, md: 3 }}>
          <Select
            placeholder='Trier par'
            data={sortOptions}
            value={sortBy}
            onChange={value => onSortChange(value as any)}
            radius='lg'
            size='md'
            styles={{ input: styles.inputStyle }}
          />
        </Grid.Col>
        <Grid.Col span={{ base: 12, md: 2 }}>
          <Group justify='flex-end' align='center' h='100%'>
            {resultCount !== undefined && (
              <Badge
                size='lg'
                radius='xl'
                style={{
                  background: styles.badgeGradient,
                  color: 'white',
                  boxShadow: styles.badgeShadow,
                }}
              >
                {resultCount} session{resultCount !== 1 ? 's' : ''}
              </Badge>
            )}
          </Group>
        </Grid.Col>
      </Grid>
      {hasActiveFilters && (
        <Group gap='xs' mt='md'>
          <Text size='sm' c='dimmed' fw={500}>
            Filtres actifs:
          </Text>
          {searchQuery && (
            <Badge
              variant='light'
              color='blue'
              radius='md'
              rightSection={
                <span style={styles.removeBtn} onClick={() => onSearchChange('')}>
                  ×
                </span>
              }
            >
              "{searchQuery}"
            </Badge>
          )}
          {deliveryModeFilter && (
            <Badge
              variant='light'
              color={deliveryColor}
              radius='md'
              leftSection={<DeliveryIcon size={12} />}
              rightSection={
                <span style={styles.removeBtn} onClick={() => onDeliveryModeChange('')}>
                  ×
                </span>
              }
            >
              {deliveryLabel}
            </Badge>
          )}
        </Group>
      )}
    </Card>
  );
};
