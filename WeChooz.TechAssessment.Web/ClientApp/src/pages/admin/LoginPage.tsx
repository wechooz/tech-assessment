import { useState } from 'react';
import {
  Paper,
  TextInput,
  PasswordInput,
  Button,
  Title,
  Text,
  Container,
  Stack,
  Alert,
  Box,
} from '@mantine/core';
import { useForm, zodResolver } from '@mantine/form';
import { IconMail, IconLock, IconAlertCircle } from '@tabler/icons-react';
import { z } from 'zod';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '../../store/auth';
import { authApi } from '../../api/auth';
import { notify } from '../../utils/notifications';
import type { User } from '../../types/index';
const loginSchema = z.object({
  email: z.string().min(1, 'Email requis').email('Email invalide'),
  password: z.string().min(1, 'Mot de passe requis'),
});
const styles = {
  background: 'linear-gradient(135deg, #2D7D8E 0%, #4A9BA0 50%, #FF6B6B 100%)',
  teal: '#2D7D8E',
  shadow: '0 4px 20px rgba(45, 125, 142, 0.3)',
  buttonGradient: 'linear-gradient(135deg, #2D7D8E 0%, #4A9BA0 100%)',
};
export function LoginPage() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const { login } = useAuthStore();
  const navigate = useNavigate();
  const form = useForm({
    validate: zodResolver(loginSchema),
    initialValues: { email: '', password: '' },
  });
  const handleSubmit = async (values: typeof form.values) => {
    setLoading(true);
    setError(null);
    try {
      const data = await authApi.login(values);
      if (data.success && data.user) {
        const user: User = {
          id: data.user.id,
          userName: data.user.email,
          email: data.user.email,
          firstName: data.user.firstName,
          lastName: data.user.lastName,
          role: data.user.role,
        };
        login(user);
        navigate('/admin');
      } else {
        const errorMessage = data.message || 'Échec de la connexion';
        setError(errorMessage);
        notify.auth.loginError(errorMessage);
      }
    } catch (error) {
      const errorMessage = 'Erreur de connexion au serveur';
      setError(errorMessage);
      notify.auth.loginError(errorMessage);
    } finally {
      setLoading(false);
    }
  };
  return (
    <Box
      style={{
        minHeight: '100vh',
        background: styles.background,
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: '20px',
      }}
    >
      <Container size='xs' w='100%' maw={440}>
        <Paper shadow='xl' p={40} radius='lg'>

          <Stack align='center' mb='xl'>
            <Box
              style={{
                padding: '16px',
                borderRadius: '12px',
                background: 'rgba(255, 255, 255, 0.95)',
                boxShadow: styles.shadow,
              }}
            >
              <img
                src='/src/components/ui/logo.png'
                alt='WeChooz Logo'
                style={{ height: '60px', objectFit: 'contain' }}
              />
            </Box>
            <Title order={2} size='h3' fw={600} style={{ color: styles.teal, textAlign: 'center' }}>
              Administration
            </Title>
            <Text c='dimmed' size='sm' ta='center'>
              Plateforme de gestion des formations CSE
            </Text>
          </Stack>

          <form onSubmit={form.onSubmit(handleSubmit)}>
            <Stack gap='lg'>
              {error && (
                <Alert icon={<IconAlertCircle size={16} />} color='red' variant='light'>
                  {error}
                </Alert>
              )}
              <TextInput
                label='Email'
                placeholder='votre.email@wechooz.com'
                leftSection={<IconMail size={16} />}
                {...form.getInputProps('email')}
              />
              <PasswordInput
                label='Mot de passe'
                placeholder='Entrez votre mot de passe'
                leftSection={<IconLock size={16} />}
                {...form.getInputProps('password')}
              />
              <Button
                type='submit'
                loading={loading}
                fullWidth
                style={{
                  background: styles.buttonGradient,
                  height: 48,
                  fontWeight: 600,
                  boxShadow: styles.shadow,
                }}
              >
                Se connecter
              </Button>
            </Stack>
          </form>

          <Box
            mt='xl'
            p='md'
            style={{
              backgroundColor: 'rgba(45, 125, 142, 0.1)',
              borderRadius: 8,
              border: '1px solid rgba(45, 125, 142, 0.2)',
            }}
          >
            <Text size='xs' fw={600} mb='xs' c='dark.6'>
              Comptes de test :
            </Text>
            <Text size='xs'>
              formation@wechooz.com / FormationPass123!<br/>
              sales@wechooz.com / SalesPass456!
            </Text>
          </Box>

          <Text ta='center' mt='xl' size='xs' c='dimmed'>
            © 2025 WeChooz. Tous droits réservés.
          </Text>
        </Paper>
        <Text
          ta='center'
          mt='lg'
          size='sm'
          c='white'
          style={{ textShadow: '0 1px 2px rgba(0,0,0,0.3)' }}
        >
          Simplifiez votre dialogue social avec WeChooz
        </Text>
      </Container>
    </Box>
  );
}