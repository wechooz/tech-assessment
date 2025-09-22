import { Container, Title, Text, Button, Stack, Box, Group } from '@mantine/core';
import { IconHome, IconArrowLeft, IconSearch } from '@tabler/icons-react';
import { useNavigate } from 'react-router-dom';
import { WeChoozColors } from '../theme/colors';

export function NotFoundPage() {
  const navigate = useNavigate();
  const { primary: p, neutral: n } = WeChoozColors;

  const goHome = () => navigate('/');
  const goBack = () => navigate(-1);

  return (
    <Container size='sm' py='xl'>
      <Stack
        align='center'
        gap='xl'
        style={{ textAlign: 'center', minHeight: '80vh', justifyContent: 'center' }}
      >
        {}
        <Box>
          <Title
            order={1}
            size='8rem'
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
          <Title order={2} size='2rem' fw={700} style={{ color: p[700] }}>
            Page non trouvée
          </Title>
          <Text size='lg' c='dimmed' maw={500} mx='auto'>
            Désolé, la page que vous recherchez n'existe pas ou a été déplacée. Vérifiez l'URL ou
            retournez à l'accueil pour découvrir nos formations.
          </Text>
        </Stack>

        {}
        <Box
          style={{
            padding: '2rem',
            borderRadius: '50%',
            background: `linear-gradient(135deg, ${n[50]} 0%, ${p[50]} 100%)`,
            border: `2px solid ${p[200]}`,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
          }}
        >
          <IconSearch size={64} color={p[400]} />
        </Box>

        {}
        <Group gap='md' justify='center'>
          <Button
            leftSection={<IconHome size={20} />}
            variant='gradient'
            gradient={{ from: p[500], to: p[600] }}
            size='lg'
            radius='lg'
            onClick={goHome}
            style={{
              boxShadow: `0 4px 12px ${p[300]}`,
              fontWeight: 600,
            }}
          >
            Retour à l'accueil
          </Button>

          <Button
            leftSection={<IconArrowLeft size={20} />}
            variant='outline'
            color={p[500]}
            size='lg'
            radius='lg'
            onClick={goBack}
            style={{
              borderColor: p[300],
              color: p[600],
              fontWeight: 600,
            }}
          >
            Page précédente
          </Button>
        </Group>

        {}
        <Box
          p='lg'
          style={{
            background: `linear-gradient(135deg, ${n[50]} 0%, ${p[50]} 100%)`,
            border: `1px solid ${p[200]}`,
            borderRadius: '12px',
            marginTop: '2rem',
          }}
        >
          <Text size='sm' c='dimmed' ta='center'>
            Si vous pensez qu'il s'agit d'une erreur, veuillez nous contacter ou essayez de naviguer
            vers nos sections principales :
          </Text>
          <Group gap='xs' justify='center' mt='sm'>
            <Button variant='subtle' color={p[500]} size='sm' onClick={goHome}>
              Formations
            </Button>
            <Text size='sm' c='dimmed'>
              •
            </Text>
            <Button
              variant='subtle'
              color={p[500]}
              size='sm'
              onClick={() => navigate('/admin/login')}
            >
              Administration
            </Button>
          </Group>
        </Box>
      </Stack>
    </Container>
  );
}