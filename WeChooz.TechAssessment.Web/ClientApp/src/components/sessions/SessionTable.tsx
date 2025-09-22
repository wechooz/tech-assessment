import React from 'react';
import {
  Table,
  Card,
  Badge,
  Group,
  ActionIcon,
  Text,
  Stack,
  Box,
  Tooltip,
  Progress,
  Button,
} from '@mantine/core';
import {
  IconEdit,
  IconTrash,
  IconEye,
  IconMapPin,
  IconWifi,
  IconUsers,
  IconCalendar,
  IconPlus,
} from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Session } from '../../types';
interface SessionTableProps {
  sessions: Session[];
  searchQuery?: string;
  deliveryModeFilter?: string;
  onCreateSession: () => void;
  onViewSession: (session: Session) => void;
  onEditSession: (session: Session) => void;
  onDeleteSession: (session: Session) => void;
}

const styles = {
  emptyCard: {
    background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, white 100%)`,
    border: `1px solid ${WeChoozColors.primary[100]}`,
    textAlign: 'center' as const,
  },
  iconBox: {
    padding: '24px',
    borderRadius: '50%',
    background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
    color: 'white',
    boxShadow: `0 8px 20px ${WeChoozColors.primary[300]}`,
  },
  tableCard: {
    background: 'white',
    border: `1px solid ${WeChoozColors.primary[100]}`,
    boxShadow: `0 4px 12px ${WeChoozColors.primary[50]}`,
    overflow: 'hidden',
  },
  tableHeader: {
    background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`,
  },
  headerCell: { color: WeChoozColors.primary[700], fontWeight: 600 },
  rowStyle: { transition: 'all 0.2s ease', cursor: 'pointer' },
  buttonShadow: `0 4px 12px ${WeChoozColors.primary[300]}`,
};
const formatDate = (date: string) =>
  new Date(date).toLocaleDateString('fr-FR', {
    weekday: 'short',
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  });
const getOccupancyRate = (session: Session) => {
  const participantCount = session.participantCount ?? session.participants?.length ?? 0;
  const remainingCapacity = session.remainingCapacity ?? session.availableSpots ?? 0;
  const totalCapacity = participantCount + remainingCapacity;
  return totalCapacity > 0 ? (participantCount / totalCapacity) * 100 : 0;
};
const getOccupancyColor = (rate: number) =>
  rate >= 80 ? 'red' : rate >= 60 ? 'orange' : rate >= 40 ? 'yellow' : 'green';
const ActionButton: React.FC<{
  label: string;
  color: string;
  icon: React.ComponentType<any>;
  onClick: () => void;
}> = ({ label, color, icon: Icon, onClick }) => (
  <Tooltip label={label}>
    <ActionIcon
      variant='light'
      color={color}
      radius='xl'
      onClick={e => {
        e.stopPropagation();
        onClick();
      }}
    >
      <Icon size={16} />
    </ActionIcon>
  </Tooltip>
);
export const SessionTable: React.FC<SessionTableProps> = ({
  sessions,
  searchQuery,
  deliveryModeFilter,
  onCreateSession,
  onViewSession,
  onEditSession,
  onDeleteSession,
}) => {
  const hasFilters = searchQuery || deliveryModeFilter;
  if (sessions.length === 0) {
    return (
      <Card padding='xl' radius='lg' style={styles.emptyCard}>
        <Stack align='center' gap='lg'>
          <Box style={styles.iconBox}>
            <IconCalendar size={32} />
          </Box>
          <div>
            <Text size='xl' fw={700} style={{ color: WeChoozColors.primary[700] }}>
              {hasFilters ? 'Aucune session trouvée' : 'Aucune session programmée'}
            </Text>
            <Text c='dimmed' mt='xs'>
              {hasFilters
                ? 'Essayez de modifier vos critères de recherche'
                : 'Commencez par créer votre première session'}
            </Text>
          </div>
          {!hasFilters && (
            <Button
              leftSection={<IconPlus size={16} />}
              variant='gradient'
              gradient={{ from: WeChoozColors.primary[500], to: WeChoozColors.primary[600] }}
              size='lg'
              radius='xl'
              onClick={onCreateSession}
              style={{ boxShadow: styles.buttonShadow }}
            >
              Créer une session
            </Button>
          )}
        </Stack>
      </Card>
    );
  }
  return (
    <Card padding='0' radius='lg' style={styles.tableCard}>
      <Table.ScrollContainer minWidth={800}>
        <Table highlightOnHover verticalSpacing='md' horizontalSpacing='lg'>
          <Table.Thead style={styles.tableHeader}>
            <Table.Tr>
              {[
                'Formation',
                'Date de début',
                'Mode',
                'Participants',
                "Taux d'occupation",
                'Actions',
              ].map(header => (
                <Table.Th key={header} style={styles.headerCell}>
                  {header}
                </Table.Th>
              ))}
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {sessions.map(session => {
              const occupancyRate = getOccupancyRate(session);

              const participantCount =
                session.participantCount ?? session.participants?.length ?? 0;
              const remainingCapacity = session.remainingCapacity ?? session.availableSpots ?? 0;
              const totalCapacity = participantCount + remainingCapacity;
              const DeliveryIcon = session.deliveryMode === 'présentiel' ? IconMapPin : IconWifi;
              const deliveryColor = session.deliveryMode === 'présentiel' ? 'orange' : 'blue';
              const deliveryLabel =
                session.deliveryMode === 'présentiel' ? 'Présentiel' : 'Distance';
              return (
                <Table.Tr
                  key={session.id}
                  style={styles.rowStyle}
                  onMouseEnter={e => {
                    e.currentTarget.style.backgroundColor = WeChoozColors.primary[50];
                  }}
                  onMouseLeave={e => {
                    e.currentTarget.style.backgroundColor = 'transparent';
                  }}
                  onClick={() => onViewSession(session)}
                >
                  <Table.Td>
                    <div>
                      <Text fw={600} style={{ color: WeChoozColors.primary[700] }}>
                        {session.courseName || 'Formation inconnue'}
                      </Text>
                      {session.courseShortDescription && (
                        <Text size="xs" c="dimmed" mt={2}>
                          {session.courseShortDescription}
                        </Text>
                      )}
                    </div>
                  </Table.Td>
                  <Table.Td>
                    <Group gap='xs'>
                      <IconCalendar size={16} color={WeChoozColors.primary[500]} />
                      <Text size='sm' fw={500}>
                        {formatDate(session.startDate)}
                      </Text>
                    </Group>
                  </Table.Td>
                  <Table.Td>
                    <Badge
                      leftSection={<DeliveryIcon size={12} />}
                      color={deliveryColor}
                      variant='light'
                      radius='md'
                      size='md'
                    >
                      {deliveryLabel}
                    </Badge>
                  </Table.Td>
                  <Table.Td>
                    <Group gap='xs'>
                      <IconUsers size={16} color={WeChoozColors.secondary[500]} />
                      <Text size='sm' fw={500}>
                        {participantCount}
                      </Text>
                      <Text size='sm' c='dimmed'>
                        / {totalCapacity}
                      </Text>
                    </Group>
                  </Table.Td>
                  <Table.Td>
                    <Stack gap='xs'>
                      <Progress
                        value={occupancyRate}
                        color={getOccupancyColor(occupancyRate)}
                        size='md'
                        radius='xl'
                      />
                      <Text size='xs' c='dimmed' ta='center'>
                        {Math.round(occupancyRate)}%
                      </Text>
                    </Stack>
                  </Table.Td>
                  <Table.Td>
                    <Group gap='xs'>
                      <ActionButton
                        label='Voir les détails'
                        color='blue'
                        icon={IconEye}
                        onClick={() => onViewSession(session)}
                      />
                      <ActionButton
                        label='Modifier'
                        color='orange'
                        icon={IconEdit}
                        onClick={() => onEditSession(session)}
                      />
                      <ActionButton
                        label='Supprimer'
                        color='red'
                        icon={IconTrash}
                        onClick={() => onDeleteSession(session)}
                      />
                    </Group>
                  </Table.Td>
                </Table.Tr>
              );
            })}
          </Table.Tbody>
        </Table>
      </Table.ScrollContainer>
    </Card>
  );
};
