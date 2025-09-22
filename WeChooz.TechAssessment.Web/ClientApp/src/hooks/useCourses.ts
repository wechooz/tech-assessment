import { useState, useEffect } from 'react';
import { coursesApi } from '../api';
import type { Course } from '../types';
import { withAuthErrorHandling } from '../utils/authErrorHandler';
interface UseCoursesReturn {
  courses: Course[];
  loading: boolean;
  error: string | null;
  refetch: () => Promise<void>;
  removeCourse: (courseId: string) => void;
  addCourse: (course: Course) => void;
  updateCourse: (course: Course) => void;
}
export const useCourses = (): UseCoursesReturn => {
  const [courses, setCourses] = useState<Course[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const fetchCourses = async () => {
    try {
      setLoading(true);
      setError(null);

      const data = await withAuthErrorHandling(
        () => coursesApi.getAll(),
        () => {
          setError('Erreur lors du chargement des formations');
        }
      );

      if (data) {
        setCourses(data);
      }
    } catch (err) {
      setError('Erreur lors du chargement des formations');
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    fetchCourses();
  }, []);

  const removeCourse = (courseId: string) => {
    setCourses(prev => prev.filter(course => course.id !== courseId));
  };
  const addCourse = (course: Course) => {
    setCourses(prev => [course, ...prev]);
  };
  const updateCourse = (updatedCourse: Course) => {
    setCourses(prev =>
      prev.map(course =>
        course.id === updatedCourse.id ? updatedCourse : course
      )
    );
  };
  return {
    courses,
    loading,
    error,
    refetch: fetchCourses,
    removeCourse,
    addCourse,
    updateCourse,
  };
};