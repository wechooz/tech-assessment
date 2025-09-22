import { Box, Container, Grid, Stack, Group, Title, Text, Divider, Image } from '@mantine/core';

interface FooterProps {
  colors: { primary: any; neutral: any };
}

export function Footer({ colors }: FooterProps) {
  const { neutral: n } = colors;
  const textStyle = { color: 'rgba(255,255,255,0.8)' };
  const linkStyle = { color: 'rgba(255,255,255,0.6)' };
  const logoStyle = { filter: 'brightness(0) invert(1)', opacity: 0.9 };

  return (
    <Box
      mt={120}
      style={{
        background: `linear-gradient(135deg, ${n[800]} 0%, ${n[900]} 100%)`,
        color: 'white',
      }}
    >
      <Container size='xl' py='xl'>
        <Grid>
          <Grid.Col span={{ base: 12, md: 7 }}>
            <Stack gap='md'>
              <Group gap='md'>
                <Image
                  src='/logo.png'
                  alt='WeChooz Logo'
                  height={48}
                  width='auto'
                  fit='contain'
                  style={logoStyle}
                />
                <Box>
                  <Title order={3} size='h3' style={{ color: 'white' }}>
                    WeChooz
                  </Title>
                  <Text size='sm' style={textStyle}>
                    Formation Dialogue Social
                  </Text>
                </Box>
              </Group>
              <Text size='sm' style={{ color: 'rgba(255,255,255,0.7)', lineHeight: 1.6 }}>
                Spécialiste de la formation en dialogue social, WeChooz accompagne les élus CSE et
                présidents dans le développement de leurs compétences.
              </Text>
            </Stack>
          </Grid.Col>

          <Grid.Col span={{ base: 12, md: 3 }} offset={{ md: 2 }}>
            <Stack gap='md'>
              <Title order={4} size='h4' style={{ color: 'white' }}>
                Formation
              </Title>
              {[
                '• Élus du CSE',
                '• Présidents de CSE',
              ].map((item, i) => (
                <Text key={i} size='sm' style={textStyle}>
                  {item}
                </Text>
              ))}
            </Stack>
          </Grid.Col>
        </Grid>

        <Divider color='rgba(255,255,255,0.2)' my='xl' />

        <Group justify='space-between' align='center'>
          <Text size='sm' style={linkStyle}>
            © 2025 WeChooz. Tous droits réservés.
          </Text>
          <Group gap='md'>
            <Text size='sm' style={linkStyle}>
              Mentions légales
            </Text>
            <Text size='sm' style={linkStyle}>
              Politique de confidentialité
            </Text>
          </Group>
        </Group>
      </Container>
    </Box>
  );
}