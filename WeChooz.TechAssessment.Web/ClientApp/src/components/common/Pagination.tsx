import { useState, useEffect, useMemo, useCallback } from 'react';
import { Group, Button, Text, Select, TextInput } from '@mantine/core';
import { IconChevronLeft, IconChevronRight, IconSearch } from '@tabler/icons-react';

interface PaginationProps {
  currentPage: number;
  totalPages: number;
  totalCount: number;
  pageSize: number;
  onPageChange: (page: number) => void;
  onPageSizeChange: (pageSize: number) => void;
  onSearchChange?: (search: string) => void;
  loading?: boolean;
  showSearch?: boolean;
  searchPlaceholder?: string;
}

const PAGE_SIZE_OPTIONS = [
  { value: '5', label: '5 par page' },
  { value: '10', label: '10 par page' },
  { value: '25', label: '25 par page' },
  { value: '50', label: '50 par page' },
] as const;

const useSearchDebounce = (onSearchChange?: (search: string) => void, delay = 300) => {
  const [searchValue, setSearchValue] = useState('');

  useEffect(() => {
    if (!onSearchChange) return;
    const timer = setTimeout(() => onSearchChange(searchValue), delay);
    return () => clearTimeout(timer);
  }, [searchValue, onSearchChange, delay]);

  return { searchValue, setSearchValue };
};

const getVisiblePages = (currentPage: number, totalPages: number): (number | string)[] => {
  const delta = 2;
  const range: number[] = [];
  const rangeWithDots: (number | string)[] = [];

  for (let i = Math.max(2, currentPage - delta); i <= Math.min(totalPages - 1, currentPage + delta); i++) {
    range.push(i);
  }

  if (currentPage - delta > 2) {
    rangeWithDots.push(1, '...');
  } else {
    rangeWithDots.push(1);
  }

  rangeWithDots.push(...range);

  if (currentPage + delta < totalPages - 1) {
    rangeWithDots.push('...', totalPages);
  } else if (totalPages > 1) {
    rangeWithDots.push(totalPages);
  }

  return rangeWithDots;
};

export const Pagination = ({
  currentPage,
  totalPages,
  totalCount,
  pageSize,
  onPageChange,
  onPageSizeChange,
  onSearchChange,
  loading = false,
  showSearch = true,
  searchPlaceholder = 'Rechercher...',
}: PaginationProps) => {
  const { searchValue, setSearchValue } = useSearchDebounce(onSearchChange);

  const displayText = useMemo(() => {
    if (totalCount === 0) return 'Aucun résultat';
    const start = (currentPage - 1) * pageSize + 1;
    const end = Math.min(currentPage * pageSize, totalCount);
    return `Affichage de ${start} à ${end} sur ${totalCount} résultats`;
  }, [currentPage, pageSize, totalCount]);

  const visiblePages = useMemo(() =>
    getVisiblePages(currentPage, totalPages),
    [currentPage, totalPages]
  );

  const handlePageSizeChange = useCallback((value: string | null) => {
    value && onPageSizeChange(parseInt(value));
  }, [onPageSizeChange]);

  const handlePrevPage = useCallback(() =>
    onPageChange(currentPage - 1),
    [onPageChange, currentPage]
  );

  const handleNextPage = useCallback(() =>
    onPageChange(currentPage + 1),
    [onPageChange, currentPage]
  );

  const handlePageClick = useCallback((page: number | string) => {
    typeof page === 'number' && onPageChange(page);
  }, [onPageChange]);

  const handleSearchChange = useCallback((e: React.ChangeEvent<HTMLInputElement>) => {
    setSearchValue(e.currentTarget.value);
  }, [setSearchValue]);

  return (
    <Group justify='space-between' align='center' mt='md'>
      {showSearch && onSearchChange && (
        <TextInput
          placeholder={searchPlaceholder}
          leftSection={<IconSearch size={16} />}
          value={searchValue}
          onChange={handleSearchChange}
          disabled={loading}
          style={{ minWidth: 250 }}
        />
      )}

      <Text size='sm' c='dimmed'>
        {displayText}
      </Text>

      <Group gap='xs'>
        <Select
          data={PAGE_SIZE_OPTIONS}
          value={pageSize.toString()}
          onChange={handlePageSizeChange}
          disabled={loading}
          size='sm'
          style={{ width: 120 }}
        />

        <Button
          variant='light'
          size='sm'
          leftSection={<IconChevronLeft size={16} />}
          onClick={handlePrevPage}
          disabled={currentPage <= 1 || loading}
        >
          Précédent
        </Button>

        {totalPages > 1 && (
          <Group gap='xs'>
            {visiblePages.map((page, index) => (
              <Button
                key={index}
                variant={page === currentPage ? 'filled' : 'light'}
                size='sm'
                onClick={() => handlePageClick(page)}
                disabled={typeof page !== 'number' || loading}
                style={{ minWidth: 40 }}
              >
                {page}
              </Button>
            ))}
          </Group>
        )}

        <Button
          variant='light'
          size='sm'
          rightSection={<IconChevronRight size={16} />}
          onClick={handleNextPage}
          disabled={currentPage >= totalPages || loading}
        >
          Suivant
        </Button>
      </Group>
    </Group>
  );
};