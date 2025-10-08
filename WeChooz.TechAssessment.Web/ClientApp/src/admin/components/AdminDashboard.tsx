import React, { useState } from 'react';
import {
  AppShell,
  NavLink,
  Title,
  Group,
  Button,
  Badge,
  Text,
  Stack,
  Paper,
  Container,
  ThemeIcon,
  Grid,
  Card,
} from '@mantine/core';
import {
  IconBook,
  IconCalendar,
  IconUsers,
  IconChalkboard,
  IconLogout,
  IconDashboard,
  IconSettings,
  IconChevronRight,
} from '@tabler/icons-react';
import { useAuth } from '../contexts/AuthContext';
import CourseManagement from './CourseManagement';
import SessionManagement from './SessionManagement';
import ParticipantManagement from './ParticipantManagement';
import TrainerManagement from './TrainerManagement';

type NavigationItem = 'dashboard' | 'courses' | 'sessions' | 'participants' | 'trainers';

const AdminDashboard: React.FC = () => {
  const [activeSection, setActiveSection] = useState<NavigationItem>('dashboard');
  const {
    user,
    logout,
    canManageCourses,
    canManageSessions,
    canManageParticipants,
    canManageTrainers,
  } = useAuth();

  const handleLogout = async () => {
    await logout();
  };

  const renderContent = () => {
    switch (activeSection) {
      case 'courses':
        return <CourseManagement />;
      case 'sessions':
        return <SessionManagement />;
      case 'participants':
        return <ParticipantManagement />;
      case 'trainers':
        return <TrainerManagement />;
      default:
        return <DashboardHome />;
    }
  };

  const navigationItems = [
    {
      key: 'dashboard' as NavigationItem,
      label: 'Tableau de bord',
      icon: IconDashboard,
      available: true,
    },
    {
      key: 'courses' as NavigationItem,
      label: 'Cours',
      icon: IconBook,
      available: canManageCourses,
    },
    {
      key: 'sessions' as NavigationItem,
      label: 'Sessions',
      icon: IconCalendar,
      available: canManageSessions,
    },
    {
      key: 'participants' as NavigationItem,
      label: 'Participants',
      icon: IconUsers,
      available: canManageParticipants,
    },
    {
      key: 'trainers' as NavigationItem,
      label: 'Formateurs',
      icon: IconChalkboard,
      available: canManageTrainers,
    },
  ];

  return (
    <AppShell
      navbar={{
        width: 300,
        breakpoint: 'sm',
      }}
      padding="md"
    >
      <AppShell.Navbar p="md">
        <AppShell.Section>
          <Group justify="space-between" mb="md">
            <div>
              <Title order={3} size="h4">
                Administration
              </Title>
              <Text size="sm" c="dimmed">
                WeChooz Formations
              </Text>
            </div>
          </Group>
        </AppShell.Section>

        <AppShell.Section grow>
          <Stack gap="xs">
            {navigationItems
              .filter(item => item.available)
              .map((item) => (
                <NavLink
                  key={item.key}
                  label={item.label}
                  leftSection={<item.icon size={20} />}
                  rightSection={<IconChevronRight size={14} />}
                  active={activeSection === item.key}
                  onClick={() => setActiveSection(item.key)}
                  variant="filled"
                />
              ))}
          </Stack>
        </AppShell.Section>

        <AppShell.Section>
          <Stack gap="sm">
            <Paper withBorder p="sm" bg="blue.0">
              <Group gap="xs">
                <ThemeIcon size="sm" color="blue" variant="light">
                  <IconSettings size={14} />
                </ThemeIcon>
                <div>
                  <Text size="sm" fw={500}>
                    {user?.login}
                  </Text>
                  <Badge size="xs" color={user?.role === 'formation' ? 'green' : 'orange'}>
                    {user?.role}
                  </Badge>
                </div>
              </Group>
            </Paper>

            <Button
              variant="subtle"
              color="red"
              leftSection={<IconLogout size={16} />}
              onClick={handleLogout}
              fullWidth
            >
              Déconnexion
            </Button>
          </Stack>
        </AppShell.Section>
      </AppShell.Navbar>

      <AppShell.Main>
        {renderContent()}
      </AppShell.Main>
    </AppShell>
  );
};

const DashboardHome: React.FC = () => {
  const { user, canManageCourses, canManageSessions, canManageParticipants, canManageTrainers } = useAuth();

  const features = [
    {
      title: 'Cours',
      description: 'Gérer les formations et leurs contenus',
      icon: IconBook,
      available: canManageCourses,
      color: 'blue',
    },
    {
      title: 'Sessions',
      description: 'Planifier et organiser les sessions',
      icon: IconCalendar,
      available: canManageSessions,
      color: 'green',
    },
    {
      title: 'Participants',
      description: 'Gérer les inscriptions et participants',
      icon: IconUsers,
      available: canManageParticipants,
      color: 'orange',
    },
    {
      title: 'Formateurs',
      description: 'Gérer l\'équipe de formation',
      icon: IconChalkboard,
      available: canManageTrainers,
      color: 'grape',
    },
  ];

  return (
    <Container size="xl">
      <Stack gap="xl">
        <div>
          <Title order={1} size="h2" mb="sm">
            Bienvenue, {user?.login}
          </Title>
          <Text size="lg" c="dimmed">
            Interface d'administration des formations WeChooz
          </Text>
        </div>

        <Paper withBorder p="md" bg="blue.0">
          <Group gap="md">
            <ThemeIcon size={40} color="blue" variant="light">
              <IconSettings size={24} />
            </ThemeIcon>
            <div>
              <Text fw={500}>Rôle actuel</Text>
              <Group gap="xs">
                <Badge color={user?.role === 'formation' ? 'green' : 'orange'}>
                  {user?.role}
                </Badge>
                <Text size="sm" c="dimmed">
                  {user?.role === 'formation'
                    ? 'Accès total à toutes les fonctionnalités'
                    : 'Accès limité à la gestion des participants'
                  }
                </Text>
              </Group>
            </div>
          </Group>
        </Paper>

        <div>
          <Title order={2} size="h3" mb="md">
            Fonctionnalités disponibles
          </Title>
          <Grid>
            {features
              .filter(feature => feature.available)
              .map((feature) => (
                <Grid.Col key={feature.title} span={{ base: 12, sm: 6, md: 3 }}>
                  <Card withBorder p="lg" style={{ height: '100%' }}>
                    <Stack gap="md" align="center">
                      <ThemeIcon size={50} color={feature.color} variant="light">
                        <feature.icon size={28} />
                      </ThemeIcon>
                      <div style={{ textAlign: 'center' }}>
                        <Text fw={500} mb="xs">
                          {feature.title}
                        </Text>
                        <Text size="sm" c="dimmed">
                          {feature.description}
                        </Text>
                      </div>
                    </Stack>
                  </Card>
                </Grid.Col>
              ))}
          </Grid>
        </div>

        {!canManageCourses && (
          <Paper withBorder p="md" bg="orange.0">
            <Group gap="md">
              <ThemeIcon size={30} color="orange" variant="light">
                <IconSettings size={18} />
              </ThemeIcon>
              <div>
                <Text fw={500} c="orange.7">
                  Accès limité
                </Text>
                <Text size="sm" c="dimmed">
                  Votre rôle "sales" ne vous permet d'accéder qu'à la gestion des participants.
                  Contactez un administrateur "formation" pour plus de droits.
                </Text>
              </div>
            </Group>
          </Paper>
        )}
      </Stack>
    </Container>
  );
};

export default AdminDashboard;
