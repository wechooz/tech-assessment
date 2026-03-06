import {
  ActionIcon,
  AppShell,
  Avatar,
  Badge,
  Burger,
  Group,
  NavLink,
  Stack,
  Text,
  Title,
  Tooltip,
  useMantineColorScheme,
} from "@mantine/core";
import { useDisclosure } from "@mantine/hooks";
import { IconBook, IconLogout, IconMoon, IconSun, IconUsers } from "@tabler/icons-react";
import type { ReactNode } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../auth";

const NAV_ITEMS = [
  { label: "Formations", icon: IconBook, path: "/courses" },
  { label: "Sessions", icon: IconUsers, path: "/sessions" },
];

export default function AdminLayout({ children }: { children: ReactNode }) {
  const [opened, { toggle }] = useDisclosure();
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const { colorScheme, toggleColorScheme } = useMantineColorScheme();

  async function handleLogout() {
    await logout();
    navigate("/login");
  }

  return (
    <AppShell
      header={{ height: 60 }}
      navbar={{ width: 220, breakpoint: "sm", collapsed: { mobile: !opened } }}
      padding="md"
    >
      <AppShell.Header>
        <Group h="100%" px="md" justify="space-between">
          <Group>
            <Burger opened={opened} onClick={toggle} hiddenFrom="sm" size="sm" />
            <Title order={4} c="blue">WeChooz Admin</Title>
          </Group>
          <Group gap="xs">
            <Tooltip label={colorScheme === "dark" ? "Mode clair" : "Mode sombre"}>
              <ActionIcon variant="subtle" onClick={() => toggleColorScheme()}>
                {colorScheme === "dark" ? <IconSun size={18} /> : <IconMoon size={18} />}
              </ActionIcon>
            </Tooltip>
            {user && (
              <Group gap="xs">
                <Avatar size="sm" radius="xl" color="blue">
                  {user.login[0].toUpperCase()}
                </Avatar>
                <Stack gap={0}>
                  <Text size="xs" fw={600}>{user.login}</Text>
                  <Badge size="xs" variant="light" color={user.role === "formation" ? "blue" : "grape"}>
                    {user.role}
                  </Badge>
                </Stack>
                <Tooltip label="Déconnexion">
                  <ActionIcon variant="subtle" color="red" onClick={handleLogout}>
                    <IconLogout size={18} />
                  </ActionIcon>
                </Tooltip>
              </Group>
            )}
          </Group>
        </Group>
      </AppShell.Header>

      <AppShell.Navbar p="md">
        <Stack gap="xs">
          {NAV_ITEMS.filter((item) => item.path !== "/courses" || user?.role === "formation").map(({ label, icon: Icon, path }) => (
            <NavLink
              key={path}
              label={label}
              leftSection={<Icon size={16} />}
              active={location.pathname === path || location.pathname.startsWith(path + "/")}
              onClick={() => navigate(path)}
              style={{ borderRadius: 6 }}
            />
          ))}
        </Stack>
      </AppShell.Navbar>

      <AppShell.Main>{children}</AppShell.Main>
    </AppShell>
  );
}
