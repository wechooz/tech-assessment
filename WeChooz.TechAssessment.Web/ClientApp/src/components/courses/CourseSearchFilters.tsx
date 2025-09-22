import React from 'react';
import {
  Card,
  Stack,
  Group,
  Box,
  Text,
  Badge,
  Flex,
  TextInput,
  Select,
  ActionIcon,
} from '@mantine/core';
import { IconSearch, IconSortAscending, IconFilter } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
interface CourseSearchFiltersProps {
  searchQuery: string;
  onSearchChange: (query: string) => void;
  sortBy: string;
  onSortChange: (sortBy: string) => void;
  resultCount: number;
}
const { primary: p } = WeChoozColors;
const sortOptions = [
  { value: 'name', label: 'Nom A-Z' },
  { value: 'capacity', label: 'Capacité ↓' },
  { value: 'duration', label: 'Durée ↓' },
];
const inputStyle = {
  '& .mantine-TextInput-input, & .mantine-Select-input': {
    border: `2px solid ${p[200]}`,
    '&:focus': { borderColor: p[400], boxShadow: `0 0 0 3px ${p[100]}` },
  },
};
export const CourseSearchFilters: React.FC<CourseSearchFiltersProps> = ({
  searchQuery,
  onSearchChange,
  sortBy,
  onSortChange,
  resultCount,
}) => (
  <Card
    padding='xl'
    mb='xl'
    radius='xl'
    style={{
      background: 'linear-gradient(135deg, #ffffff 0%, #f8fafc 100%)',
      border: `2px solid ${p[100]}`,
      boxShadow: `0 8px 32px ${p[50]}`,
    }}
  >
    <Stack gap='lg'>
      <Group justify='space-between' align='center'>
        <Box>
          <Text size='lg' fw={600} style={{ color: p[700] }}>
            Recherche et filtres
          </Text>
          <Text size='sm' c='dimmed'>
            Trouvez rapidement la formation que vous cherchez
          </Text>
        </Box>
        <Badge size='lg' variant='light' style={{ backgroundColor: p[100], color: p[700] }}>
          {resultCount} résultat{resultCount > 1 ? 's' : ''}
        </Badge>
      </Group>
      <Flex gap='lg' align='end' wrap='wrap'>
        <Box style={{ flex: 1, minWidth: '300px' }}>
          <Text size='sm' fw={500} mb='xs' style={{ color: p[600] }}>
            Recherche
          </Text>
          <TextInput
            placeholder='Nom, description, public cible...'
            leftSection={<IconSearch size={18} color={p[500]} />}
            value={searchQuery}
            onChange={e => onSearchChange(e.currentTarget.value)}
            size='md'
            radius='lg'
            style={inputStyle}
          />
        </Box>
        <Box style={{ minWidth: '180px' }}>
          <Text size='sm' fw={500} mb='xs' style={{ color: p[600] }}>
            Trier par
          </Text>
          <Select
            placeholder='Critère de tri'
            leftSection={<IconSortAscending size={18} color={p[500]} />}
            value={sortBy}
            onChange={value => onSortChange(value || 'name')}
            data={sortOptions}
            size='md'
            radius='lg'
            style={inputStyle}
          />
        </Box>
        <ActionIcon
          variant='gradient'
          gradient={{ from: p[500], to: p[600] }}
          size='xl'
          radius='lg'
          style={{ boxShadow: `0 4px 12px ${p[300]}` }}
        >
          <IconFilter size={20} />
        </ActionIcon>
      </Flex>
    </Stack>
  </Card>
);