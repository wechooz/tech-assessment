import React from 'react';
import { Modal, Stack, Text, Group, Button, Box, Alert } from '@mantine/core';
import { IconTrash, IconAlertTriangle, IconBook } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
import type { Course } from '../../types';
interface CourseDeleteModalProps {
  course: Course | null;
  opened: boolean;
  onClose: () => void;
  onConfirm: (course: Course) => Promise<void>;
  loading?: boolean;
}
export const CourseDeleteModal: React.FC<CourseDeleteModalProps> = ({ course, opened, onClose, onConfirm, loading = false }) => {
  if (!course) return null;
  const confirm = async () => {
    try {
      await onConfirm(course);
      onClose();
    } catch (error) {
    }
  };
  return (
    <Modal opened={opened} onClose={onClose} size='md' centered radius='xl' title={<Group gap='sm'><Box style={{ padding: '10px', borderRadius: '12px', background: 'linear-gradient(135deg, #ef4444 0%, #dc2626 100%)', color: 'white', boxShadow: '0 4px 12px rgba(239, 68, 68, 0.3)' }}><IconTrash size={24} /></Box><div><Text size='lg' fw={700} style={{ color: '#dc2626' }}>Supprimer la formation</Text><Text size='sm' c='dimmed'>Cette action est irréversible</Text></div></Group>} styles={{ header: { background: 'linear-gradient(135deg, #fef2f2 0%, #fee2e2 100%)', borderBottom: '2px solid #fecaca', paddingBottom: '20px', borderRadius: '16px 16px 0 0' }, body: { padding: '32px', background: 'linear-gradient(135deg, #fefefe 0%, #fef2f2 100%)' }, content: { borderRadius: '16px', overflow: 'hidden', boxShadow: `0 20px 40px ${WeChoozColors.primary[300]}` } }}>
      <Stack gap='xl'>
        <Alert icon={<IconAlertTriangle size={20} />} title='Attention' color='red' variant='light' radius='lg' styles={{ root: { background: 'linear-gradient(135deg, #fef2f2 0%, #fee2e2 100%)', border: '1px solid #fecaca' } }}><Text size='sm'>Vous êtes sur le point de supprimer définitivement cette formation. Cette action ne peut pas être annulée.</Text></Alert>
        <Box style={{ padding: '20px', borderRadius: '12px', background: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, ${WeChoozColors.primary[100]} 100%)`, border: `1px solid ${WeChoozColors.primary[200]}` }}>
          <Group gap='sm' mb='md'><Box style={{ padding: '8px', borderRadius: '8px', background: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`, color: 'white', boxShadow: `0 2px 8px ${WeChoozColors.primary[300]}` }}><IconBook size={18} /></Box><Text size='sm' fw={600} style={{ color: WeChoozColors.primary[700] }}>Formation à supprimer</Text></Group>
          <Stack gap='xs'>
            <Text size='lg' fw={700} style={{ color: WeChoozColors.primary[800] }}>{course.name}</Text>
            <Text size='sm' c='dimmed' style={{ lineHeight: 1.5 }}>{course.shortDescription}</Text>
            <Group gap='md' mt='sm'>
              <Text size='xs' style={{ color: WeChoozColors.primary[600] }}><Text component='span' fw={600}>Formateur:</Text> {course.trainerFirstName} {course.trainerLastName}</Text>
              <Text size='xs' style={{ color: WeChoozColors.primary[600] }}><Text component='span' fw={600}>Capacité:</Text> {course.maxCapacity} places</Text>
            </Group>
          </Stack>
        </Box>
        <Text size='md' fw={600} style={{ color: '#dc2626', textAlign: 'center' }}>Êtes-vous sûr de vouloir supprimer cette formation ?</Text>
        <Group justify='flex-end' gap='sm' pt='md'>
          <Button variant='light' color='gray' onClick={onClose} disabled={loading} size='md'>Annuler</Button>
          <Button color='red' onClick={confirm} loading={loading} size='md' variant='gradient' gradient={{ from: '#ef4444', to: '#dc2626' }} style={{ boxShadow: '0 4px 12px rgba(239, 68, 68, 0.3)' }}>Supprimer définitivement</Button>
        </Group>
      </Stack>
    </Modal>
  );
};