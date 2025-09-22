import { Card, Group, Text, SimpleGrid, Box, ThemeIcon } from '@mantine/core';
import { IconBook, IconUsers, IconTrendingUp, IconAward } from '@tabler/icons-react';

interface StatsSectionProps {
  totalSessions: number;
  totalParticipants: number;
  availableSpots: number;
  colors: { primary: any; secondary: any; supporting: any; neutral: any };
}

export function StatsSection({
  totalSessions,
  totalParticipants,
  availableSpots,
  colors,
}: StatsSectionProps) {
  const { primary: p, secondary: s, supporting: sp, neutral: n } = colors;
  const stats = [
    { value: totalSessions, label: 'Sessions', icon: IconBook, color: p },
    { value: totalParticipants, label: 'Participants', icon: IconUsers, color: s },
    { value: availableSpots, label: 'Places disponibles', icon: IconTrendingUp, color: sp },
    { value: '98%', label: 'Satisfaction', icon: IconAward, color: n },
  ];

  return (
    <Box mt='xl' mb='xl'>
      <SimpleGrid cols={{ base: 2, sm: 4 }} spacing='lg'>
        {stats.map(({ value, label, icon: Icon, color: c }) => (
          <Card
            key={label}
            padding='xl'
            radius='xl'
            style={{
              background: `linear-gradient(135deg, ${c[50]} 0%, ${c[100]} 100%)`,
              border: `2px solid ${c[200]}`,
              boxShadow: `0 8px 24px ${c[200]}`,
            }}
          >
            <Group align='center' mb='md'>
              <ThemeIcon
                size={48}
                radius='xl'
                variant='gradient'
                gradient={{ from: c[500], to: c[600] }}
              >
                <Icon size={24} />
              </ThemeIcon>
              <Box>
                <Text size='2xl' fw={900} style={{ color: c[800] }}>
                  {value}
                </Text>
                <Text size='sm' fw={600} style={{ color: c[600] }}>
                  {label}
                </Text>
              </Box>
            </Group>
          </Card>
        ))}
      </SimpleGrid>
    </Box>
  );
}