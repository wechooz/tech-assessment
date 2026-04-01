import React from "react";
import {
  AppShell,
  Burger,
  Button,
  Group,
  NavLink,
  Text,
  useMantineColorScheme,
} from "@mantine/core";
import { useDisclosure } from "@mantine/hooks";
import {
  IconBook2,
  IconCalendarEvent,
  IconLogout,
  IconMoon,
  IconSun,
} from "@tabler/icons-react";
import { NavLink as RouterNavLink, useNavigate } from "react-router-dom";
import { useAuth } from "./AuthContext";

export function AdminShell({ children }: { children: React.ReactNode }) {
  const [opened, { toggle }] = useDisclosure();
  const { user } = useAuth();
  const navigate = useNavigate();
  const { colorScheme, toggleColorScheme } = useMantineColorScheme();

  const handleLogout = async () => {
    await fetch("/_api/admin/logout", { method: "POST", credentials: "include" });
    navigate("/login");
    window.location.reload();
  };

  return (
    <AppShell
      header={{ height: 56 }}
      navbar={{ width: 220, breakpoint: "sm", collapsed: { mobile: !opened } }}
      padding="md"
    >
      <AppShell.Header>
        <Group h="100%" px="md" justify="space-between">
          <Group>
            <Burger opened={opened} onClick={toggle} hiddenFrom="sm" size="sm" />
            <Text fw={700}>WeChooz — Admin</Text>
          </Group>
          <Group>
            <Button
              variant="subtle"
              size="xs"
              onClick={() => toggleColorScheme()}
              aria-label="Changer le thème"
            >
              {colorScheme === "dark" ? (
                <IconSun size={16} />
              ) : (
                <IconMoon size={16} />
              )}
            </Button>
            {user && (
              <Group gap="xs">
                <Text size="sm" c="dimmed">
                  {user.name}
                </Text>
                <Button
                  variant="subtle"
                  size="xs"
                  color="red"
                  leftSection={<IconLogout size={16} />}
                  onClick={() => void handleLogout()}
                >
                  Déconnexion
                </Button>
              </Group>
            )}
          </Group>
        </Group>
      </AppShell.Header>

      <AppShell.Navbar p="md">
        <NavLink
          component={RouterNavLink}
          to="/cours"
          label="Cours"
          leftSection={<IconBook2 size={16} />}
        />
        <NavLink
          component={RouterNavLink}
          to="/sessions"
          label="Sessions"
          leftSection={<IconCalendarEvent size={16} />}
        />
      </AppShell.Navbar>

      <AppShell.Main>{children}</AppShell.Main>
    </AppShell>
  );
}
