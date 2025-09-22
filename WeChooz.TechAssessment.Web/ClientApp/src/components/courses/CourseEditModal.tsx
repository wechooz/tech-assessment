import { useEffect, useMemo, useCallback } from 'react';
import { Modal, Stack, TextInput, Textarea, NumberInput, Select, Button, Group, Text, Box, Grid } from '@mantine/core';
import { useForm, zodResolver } from '@mantine/form';
import { IconUser, IconClock, IconFileText, IconBook } from '@tabler/icons-react';
import { z } from 'zod';
import { WeChoozColors } from '../../theme/colors';
import type { Course } from '../../types';
interface CourseEditModalProps {
  course: Course | null;
  opened: boolean;
  onClose: () => void;
  onSave: (course: Partial<Course>) => Promise<void>;
  loading?: boolean;
}
const { primary: p } = WeChoozColors;

const courseSchema = z.object({
  name: z.string().min(1, 'Le nom est obligatoire').max(100, 'Le nom ne peut pas dépasser 100 caractères'),
  shortDescription: z.string().min(1, 'La description courte est obligatoire').max(200, 'La description courte ne peut pas dépasser 200 caractères'),
  longDescription: z.string().min(1, 'La description longue est obligatoire').max(10000, 'La description longue ne peut pas dépasser 10000 caractères'),
  durationInDays: z.number().min(1, 'La durée doit être au moins de 1 jour').max(30, 'La durée ne peut pas dépasser 30 jours'),
  targetAudience: z.enum(['élu du CSE', 'président du CSE'], {
    errorMap: () => ({ message: 'Le public cible doit être "élu du CSE" ou "président du CSE"' })
  }),
  maxCapacity: z.number().min(1, 'La capacité doit être au moins de 1').max(100, 'La capacité ne peut pas dépasser 100'),
  trainerFirstName: z.string().min(1, 'Le prénom du formateur est obligatoire').max(50, 'Le prénom ne peut pas dépasser 50 caractères'),
  trainerLastName: z.string().min(1, 'Le nom du formateur est obligatoire').max(50, 'Le nom ne peut pas dépasser 50 caractères'),
});

type CourseFormData = z.infer<typeof courseSchema>;

const audienceOptions = [
  { value: 'élu du CSE', label: 'Élu du CSE' },
  { value: 'président du CSE', label: 'Président du CSE' },
] as const;

const STYLES = {
  input: { input: { '&:focus': { borderColor: p[400], boxShadow: `0 0 0 2px ${p[100]}` } } },
  sectionIcon: {
    padding: '8px',
    borderRadius: '8px',
    background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
    color: p[600],
  },
  sectionText: { color: p[700] },
  titleIcon: {
    padding: '8px',
    borderRadius: '8px',
    background: `linear-gradient(135deg, ${p[500]} 0%, ${p[600]} 100%)`,
    color: 'white',
  },
  titleText: { color: p[700] },
  modalStyles: {
    header: { borderBottom: `2px solid ${p[100]}`, paddingBottom: '16px' },
    body: { padding: '24px' },
    content: { borderRadius: '16px', overflow: 'hidden', boxShadow: `0 20px 40px ${p[300]}` },
  },
  buttonGradient: { from: p[500], to: p[600] },
  buttonShadow: { boxShadow: `0 4px 12px ${p[300]}` },
  defaultValues: {
    name: '',
    shortDescription: '',
    longDescription: '',
    durationInDays: 1,
    targetAudience: 'élu du CSE' as const,
    maxCapacity: 12,
    trainerFirstName: '',
    trainerLastName: '',
  } as CourseFormData,
} as const;
const FormSection = ({ title, icon: Icon, children }: { title: string; icon: any; children: React.ReactNode }) => (
  <Box>
    <Group gap='sm' mb='md'>
      <Box style={STYLES.sectionIcon}>
        <Icon size={18} />
      </Box>
      <Text size='sm' fw={600} style={STYLES.sectionText}>{title}</Text>
    </Group>
    {children}
  </Box>
);
export const CourseEditModal = ({ course, opened, onClose, onSave, loading = false }: CourseEditModalProps) => {
  const form = useForm<CourseFormData>({
    validate: zodResolver(courseSchema),
    initialValues: STYLES.defaultValues,
  });

  const formValues = useMemo((): CourseFormData => course ? {
    name: course.name,
    shortDescription: course.shortDescription,
    longDescription: course.longDescription,
    durationInDays: course.durationInDays,
    targetAudience: (course.targetAudience === 'élu du CSE' || course.targetAudience === 'président du CSE') 
      ? course.targetAudience as 'élu du CSE' | 'président du CSE'
      : 'élu du CSE',
    maxCapacity: course.maxCapacity,
    trainerFirstName: course.trainerFirstName,
    trainerLastName: course.trainerLastName,
  } : STYLES.defaultValues, [course]);

  const modalTitle = useMemo(() => (
    <Group gap='sm'>
      <Box style={STYLES.titleIcon}>
        <IconBook size={20} />
      </Box>
      <Text size='lg' fw={600} style={STYLES.titleText}>
        {course ? 'Modifier la formation' : 'Créer une formation'}
      </Text>
    </Group>
  ), [course]);

  const buttonText = useMemo(() =>
    course ? 'Modifier la formation' : 'Créer la formation',
    [course]
  );

  useEffect(() => {
    if (opened) {
      form.setInitialValues(formValues);
      form.reset();
      form.clearErrors();
    }
  }, [opened, course?.id, formValues]);

  const submit = useCallback(async (values: CourseFormData) => {
    try {
      await onSave(values);
      onClose();
    } catch (error) {}
  }, [onSave, onClose]);

  return (
    <Modal opened={opened} onClose={onClose} size='lg' centered radius='xl' title={modalTitle} styles={STYLES.modalStyles}>
      <form onSubmit={form.onSubmit(submit)}>
        <Stack gap='xl'>
          <FormSection title='Informations générales' icon={IconFileText}>
            <Stack gap='md'>
              <TextInput label='Nom de la formation' placeholder='Ex: Formation CSE - Dialogue Social' required {...form.getInputProps('name')} styles={STYLES.input} />
              <Textarea label='Description courte' placeholder='Résumé en quelques mots de la formation...' required minRows={2} maxRows={3} {...form.getInputProps('shortDescription')} styles={STYLES.input} />
              <Textarea
                label='Description détaillée'
                placeholder='Description complète de la formation, objectifs, contenu (HTML supporté et sécurisé automatiquement)...'
                required
                minRows={6}
                maxRows={12}
                description={`${form.values.longDescription?.length || 0}/10000 caractères`}
                {...form.getInputProps('longDescription')}
                styles={STYLES.input}
              />
            </Stack>
          </FormSection>
          <FormSection title='Détails de la formation' icon={IconClock}>
            <Grid>
              <Grid.Col span={6}>
                <NumberInput label='Durée (en jours)' placeholder='1' required min={1} max={30} {...form.getInputProps('durationInDays')} styles={STYLES.input} />
              </Grid.Col>
              <Grid.Col span={6}>
                <NumberInput label='Capacité maximale' placeholder='12' required min={1} max={100} {...form.getInputProps('maxCapacity')} styles={STYLES.input} />
              </Grid.Col>
            </Grid>
            <Select label='Public cible' placeholder='Sélectionnez le public cible' required data={audienceOptions} searchable {...form.getInputProps('targetAudience')} styles={STYLES.input} />
          </FormSection>
          <FormSection title='Informations formateur' icon={IconUser}>
            <Grid>
              <Grid.Col span={6}>
                <TextInput label='Prénom du formateur' placeholder='Marie' required {...form.getInputProps('trainerFirstName')} styles={STYLES.input} />
              </Grid.Col>
              <Grid.Col span={6}>
                <TextInput label='Nom du formateur' placeholder='Dubois' required {...form.getInputProps('trainerLastName')} styles={STYLES.input} />
              </Grid.Col>
            </Grid>
          </FormSection>
          <Group justify='flex-end' gap='sm' pt='md'>
            <Button variant='light' color='gray' onClick={onClose} disabled={loading}>Annuler</Button>
            <Button type='submit' variant='gradient' gradient={STYLES.buttonGradient} loading={loading} style={STYLES.buttonShadow}>{buttonText}</Button>
          </Group>
        </Stack>
      </form>
    </Modal>
  );
};