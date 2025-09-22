import { Grid, Card, Box, Group, Stack, Text } from '@mantine/core';
import { IconBook, IconUsers, IconCalendar, IconStar } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Course } from '../../types';
import { useMemo, useCallback } from 'react';
interface CourseStatsProps {
  courses: Course[];
}
const STAT_STYLES = {
  defaults: {
    background: '#f8f9fa',
    border: '#e9ecef',
    shadow: '0 2px 4px rgba(0,0,0,0.1)',
    iconGrad1: '#6c757d',
    iconGrad2: '#495057',
    textColor: '#000000',
    subtitleColor: '#6c757d',
  },
  card: {
    transition: 'all 0.3s ease',
    cursor: 'pointer',
    position: 'relative' as const,
    overflow: 'hidden',
  },
  decorativeCircle: {
    position: 'absolute' as const,
    top: -20,
    right: -20,
    width: 80,
    height: 80,
    borderRadius: '50%',
    opacity: 0.3,
  },
  iconBox: {
    padding: '16px',
    borderRadius: '16px',
    color: 'white',
  },
} as const;

const StatCard = ({ icon: Icon, label, value, subtitle, c }: {
  icon: any;
  label: string;
  value: string | number;
  subtitle: string;
  c: string[] | undefined;
}) => {
  const cardStyle = useMemo(() => ({
    ...STAT_STYLES.card,
    background: c?.[0] || STAT_STYLES.defaults.background,
    border: `2px solid ${c?.[1] || STAT_STYLES.defaults.border}`,
    boxShadow: c?.[2] || STAT_STYLES.defaults.shadow,
  }), [c]);

  const decorativeStyle = useMemo(() => ({
    ...STAT_STYLES.decorativeCircle,
    background: `linear-gradient(135deg, ${c?.[3] || STAT_STYLES.defaults.iconGrad1} 0%, ${c?.[4] || STAT_STYLES.defaults.iconGrad2} 100%)`,
  }), [c]);

  const iconBoxStyle = useMemo(() => ({
    ...STAT_STYLES.iconBox,
    background: `linear-gradient(135deg, ${c?.[3] || STAT_STYLES.defaults.iconGrad1} 0%, ${c?.[4] || STAT_STYLES.defaults.iconGrad2} 100%)`,
    boxShadow: c?.[5] || STAT_STYLES.defaults.shadow,
  }), [c]);

  const valueStyle = useMemo(() => ({ color: c?.[6] || STAT_STYLES.defaults.textColor }), [c]);
  const subtitleStyle = useMemo(() => ({ color: c?.[7] || STAT_STYLES.defaults.subtitleColor }), [c]);

  const handleMouseEnter = useCallback((e: React.MouseEvent<HTMLDivElement>) => {
    e.currentTarget.style.transform = 'translateY(-4px)';
    e.currentTarget.style.boxShadow = c?.[2]?.replace('0.3)', '0.4)') || '0 4px 8px rgba(0,0,0,0.2)';
  }, [c]);

  const handleMouseLeave = useCallback((e: React.MouseEvent<HTMLDivElement>) => {
    e.currentTarget.style.transform = 'translateY(0)';
    e.currentTarget.style.boxShadow = c?.[2] || STAT_STYLES.defaults.shadow;
  }, [c]);

  return (
    <Card padding='xl' radius='xl' style={cardStyle} onMouseEnter={handleMouseEnter} onMouseLeave={handleMouseLeave}>
      <Box style={decorativeStyle} />
      <Group align='center' gap='lg'>
        <Box style={iconBoxStyle}>
          <Icon size={28} />
        </Box>
        <Stack gap='xs'>
          <Text size='xs' c='dimmed' tt='uppercase' fw={700}>{label}</Text>
          <Text size='2xl' fw={900} style={valueStyle}>{value}</Text>
          <Text size='xs' style={subtitleStyle}>{subtitle}</Text>
        </Stack>
      </Group>
    </Card>
  );
};
const createStatColors = (colorSet: any) => [
  `linear-gradient(135deg, ${colorSet[50]} 0%, ${colorSet[100]} 100%)`,
  colorSet[200],
  `0 8px 32px ${colorSet[100]}`,
  colorSet[500],
  colorSet[600],
  `0 8px 20px ${colorSet[300]}`,
  colorSet[700],
  colorSet[600],
];

export const CourseStats = ({ courses }: CourseStatsProps) => {
  const totalCapacity = useMemo(() => courses.reduce((sum, course) => sum + course.maxCapacity, 0), [courses]);

  const stats = useMemo(() => [
    {
      icon: IconBook,
      label: 'Formations',
      value: courses.length,
      subtitle: '+2 ce mois',
      c: createStatColors(WeChoozColors.primary),
    },
    {
      icon: IconUsers,
      label: 'Capacité',
      value: totalCapacity,
      subtitle: 'places totales',
      c: createStatColors(WeChoozColors.secondary),
    },
    {
      icon: IconCalendar,
      label: 'Sessions',
      value: 12,
      subtitle: 'programmées',
      c: createStatColors(WeChoozColors.supporting),
    },
    {
      icon: IconStar,
      label: 'Satisfaction',
      value: '4.8★',
      subtitle: 'note moyenne',
      c: [
        'linear-gradient(135deg, #f8fafc 0%, #e2e8f0 100%)',
        '#cbd5e1',
        '0 8px 32px rgba(148, 163, 184, 0.3)',
        '#64748b',
        '#475569',
        '0 8px 20px rgba(100, 116, 139, 0.4)',
        '#475569',
        '#64748b',
      ],
    },
  ], [courses.length, totalCapacity]);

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