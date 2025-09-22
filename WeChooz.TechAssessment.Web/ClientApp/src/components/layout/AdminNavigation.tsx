import { Stack, Text, ThemeIcon, Box, UnstyledButton } from '@mantine/core';
import { IconBook, IconUsers, IconCalendar, type Icon } from '@tabler/icons-react';
import { Link, useLocation } from 'react-router-dom';
import { ROUTES } from '../../utils/constants';
import { WeChoozColors } from '../../theme/colors';
import { usePermissions } from '../../hooks/usePermissions';
import type { CSSProperties } from 'react';

interface NavigationItem {
  label: string;
  icon: Icon;
  href: string;
  description: string;
  requiredPermission: string;
}

const NAVIGATION_ITEMS: NavigationItem[] = [
  {
    label: 'Formations',
    icon: IconBook,
    href: ROUTES.COURSES,
    description: 'Gérer les formations',
    requiredPermission: 'canViewCourses',
  },
  {
    label: 'Participants',
    icon: IconUsers,
    href: ROUTES.PARTICIPANTS,
    description: 'Liste des participants',
    requiredPermission: 'canViewParticipants',
  },
  {
    label: 'Sessions',
    icon: IconCalendar,
    href: ROUTES.SESSIONS,
    description: 'Planification des sessions',
    requiredPermission: 'canViewSessions',
  },
] as const;

const getNavigationItemStyle = (isActive: boolean): CSSProperties => ({
  borderRadius: '8px',
  padding: '12px 16px',
  transition: 'all 0.2s ease',
  border: '1px solid transparent',
  backgroundColor: isActive ? WeChoozColors.primary[500] : 'transparent',
  color: isActive ? 'white' : 'inherit',
  borderColor: isActive ? WeChoozColors.primary[600] : 'transparent',
  boxShadow: isActive ? `0 2px 8px ${WeChoozColors.primary[200]}` : 'none',
  textDecoration: 'none',
  display: 'flex',
  alignItems: 'center',
  gap: '12px',
  width: '100%',
});

const NavigationItem = ({ item, isActive }: { item: NavigationItem; isActive: boolean }) => (
  <UnstyledButton
    key={item.label}
    component={Link}
    to={item.href}
    style={getNavigationItemStyle(isActive)}
    onMouseEnter={e => {
      if (!isActive) {
        e.currentTarget.style.backgroundColor = WeChoozColors.primary[50];
        e.currentTarget.style.borderColor = WeChoozColors.primary[200];
        e.currentTarget.style.transform = 'translateX(2px)';
      }
    }}
    onMouseLeave={e => {
      if (!isActive) {
        e.currentTarget.style.backgroundColor = 'transparent';
        e.currentTarget.style.borderColor = 'transparent';
        e.currentTarget.style.transform = 'translateX(0)';
      }
    }}
  >
    <ThemeIcon
      variant="light"
      size="sm"
      style={{
        backgroundColor: isActive ? 'rgba(255, 255, 255, 0.2)' : WeChoozColors.primary[50],
        color: isActive ? 'white' : WeChoozColors.primary[600],
        border: isActive
          ? '1px solid rgba(255, 255, 255, 0.3)'
          : `1px solid ${WeChoozColors.primary[200]}`,
      }}
    >
      <item.icon size={16} />
    </ThemeIcon>
    <Box style={{ flex: 1 }}>
      <Text size="sm" fw={500} style={{ color: isActive ? 'white' : 'inherit' }}>
        {item.label}
      </Text>
      <Text size="xs" c={isActive ? 'rgba(255, 255, 255, 0.8)' : 'dimmed'} lineClamp={1}>
        {item.description}
      </Text>
    </Box>
  </UnstyledButton>
);

export const AdminNavigation = () => {
  const location = useLocation();
  const permissions = usePermissions();

  const navigationItems = NAVIGATION_ITEMS.filter(item => {
    const permissionCheck = permissions[item.requiredPermission as keyof typeof permissions];
    return typeof permissionCheck === 'function'
      ? (permissionCheck as () => boolean)()
      : Boolean(permissionCheck);
  });

  return (
    <Stack gap="xs">
      {navigationItems.map(item => {
        const isActive = location.pathname === item.href;
        return <NavigationItem key={item.label} item={item} isActive={isActive} />;
      })}
    </Stack>
  );
};
