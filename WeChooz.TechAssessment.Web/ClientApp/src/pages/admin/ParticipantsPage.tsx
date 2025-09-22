import { useState, useEffect, useCallback } from 'react';
import { Container, Title, Text, Button, Box, Flex, Loader, Alert, Group } from '@mantine/core';
import { IconPlus } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Participant, PaginatedResult, PaginationRequest } from '../../types';
import { participantsApi } from '../../api';
import { notify } from '../../utils/notifications';
import { withAuthErrorHandling } from '../../utils/authErrorHandler';
import {
  ParticipantStats,
  ParticipantTable,
  ParticipantEditModal,
  ParticipantDeleteModal,
  ParticipantSearchFilters,
} from '../../components/participants';
import { Pagination } from '../../components/common/Pagination';
export function ParticipantsPage() {
  const [paginatedData, setPaginatedData] = useState<PaginatedResult<Participant> | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [paginationParams, setPaginationParams] = useState<PaginationRequest>({
    page: 1,
    pageSize: 10,
    search: '',
    sortBy: 'lastName',
    sortDirection: 'asc',
  });

  const [allParticipants, setAllParticipants] = useState<Participant[]>([]);
  const [companies, setCompanies] = useState<string[]>([]);

  const [companyFilter, setCompanyFilter] = useState('');

  const [editingParticipant, setEditingParticipant] = useState<Participant | null>(null);
  const [editModalOpened, setEditModalOpened] = useState(false);
  const [deleteModalOpened, setDeleteModalOpened] = useState(false);
  const [deletingParticipant, setDeletingParticipant] = useState<Participant | null>(null);
  const [saveLoading, setSaveLoading] = useState(false);
  const [deleteLoading, setDeleteLoading] = useState(false);
  const [participantHasSessions, setParticipantHasSessions] = useState(false);
  const [checkingParticipant, setCheckingParticipant] = useState(false);

  const fetchParticipants = useCallback(async (params: PaginationRequest) => {
    try {
      setLoading(true);
      setError(null);

      const result = await withAuthErrorHandling(
        () => participantsApi.getPaginated(params),
        () => {
          setError('Erreur lors du chargement des participants');
        }
      );

      if (!result) {
        return;
      }

      setPaginatedData(result);
    } catch (err) {
      setError('Erreur lors du chargement des participants');
    } finally {
      setLoading(false);
    }
  }, []);

  const fetchAllParticipants = useCallback(async () => {
    try {
      const participants = await withAuthErrorHandling(
        () => participantsApi.getAll(),
        () => {
        }
      );

      if (!participants) {
        return;
      }

      setAllParticipants(participants);

      const uniqueCompanies = [...new Set(participants.map(p => p.companyName))].sort();
      setCompanies(uniqueCompanies);
    } catch (err) {
    }
  }, []);

  useEffect(() => {
    const params: PaginationRequest = {
      page: paginationParams.page,
      pageSize: paginationParams.pageSize,
      ...(paginationParams.search && { search: paginationParams.search }),
      ...(paginationParams.sortBy && { sortBy: paginationParams.sortBy }),
      ...(paginationParams.sortDirection && { sortDirection: paginationParams.sortDirection }),
      ...(paginationParams.companyFilter && { companyFilter: paginationParams.companyFilter }),
    };
    fetchParticipants(params);
  }, [
    fetchParticipants,
    paginationParams.page,
    paginationParams.pageSize,
    paginationParams.search,
    paginationParams.sortBy,
    paginationParams.sortDirection,
    paginationParams.companyFilter,
  ]);
  useEffect(() => {
    fetchAllParticipants();
  }, [fetchAllParticipants]);

  const handlePageChange = useCallback((page: number) => {
    setPaginationParams(prev => ({ ...prev, page }));
  }, []);
  const handlePageSizeChange = useCallback((pageSize: number) => {
    setPaginationParams(prev => ({ ...prev, pageSize, page: 1 }));
  }, []);
  const handleSearchChange = useCallback((search: string) => {
    if (search.length === 0 || search.length >= 3) {
      setPaginationParams(prev => ({ ...prev, search, page: 1 }));
    }
  }, []);

  const handleCompanyFilterChange = useCallback((company: string) => {
    setCompanyFilter(company);
    setPaginationParams(prev => ({ ...prev, companyFilter: company, page: 1 }));
  }, []);
  const handleSortChange = useCallback((sortBy: 'name' | 'email' | 'company' | 'recent') => {
    let apiSortBy = 'lastName';
    let sortDirection: 'asc' | 'desc' = 'asc';
    switch (sortBy) {
      case 'name':
        apiSortBy = 'lastName';
        break;
      case 'email':
        apiSortBy = 'email';
        break;
      case 'company':
        apiSortBy = 'companyName';
        break;
      case 'recent':
        apiSortBy = 'id';
        sortDirection = 'desc';
        break;
    }
    setPaginationParams(prev => ({ ...prev, sortBy: apiSortBy, sortDirection, page: 1 }));
  }, []);

  const getSortByDisplayValue = (): 'name' | 'email' | 'company' | 'recent' => {
    switch (paginationParams.sortBy) {
      case 'email':
        return 'email';
      case 'companyName':
        return 'company';
      case 'id':
        return 'recent';
      default:
        return 'name';
    }
  };
  const handleCreateParticipant = () => {
    setEditingParticipant(null);
    setEditModalOpened(true);
  };
  const handleEditParticipant = (participant: Participant) => {
    setEditingParticipant(participant);
    setEditModalOpened(true);
  };
  const handleDeleteParticipant = async (participant: Participant) => {
    setDeletingParticipant(participant);
    setCheckingParticipant(true);
    try {
      const hasSessions = await participantsApi.checkHasSessions(participant.id);
      setParticipantHasSessions(hasSessions);
      setDeleteModalOpened(true);
    } catch (error) {
      setParticipantHasSessions(false);
      setDeleteModalOpened(true);
    } finally {
      setCheckingParticipant(false);
    }
  };
  const handleConfirmDelete = async (participant: Participant) => {
    setDeleteLoading(true);
    try {
      await participantsApi.delete(participant.id);
      notify.participants.deleted(`${participant.firstName} ${participant.lastName}`);
      setDeleteModalOpened(false);
      setDeletingParticipant(null);

      const currentPageItems = paginatedData?.items.length || 0;
      const currentPage = paginationParams.page;

      let targetPage = currentPage;
      if (currentPageItems === 1 && currentPage > 1) {
        targetPage = currentPage - 1;
      }
      const newParams = { ...paginationParams, page: targetPage };
      if (targetPage !== currentPage) {
        setPaginationParams(newParams);
      }

      await fetchParticipants(newParams);
      await fetchAllParticipants();
    } catch (error) {
      notify.participants.removeError();
    } finally {
      setDeleteLoading(false);
    }
  };
  const handleSaveParticipant = async (participantData: Partial<Participant>) => {
    setSaveLoading(true);
    try {
      if (editingParticipant) {
        const updateData = {
          id: editingParticipant.id,
          ...participantData,
        } as Participant;
        const updatedParticipant = await participantsApi.update(editingParticipant.id, updateData);
        notify.participants.updated(
          `${updatedParticipant.firstName} ${updatedParticipant.lastName}`
        );

        await fetchParticipants(paginationParams);
      } else {
        const newParticipant = await participantsApi.create(
          participantData as Omit<Participant, 'id'>
        );
        notify.participants.created(`${newParticipant.firstName} ${newParticipant.lastName}`);

        const newParams = { ...paginationParams, page: 1 };
        setPaginationParams(newParams);
        await fetchParticipants(newParams);
      }
      setEditModalOpened(false);
      setEditingParticipant(null);

      await fetchAllParticipants();
    } catch (error) {
      if (error instanceof Error) {
        notify.system.loadingError('la sauvegarde du participant');
      } else {
        notify.system.loadingError('la sauvegarde du participant');
      }
    } finally {
      setSaveLoading(false);
    }
  };
  if (loading) {
    return (
      <Container size='xl' py='xl'>
        <Flex justify='center' align='center' h={400}>
          <Loader size='xl' color={WeChoozColors.primary[500]} />
        </Flex>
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
        <Group justify='space-between' align='flex-end' mb='lg'>
          <div>
            <Title
              order={1}
              size='2.5rem'
              fw={800}
              style={{
                background: `linear-gradient(135deg, ${WeChoozColors.primary[600]} 0%, ${WeChoozColors.primary[400]} 100%)`,
                WebkitBackgroundClip: 'text',
                WebkitTextFillColor: 'transparent',
                backgroundClip: 'text',
              }}
            >
              Gestion des Participants
            </Title>
            <Text size='lg' c='dimmed' mt='xs'>
              Gérez les participants aux formations WeChooz
            </Text>
          </div>
          <Button
            leftSection={<IconPlus size={20} />}
            variant='gradient'
            gradient={{ from: WeChoozColors.primary[500], to: WeChoozColors.primary[600] }}
            size='lg'
            radius='lg'
            onClick={handleCreateParticipant}
            style={{
              boxShadow: `0 4px 12px ${WeChoozColors.primary[300]}`,
            }}
          >
            Nouveau Participant
          </Button>
        </Group>
        <ParticipantStats
          participants={allParticipants}
          companies={companies}
          filteredCount={paginatedData?.totalCount || 0}
        />
      </Box>

      <ParticipantSearchFilters
        searchQuery={paginationParams.search || ''}
        onSearchChange={handleSearchChange}
        companyFilter={companyFilter}
        onCompanyChange={handleCompanyFilterChange}
        sortBy={getSortByDisplayValue()}
        onSortChange={handleSortChange}
        companies={companies}
      />

      <ParticipantTable
        participants={paginatedData?.items || []}
        searchQuery={paginationParams.search || ''}
        companyFilter={companyFilter}
        onCreateParticipant={handleCreateParticipant}
        onEditParticipant={handleEditParticipant}
        onDeleteParticipant={handleDeleteParticipant}
      />

      {paginatedData && (
        <Pagination
          currentPage={paginationParams.page}
          totalPages={paginatedData.totalPages}
          totalCount={paginatedData.totalCount}
          pageSize={paginationParams.pageSize}
          onPageChange={handlePageChange}
          onPageSizeChange={handlePageSizeChange}
          loading={loading}
          showSearch={false}
        />
      )}

      <ParticipantEditModal
        participant={editingParticipant}
        opened={editModalOpened}
        onClose={() => setEditModalOpened(false)}
        onSave={handleSaveParticipant}
        loading={saveLoading}
      />

      <ParticipantDeleteModal
        participant={deletingParticipant}
        opened={deleteModalOpened}
        onClose={() => {
          setDeleteModalOpened(false);
          setParticipantHasSessions(false);
        }}
        onConfirm={handleConfirmDelete}
        loading={deleteLoading}
        hasSessions={participantHasSessions}
        checking={checkingParticipant}
      />
    </Container>
  );
}