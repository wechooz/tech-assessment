import {
  AppShell,
  Burger,
  Group,
  Text,
  Box,
  Avatar,
  Badge,
  ActionIcon,
  Tooltip,
} from '@mantine/core';
import { useDisclosure } from '@mantine/hooks';
import { IconLogout } from '@tabler/icons-react';
import { useAuthStore } from '@/store/auth';
import { WeChoozColors } from '../../theme/colors';
import type { ReactNode } from 'react';

interface AppShellLayoutProps {
  children: ReactNode;
  navbar?: ReactNode;
}

interface User {
  firstName?: string;
  lastName?: string;
  email?: string;
  userName?: string;
  role?: string;
}

const commonStyles = {
  headerGradient: `linear-gradient(135deg, rgba(255,255,255,0.95) 0%, ${WeChoozColors.primary[50]} 50%, ${WeChoozColors.primary[100]} 100%)`,
  cardGradient: `linear-gradient(135deg, white 0%, ${WeChoozColors.primary[50]} 100%)`,
  userCardGradient: `linear-gradient(135deg, rgba(255,255,255,0.95) 0%, ${WeChoozColors.primary[50]} 100%)`,
  logoShadow: `0 8px 32px rgba(45, 125, 142, 0.2)`,
  cardShadow: `0 8px 32px rgba(45, 125, 142, 0.15)`,
  transition: 'all 0.3s ease',
} as const;

const getDisplayName = (user: User): string => {
  if (user.firstName && user.lastName && user.lastName.trim() && user.firstName !== user.email) {
    return `${user.firstName} ${user.lastName}`;
  }
  if (user.firstName && user.firstName !== user.email) return user.firstName;
  if (user.email) {
    const emailPart = user.email.split('@')[0];
    if (emailPart) {
      const nameParts = emailPart.split('.');
      if (nameParts.length >= 2) {
        return nameParts
          .map((part: string) => part.charAt(0).toUpperCase() + part.slice(1))
          .join(' ');
      }
    }
  }
  return user.userName || 'Utilisateur';
};
const LogoSection = () => (
  <Group gap="md">
    <Box
      style={{
        padding: '12px',
        borderRadius: '16px',
        background: commonStyles.cardGradient,
        boxShadow: commonStyles.logoShadow,
        border: `2px solid ${WeChoozColors.primary[100]}`,
        display: 'flex',
        alignItems: 'center',
        transition: commonStyles.transition,
        cursor: 'pointer',
      }}
      onMouseEnter={e => {
        e.currentTarget.style.transform = 'translateY(-2px)';
        e.currentTarget.style.boxShadow = `0 12px 40px rgba(45, 125, 142, 0.3)`;
      }}
      onMouseLeave={e => {
        e.currentTarget.style.transform = 'translateY(0)';
        e.currentTarget.style.boxShadow = commonStyles.logoShadow;
      }}
    >
      <img
        src="/logo.png"
        alt="WeChooz Logo"
        style={{ height: '36px', objectFit: 'contain' }}
      />
    </Box>
    <Box>
      <Text
        size="xl"
        fw={700}
        style={{
          color: WeChoozColors.primary[700],
          lineHeight: 1.2,
          background: `linear-gradient(135deg, ${WeChoozColors.primary[600]} 0%, ${WeChoozColors.primary[400]} 100%)`,
          WebkitBackgroundClip: 'text',
          WebkitTextFillColor: 'transparent',
          backgroundClip: 'text',
        }}
      >
        WeChooz
      </Text>
      <Text
        size="sm"
        fw={500}
        style={{
          color: WeChoozColors.primary[500],
          marginTop: '-4px',
          letterSpacing: '0.5px',
        }}
      >
        Administration
      </Text>
    </Box>
  </Group>
);

const UserSection = ({ user, logout }: { user: User; logout: () => void }) => (
  <Group gap="lg">
    <Group
      gap="md"
      style={{
        padding: '12px 20px',
        borderRadius: '20px',
        background: commonStyles.userCardGradient,
        border: `2px solid ${WeChoozColors.primary[200]}`,
        boxShadow: commonStyles.cardShadow,
        backdropFilter: 'blur(10px)',
        transition: commonStyles.transition,
      }}
      onMouseEnter={e => {
        e.currentTarget.style.transform = 'translateY(-1px)';
        e.currentTarget.style.boxShadow = `0 12px 40px rgba(45, 125, 142, 0.25)`;
      }}
      onMouseLeave={e => {
        e.currentTarget.style.transform = 'translateY(0)';
        e.currentTarget.style.boxShadow = commonStyles.cardShadow;
      }}
    >
      <Avatar
        size="md"
        radius="xl"
        style={{
          background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
          color: 'white',
          border: '3px solid white',
          boxShadow: `0 4px 16px rgba(45, 125, 142, 0.3)`,
          fontSize: '16px',
          fontWeight: 600,
        }}
      >
        {user.firstName?.charAt(0) || user.userName?.charAt(0) || 'U'}
      </Avatar>
      <Box>
        <Text
          size="md"
          fw={700}
          style={{
            color: WeChoozColors.primary[800],
            lineHeight: 1.2,
            marginBottom: '4px',
            textShadow: '0 1px 2px rgba(45, 125, 142, 0.1)',
          }}
        >
          {getDisplayName(user)}
        </Text>
        <Group gap="xs" align="center">
          <Text
            size="xs"
            fw={500}
            style={{
              color: WeChoozColors.primary[600],
              opacity: 0.8,
              fontStyle: 'italic',
              letterSpacing: '0.3px',
            }}
          >
            {user.email}
          </Text>
          <Box
            style={{
              width: '3px',
              height: '3px',
              borderRadius: '50%',
              background: WeChoozColors.primary[400],
              opacity: 0.6,
            }}
          />
          <Badge
            size="xs"
            variant="gradient"
            gradient={{
              from: WeChoozColors.primary[500],
              to: WeChoozColors.primary[700],
            }}
            style={{
              color: 'white',
              textTransform: 'uppercase',
              fontWeight: 700,
              letterSpacing: '1px',
              fontSize: '10px',
              boxShadow: `0 2px 8px rgba(45, 125, 142, 0.4)`,
              border: '1px solid rgba(255,255,255,0.2)',
            }}
          >
            {user.role || 'USER'}
          </Badge>
        </Group>
      </Box>
    </Group>
    <Tooltip
      label="Déconnexion"
      position="bottom"
      withArrow
      style={{
        backgroundColor: 'rgba(239, 68, 68, 0.9)',
        color: 'white',
        fontWeight: 500,
      }}
    >
      <ActionIcon
        variant="gradient"
        gradient={{ from: 'red.5', to: 'red.7' }}
        size="xl"
        radius="xl"
        onClick={logout}
        style={{
          boxShadow: '0 6px 20px rgba(239, 68, 68, 0.4)',
          transition: 'all 0.3s ease',
          border: '2px solid rgba(255,255,255,0.9)',
        }}
        onMouseEnter={e => {
          e.currentTarget.style.transform = 'translateY(-2px) scale(1.05)';
          e.currentTarget.style.boxShadow = '0 8px 25px rgba(239, 68, 68, 0.5)';
        }}
        onMouseLeave={e => {
          e.currentTarget.style.transform = 'translateY(0) scale(1)';
          e.currentTarget.style.boxShadow = '0 6px 20px rgba(239, 68, 68, 0.4)';
        }}
      >
        <IconLogout size={20} />
      </ActionIcon>
    </Tooltip>
  </Group>
);

export const AppShellLayout = ({ children, navbar }: AppShellLayoutProps) => {
  const [opened, { toggle }] = useDisclosure();
  const { user, logout } = useAuthStore();

  return (
    <AppShell
      header={{ height: 70 }}
      {...(navbar && { navbar: { width: 300, breakpoint: 'sm', collapsed: { mobile: !opened } } })}
      padding="md"
    >
      <AppShell.Header>
        <Group
          h="100%"
          px="xl"
          justify="space-between"
          style={{
            borderBottom: `2px solid ${WeChoozColors.primary[200]}`,
            background: commonStyles.headerGradient,
            backdropFilter: 'blur(10px)',
            boxShadow: `0 4px 20px rgba(45, 125, 142, 0.15)`,
          }}
        >
          <Group>
            {navbar && <Burger opened={opened} onClick={toggle} hiddenFrom="sm" size="sm" />}
            <LogoSection />
          </Group>
          {user && <UserSection user={user} logout={logout} />}
        </Group>
      </AppShell.Header>
      {navbar && <AppShell.Navbar p="md">{navbar}</AppShell.Navbar>}
      <AppShell.Main>{children}</AppShell.Main>
    </AppShell>
  );
};