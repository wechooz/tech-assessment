import React from 'react';
import { Grid, Card, Box, Group, Stack, Text } from '@mantine/core';
import { IconUsers, IconBuilding, IconFilter } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Participant } from '../../types';
interface ParticipantStatsProps {
  participants: Participant[];
  companies: string[];
  filteredCount: number;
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
export const ParticipantStats: React.FC<ParticipantStatsProps> = ({
  participants,
  companies,
  filteredCount,
}) => {
  const displayCount = filteredCount !== undefined ? filteredCount : participants.length;
  const participantSubtitle =
    filteredCount !== undefined && filteredCount !== participants.length
      ? `sur ${participants.length} total`
      : 'inscrits';
  const stats = [
    {
      icon: IconUsers,
      label: 'Participants',
      value: displayCount,
      subtitle: participantSubtitle,
      colors: createColorSet(WeChoozColors.primary),
    },
    {
      icon: IconBuilding,
      label: 'Entreprises',
      value: companies.length,
      subtitle: 'organisations',
      colors: createColorSet(WeChoozColors.secondary),
    },
    {
      icon: IconFilter,
      label: 'Résultats',
      value: filteredCount,
      subtitle: 'après filtrage',
      colors: createColorSet(WeChoozColors.supporting),
    },
  ];
  return (
    <Grid mb='xl'>
      {stats.map(stat => (
        <Grid.Col key={stat.label} span={{ base: 12, sm: 6, md: 4 }}>
          <StatCard {...stat} />
        </Grid.Col>
      ))}
    </Grid>
  );
};