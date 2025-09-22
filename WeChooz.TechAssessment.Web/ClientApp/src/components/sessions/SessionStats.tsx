import React from 'react';
import { Grid, Card, Box, Group, Stack, Text } from '@mantine/core';
import { IconCalendar, IconUsers, IconMapPin, IconWifi } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Session } from '../../types';
interface SessionStatsProps {
  sessions: Session[];
  filteredCount?: number;
}

const createColorSet = (colors: any) => ({
  background: `linear-gradient(135deg, ${colors[50]} 0%, ${colors[100]} 100%)`,
  border: colors[200],
  shadow: `0 8px 32px ${colors[100]}`,
  iconGradient: [colors[500], colors[600]],
  iconShadow: `0 8px 20px ${colors[300]}`,
  text: colors[700],
  subtitle: colors[600],
});
const distanceColors = {
  background: 'linear-gradient(135deg, #f8fafc 0%, #e2e8f0 100%)',
  border: '#cbd5e1',
  shadow: '0 8px 32px rgba(148, 163, 184, 0.3)',
  iconGradient: ['#64748b', '#475569'],
  iconShadow: '0 8px 20px rgba(100, 116, 139, 0.4)',
  text: '#475569',
  subtitle: '#64748b',
};
const cardStyles = {
  transition: 'all 0.3s ease',
  cursor: 'pointer',
  position: 'relative' as const,
  overflow: 'hidden' as const,
};
const StatCard: React.FC<{
  icon: React.ComponentType<any>;
  label: string;
  value: string | number;
  subtitle: string;
  colors: any;
}> = ({ icon: Icon, label, value, subtitle, colors }) => (
  <Card
    padding='xl'
    radius='xl'
    style={{
      ...cardStyles,
      background: colors.background,
      border: `2px solid ${colors.border}`,
      boxShadow: colors.shadow,
    }}
    onMouseEnter={e => {
      e.currentTarget.style.transform = 'translateY(-4px)';
      e.currentTarget.style.boxShadow = colors.shadow.replace('0.3)', '0.4)');
    }}
    onMouseLeave={e => {
      e.currentTarget.style.transform = 'translateY(0)';
      e.currentTarget.style.boxShadow = colors.shadow;
    }}
  >
    <Box
      style={{
        position: 'absolute',
        top: -20,
        right: -20,
        width: 80,
        height: 80,
        borderRadius: '50%',
        background: `linear-gradient(135deg, ${colors.iconGradient[0]} 0%, ${colors.iconGradient[1]} 100%)`,
        opacity: 0.3,
      }}
    />
    <Group align='center' gap='lg'>
      <Box
        style={{
          padding: '16px',
          borderRadius: '16px',
          background: `linear-gradient(135deg, ${colors.iconGradient[0]} 0%, ${colors.iconGradient[1]} 100%)`,
          color: 'white',
          boxShadow: colors.iconShadow,
        }}
      >
        <Icon size={28} />
      </Box>
      <Stack gap='xs'>
        <Text size='xs' c='dimmed' tt='uppercase' fw={700}>
          {label}
        </Text>
        <Text size='2xl' fw={900} style={{ color: colors.text }}>
          {value}
        </Text>
        <Text size='xs' style={{ color: colors.subtitle }}>
          {subtitle}
        </Text>
      </Stack>
    </Group>
  </Card>
);
export const SessionStats: React.FC<SessionStatsProps> = ({ sessions, filteredCount }) => {
  const totalParticipants = sessions.reduce(
    (sum, session) => sum + (session.participantCount ?? session.participants?.length ?? 0),
    0
  );
  const availableSpots = sessions.reduce(
    (sum, session) => sum + (session.remainingCapacity ?? session.availableSpots ?? 0),
    0
  );
  const presentielSessions = sessions.filter(
    session => session.deliveryMode === 'présentiel'
  ).length;
  const distanceSessions = sessions.filter(session => session.deliveryMode === 'à distance').length;
  const displayCount = filteredCount !== undefined ? filteredCount : sessions.length;
  const sessionSubtitle =
    filteredCount !== undefined && filteredCount !== sessions.length
      ? `sur ${sessions.length} total`
      : 'programmées';
  const stats = [
    {
      icon: IconCalendar,
      label: 'Sessions',
      value: displayCount,
      subtitle: sessionSubtitle,
      colors: createColorSet(WeChoozColors.primary),
    },
    {
      icon: IconUsers,
      label: 'Participants',
      value: totalParticipants,
      subtitle: `${availableSpots} places disponibles`,
      colors: createColorSet(WeChoozColors.secondary),
    },
    {
      icon: IconMapPin,
      label: 'Présentiel',
      value: presentielSessions,
      subtitle: 'sessions en salle',
      colors: createColorSet(WeChoozColors.supporting),
    },
    {
      icon: IconWifi,
      label: 'Distance',
      value: distanceSessions,
      subtitle: 'sessions en ligne',
      colors: distanceColors,
    },
  ];
  return (
    <Grid mb='xl'>
      {stats.map(stat => (
        <Grid.Col key={stat.label} span={{ base: 12, sm: 6, md: 3 }}>
          <StatCard {...stat} />
        </Grid.Col>
      ))}
    </Grid>
  );
};
