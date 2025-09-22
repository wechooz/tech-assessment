import React, { useEffect } from 'react';
import { Modal, Stack, Select, Button, Group, Text, Box, Grid } from '@mantine/core';
import { DateTimePicker } from '@mantine/dates';
import { useForm, zodResolver } from '@mantine/form';
import { IconCalendar, IconMapPin, IconWifi, IconBook } from '@tabler/icons-react';
import { z } from 'zod';
import { WeChoozColors } from '../../theme/colors';
import type { Session, Course } from '../../types';
interface SessionEditModalProps {
  session: Session | null;
  courses: Course[];
  opened: boolean;
  onClose: () => void;
  onSave: (session: Partial<Session>) => Promise<void>;
  loading?: boolean;
}

const sessionSchema = z.object({
  courseId: z.string().min(1, 'La formation est obligatoire'),
  startDate: z
    .date({
      required_error: 'La date de début est obligatoire',
      invalid_type_error: 'Date invalide',
    })
    .refine(date => date > new Date(), 'La date de début doit être dans le futur'),
  deliveryMode: z.enum(['présentiel', 'à distance'], {
    required_error: 'Le mode de livraison est obligatoire',
  }),
});
const styles = {
  gradientPrimary: `linear-gradient(135deg, ${WeChoozColors.primary[500]} 0%, ${WeChoozColors.primary[600]} 100%)`,
  gradientHeader: `linear-gradient(135deg, ${WeChoozColors.primary[50]} 0%, white 100%)`,
  iconBox: { padding: '8px', borderRadius: '8px', color: 'white' },
  borderPrimary: `1px solid ${WeChoozColors.primary[200]}`,
  inputStyle: (hasError: boolean) => ({
    borderColor: hasError ? 'red' : WeChoozColors.primary[300],
    '&:focus': {
      borderColor: WeChoozColors.primary[500],
      boxShadow: `0 0 0 2px ${WeChoozColors.primary[100]}`,
    },
  }),
  shadow: `0 4px 12px ${WeChoozColors.primary[300]}`,
};
const deliveryModeOptions = [
  { value: 'présentiel', label: 'Présentiel' },
  { value: 'à distance', label: 'À distance' },
];
type SessionFormData = z.infer<typeof sessionSchema>;
export const SessionEditModal: React.FC<SessionEditModalProps> = ({
  session,
  courses,
  opened,
  onClose,
  onSave,
  loading = false,
}) => {
  const form = useForm<SessionFormData>({
    validate: zodResolver(sessionSchema),
    initialValues: {
      courseId: session?.courseId || '',
      startDate: session ? new Date(session.startDate) : new Date(),
      deliveryMode: (session?.deliveryMode as 'présentiel' | 'à distance') || 'présentiel',
    },
  });
  useEffect(() => {
    if (opened) {
      if (session) {
        form.setValues({
          courseId: session.courseId,
          startDate: new Date(session.startDate),
          deliveryMode: session.deliveryMode as 'présentiel' | 'à distance',
        });
      } else {
        form.reset();
      }
    }
  }, [session, opened]);
  const handleSubmit = async (values: SessionFormData) => {
    try {
      await onSave({ ...values, startDate: values.startDate.toISOString() });
      onClose();
    } catch (error) {
    }
  };
  const courseOptions = courses.map(course => ({ value: course.id, label: course.name }));
  const DeliveryIcon = form.values.deliveryMode === 'présentiel' ? IconMapPin : IconWifi;
  const isEdit = !!session;
  return (
    <Modal
      opened={opened}
      onClose={onClose}
      size='lg'
      centered
      radius='xl'
      title={
        <Group gap='sm'>
          <Box style={{ ...styles.iconBox, background: styles.gradientPrimary }}>
            <IconCalendar size={20} />
          </Box>
          <Stack gap={0}>
            <Text size='lg' fw={700} style={{ color: WeChoozColors.primary[700] }}>
              {isEdit ? 'Modifier la session' : 'Nouvelle session'}
            </Text>
            <Text size='sm' c='dimmed'>
              {isEdit
                ? 'Modifiez les informations de la session'
                : 'Créez une nouvelle session de formation'}
            </Text>
          </Stack>
        </Group>
      }
      styles={{
        title: { width: '100%' },
        header: { background: styles.gradientHeader, borderBottom: styles.borderPrimary, paddingBottom: '16px' },
        body: { padding: '24px' },
        content: { borderRadius: '16px', overflow: 'hidden', boxShadow: `0 20px 40px ${WeChoozColors.primary[300]}` },
      }}
    >
      <form onSubmit={form.onSubmit(handleSubmit)}>
        <Stack gap='lg'>
          <Grid>
            <Grid.Col span={12}>
              <Select
                label='Formation'
                placeholder='Sélectionnez une formation'
                data={courseOptions}
                leftSection={<IconBook size={16} />}
                required
                searchable
                clearable
                {...form.getInputProps('courseId')}
                styles={{ input: styles.inputStyle(!!form.errors['courseId']) }}
              />
            </Grid.Col>
            <Grid.Col span={12}>
              <DateTimePicker
                label='Date et heure de début'
                placeholder="Sélectionnez la date et l'heure"
                leftSection={<IconCalendar size={16} />}
                required
                minDate={new Date()}
                {...form.getInputProps('startDate')}
                styles={{ input: styles.inputStyle(!!form.errors['startDate']) }}
              />
            </Grid.Col>
            <Grid.Col span={12}>
              <Select
                label='Mode de livraison'
                placeholder='Sélectionnez le mode'
                data={deliveryModeOptions}
                leftSection={<DeliveryIcon size={16} />}
                required
                {...form.getInputProps('deliveryMode')}
                styles={{ input: styles.inputStyle(!!form.errors['deliveryMode']) }}
              />
            </Grid.Col>
          </Grid>
          <Group justify='flex-end' gap='md' pt='md'>
            <Button variant='subtle' color='gray' onClick={onClose} disabled={loading}>
              Annuler
            </Button>
            <Button
              type='submit'
              loading={loading}
              leftSection={<IconCalendar size={16} />}
              variant='gradient'
              gradient={{ from: WeChoozColors.primary[500], to: WeChoozColors.primary[600] }}
              style={{ boxShadow: styles.shadow }}
            >
              {isEdit ? 'Modifier' : 'Créer'} la session
            </Button>
          </Group>
        </Stack>
      </form>
    </Modal>
  );
};