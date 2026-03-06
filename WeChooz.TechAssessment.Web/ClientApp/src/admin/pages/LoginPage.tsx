import {
  Alert,
  Box,
  Button,
  Center,
  Paper,
  Stack,
  Text,
  TextInput,
  Title,
} from "@mantine/core";
import { IconAlertCircle, IconUser } from "@tabler/icons-react";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../auth";

export default function LoginPage() {
  const { login, loading } = useAuth();
  const navigate = useNavigate();
  const [loginValue, setLoginValue] = useState("");
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!loginValue.trim()) return;
    setError(null);
    try {
      await login(loginValue.trim());
      navigate("/");
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Identifiant incorrect.");
    }
  }

  return (
    <Center h="100vh">
      <Box w={380}>
        <Stack gap="xl">
          <Stack gap="xs" align="center">
            <Title order={2} c="blue">WeChooz Admin</Title>
            <Text c="dimmed" size="sm">Connectez-vous pour accéder au backoffice</Text>
          </Stack>

          <Paper withBorder shadow="sm" p="xl" radius="md">
            <form onSubmit={handleSubmit}>
              <Stack gap="md">
                {error && (
                  <Alert icon={<IconAlertCircle size={16} />} color="red" variant="light">
                    {error}
                  </Alert>
                )}

                <TextInput
                  label="Identifiant"
                  placeholder="Votre identifiant"
                  required
                  leftSection={<IconUser size={16} />}
                  value={loginValue}
                  onChange={(e) => setLoginValue(e.target.value)}
                  autoFocus
                />

                <Button type="submit" fullWidth loading={loading} mt="xs">
                  Se connecter
                </Button>
              </Stack>
            </form>
          </Paper>
        </Stack>
      </Box>
    </Center>
  );
}
