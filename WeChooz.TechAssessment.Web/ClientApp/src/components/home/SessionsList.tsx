import {
  Box,
  Title,
  Text,
  Group,
  Badge,
  Card,
  Stack,
  Grid,
  Avatar,
  Button,
  ThemeIcon,
  Modal,
  ScrollArea,
} from '@mantine/core';
import {
  IconCalendar,
  IconMapPin,
  IconClock,
  IconEye,
  IconUser,
  IconUsers,
} from '@tabler/icons-react';
import type { Session, SessionSearchResult } from '../../types';

interface SessionWithCourse extends Session {
  courseName: string;
  courseShortDescription: string;
  courseLongDescription: string;
  courseTargetAudience: string;
  courseDurationInDays: number;
  courseTrainerFirstName: string;
  courseTrainerLastName: string;
}

interface SessionsListProps {
  searchResults?: SessionSearchResult | null;
  filteredSessions?: SessionWithCourse[];
  searchQuery: string;
  presentielSessions: number;
  distanceSessions: number;
  selectedSession: SessionWithCourse | null;
  opened: boolean;
  onOpenSessionDetails: (session: SessionWithCourse) => void;
  onCloseModal: () => void;
  onResetFilters: () => void;
  colors: { primary: any; secondary: any; supporting: any; neutral: any };
}

export function SessionsList({
  searchResults,
  filteredSessions,
  searchQuery,
  presentielSessions,
  distanceSessions,
  selectedSession,
  opened,
  onOpenSessionDetails,
  onCloseModal,
  onResetFilters,
  colors,
}: SessionsListProps) {
  const { primary: p, supporting: sp, neutral: n } = colors;

  const sessions = searchResults?.sessions || filteredSessions || [];
  const iconBoxStyle = {
    padding: '4px',
    borderRadius: '6px',
    background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
    display: 'flex',
    alignItems: 'center',
  };
  const cardStyle = {
    background: `linear-gradient(135deg, ${n[50]} 0%, ${p[50]} 100%)`,
    border: `2px solid ${p[200]}`,
    boxShadow: `0 8px 24px ${p[200]}`,
  };

  return (
    <>
      <Box mb='lg'>
        <Group justify='space-between' align='center'>
          <Box>
            <Title order={2} size='h2' style={{ color: p[800] }}>
              Sessions de Formation
            </Title>
            <Text size='md' c='dimmed' mt='xs'>
              {sessions.length} session{sessions.length > 1 ? 's' : ''} trouvée
              {sessions.length > 1 ? 's' : ''}
              {searchQuery && ` pour "${searchQuery}"`}
            </Text>
          </Box>
          <Group gap='sm'>
            <Badge
              size='lg'
              variant='gradient'
              gradient={{ from: p[500], to: p[600] }}
              style={{ fontWeight: 600 }}
            >
              {presentielSessions} Présentiel
            </Badge>
            <Badge
              size='lg'
              variant='gradient'
              gradient={{ from: sp[500], to: sp[600] }}
              style={{ fontWeight: 600 }}
            >
              {distanceSessions} À distance
            </Badge>
          </Group>
        </Group>
      </Box>
      {sessions.length === 0 ? (
        <Card padding='xl' radius='xl' style={{ ...cardStyle, textAlign: 'center' }}>
          <ThemeIcon
            size={80}
            radius='xl'
            variant='gradient'
            gradient={{ from: p[400], to: p[500] }}
            mx='auto'
            mb='lg'
          >
            <IconUsers size={40} />
          </ThemeIcon>
          <Title order={3} size='h3' mb='md' style={{ color: p[700] }}>
            Aucune session disponible
          </Title>
          <Text size='lg' c='dimmed' mb='lg'>
            Aucune session ne correspond à vos critères de recherche.
          </Text>
          <Button variant='outline' color={p[600]} onClick={onResetFilters} size='lg' radius='lg'>
            Réinitialiser les filtres
          </Button>
        </Card>
      ) : (
        <Stack gap='xl'>
          {sessions.map(session => (
            <Card
              key={session.id}
              padding='0'
              radius='xl'
              style={{
                ...cardStyle,
                overflow: 'hidden',
                transition: 'all 0.3s ease',
                cursor: 'pointer',
              }}
              onMouseEnter={e => {
                e.currentTarget.style.transform = 'translateY(-4px)';
                e.currentTarget.style.boxShadow = `0 12px 32px ${p[300]}`;
              }}
              onMouseLeave={e => {
                e.currentTarget.style.transform = 'translateY(0)';
                e.currentTarget.style.boxShadow = `0 8px 24px ${p[200]}`;
              }}
              onClick={() => onOpenSessionDetails(session as SessionWithCourse)}
            >
              <Box p='lg'>
                <Grid>
                  <Grid.Col span={{ base: 12, md: 8 }}>
                    <Stack gap='md'>
                      <Title order={3} size='h3' style={{ color: p[800] }}>
                        {session.courseName}
                      </Title>
                      <Text c='dimmed' size='md' fw={500}>
                        {session.courseShortDescription}
                      </Text>
                      <Group gap='lg' wrap='wrap'>
                        <Group gap='xs'>
                          <Box style={iconBoxStyle}>
                            <IconUser size={14} color={p[600]} />
                          </Box>
                          <Badge
                            variant='gradient'
                            gradient={{ from: p[200], to: p[300] }}
                            size='lg'
                            radius='xl'
                            style={{
                              color: p[800],
                              fontWeight: 600,
                              padding: '6px 12px',
                              boxShadow: `0 2px 8px ${p[200]}`,
                            }}
                          >
                            {session.courseTargetAudience}
                          </Badge>
                        </Group>
                        <Group gap='xs'>
                          <Box style={iconBoxStyle}>
                            <IconCalendar size={14} color={p[600]} />
                          </Box>
                          <Text size='sm' fw={600} style={{ color: p[700] }}>
                            {new Date(session.startDate).toLocaleDateString('fr-FR')}
                          </Text>
                        </Group>
                        <Group gap='xs'>
                          <Box style={iconBoxStyle}>
                            <IconClock size={14} color={p[600]} />
                          </Box>
                          <Text size='sm' fw={600} style={{ color: p[700] }}>
                            {session.courseDurationInDays || 1} jour
                            {(session.courseDurationInDays || 1) > 1 ? 's' : ''}
                          </Text>
                        </Group>
                        <Group gap='xs'>
                          <Box style={iconBoxStyle}>
                            <IconMapPin size={14} color={p[600]} />
                          </Box>
                          <Badge
                            variant='gradient'
                            gradient={{
                              from: session.deliveryMode === 'présentiel' ? '#FF8C42' : '#17A2B8',
                              to: session.deliveryMode === 'présentiel' ? '#FF6B35' : '#138496',
                            }}
                            size='lg'
                            radius='xl'
                            style={{
                              color: 'white',
                              fontWeight: 600,
                              padding: '6px 12px',
                              boxShadow: `0 2px 8px ${session.deliveryMode === 'présentiel' ? '#FF8C42' : '#17A2B8'}40`,
                            }}
                          >
                            {session.deliveryMode}
                          </Badge>
                        </Group>
                      </Group>
                      <Group gap='xl' wrap='wrap'>
                        <Group gap='sm'>
                          <Avatar
                            size='sm'
                            radius='xl'
                            style={{
                              background: 'linear-gradient(135deg, #FF8C42 0%, #FF6B35 100%)',
                              color: 'white',
                              fontWeight: 700,
                              fontSize: '12px',
                            }}
                          >
                            {(session.courseTrainerFirstName || 'F').charAt(0)}
                            {(session.courseTrainerLastName || 'L').charAt(0)}
                          </Avatar>
                          <Text size='sm' fw={600} style={{ color: p[700] }}>
                            <strong>Formateur:</strong> {session.courseTrainerFirstName || 'Formateur'}{' '}
                            {session.courseTrainerLastName || 'Expert'}
                          </Text>
                        </Group>
                        <Text
                          size='sm'
                          fw={700}
                          style={{ color: session.remainingCapacity < 5 ? '#E03131' : '#40C057' }}
                        >
                          {session.remainingCapacity} places restantes
                        </Text>
                      </Group>
                    </Stack>
                  </Grid.Col>
                  <Grid.Col span={{ base: 12, md: 4 }}>
                    <Stack justify='center' h='100%' gap='sm'>
                      <Button
                        fullWidth
                        variant='gradient'
                        gradient={{ from: p[500], to: p[600] }}
                        leftSection={<IconEye size={16} />}
                        disabled={session.remainingCapacity === 0}
                        size='lg'
                        radius='xl'
                        style={{ boxShadow: `0 8px 24px ${p[300]}`, fontWeight: 700 }}
                      >
                        {session.remainingCapacity === 0 ? 'Session complète' : 'Voir les détails'}
                      </Button>
                      {session.remainingCapacity < 5 && session.remainingCapacity > 0 && (
                        <Text size='xs' ta='center' c='orange' fw={600}>
                          ⚠️ Places limitées !
                        </Text>
                      )}
                    </Stack>
                  </Grid.Col>
                </Grid>
              </Box>
            </Card>
          ))}
        </Stack>
      )}
      <Modal
        opened={opened}
        onClose={onCloseModal}
        title={
          <Group gap='sm'>
            <Box
              style={{
                padding: '8px',
                borderRadius: '8px',
                background: `linear-gradient(135deg, ${p[500]} 0%, ${p[600]} 100%)`,
                color: 'white',
                boxShadow: `0 2px 8px ${p[300]}`,
              }}
            >
              <IconEye size={20} />
            </Box>
            <Stack gap={0}>
              <Text size='lg' fw={700} style={{ color: p[700] }}>
                Détails de la session
              </Text>
              <Text size='sm' c='dimmed'>
                Informations complètes de la formation
              </Text>
            </Stack>
          </Group>
        }
        size='xl'
        centered
        radius='xl'
        styles={{
          title: { width: '100%' },
          header: {
            background: `linear-gradient(135deg, ${p[50]} 0%, white 100%)`,
            borderBottom: `2px solid ${p[100]}`,
            paddingBottom: '16px',
          },
          body: { padding: '24px' },
          content: {
            borderRadius: '16px',
            overflow: 'hidden',
            boxShadow: `0 20px 40px ${p[300]}`
          },
        }}
      >
        {selectedSession && (
          <Stack gap='xl'>
            {}
            <Box
              style={{
                padding: '20px',
                borderRadius: '12px',
                background: `linear-gradient(135deg, ${p[50]} 0%, ${p[100]} 100%)`,
                border: `1px solid ${p[200]}`,
              }}
            >
              <Title order={2} style={{ color: p[800], marginBottom: '8px' }}>
                {selectedSession.courseName}
              </Title>
              <Text size='md' c='dimmed' style={{ lineHeight: 1.5 }}>
                {selectedSession.courseShortDescription}
              </Text>
              <Group gap='md' mt='md'>
                <Badge
                  variant='gradient'
                  gradient={{ from: p[200], to: p[300] }}
                  size='lg'
                  radius='xl'
                  style={{ color: p[800], fontWeight: 600, padding: '6px 12px' }}
                >
                  {selectedSession.courseTargetAudience}
                </Badge>
                <Badge
                  variant='gradient'
                  gradient={{
                    from: selectedSession.deliveryMode === 'présentiel' ? '#FF8C42' : '#17A2B8',
                    to: selectedSession.deliveryMode === 'présentiel' ? '#FF6B35' : '#138496',
                  }}
                  size='lg'
                  radius='xl'
                  style={{ color: 'white', fontWeight: 600, padding: '6px 12px' }}
                >
                  {selectedSession.deliveryMode}
                </Badge>
              </Group>
            </Box>

            {}
            <Box>
              <Group gap='sm' mb='md'>
                <Box
                  style={{
                    padding: '8px',
                    borderRadius: '8px',
                    background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
                    color: p[600],
                  }}
                >
                  <IconCalendar size={18} />
                </Box>
                <Text size='sm' fw={600} style={{ color: p[700] }}>
                  Informations de la session
                </Text>
              </Group>
              <Grid>
                <Grid.Col span={4}>
                  <Box
                    style={{
                      padding: '16px',
                      borderRadius: '8px',
                      background: `linear-gradient(135deg, ${n[50]} 0%, ${p[25]} 100%)`,
                      border: `1px solid ${p[100]}`,
                      textAlign: 'center',
                    }}
                  >
                    <Text size='xs' fw={600} style={{ color: p[600], textTransform: 'uppercase' }}>
                      Date de début
                    </Text>
                    <Text size='md' fw={700} style={{ color: p[800], marginTop: '4px' }}>
                      {new Date(selectedSession.startDate).toLocaleDateString('fr-FR', {
                        weekday: 'long',
                        year: 'numeric',
                        month: 'long',
                        day: 'numeric',
                      })}
                    </Text>
                  </Box>
                </Grid.Col>
                <Grid.Col span={4}>
                  <Box
                    style={{
                      padding: '16px',
                      borderRadius: '8px',
                      background: `linear-gradient(135deg, ${n[50]} 0%, ${p[25]} 100%)`,
                      border: `1px solid ${p[100]}`,
                      textAlign: 'center',
                    }}
                  >
                    <Text size='xs' fw={600} style={{ color: p[600], textTransform: 'uppercase' }}>
                      Durée
                    </Text>
                    <Text size='md' fw={700} style={{ color: p[800], marginTop: '4px' }}>
                      {selectedSession.courseDurationInDays} jour
                      {selectedSession.courseDurationInDays > 1 ? 's' : ''}
                    </Text>
                  </Box>
                </Grid.Col>
                <Grid.Col span={4}>
                  <Box
                    style={{
                      padding: '16px',
                      borderRadius: '8px',
                      background: `linear-gradient(135deg, ${n[50]} 0%, ${selectedSession.remainingCapacity < 5 ? '#FEF2F2' : '#F0FDF4'} 100%)`,
                      border: `1px solid ${selectedSession.remainingCapacity < 5 ? '#FECACA' : '#BBF7D0'}`,
                      textAlign: 'center',
                    }}
                  >
                    <Text size='xs' fw={600} style={{ color: p[600], textTransform: 'uppercase' }}>
                      Places restantes
                    </Text>
                    <Text
                      size='md'
                      fw={700}
                      style={{
                        color: selectedSession.remainingCapacity < 5 ? '#DC2626' : '#16A34A',
                        marginTop: '4px'
                      }}
                    >
                      {selectedSession.remainingCapacity}
                    </Text>
                  </Box>
                </Grid.Col>
              </Grid>
            </Box>

            {}
            <Box>
              <Group gap='sm' mb='md'>
                <Box
                  style={{
                    padding: '8px',
                    borderRadius: '8px',
                    background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
                    color: p[600],
                  }}
                >
                  <IconUser size={18} />
                </Box>
                <Text size='sm' fw={600} style={{ color: p[700] }}>
                  Formateur
                </Text>
              </Group>
              <Box
                style={{
                  padding: '16px',
                  borderRadius: '8px',
                  background: `linear-gradient(135deg, ${n[50]} 0%, ${p[25]} 100%)`,
                  border: `1px solid ${p[100]}`,
                }}
              >
                <Group gap='md'>
                  <Avatar
                    size='lg'
                    radius='xl'
                    style={{
                      background: 'linear-gradient(135deg, #FF8C42 0%, #FF6B35 100%)',
                      color: 'white',
                      fontWeight: 700,
                      fontSize: '18px',
                    }}
                  >
                    {selectedSession.courseTrainerFirstName.charAt(0)}
                    {selectedSession.courseTrainerLastName.charAt(0)}
                  </Avatar>
                  <Box>
                    <Text size='lg' fw={700} style={{ color: p[800] }}>
                      {selectedSession.courseTrainerFirstName} {selectedSession.courseTrainerLastName}
                    </Text>
                    <Text size='sm' c='dimmed'>
                      Formateur expert en dialogue social
                    </Text>
                  </Box>
                </Group>
              </Box>
            </Box>

            {}
            <Box>
              <Group gap='sm' mb='md'>
                <Box
                  style={{
                    padding: '8px',
                    borderRadius: '8px',
                    background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
                    color: p[600],
                  }}
                >
                  <IconEye size={18} />
                </Box>
                <Text size='sm' fw={600} style={{ color: p[700] }}>
                  Description complète
                </Text>
              </Group>
              <Box
                style={{
                  padding: '20px',
                  borderRadius: '8px',
                  background: `linear-gradient(135deg, ${n[50]} 0%, ${p[25]} 100%)`,
                  border: `1px solid ${p[100]}`,
                }}
              >
                <ScrollArea h={250}>
                  {(() => {

                    const decodedHtml = selectedSession.courseLongDescription
                      ?.replace(/&lt;/g, '<')
                      .replace(/&gt;/g, '>')
                      .replace(/&quot;/g, '"')
                      .replace(/&#39;/g, "'")
                      .replace(/&amp;/g, '&') || 'No description available';

                    return (
                      <div
                        style={{
                          lineHeight: 1.6,
                          fontSize: '14px',
                        }}
                        dangerouslySetInnerHTML={{ __html: decodedHtml }}
                      />
                    );
                  })()}
                </ScrollArea>
              </Box>
            </Box>
          </Stack>
        )}
      </Modal>
    </>
  );
}