import { useState, useMemo } from 'react';
import type { Course } from '../types';
interface UseCourseFiltersReturn {
  searchQuery: string;
  setSearchQuery: (query: string) => void;
  sortBy: string;
  setSortBy: (sortBy: string) => void;
  filteredCourses: Course[];
}
const sortCourses = (courses: Course[], sortBy: string): Course[] => {
  return [...courses].sort((a, b) => {
    switch (sortBy) {
      case 'name':
        return a.name.localeCompare(b.name);
      case 'capacity':
        return b.maxCapacity - a.maxCapacity;
      case 'duration':
        return b.durationInDays - a.durationInDays;
      default:
        return 0;
    }
  });
};
const filterCourses = (courses: Course[], searchQuery: string): Course[] => {
  if (!searchQuery.trim()) return courses;
  const query = searchQuery.toLowerCase();
  return courses.filter(
    course =>
      course.name.toLowerCase().includes(query) ||
      course.shortDescription.toLowerCase().includes(query) ||
      course.targetAudience.toLowerCase().includes(query) ||
      `${course.trainerFirstName} ${course.trainerLastName}`.toLowerCase().includes(query)
  );
};
export const useCourseFilters = (courses: Course[]): UseCourseFiltersReturn => {
  const [searchQuery, setSearchQuery] = useState('');
  const [sortBy, setSortBy] = useState('name');
  const filteredCourses = useMemo(() => {
    const filtered = filterCourses(courses, searchQuery);
    return sortCourses(filtered, sortBy);
  }, [courses, searchQuery, sortBy]);
  return {
    searchQuery,
    setSearchQuery,
    sortBy,
    setSortBy,
    filteredCourses,
  };
};