import { useState } from 'react';
import { Container, Title, Text, Button, Box, Flex, Loader, Alert } from '@mantine/core';
import { IconTrendingUp } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Course } from '../../types';
import { useCourses, useCourseFilters } from '../../hooks';
import { coursesApi } from '../../api';
import { notify } from '../../utils/notifications';
import {
  CourseStats,
  CourseSearchFilters,
  CourseGrid,
  CourseDetailModal,
  CourseEditModal,
  CourseDeleteModal,
} from '../../components/courses';
export function CoursesPage() {
  const { courses, loading, error, refetch, removeCourse, addCourse, updateCourse } = useCourses();
  const { searchQuery, setSearchQuery, sortBy, setSortBy, filteredCourses } =
    useCourseFilters(courses);
  const [selectedCourse, setSelectedCourse] = useState<Course | null>(null);
  const [detailModalOpened, setDetailModalOpened] = useState(false);
  const [editModalOpened, setEditModalOpened] = useState(false);
  const [editingCourse, setEditingCourse] = useState<Course | null>(null);
  const [saveLoading, setSaveLoading] = useState(false);
  const [deleteModalOpened, setDeleteModalOpened] = useState(false);
  const [deletingCourse, setDeletingCourse] = useState<Course | null>(null);
  const [deleteLoading, setDeleteLoading] = useState(false);
  const handleViewCourse = (course: Course) => {
    setSelectedCourse(course);
    setDetailModalOpened(true);
  };
  const handleEditCourse = (course: Course) => {
    setEditingCourse(course);
    setEditModalOpened(true);
  };
  const handleDeleteCourse = (course: Course) => {
    setDeletingCourse(course);
    setDeleteModalOpened(true);
  };
  const handleConfirmDelete = async (course: Course) => {
    setDeleteLoading(true);
    try {

      removeCourse(course.id);

      await coursesApi.delete(course.id);

      notify.courses.deleted(course.name);
      setDeleteModalOpened(false);
      setDeletingCourse(null);
    } catch (error) {
      if (error instanceof Error) {
        notify.courses.error('la suppression', error.message);
      } else {
        notify.courses.error('la suppression');
      }

      await refetch();
    } finally {
      setDeleteLoading(false);
    }
  };
  const handleCreateCourse = () => {
    setEditingCourse(null);
    setEditModalOpened(true);
  };
  const handleSaveCourse = async (courseData: Partial<Course>) => {
    setSaveLoading(true);
    try {
      if (editingCourse) {

        const updateData = {
          id: editingCourse.id,
          ...courseData,
        } as Course;

        updateCourse(updateData);

        const updatedCourse = await coursesApi.update(editingCourse.id, updateData);

        updateCourse(updatedCourse);
        notify.courses.updated(updatedCourse.name);
      } else {

        const newCourse = await coursesApi.create(courseData as Omit<Course, 'id'>);

        addCourse(newCourse);
        notify.courses.created(newCourse.name);
      }
      setEditModalOpened(false);
      setEditingCourse(null);
    } catch (error) {
      if (error instanceof Error) {
        notify.courses.error(editingCourse ? 'la modification' : 'la création', error.message);
      } else {
        notify.courses.error(editingCourse ? 'la modification' : 'la création');
      }

      await refetch();
    } finally {
      setSaveLoading(false);
    }
  };
  if (loading) {
    return (
      <Container size='xl' py='xl'>
        <Box
          style={{
            display: 'flex',
            justifyContent: 'center',
            alignItems: 'center',
            minHeight: '400px',
          }}
        >
          <Loader size='lg' />
        </Box>
      </Container>
    );
  }
  if (error) {
    return (
      <Container size='xl' py='xl'>
        <Alert color='red' title='Erreur'>
          {error}
        </Alert>
      </Container>
    );
  }
  return (
    <Container size='xl' py='xl'>

      <Box mb='xl'>
        <Flex justify='space-between' align='center' mb='lg'>
          <Box>
            <Title order={1} style={{ color: WeChoozColors.primary[700], marginBottom: '8px' }}>
              Formations CSE
            </Title>
            <Text size='lg' c='dimmed'>
              Gérez et organisez vos formations d'entreprise
            </Text>
          </Box>
          <Button
            leftSection={<IconTrendingUp size={16} />}
            style={{
              background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
              boxShadow: `0 4px 12px ${WeChoozColors.primary[200]}`,
            }}
            onClick={handleCreateCourse}
          >
            Nouvelle formation
          </Button>
        </Flex>

        <CourseStats courses={courses} />

        <CourseSearchFilters
          searchQuery={searchQuery}
          onSearchChange={setSearchQuery}
          sortBy={sortBy}
          onSortChange={setSortBy}
          resultCount={filteredCourses.length}
        />
      </Box>

      <CourseGrid
        courses={filteredCourses}
        isLoading={loading}
        searchQuery={searchQuery}
        onViewCourse={handleViewCourse}
        onEditCourse={handleEditCourse}
        onDeleteCourse={handleDeleteCourse}
        onCreateCourse={handleCreateCourse}
      />

      <CourseDetailModal
        course={selectedCourse}
        opened={detailModalOpened}
        onClose={() => setDetailModalOpened(false)}
      />

      <CourseEditModal
        course={editingCourse}
        opened={editModalOpened}
        onClose={() => setEditModalOpened(false)}
        onSave={handleSaveCourse}
        loading={saveLoading}
      />

      <CourseDeleteModal
        course={deletingCourse}
        opened={deleteModalOpened}
        onClose={() => setDeleteModalOpened(false)}
        onConfirm={handleConfirmDelete}
        loading={deleteLoading}
      />
    </Container>
  );
}