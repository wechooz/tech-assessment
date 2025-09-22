import React, { useEffect } from 'react';
import { Modal, Stack, TextInput, Button, Group, Text, Box, Grid } from '@mantine/core';
import { useForm, zodResolver } from '@mantine/form';
import { IconUser, IconMail, IconBuilding, IconUsers } from '@tabler/icons-react';
import { z } from 'zod';
import { WeChoozColors } from '../../theme/colors';
import type { Participant } from '../../types';
interface ParticipantEditModalProps {
  participant: Participant | null;
  opened: boolean;
  onClose: () => void;
  onSave: (participant: Partial<Participant>) => Promise<void>;
  loading?: boolean;
}
const { primary: p } = WeChoozColors;
const participantSchema = z.object({
  firstName: z
    .string()
    .min(1, 'Le prénom est obligatoire')
    .max(50, 'Le prénom ne peut pas dépasser 50 caractères'),
  lastName: z
    .string()
    .min(1, 'Le nom est obligatoire')
    .max(50, 'Le nom ne peut pas dépasser 50 caractères'),
  email: z.string().min(1, "L'email est obligatoire"),
  companyName: z
    .string()
    .min(1, "Le nom de l'entreprise est obligatoire")
    .max(100, "Le nom de l'entreprise ne peut pas dépasser 100 caractères"),
});
type ParticipantFormData = z.infer<typeof participantSchema>;
const inputStyle = {
  input: { '&:focus': { borderColor: p[400], boxShadow: `0 0 0 2px ${p[100]}` } },
};
const FormSection = ({
  title,
  icon: Icon,
  children,
}: {
  title: string;
  icon: any;
  children: React.ReactNode;
}) => (
  <Box>
    <Group gap='sm' mb='md'>
      <Box
        style={{
          padding: '8px',
          borderRadius: '8px',
          background: `linear-gradient(135deg, ${p[100]} 0%, ${p[200]} 100%)`,
          color: p[600],
        }}
      >
        <Icon size={18} />
      </Box>
      <Text size='sm' fw={600} style={{ color: p[700] }}>
        {title}
      </Text>
    </Group>
    {children}
  </Box>
);
export const ParticipantEditModal: React.FC<ParticipantEditModalProps> = ({
  participant,
  opened,
  onClose,
  onSave,
  loading = false,
}) => {
  const form = useForm<ParticipantFormData>({
    validate: zodResolver(participantSchema),
    initialValues: { firstName: '', lastName: '', email: '', companyName: '' },
  });
  useEffect(() => {
    if (opened) {
      const values = participant
        ? {
            firstName: participant.firstName,
            lastName: participant.lastName,
            email: participant.email,
            companyName: participant.companyName,
          }
        : { firstName: '', lastName: '', email: '', companyName: '' };
      form.setInitialValues(values);
      form.reset();
      form.clearErrors();
    }
  }, [opened, participant?.id]);
  const submit = async (values: ParticipantFormData) => {
    try {
      await onSave(values);
      onClose();
    } catch (error) {}
  };
  return (
    <Modal
      opened={opened}
      onClose={onClose}
      size='lg'
      centered
      radius='xl'
      title={
        <Group gap='sm'>
          <Box
            style={{
              padding: '8px',
              borderRadius: '8px',
              background: `linear-gradient(135deg, ${p[500]} 0%, ${p[600]} 100%)`,
              color: 'white',
            }}
          >
            <IconUsers size={20} />
          </Box>
          <Text size='lg' fw={600} style={{ color: p[700] }}>
            {participant ? 'Modifier le participant' : 'Créer un participant'}
          </Text>
        </Group>
      }
      styles={{
        header: { borderBottom: `2px solid ${p[100]}`, paddingBottom: '16px' },
        body: { padding: '24px' },
        content: { borderRadius: '16px', overflow: 'hidden', boxShadow: `0 20px 40px ${p[300]}` },
      }}
    >
      <form onSubmit={form.onSubmit(submit)}>
        <Stack gap='xl'>
          <FormSection title='Informations personnelles' icon={IconUser}>
            <Grid>
              <Grid.Col span={6}>
                <TextInput
                  label='Prénom'
                  placeholder='Ex: Marie'
                  required
                  {...form.getInputProps('firstName')}
                  styles={inputStyle}
                />
              </Grid.Col>
              <Grid.Col span={6}>
                <TextInput
                  label='Nom'
                  placeholder='Ex: Dubois'
                  required
                  {...form.getInputProps('lastName')}
                  styles={inputStyle}
                />
              </Grid.Col>
            </Grid>
          </FormSection>
          <FormSection title='Informations de contact' icon={IconMail}>
            <TextInput
              label='Adresse email'
              placeholder='Ex: marie.dubois@exemple.com'
              required
              {...form.getInputProps('email')}
              styles={inputStyle}
            />
          </FormSection>
          <FormSection title='Informations entreprise' icon={IconBuilding}>
            <TextInput
              label="Nom de l'entreprise"
              placeholder='Ex: Entreprise ABC'
              required
              {...form.getInputProps('companyName')}
              styles={inputStyle}
            />
          </FormSection>
          <Group justify='flex-end' gap='sm' pt='md'>
            <Button variant='light' color='gray' onClick={onClose} disabled={loading}>
              Annuler
            </Button>
            <Button
              type='submit'
              variant='gradient'
              gradient={{ from: p[500], to: p[600] }}
              loading={loading}
              style={{ boxShadow: `0 4px 12px ${p[300]}` }}
            >
              {participant ? 'Modifier le participant' : 'Créer le participant'}
            </Button>
          </Group>
        </Stack>
      </form>
    </Modal>
  );
};
