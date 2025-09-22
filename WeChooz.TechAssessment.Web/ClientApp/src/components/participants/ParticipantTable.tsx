import React from 'react';
import {
  Card,
  Box,
  Text,
  Button,
  Table,
  ScrollArea,
  Group,
  Avatar,
  Badge,
  ActionIcon,
} from '@mantine/core';
import {
  IconUsers,
  IconPlus,
  IconMail,
  IconBuilding,
  IconEdit,
  IconTrash,
} from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Participant } from '../../types';
interface ParticipantTableProps {
  participants: Participant[];
  searchQuery: string;
  companyFilter: string;
  onCreateParticipant: () => void;
  onEditParticipant: (participant: Participant) => void;
  onDeleteParticipant: (participant: Participant) => void;
}
const { primary: p, neutral: n } = WeChoozColors;
export const ParticipantTable: React.FC<ParticipantTableProps> = ({
  participants,
  searchQuery,
  companyFilter,
  onCreateParticipant,
  onEditParticipant,
  onDeleteParticipant,
}) => (
  <Card
    padding='0'
    radius='lg'
    style={{
      background: `linear-gradient(135deg, ${n[50]} 0%, ${p[50]} 100%)`,
      border: `1px solid ${p[200]}`,
      boxShadow: `0 4px 12px ${p[200]}`,
      overflow: 'hidden',
    }}
  >
    {participants.length === 0 ? (
      <Box
        p='xl'
        style={{
          textAlign: 'center',
          background: `linear-gradient(135deg, ${n[50]} 0%, ${p[50]} 100%)`,
        }}
      >
        <IconUsers size={64} color={p[400]} style={{ margin: '0 auto 16px' }} />
        <Text size='lg' fw={600} mb='xs' style={{ color: p[700] }}>
          {searchQuery || companyFilter
            ? 'Aucun participant trouvé'
            : 'Aucun participant enregistré'}
        </Text>
        <Text c='dimmed' mb='lg'>
          {searchQuery || companyFilter
            ? 'Essayez de modifier vos critères de recherche'
            : 'Commencez par ajouter votre premier participant'}
        </Text>
        {!searchQuery && !companyFilter && (
          <Button
            leftSection={<IconPlus size={16} />}
            variant='gradient'
            gradient={{ from: p[500], to: p[600] }}
            onClick={onCreateParticipant}
          >
            Créer le premier participant
          </Button>
        )}
      </Box>
    ) : (
      <ScrollArea
        styles={{
          scrollbar: {
            '&[data-orientation="horizontal"] .mantine-ScrollArea-thumb': {
              backgroundColor: p[400],
            },
            '&[data-orientation="vertical"] .mantine-ScrollArea-thumb': { backgroundColor: p[400] },
          },
        }}
      >
        <Table
          striped
          highlightOnHover
          withTableBorder={false}
          withColumnBorders={false}
          styles={{
            table: { borderCollapse: 'separate', borderSpacing: '0' },
            th: {
              background: `linear-gradient(135deg, ${p[500]} 0%, ${p[600]} 100%)`,
              color: 'white',
              fontWeight: 700,
              fontSize: '13px',
              padding: '20px 24px',
              borderBottom: 'none',
              textTransform: 'uppercase',
              letterSpacing: '0.5px',
              position: 'sticky',
              top: 0,
              zIndex: 10,
              boxShadow: `0 2px 8px ${p[300]}`,
            },
            td: {
              padding: '20px 24px',
              borderBottom: `1px solid ${p[200]}`,
              fontSize: '14px',
              verticalAlign: 'middle',
              backgroundColor: 'white',
              transition: 'all 0.2s ease',
            },
          }}
        >
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Participant</Table.Th>
              <Table.Th>Email</Table.Th>
              <Table.Th>Entreprise</Table.Th>
              <Table.Th style={{ textAlign: 'center' }}>Actions</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {participants.map(participant => (
              <Table.Tr key={participant.id}>
                <Table.Td>
                  <Group gap='md'>
                    <Avatar
                      size='lg'
                      radius='xl'
                      style={{
                        background: 'linear-gradient(135deg, #FF8C42 0%, #FF6B35 100%)',
                        color: 'white',
                        fontWeight: 700,
                        fontSize: '16px',
                        boxShadow: '0 4px 12px rgba(255, 140, 66, 0.4)',
                        border: '2px solid white',
                      }}
                    >
                      {participant.firstName.charAt(0)}
                      {participant.lastName.charAt(0)}
                    </Avatar>
                    <Box>
                      <Text size='md' fw={700} style={{ color: p[800], lineHeight: 1.3 }}>
                        {participant.firstName} {participant.lastName}
                      </Text>
                      <Text size='xs' style={{ color: p[500], fontWeight: 500 }}>
                        ID: {participant.id.slice(0, 8)}...
                      </Text>
                    </Box>
                  </Group>
                </Table.Td>
                <Table.Td>
                  <Group gap='sm'>
                    <Box
                      style={{
                        padding: '8px',
                        borderRadius: '8px',
                        background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                      }}
                    >
                      <IconMail size={16} color={p[600]} />
                    </Box>
                    <Text size='sm' fw={500} style={{ color: p[700] }}>
                      {participant.email}
                    </Text>
                  </Group>
                </Table.Td>
                <Table.Td>
                  <Badge
                    variant='gradient'
                    gradient={{ from: p[200], to: p[300] }}
                    size='lg'
                    radius='xl'
                    style={{
                      color: p[800],
                      fontWeight: 600,
                      padding: '8px 16px',
                      boxShadow: `0 2px 8px ${p[200]}`,
                    }}
                    leftSection={
                      <Box
                        style={{
                          padding: '2px',
                          borderRadius: '4px',
                          background: p[500],
                          display: 'flex',
                          alignItems: 'center',
                        }}
                      >
                        <IconBuilding size={12} color='white' />
                      </Box>
                    }
                  >
                    {participant.companyName}
                  </Badge>
                </Table.Td>
                <Table.Td>
                  <Group justify='center' gap='sm'>
                    <ActionIcon
                      variant='gradient'
                      gradient={{ from: 'blue.5', to: 'blue.6' }}
                      size='lg'
                      radius='xl'
                      onClick={() => onEditParticipant(participant)}
                      style={{
                        boxShadow: '0 4px 12px rgba(59, 130, 246, 0.3)',
                        transition: 'all 0.2s ease',
                        '&:hover': {
                          transform: 'translateY(-2px) scale(1.05)',
                          boxShadow: '0 6px 16px rgba(59, 130, 246, 0.4)',
                        },
                      }}
                    >
                      <IconEdit size={16} />
                    </ActionIcon>
                    <ActionIcon
                      variant='gradient'
                      gradient={{ from: 'red.5', to: 'red.6' }}
                      size='lg'
                      radius='xl'
                      onClick={() => onDeleteParticipant(participant)}
                      style={{
                        boxShadow: '0 4px 12px rgba(239, 68, 68, 0.3)',
                        transition: 'all 0.2s ease',
                        '&:hover': {
                          transform: 'translateY(-2px) scale(1.05)',
                          boxShadow: '0 6px 16px rgba(239, 68, 68, 0.4)',
                        },
                      }}
                    >
                      <IconTrash size={16} />
                    </ActionIcon>
                  </Group>
                </Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      </ScrollArea>
    )}
  </Card>
);