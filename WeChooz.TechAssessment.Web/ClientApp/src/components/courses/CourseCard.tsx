import { Card, Box, Group, Text, Badge, Grid, Button, ActionIcon } from '@mantine/core';
import { IconUser, IconClock, IconUsers, IconEye, IconEdit, IconTrash, type Icon } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Course } from '../../types';
import type { CSSProperties } from 'react';
import { useCallback, useMemo } from 'react';

interface CourseCardProps {
  course: Course;
  index: number;
  onView: (course: Course) => void;
  onEdit?: (course: Course) => void;
  onDelete?: (course: Course) => void;
}

interface InfoBoxProps {
  icon: Icon;
  label: string;
  value: string;
  colors: readonly [string, string, string, string];
}

const STYLES = {
  topBar: `linear-gradient(90deg, ${WeChoozColors.primary[400]} 0%, ${WeChoozColors.secondary[400]} 50%, ${WeChoozColors.supporting[400]} 100%)`,
  trainerBox: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`,
  trainerIcon: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
  cardBase: {
    height: '100%',
    display: 'flex',
    flexDirection: 'column',
    transition: 'all 0.4s cubic-bezier(0.4, 0, 0.2, 1)',
    cursor: 'pointer',
    background: 'white',
    border: `2px solid ${WeChoozColors.neutral[100]}`,
    overflow: 'hidden',
    position: 'relative',
    boxShadow: '0 4px 20px rgba(0, 0, 0, 0.08)',
    transform: 'translateY(0)',
  } as CSSProperties,
  infoBoxColors: {
    duration: [WeChoozColors.secondary[50], WeChoozColors.secondary[200], WeChoozColors.secondary[600], WeChoozColors.secondary[700]] as const,
    audience: [WeChoozColors.supporting[50], WeChoozColors.supporting[200], WeChoozColors.supporting[600], WeChoozColors.supporting[700]] as const,
  },
} as const;

const getCardStyle = (index: number): CSSProperties => ({
  ...STYLES.cardBase,
  animationDelay: `${index * 0.1}s`,
});

const InfoBox = ({ icon: Icon, label, value, colors }: InfoBoxProps) => {
  const boxStyle = useMemo(() => ({
    padding: '12px',
    background: colors[0],
    borderRadius: '10px',
    border: `1px solid ${colors[1]}`,
    textAlign: 'center' as const,
  }), [colors]);

  const iconStyle = useMemo(() => ({ marginBottom: '4px' }), []);
  const valueStyle = useMemo(() => ({ color: colors[3] }), [colors]);

  return (
    <Box style={boxStyle}>
      <Icon size={20} color={colors[2]} style={iconStyle} />
      <Text size="xs" c="dimmed" fw={600} tt="uppercase">{label}</Text>
      <Text size="sm" fw={700} style={valueStyle} lineClamp={1}>{value}</Text>
    </Box>
  );
};
const TrainerSection = ({ course }: { course: Course }) => {
  const containerStyle = useMemo(() => ({ height: '80px', marginBottom: '16px' }), []);
  const boxStyle = useMemo(() => ({
    padding: '16px',
    background: STYLES.trainerBox,
    borderRadius: '12px',
    border: `1px solid ${WeChoozColors.primary[200]}`,
    height: '100%',
  }), []);
  const groupStyle = useMemo(() => ({ height: '100%' }), []);
  const iconBoxStyle = useMemo(() => ({
    padding: '12px',
    borderRadius: '12px',
    color: 'white',
    background: STYLES.trainerIcon,
    boxShadow: `0 4px 12px ${WeChoozColors.primary[300]}`,
  }), []);
  const flexStyle = useMemo(() => ({ flex: 1 }), []);
  const nameStyle = useMemo(() => ({ color: WeChoozColors.primary[700] }), []);
  const trainerName = useMemo(() => `${course.trainerFirstName} ${course.trainerLastName}`, [course.trainerFirstName, course.trainerLastName]);

  return (
    <Box style={containerStyle}>
      <Box style={boxStyle}>
        <Group gap="md" align="center" style={groupStyle}>
          <Box style={iconBoxStyle}>
            <IconUser size={20} />
          </Box>
          <Box style={flexStyle}>
            <Text size="xs" c="dimmed" fw={600} tt="uppercase">Formateur expert</Text>
            <Text size="md" fw={600} style={nameStyle}>{trainerName}</Text>
          </Box>
        </Group>
      </Box>
    </Box>
  );
};

interface ActionButtonsProps {
  course: Course;
  onView: (course: Course) => void;
  onEdit?: ((course: Course) => void) | undefined;
  onDelete?: ((course: Course) => void) | undefined;
}

const ActionButtons = ({ course, onView, onEdit, onDelete }: ActionButtonsProps) => {
  const handleClick = useCallback((e: React.MouseEvent, fn: () => void) => {
    e.stopPropagation();
    fn();
  }, []);

  const handleView = useCallback((e: React.MouseEvent) => handleClick(e, () => onView(course)), [handleClick, onView, course]);
  const handleEdit = useCallback((e: React.MouseEvent) => handleClick(e, () => onEdit?.(course)), [handleClick, onEdit, course]);
  const handleDelete = useCallback((e: React.MouseEvent) => handleClick(e, () => onDelete?.(course)), [handleClick, onDelete, course]);

  const buttonStyle = useMemo(() => ({
    flex: 1,
    fontWeight: 600,
    boxShadow: `0 4px 12px ${WeChoozColors.primary[300]}`,
  }), []);
  const editStyle = useMemo(() => ({ boxShadow: '0 2px 8px rgba(59, 130, 246, 0.3)' }), []);
  const deleteStyle = useMemo(() => ({ boxShadow: '0 2px 8px rgba(239, 68, 68, 0.3)' }), []);
  const gradient = useMemo(() => ({ from: WeChoozColors.primary[500], to: WeChoozColors.primary[600] }), []);

  return (
    <Group mt="xl" gap="sm">
      <Button variant="gradient" gradient={gradient} size="md" radius="lg" leftSection={<IconEye size={16} />} style={buttonStyle} onClick={handleView}>
        Détails
      </Button>
      {onEdit && (
        <ActionIcon variant="light" color="blue" size="lg" radius="lg" style={editStyle} onClick={handleEdit}>
          <IconEdit size={18} />
        </ActionIcon>
      )}
      {onDelete && (
        <ActionIcon variant="light" color="red" size="lg" radius="lg" style={deleteStyle} onClick={handleDelete}>
          <IconTrash size={18} />
        </ActionIcon>
      )}
    </Group>
  );
};

export const CourseCard = ({ course, index, onView, onEdit, onDelete }: CourseCardProps) => {
  const handleHover = useCallback((e: React.MouseEvent<HTMLDivElement>, enter: boolean) => {
    const style = e.currentTarget.style;
    if (enter) {
      style.transform = 'translateY(-12px) scale(1.02)';
      style.boxShadow = '0 25px 50px rgba(0, 0, 0, 0.15)';
      style.borderColor = WeChoozColors.primary[300];
    } else {
      style.transform = 'translateY(0) scale(1)';
      style.boxShadow = '0 4px 20px rgba(0, 0, 0, 0.08)';
      style.borderColor = WeChoozColors.neutral[100];
    }
  }, []);

  const handleCardClick = useCallback((e: React.MouseEvent) => {
    if (!(e.target as HTMLElement).closest('button, [role="button"]')) {
      onView(course);
    }
  }, [onView, course]);

  const handleMouseEnter = useCallback((e: React.MouseEvent<HTMLDivElement>) => handleHover(e, true), [handleHover]);
  const handleMouseLeave = useCallback((e: React.MouseEvent<HTMLDivElement>) => handleHover(e, false), [handleHover]);

  const cardStyle = useMemo(() => getCardStyle(index), [index]);
  const topBarStyle = useMemo(() => ({
    position: 'absolute' as const,
    top: 0,
    left: 0,
    right: 0,
    height: '4px',
    background: STYLES.topBar,
  }), []);
  const contentStyle = useMemo(() => ({ padding: '24px', flex: 1, display: 'flex', flexDirection: 'column' as const }), []);
  const headerStyle = useMemo(() => ({ height: '140px', marginBottom: '16px' }), []);
  const badgeStyle = useMemo(() => ({
    backgroundColor: WeChoozColors.primary[100],
    color: WeChoozColors.primary[700],
    fontWeight: 600,
    textTransform: 'uppercase' as const,
    letterSpacing: '0.5px',
  }), []);
  const capacityBadgeStyle = useMemo(() => ({
    fontWeight: 700,
    boxShadow: `0 4px 12px ${WeChoozColors.secondary[200]}`,
  }), []);
  const capacityGradient = useMemo(() => ({ from: WeChoozColors.secondary[400], to: WeChoozColors.secondary[600] }), []);
  const titleStyle = useMemo(() => ({
    color: WeChoozColors.primary[800],
    lineHeight: 1.2,
    marginBottom: '8px',
  }), []);
  const descStyle = useMemo(() => ({ lineHeight: 1.5 }), []);
  const gridContainerStyle = useMemo(() => ({ flex: 1, display: 'flex', flexDirection: 'column' as const, justifyContent: 'flex-end' }), []);
  const durationText = useMemo(() => `${course.durationInDays} jour${course.durationInDays > 1 ? 's' : ''}`, [course.durationInDays]);
  const capacityText = useMemo(() => `${course.maxCapacity} places`, [course.maxCapacity]);

  return (
    <Card padding="0" radius="xl" withBorder={false} onClick={handleCardClick} onMouseEnter={handleMouseEnter} onMouseLeave={handleMouseLeave} style={cardStyle}>
      <Box style={topBarStyle} />
      <Box style={contentStyle}>
        <Box style={headerStyle}>
          <Group justify="space-between" align="flex-start" mb="sm">
            <Badge size="sm" variant="light" radius="lg" style={badgeStyle}>Formation CSE</Badge>
            <Badge size="lg" variant="gradient" gradient={capacityGradient} radius="xl" style={capacityBadgeStyle}>{capacityText}</Badge>
          </Group>
          <Text fw={700} size="xl" style={titleStyle}>{course.name}</Text>
          <Text size="sm" c="dimmed" lineClamp={2} style={descStyle}>{course.shortDescription}</Text>
        </Box>
        <TrainerSection course={course} />
        <Box style={gridContainerStyle}>
          <Grid gutter="sm">
            <Grid.Col span={6}>
              <InfoBox icon={IconClock} label="Durée" value={durationText} colors={STYLES.infoBoxColors.duration} />
            </Grid.Col>
            <Grid.Col span={6}>
              <InfoBox icon={IconUsers} label="Public" value={course.targetAudience} colors={STYLES.infoBoxColors.audience} />
            </Grid.Col>
          </Grid>
        </Box>
        <ActionButtons course={course} onView={onView} onEdit={onEdit} onDelete={onDelete} />
      </Box>
    </Card>
  );
};