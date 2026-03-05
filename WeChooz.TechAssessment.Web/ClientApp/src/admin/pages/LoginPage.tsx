import {
  Alert,
  Box,
  Button,
  Center,
  Paper,
  SegmentedControl,
  Stack,
  Text,
  Title,
} from "@mantine/core";
import { IconAlertCircle } from "@tabler/icons-react";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../auth";

export default function LoginPage() {
  const { login, loading } = useAuth();
  const navigate = useNavigate();
  const [role, setRole] = useState<"formation" | "sales">("formation");
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      await login(role);
      navigate("/courses");
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Identifiants incorrects.");
    }
  }

  return (
    <Center h="100vh">
      <Box w={380}>
        <Stack gap="xl">
          <Stack gap="xs" align="center">
            <Title order={2} c="blue">WeChooz Admin</Title>
            <Text c="dimmed" size="sm">Choisissez votre rôle pour accéder au backoffice</Text>
          </Stack>

          <Paper withBorder shadow="sm" p="xl" radius="md">
            <form onSubmit={handleSubmit}>
              <Stack gap="md">
                {error && (
                  <Alert icon={<IconAlertCircle size={16} />} color="red" variant="light">
                    {error}
                  </Alert>
                )}

                <Stack gap="xs">
                  <Text size="sm" fw={500}>Rôle</Text>
                  <SegmentedControl
                    fullWidth
                    value={role}
                    onChange={(v) => setRole(v as "formation" | "sales")}
                    data={[
                      { label: "Formation", value: "formation" },
                      { label: "Sales", value: "sales" },
                    ]}
                  />
                </Stack>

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
