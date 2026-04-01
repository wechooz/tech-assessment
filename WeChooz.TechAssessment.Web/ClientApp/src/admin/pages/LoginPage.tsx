import React, { useState } from "react";
import {
  Button,
  Center,
  Paper,
  Stack,
  Text,
  TextInput,
  Title,
} from "@mantine/core";
import { login } from "../api";
import { useAuth } from "../AuthContext";

export function LoginPage() {
  const { refresh } = useAuth();
  const [value, setValue] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!value.trim()) return;
    setLoading(true);
    setError("");
    try {
      await login(value.trim());
      await refresh();
    } catch {
      setError("Identifiants invalides.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <Center h="100vh">
      <Paper shadow="md" p="xl" w={360}>
        <form onSubmit={(e) => void handleSubmit(e)}>
          <Stack>
            <Title order={2} ta="center">
              Administration
            </Title>
            <Text c="dimmed" ta="center" size="sm">
              Sélectionnez votre profil pour vous connecter
            </Text>
            <TextInput
              label="Identifiant"
              placeholder="formation ou sales"
              value={value}
              onChange={(e) => setValue(e.currentTarget.value)}
              required
              autoFocus
            />
            {error && (
              <Text c="red" size="sm">
                {error}
              </Text>
            )}
            <Button type="submit" loading={loading}>
              Se connecter
            </Button>
          </Stack>
        </form>
      </Paper>
    </Center>
  );
}
