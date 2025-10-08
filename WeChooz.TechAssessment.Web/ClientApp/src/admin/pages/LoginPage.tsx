import React, { useState } from 'react';
import {
  Container,
  Paper,
  TextInput,
  Button,
  Title,
  Text,
  Alert,
  Stack,
  Group,
  ThemeIcon,
} from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { IconLogin, IconAlertCircle, IconShield } from '@tabler/icons-react';
import { useAuth } from '../contexts/AuthContext';

const LoginPage: React.FC = () => {
  const [login, setLogin] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const { login: authenticate } = useAuth();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!login.trim()) {
      setError('Veuillez saisir un identifiant');
      return;
    }

    if (login !== 'formation' && login !== 'sales') {
      setError('Identifiant invalide. Utilisez "formation" ou "sales"');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      await authenticate({ login: login.trim() });
      notifications.show({
        title: 'Connexion réussie',
        message: `Bienvenue dans l'interface d'administration`,
        color: 'green',
      });
    } catch (error) {
      const errorMessage = error instanceof Error ? error.message : 'Erreur de connexion';
      setError(errorMessage);
      notifications.show({
        title: 'Erreur de connexion',
        message: errorMessage,
        color: 'red',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleQuickLogin = (role: 'formation' | 'sales') => {
    setLogin(role);
    setError(null);
  };

  return (
    <Container size="sm" style={{ marginTop: '10vh' }}>
      <Paper shadow="md" radius="lg" p="xl">
        <Stack gap="lg">
          <div style={{ textAlign: 'center' }}>
            <ThemeIcon size={60} radius="xl" variant="light" color="blue" mx="auto" mb="sm">
              <IconShield size={30} />
            </ThemeIcon>
            <Title order={2} size="h1">
              Administration WeChooz
            </Title>
            <Text c="dimmed" size="sm" mt="sm">
              Interface de gestion des formations CSE
            </Text>
          </div>

          <form onSubmit={handleSubmit}>
            <Stack gap="md">
              <TextInput
                label="Identifiant"
                placeholder="formation ou sales"
                value={login}
                onChange={(e) => setLogin(e.target.value)}
                required
                leftSection={<IconLogin size={16} />}
                error={error}
              />

              <Button
                type="submit"
                fullWidth
                loading={loading}
                leftSection={<IconLogin size={16} />}
              >
                Se connecter
              </Button>
            </Stack>
          </form>

          <div>
            <Text size="sm" c="dimmed" mb="xs">
              Connexion rapide :
            </Text>
            <Group gap="xs" grow>
              <Button
                variant="outline"
                size="sm"
                onClick={() => handleQuickLogin('formation')}
                disabled={loading}
              >
                Formation
              </Button>
              <Button
                variant="outline"
                size="sm"
                onClick={() => handleQuickLogin('sales')}
                disabled={loading}
              >
                Sales
              </Button>
            </Group>
          </div>

          <Alert
            icon={<IconAlertCircle size={16} />}
            title="Informations d'accès"
            color="blue"
            variant="light"
          >
            <Text size="sm">
              <strong>formation</strong> : Accès complet (cours, sessions, formateurs, participants)
            </Text>
            <Text size="sm">
              <strong>sales</strong> : Gestion des participants uniquement
            </Text>
          </Alert>
        </Stack>
      </Paper>
    </Container>
  );
};

export default LoginPage;
