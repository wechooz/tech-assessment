import { Container, Title, Text, Group, Badge, Button, Stack, Grid, Box, Center, ThemeIcon, Image } from '@mantine/core';
import { IconAward, IconChevronRight, IconPhone, IconBuilding, IconSettings } from '@tabler/icons-react';
import { useMemo } from 'react';

interface HeroSectionProps {
  colors: { primary: any; secondary: any; supporting: any };
}

export function HeroSection({ colors }: HeroSectionProps) {
  const { primary: p, supporting: sp } = colors;

  const styles = useMemo(() => ({
    container: {
      background: `linear-gradient(135deg, ${p[600]} 0%, ${p[400]} 50%, ${sp[500]} 100%)`,
      position: 'relative' as const,
      overflow: 'hidden',
    },
    logo: { filter: 'brightness(0) invert(1)', opacity: 0.95 },
    badge: {
      color: p[700],
      fontWeight: 600,
      width: 'fit-content',
      padding: '4px 8px',
    },
    title: { color: 'white', lineHeight: 1.2 },
    text: { color: 'rgba(255,255,255,0.9)', lineHeight: 1.5 },
    primaryButton: { fontWeight: 600, boxShadow: '0 4px 12px rgba(0,0,0,0.15)' },
    secondaryButton: { fontWeight: 500, borderColor: 'rgba(255,255,255,0.5)' },
    statsBox: {
      background: 'rgba(255,255,255,0.1)',
      borderRadius: '24px',
      padding: '48px',
      backdropFilter: 'blur(10px)',
      border: '1px solid rgba(255,255,255,0.2)',
      textAlign: 'center' as const,
    },
    statsTitle: { color: 'white' },
    statsSubtitle: { color: 'rgba(255,255,255,0.8)' },
    decorative1: {
      position: 'absolute' as const,
      top: '20%',
      right: '10%',
      width: '200px',
      height: '200px',
      background: 'rgba(255,255,255,0.1)',
      borderRadius: '50%',
      filter: 'blur(40px)',
    },
    decorative2: {
      position: 'absolute' as const,
      bottom: '10%',
      left: '5%',
      width: '150px',
      height: '150px',
      background: 'rgba(255,255,255,0.08)',
      borderRadius: '50%',
      filter: 'blur(30px)',
    },
  }), [p, sp]);

  const gradients = useMemo(() => ({
    badge: { from: 'white', to: 'rgba(255,255,255,0.8)' },
    themeIcon: { from: 'white', to: 'rgba(255,255,255,0.8)' },
  }), []);

  return (
    <Box style={styles.container}>
      <Container size='xl' py={30}>
        <Grid align='center'>
          <Grid.Col span={{ base: 12, md: 6 }}>
            <Stack gap='md'>
              <Box mb='sm'>
                <Image src='/logo.png' alt='WeChooz Logo' height={50} width='auto' fit='contain' style={styles.logo} />
              </Box>
              <Badge size='sm' variant='gradient' gradient={gradients.badge} style={styles.badge}>
                <Group gap='xs'>
                  <IconAward size={14} />
                  Formation Professionnelle
                </Group>
              </Badge>
              <Title order={1} size='1.8rem' fw={800} style={styles.title}>Excellence en Dialogue Social</Title>
              <Text size='md' style={styles.text}>
                Développez vos compétences en dialogue social avec nos formations expertes. Devenez un élu CSE performant grâce à nos programmes certifiés et nos formateurs expérimentés.
              </Text>
              <Group gap='sm' mt='lg'>
                <Button size='md' variant='white' color={p[600]} rightSection={<IconChevronRight size={16} />} style={styles.primaryButton}>
                  Découvrir nos formations
                </Button>
                <Button size='md' variant='outline' color='white' rightSection={<IconPhone size={16} />} style={styles.secondaryButton}>
                  Nous contacter
                </Button>
              </Group>
              <Group gap='sm' mt='md'>
                <Button 
                  size='sm' 
                  variant='gradient' 
                  gradient={{ from: 'orange.5', to: 'red.6' }}
                  leftSection={<IconSettings size={16} />}
                  component='a'
                  href='/admin/login'
                  style={{
                    boxShadow: '0 4px 12px rgba(255, 69, 0, 0.3)',
                    fontWeight: 600,
                    border: '1px solid rgba(255,255,255,0.2)'
                  }}
                >
                  Accès Administration
                </Button>
              </Group>
            </Stack>
          </Grid.Col>
          <Grid.Col span={{ base: 12, md: 6 }}>
            <Center>
              <Box style={styles.statsBox}>
                <ThemeIcon size={120} radius='xl' variant='gradient' gradient={gradients.themeIcon}>
                  <IconBuilding size={60} color={p[600]} />
                </ThemeIcon>
                <Text size='lg' fw={700} mt='md' style={styles.statsTitle}>+500 Élus Formés</Text>
                <Text size='sm' style={styles.statsSubtitle}>Depuis 2020</Text>
              </Box>
            </Center>
          </Grid.Col>
        </Grid>
      </Container>
      <Box style={styles.decorative1} />
      <Box style={styles.decorative2} />
    </Box>
  );
}