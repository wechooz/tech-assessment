import { Container, Title, Text, Button, Stack, Box, Group } from '@mantine/core';
import { IconHome, IconArrowLeft, IconShield } from '@tabler/icons-react';
import { useNavigate } from 'react-router-dom';
import { WeChoozColors } from '../../theme/colors';

export function AdminNotFoundPage() {
  const navigate = useNavigate();
  const { primary: p, neutral: n } = WeChoozColors;

  const goToDashboard = () => navigate('/admin/sessions');
  const goBack = () => navigate(-1);

  return (
    <Container size='sm' py='xl'>
      <Stack
        align='center'
        gap='xl'
        style={{ textAlign: 'center', minHeight: '60vh', justifyContent: 'center' }}
      >
        {}
        <Box>
          <Title
            order={1}
            size='6rem'
            fw={900}
            style={{
              background: `linear-gradient(135deg, ${p[600]} 0%, ${p[400]} 100%)`,
              WebkitBackgroundClip: 'text',
              WebkitTextFillColor: 'transparent',
              backgroundClip: 'text',
              lineHeight: 1,
              margin: 0,
            }}
          >
            404
          </Title>
        </Box>

        {}
        <Stack align='center' gap='md'>
          <Title order={2} size='1.5rem' fw={700} style={{ color: p[700] }}>
            Page d'administration non trouvée
          </Title>
          <Text size='md' c='dimmed' maw={400} mx='auto'>
            Cette page d'administration n'existe pas ou vous n'avez pas les permissions nécessaires
            pour y accéder.
          </Text>
        </Stack>

        {}
        <Box
          style={{
            padding: '1.5rem',
            borderRadius: '50%',
            background: `linear-gradient(135deg, ${n[50]} 0%, ${p[50]} 100%)`,
            border: `2px solid ${p[200]}`,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
          }}
        >
          <IconShield size={48} color={p[400]} />
        </Box>

        {}
        <Group gap='md' justify='center'>
          <Button
            leftSection={<IconHome size={18} />}
            variant='gradient'
            gradient={{ from: p[500], to: p[600] }}
            size='md'
            radius='lg'
            onClick={goToDashboard}
            style={{
              boxShadow: `0 4px 12px ${p[300]}`,
              fontWeight: 600,
            }}
          >
            Tableau de bord
          </Button>

          <Button
            leftSection={<IconArrowLeft size={18} />}
            variant='outline'
            color={p[500]}
            size='md'
            radius='lg'
            onClick={goBack}
            style={{
              borderColor: p[300],
              color: p[600],
              fontWeight: 600,
            }}
          >
            Retour
          </Button>
        </Group>

        {}
        <Box
          p='md'
          style={{
            background: `linear-gradient(135deg, ${n[50]} 0%, ${p[50]} 100%)`,
            border: `1px solid ${p[200]}`,
            borderRadius: '8px',
            marginTop: '1rem',
          }}
        >
          <Text size='sm' c='dimmed' ta='center'>
            Sections disponibles :
          </Text>
          <Group gap='xs' justify='center' mt='xs'>
            <Button
              variant='subtle'
              color={p[500]}
              size='sm'
              onClick={() => navigate('/admin/sessions')}
            >
              Sessions
            </Button>
            <Text size='sm' c='dimmed'>
              •
            </Text>
            <Button
              variant='subtle'
              color={p[500]}
              size='sm'
              onClick={() => navigate('/admin/participants')}
            >
              Participants
            </Button>
            <Text size='sm' c='dimmed'>
              •
            </Text>
            <Button
              variant='subtle'
              color={p[500]}
              size='sm'
              onClick={() => navigate('/admin/courses')}
            >
              Formations
            </Button>
          </Group>
        </Box>
      </Stack>
    </Container>
  );
}