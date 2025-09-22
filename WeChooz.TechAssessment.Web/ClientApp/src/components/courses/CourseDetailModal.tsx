import { Modal, ScrollArea, Stack, Text, Group, Box, Badge, Grid, Card } from '@mantine/core';
import { IconUser, IconUsers, IconClock, IconMapPin, IconBook, IconStar } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Course } from '../../types';
import { useMemo } from 'react';
interface CourseDetailModalProps {
  course: Course | null;
  opened: boolean;
  onClose: () => void;
}
const STYLES = {
  detailCard: {
    background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`,
    border: `1px solid ${WeChoozColors.primary[200]}`,
    transition: 'all 0.2s ease'
  },
  iconBox: {
    padding: '8px',
    borderRadius: '8px',
    background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
    color: 'white',
    boxShadow: `0 2px 8px ${WeChoozColors.primary[300]}`
  },
  labelText: {
    color: WeChoozColors.primary[600],
    textTransform: 'uppercase' as const,
    letterSpacing: '0.5px'
  },
  valueText: { color: WeChoozColors.primary[800] },
  flexDiv: { flex: 1 },
  titleBox: {
    padding: '10px',
    borderRadius: '12px',
    background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
    color: 'white',
    boxShadow: `0 4px 12px ${WeChoozColors.primary[300]}`
  },
  titleText: { color: WeChoozColors.primary[700] },
  badge: {
    background: `linear-gradient(135deg, ${WeChoozColors.primary[100]} 0%, ${WeChoozColors.primary[200]} 100%)`,
    color: WeChoozColors.primary[700],
    border: 'none'
  },
  presentationCard: {
    background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`,
    border: `1px solid ${WeChoozColors.primary[200]}`,
    boxShadow: `0 4px 12px ${WeChoozColors.primary[200]}`
  },
  sectionIconBox: {
    padding: '6px',
    borderRadius: '6px',
    background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
    color: 'white'
  },
  sectionText: {
    color: WeChoozColors.primary[700],
    textTransform: 'uppercase' as const,
    letterSpacing: '0.5px'
  },
  descriptionText: { lineHeight: 1.7, color: WeChoozColors.primary[800] },
  longDescCard: {
    background: `linear-gradient(135deg, ${WeChoozColors.neutral[50]} 0%, ${WeChoozColors.primary[50]} 100%)`,
    border: `1px solid ${WeChoozColors.primary[200]}`,
    boxShadow: `0 4px 12px ${WeChoozColors.primary[200]}`
  },
  htmlContent: {
    lineHeight: 1.7,
    fontSize: '14px',
  }
} as const;

const DetailRow = ({ icon: Icon, label, value }: { icon: any; label: string; value: string }) => (
  <Card padding='md' radius='lg' style={STYLES.detailCard}>
    <Group gap='sm'>
      <Box style={STYLES.iconBox}>
        <Icon size={18} />
      </Box>
      <div style={STYLES.flexDiv}>
        <Text size='xs' fw={500} style={STYLES.labelText}>{label}</Text>
        <Text size='sm' fw={600} style={STYLES.valueText}>{value}</Text>
      </div>
    </Group>
  </Card>
);
export const CourseDetailModal = ({ course, opened, onClose }: CourseDetailModalProps) => {
  const duration = useMemo(() =>
    course && course.durationInDays > 0
      ? `${course.durationInDays} jour${course.durationInDays > 1 ? 's' : ''}`
      : 'Non spécifiée',
    [course]
  );

  const trainerName = useMemo(() =>
    course ? `${course.trainerFirstName} ${course.trainerLastName}` : '',
    [course]
  );

  const capacity = useMemo(() =>
    course ? `${course.maxCapacity} places` : '',
    [course]
  );

  const titleContent = useMemo(() => course ? (
    <Group gap='sm'>
      <Box style={STYLES.titleBox}>
        <IconBook size={24} />
      </Box>
      <div>
        <Text size='lg' fw={700} style={STYLES.titleText}>{course.name}</Text>
        <Badge variant='light' color='blue' size='sm' style={STYLES.badge}>Formation WeChooz</Badge>
      </div>
    </Group>
  ) : null, [course]);

  const modalStyles = useMemo(() => ({
    header: {
      background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`,
      borderBottom: `2px solid ${WeChoozColors.primary[200]}`,
      paddingBottom: '20px',
      borderRadius: '16px 16px 0 0'
    },
    body: {
      padding: '32px',
      background: `linear-gradient(135deg, ${WeChoozColors.neutral[50]} 0%, ${WeChoozColors.primary[50]} 100%)`
    },
    content: {
      borderRadius: '16px',
      overflow: 'hidden',
      boxShadow: `0 20px 40px ${WeChoozColors.primary[300]}`
    }
  }), []);

  const scrollAreaStyles = useMemo(() => ({
    scrollbar: {
      '&[data-orientation="vertical"] .mantine-ScrollArea-thumb': {
        backgroundColor: WeChoozColors.primary[300]
      }
    }
  }), []);

  const decodedHtml = useMemo(() =>
    course?.longDescription
      ?.replace(/&lt;/g, '<')
      .replace(/&gt;/g, '>')
      .replace(/&quot;/g, '"')
      .replace(/&#39;/g, "'")
      .replace(/&amp;/g, '&') || 'No description available',
    [course?.longDescription]
  );

  if (!course) return null;
  return (
    <Modal opened={opened} onClose={onClose} size='lg' centered radius='xl' title={titleContent} styles={modalStyles}>
      <ScrollArea h={450} scrollbarSize={8} styles={scrollAreaStyles}>
        <Stack gap='xl'>
          <Card padding='lg' radius='lg' style={STYLES.presentationCard}>
            <Group gap='sm' mb='md'>
              <Box style={STYLES.sectionIconBox}>
                <IconStar size={16} />
              </Box>
              <Text size='sm' fw={600} style={STYLES.sectionText}>Présentation</Text>
            </Group>
            <Text size='sm' style={STYLES.descriptionText}>{course.shortDescription}</Text>
          </Card>
          <Grid>
            <Grid.Col span={6}>
              <DetailRow icon={IconUser} label='Formateur' value={trainerName} />
            </Grid.Col>
            <Grid.Col span={6}>
              <DetailRow icon={IconUsers} label='Capacité' value={capacity} />
            </Grid.Col>
            <Grid.Col span={6}>
              <DetailRow icon={IconClock} label='Durée' value={duration} />
            </Grid.Col>
            <Grid.Col span={6}>
              <DetailRow icon={IconMapPin} label='Public cible' value={course.targetAudience} />
            </Grid.Col>
          </Grid>
          {course.longDescription && (
            <Card padding='lg' radius='lg' style={STYLES.longDescCard}>
              <Group gap='sm' mb='lg'>
                <Box style={STYLES.iconBox}>
                  <IconBook size={18} />
                </Box>
                <Text size='sm' fw={600} style={STYLES.sectionText}>Description détaillée</Text>
              </Group>
              <div style={STYLES.htmlContent} dangerouslySetInnerHTML={{ __html: decodedHtml }} />
            </Card>
          )}
        </Stack>
      </ScrollArea>
    </Modal>
  );
};