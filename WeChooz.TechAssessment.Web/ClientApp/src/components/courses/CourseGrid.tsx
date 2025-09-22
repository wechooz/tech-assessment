import React from 'react';
import { Grid, Card, Box, Text, Button } from '@mantine/core';
import { IconBook, IconTrendingUp } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import { CourseCard } from './CourseCard';
import type { Course } from '../../types';
interface CourseGridProps {
  courses: Course[];
  isLoading: boolean;
  searchQuery: string;
  onViewCourse: (course: Course) => void;
  onEditCourse?: (course: Course) => void;
  onDeleteCourse?: (course: Course) => void;
  onCreateCourse?: () => void;
}
const { primary: p, neutral: n } = WeChoozColors;
const EmptyState = ({
  searchQuery,
  onCreateCourse,
}: {
  searchQuery: string;
  onCreateCourse?: () => void;
}) => (
  <Card
    padding='3xl'
    radius='xl'
    style={{
      textAlign: 'center',
      background: `linear-gradient(135deg, ${n[50]} 0%, ${n[100]} 100%)`,
      border: `2px solid ${n[200]}`,
      boxShadow: `0 8px 32px ${n[100]}`,
    }}
  >
    <Box
      style={{
        padding: '24px',
        borderRadius: '50%',
        background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
        margin: '0 auto 24px',
        width: 'fit-content',
      }}
    >
      <IconBook size={48} color={p[600]} />
    </Box>
    <Text size='xl' fw={700} mb='sm' style={{ color: p[700] }}>
      Aucune formation trouvée
    </Text>
    <Text size='md' c='dimmed' mb='lg'>
      {searchQuery
        ? "Essayez de modifier vos critères de recherche ou explorez d'autres options"
        : 'Commencez par créer votre première formation pour voir apparaître le contenu ici'}
    </Text>
    {!searchQuery && onCreateCourse && (
      <Button
        variant='gradient'
        gradient={{ from: p[500], to: p[600] }}
        size='lg'
        radius='lg'
        leftSection={<IconTrendingUp size={20} />}
        style={{ fontWeight: 600, boxShadow: `0 6px 16px ${p[300]}` }}
        onClick={onCreateCourse}
      >
        Créer ma première formation
      </Button>
    )}
  </Card>
);
export const CourseGrid: React.FC<CourseGridProps> = ({
  courses,
  isLoading,
  searchQuery,
  onViewCourse,
  onEditCourse,
  onDeleteCourse,
  onCreateCourse,
}) => {
  if (courses.length === 0 && !isLoading)
    return <EmptyState searchQuery={searchQuery} onCreateCourse={onCreateCourse || (() => {})} />;
  return (
    <Grid>
      {courses.map((course, index) => (
        <Grid.Col key={course.id} span={{ base: 12, md: 6, lg: 4 }}>
          <CourseCard
            course={course}
            index={index}
            onView={onViewCourse}
            onEdit={onEditCourse || (() => {})}
            onDelete={onDeleteCourse || (() => {})}
          />
        </Grid.Col>
      ))}
    </Grid>
  );
};
