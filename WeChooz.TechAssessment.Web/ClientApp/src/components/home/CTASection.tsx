import { Card, Title, Text, Group, Button } from '@mantine/core';
import { IconPhone, IconMail } from '@tabler/icons-react';

interface CTASectionProps {
  colors: { primary: any };
}

export function CTASection({ colors }: CTASectionProps) {
  const { primary: p } = colors;
  const cardStyle = {
    background: `linear-gradient(135deg, ${p[500]} 0%, ${p[600]} 100%)`,
    border: `2px solid ${p[600]}`,
    boxShadow: `0 12px 32px ${p[300]}`,
    textAlign: 'center' as const,
    color: 'white',
  };

  return (
    <Card padding='md' radius='lg' style={cardStyle}>
      <Title order={4} size='h4' mb='xs' style={{ color: 'white' }}>
        Besoin d'aide pour choisir ?
      </Title>
      <Text mb='sm' size='sm' style={{ opacity: 0.9 }}>
        Nos conseillers sont là pour vous accompagner dans le choix de votre formation.
      </Text>
      <Group justify='center' gap='sm'>
        <Button
          size='md'
          variant='white'
          color={p[600]}
          radius='lg'
          fw={600}
          leftSection={<IconPhone size={16} />}
          style={{ boxShadow: '0 4px 12px rgba(0,0,0,0.15)' }}
        >
          Nous appeler
        </Button>
        <Button
          size='md'
          variant='outline'
          color='white'
          radius='lg'
          fw={600}
          leftSection={<IconMail size={16} />}
          style={{ borderColor: 'rgba(255,255,255,0.5)' }}
        >
          Nous écrire
        </Button>
      </Group>
    </Card>
  );
}