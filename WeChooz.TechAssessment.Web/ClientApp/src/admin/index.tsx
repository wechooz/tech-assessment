import React from "react";
import ReactDOM from "react-dom/client";
import { marked } from "marked";
import "@mantine/core/styles.css";
import "@mantine/notifications/styles.css";
import {
  MantineProvider,
  AppShell,
  Container,
  Group,
  Button,
  Table,
  Modal,
  Stack,
  TextInput,
  Textarea,
  Select,
  NumberInput,
  Alert,
  LoadingOverlay,
  Title,
  Text,
  Paper,
  SimpleGrid,
  Badge,
  Divider,
  ActionIcon,
  Tooltip,
  NavLink,
  ThemeIcon,
  Box,
  Tabs,
  useMantineTheme,
  useComputedColorScheme,
} from "@mantine/core";
import type { MantineTheme, MantineThemeOverride } from "@mantine/core";
import { useDisclosure, useLocalStorage } from "@mantine/hooks";
import { Notifications, showNotification } from "@mantine/notifications";
import AppHeader, { ThemeColorScheme } from "../shared/AppHeader";
import { sanitizeHtml } from "../shared/sanitizeHtml";

marked.setOptions({
  gfm: true,
  breaks: true,
});

type IconProps = React.ComponentPropsWithoutRef<"svg"> & { size?: number };

const SvgIcon = ({ size = 16, children, ...rest }: IconProps & { children: React.ReactNode }) => (
  <svg
    width={size}
    height={size}
    viewBox="0 0 24 24"
    fill="none"
    stroke="currentColor"
    strokeWidth={1.5}
    strokeLinecap="round"
    strokeLinejoin="round"
    aria-hidden="true"
    focusable="false"
    {...rest}
  >
    {children}
  </svg>
);

const IconPlus = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M12 5v14" />
    <path d="M5 12h14" />
  </SvgIcon>
);

const IconEdit = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M12 20h9" />
    <path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4Z" />
  </SvgIcon>
);

const IconTrash = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M3 6h18" />
    <path d="M8 6v14h8V6" />
    <path d="M10 6V4h4v2" />
  </SvgIcon>
);

const IconBooks = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M7 4h4v16H7a3 3 0 0 1-3-3V7a3 3 0 0 1 3-3Z" />
    <path d="M13 4h4a3 3 0 0 1 3 3v10a3 3 0 0 1-3 3h-4Z" />
    <path d="M7 8h4" />
    <path d="M13 8h4" />
  </SvgIcon>
);

const IconCalendar = (props: IconProps) => (
  <SvgIcon {...props}>
    <rect x="3" y="5" width="18" height="16" rx="2" />
    <path d="M8 3v4" />
    <path d="M16 3v4" />
    <path d="M3 11h18" />
  </SvgIcon>
);

const IconUsers = (props: IconProps) => (
  <SvgIcon {...props}>
    <circle cx="9" cy="8" r="3" />
    <circle cx="17" cy="9" r="2" />
    <path d="M4 19a5 5 0 0 1 10 0" />
    <path d="M14 19a4 4 0 0 1 6 0" />
  </SvgIcon>
);

const IconRefresh = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M4 7a8 8 0 0 1 12-3" />
    <path d="M16 4v4h-4" />
    <path d="M20 17a8 8 0 0 1-12 3" />
    <path d="M8 20v-4h4" />
  </SvgIcon>
);

const IconClipboard = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M16 4h2a2 2 0 0 1 2 2v13a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2" />
    <path d="M9 2h6a1 1 0 0 1 1 1v3a1 1 0 0 1-1 1H9a1 1 0 0 1-1-1V3a1 1 0 0 1 1-1Z" />
    <path d="M9 14h6" />
    <path d="M9 10h6" />
    <path d="M9 18h2" />
  </SvgIcon>
);

const adminTheme: MantineThemeOverride = {
  fontFamily: "Inter, 'Segoe UI', sans-serif",
  headings: { fontFamily: "Inter, 'Segoe UI', sans-serif" },
  primaryColor: "indigo",
  primaryShade: { light: 6, dark: 4 },
  defaultRadius: "md",
  components: {
    Paper: {
      defaultProps: {
        withBorder: true,
        shadow: "sm",
        p: "lg",
      },
    },
    Button: {
      defaultProps: {
        radius: "md",
      },
    },
    Table: {
      defaultProps: {
        highlightOnHover: true,
        striped: "odd",
        withColumnBorders: true,
        verticalSpacing: "sm",
        horizontalSpacing: "md",
      },
      styles: (theme: MantineTheme) => ({
        table: {
          borderCollapse: "separate",
          borderSpacing: 0,
        },
        thead: {
          backgroundColor: theme.colors.gray[0],
        },
        th: {
          fontSize: theme.fontSizes.xs,
          textTransform: "uppercase",
          letterSpacing: 0.4,
          fontWeight: 600,
          color: theme.colors.gray[7],
          padding: `${theme.spacing.sm} ${theme.spacing.lg}`,
        },
        td: {
          padding: `${theme.spacing.sm} ${theme.spacing.lg}`,
          fontSize: theme.fontSizes.sm,
        },
        tr: {
          transition: "background-color 120ms ease",
        },
      }),
    },
  },
};

type AdminSection = "courses" | "sessions" | "trainers" | "participants";
type AdminPermission = "catalog" | "sessions" | "trainers" | "participants";

type AdminSectionDefinition = {
  value: AdminSection;
  label: string;
  description: string;
  color: string;
  icon: React.ComponentType<IconProps>;
  permission: AdminPermission;
};

const adminSections: AdminSectionDefinition[] = [
  {
    value: "courses",
    label: "Cours",
    description: "Catalogue et audiences",
    color: "indigo",
    icon: IconBooks,
    permission: "catalog",
  },
  {
    value: "sessions",
    label: "Sessions",
    description: "Planification",
    color: "teal",
    icon: IconCalendar,
    permission: "sessions",
  },
  {
    value: "trainers",
    label: "Formateurs",
    description: "Intervenants",
    color: "violet",
    icon: IconUsers,
    permission: "trainers",
  },
  {
    value: "participants",
    label: "Participants",
    description: "Inscriptions confirmées",
    color: "cyan",
    icon: IconClipboard,
    permission: "participants",
  },
];

const AdminDataTable: React.FC<{ minWidth?: number; children: React.ReactNode }> = ({
  minWidth = 720,
  children,
}) => {
  const theme = useMantineTheme();
  const colorScheme = useComputedColorScheme("light", { getInitialValueInEffect: true });

  return (
    <Box
      mt="sm"
      style={{
        borderRadius: theme.radius.md,
        backgroundColor: colorScheme === "dark" ? theme.colors.dark[6] : theme.white,
        padding: `${theme.spacing.sm} ${theme.spacing.md}`,
        overflow: "hidden",
      }}
    >
      <Table.ScrollContainer minWidth={minWidth}>{children}</Table.ScrollContainer>
    </Box>
  );
};

type ApiMessage = { message?: string };
type Feedback = { type: "success" | "error"; text: string } | null;

type AdminProfileResponse = {
  login: string;
  canManageCatalog: boolean;
  canManageSessions: boolean;
  canManageTrainers: boolean;
  canManageParticipants: boolean;
};

type AdminProfile = {
  login: string;
  permissions: Record<AdminPermission, boolean>;
};

type CourseAdminListItem = {
  id: number;
  title: string;
  audience: string;
  deliveryMode: string;
};

type CourseAdminDetail = CourseAdminListItem & {
  shortDescription?: string | null;
  longDescriptionMarkdown?: string | null;
  longDescriptionHtml?: string | null;
};

type TrainerAdminListItem = {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
};

type TrainerAdminDetail = TrainerAdminListItem;

type SessionAdminListItem = {
  id: number;
  courseId: number;
  courseTitle: string;
  trainerId: number | null;
  trainerName: string | null;
  startDate: string;
  durationHours: number;
  deliveryMode: string;
  seatsTotal: number;
  seatsTaken: number;
};

type SessionAdminDetail = {
  id: number;
  courseId: number;
  trainerId: number | null;
  startDate: string;
  durationHours: number;
  deliveryMode: string;
  seatsTotal: number;
  seatsTaken: number;
};

type ParticipantAdminListItem = {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  companyName?: string | null;
  adminNote?: string | null;
  createdAt: string;
  updatedAt: string;
  enrollmentCount: number;
  lastSessionStartDate?: string | null;
  lastSessionTitle?: string | null;
};

type ParticipantEnrollmentHistoryItem = {
  sessionId: number;
  courseTitle: string;
  startDate: string;
  deliveryMode: string;
};

type ParticipantAdminDetail = ParticipantAdminListItem & {
  enrollments: ParticipantEnrollmentHistoryItem[];
};

class ApiError extends Error {
  status?: number;

  constructor(message: string, status?: number) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

type AdminAuthContextValue = {
  requireLogin: boolean;
  notifyAuthFailure: () => void;
};

const AdminAuthContext = React.createContext<AdminAuthContextValue>({
  requireLogin: false,
  notifyAuthFailure: () => {},
});

const useAdminAuth = () => React.useContext(AdminAuthContext);

const useAdminApi = () => {
  const { notifyAuthFailure } = useAdminAuth();

  return React.useCallback(
    async <T,>(input: RequestInfo, init?: RequestInit) => {
      try {
        return await api<T>(input, init);
      } catch (error) {
        if (error instanceof ApiError && error.status === 401) {
          notifyAuthFailure();
        }
        throw error;
      }
    },
    [notifyAuthFailure]
  );
};

const audienceOptions = [
  { value: "elu", label: "Élus" },
  { value: "president", label: "Présidents" },
];

const modeOptions = [
  { value: "presentiel", label: "Présentiel" },
  { value: "distance", label: "Distanciel" },
];

const audienceMeta: Record<string, { label: string; color: string }> = {
  elu: { label: "Élus", color: "grape" },
  president: { label: "Présidents", color: "indigo" },
};

const modeMeta: Record<string, { label: string; color: string }> = {
  presentiel: { label: "Présentiel", color: "cyan" },
  distance: { label: "Distanciel", color: "teal" },
};

const normalizeKey = (value?: string | null) => (value ?? "").toLowerCase();

const getAudienceMeta = (audience: string) => {
  const key = normalizeKey(audience);
  return audienceMeta[key] ?? { label: audience, color: "gray" };
};

const getModeMeta = (mode: string) => {
  const key = normalizeKey(mode);
  return modeMeta[key] ?? { label: mode, color: "gray" };
};

async function api<T>(input: RequestInfo, init: RequestInit = {}): Promise<T> {
  const headers = {
    "Content-Type": "application/json",
    ...(init.headers ?? {}),
    "X-Requested-With": "XMLHttpRequest",
  };
  const response = await fetch(input, {
    credentials: "include",
    ...init,
    headers,
  });

  if (response.status === 204) {
    return null as T;
  }

  const contentType = response.headers.get("content-type") ?? "";
  const rawText = await response.text();

  if (!response.ok) {
    if (response.status === 401) {
      throw new ApiError("Authentification requise. Merci de vous connecter.", 401);
    }

    if (contentType.includes("application/json") && rawText) {
      try {
        const data = JSON.parse(rawText) as ApiMessage;
        if (data?.message) {
          throw new ApiError(data.message, response.status);
        }
      } catch {
        // ignore JSON parse issues and fall back to raw text
      }
    }

    if (rawText?.trim().length) {
      throw new ApiError(rawText.trim().slice(0, 200), response.status);
    }

    throw new ApiError(`Erreur ${response.status}`, response.status);
  }

  if (!contentType.includes("application/json")) {
    if (contentType.includes("text/html")) {
      throw new ApiError(
        "Réponse inattendue (HTML). Votre session a peut-être expiré. Merci de vous reconnecter.",
        response.status
      );
    }

    throw new ApiError("Réponse inattendue du serveur. Merci de réessayer plus tard.", response.status);
  }

  try {
    return JSON.parse(rawText) as T;
  } catch {
    throw new ApiError("Impossible de lire la réponse du serveur.", response.status);
  }
}

const AdminApp = () => {
  const [requireLogin, setRequireLogin] = React.useState(false);
  const notifyAuthFailure = React.useCallback(() => setRequireLogin(true), []);

  const contextValue = React.useMemo<AdminAuthContextValue>(
    () => ({
      requireLogin,
      notifyAuthFailure,
    }),
    [notifyAuthFailure, requireLogin]
  );

  return (
    <AdminAuthContext.Provider value={contextValue}>
      <AdminAppShell />
    </AdminAuthContext.Provider>
  );
};

const AdminAppShell = () => {
  const { requireLogin, notifyAuthFailure } = useAdminAuth();
  const callApi = useAdminApi();
  const [colorScheme, setColorScheme] = useLocalStorage<ThemeColorScheme>({
    key: "wchz-color-scheme",
    defaultValue: "light",
    getInitialValueInEffect: true,
  });
  const toggleColorScheme = React.useCallback(
    () => setColorScheme((current) => (current === "dark" ? "light" : "dark")),
    [setColorScheme]
  );
  const [activeSection, setActiveSection] = React.useState<AdminSection>("courses");
  const [profile, setProfile] = React.useState<AdminProfile | null>(null);
  const [profileLoading, setProfileLoading] = React.useState(true);
  const [profileError, setProfileError] = React.useState<string | null>(null);

  React.useEffect(() => {
    if (requireLogin) return;
    let cancelled = false;

    const loadProfile = async () => {
      setProfileLoading(true);
      setProfileError(null);
      try {
        const response = await callApi<AdminProfileResponse>("/_api/admin/me");
        if (cancelled) return;
        const permissions: AdminProfile["permissions"] = {
          catalog: response.canManageCatalog,
          sessions: response.canManageSessions,
          trainers: response.canManageTrainers,
          participants: response.canManageParticipants,
        };
        setProfile({ login: response.login, permissions });
      } catch (error) {
        if (cancelled) return;
        if (error instanceof ApiError && error.status === 401) {
          notifyAuthFailure();
          return;
        }
        setProfileError((error as Error).message);
      } finally {
        if (!cancelled) {
          setProfileLoading(false);
        }
      }
    };

    void loadProfile();
    return () => {
      cancelled = true;
    };
  }, [callApi, notifyAuthFailure, requireLogin]);

  const allowedSections = React.useMemo(() => {
    if (!profile) return [] as AdminSectionDefinition[];
    return adminSections.filter((section) => profile.permissions[section.permission]);
  }, [profile]);

  React.useEffect(() => {
    if (!profile) return;
    const current = adminSections.find((section) => section.value === activeSection);
    if (current && profile.permissions[current.permission]) {
      return;
    }
    const fallback = adminSections.find((section) => profile.permissions[section.permission]);
    if (fallback) {
      setActiveSection(fallback.value);
    }
  }, [activeSection, profile]);

  const currentSection = React.useMemo(
    () => adminSections.find((section) => section.value === activeSection),
    [activeSection]
  );

  const renderSection = React.useCallback(() => {
    switch (activeSection) {
      case "courses":
        return <CoursesTab />;
      case "sessions":
        return <SessionsTab />;
      case "trainers":
        return <TrainersTab />;
      case "participants":
        return <ParticipantsTab />;
      default:
        return null;
    }
  }, [activeSection]);

  const handleLogout = React.useCallback(async () => {
    try {
      const response = await fetch("/_api/admin/logout", {
        method: "POST",
        credentials: "include",
        headers: {
          "X-Requested-With": "XMLHttpRequest",
        },
      });

      if (response.status === 204) {
        window.location.href = "/";
        return;
      }

      throw new Error(`Unexpected status ${response.status}`);
    } catch (error) {
      console.error("Failed to logout", error);
      showNotification({
        color: "red",
        title: "Erreur",
        message: "Erreur lors de la déconnexion",
      });
    }
  }, []);

  return (
    <MantineProvider theme={adminTheme} defaultColorScheme={colorScheme} forceColorScheme={colorScheme}>
      <>
        <Notifications position="top-right" />
        <AppShell padding="lg" header={{ height: 64 }} navbar={{ width: 280, breakpoint: "sm" }}>
          <AppShell.Header>
            <AppHeader
              title="Pilotage des formations"
              subtitle={
                currentSection
                  ? `Console d'administration - Section active : ${currentSection.label}`
                  : "Console d'administration - Supervision du catalogue, des sessions et des intervenants."
              }
              colorScheme={colorScheme}
              onToggleColorScheme={toggleColorScheme}
              action={{
                label: "Déconnexion",
                onClick: handleLogout,
                variant: "light",
                color: "red",
                tooltip: "Se déconnecter et revenir au site public",
                ariaLabel: "Déconnexion",
              }}
            />
          </AppShell.Header>

          <AppShell.Navbar p="md">
            <Stack gap="md">
              <Text size="xs" c="dimmed" fw={600} tt="uppercase">
                Navigation
              </Text>
              <Stack gap="xs">
                {profileLoading ? (
                  <Text size="xs" c="dimmed">
                    Chargement des sections disponibles...
                  </Text>
                ) : allowedSections.length === 0 ? (
                  <Text size="xs" c="dimmed">
                    Aucune section disponible pour votre profil.
                  </Text>
                ) : (
                  allowedSections.map((section) => {
                    const Icon = section.icon;
                    const active = section.value === activeSection;
                    return (
                      <NavLink
                        key={section.value}
                        label={section.label}
                        description={section.description}
                        active={active}
                        leftSection={
                          <ThemeIcon
                            color={section.color}
                            variant={active ? "filled" : "light"}
                            radius="md"
                            size="lg"
                          >
                            <Icon size={16} />
                          </ThemeIcon>
                        }
                        onClick={() => setActiveSection(section.value)}
                      />
                    );
                  })
                )}
              </Stack>
            </Stack>
          </AppShell.Navbar>

          <AppShell.Main>
            <Container size="xl" py="lg">
              {requireLogin ? (
                <Paper radius="lg" p="xl">
                  <Stack gap="md">
                    <Stack gap={4}>
                      <Title order={4}>Authentification requise</Title>
                      <Text size="sm" c="dimmed">
                        Depuis le front-office, ouvrez le panneau Paramètres et connectez-vous avec l'identifiant{" "}
                        <strong>formation</strong> ou <strong>sales</strong>.
                      </Text>
                    </Stack>
                    <Group>
                      <Button variant="light" onClick={() => (window.location.href = "/")}>
                        Retourner vers le site
                      </Button>
                    </Group>
                  </Stack>
                </Paper>
              ) : profileLoading ? (
                <Paper radius="lg" p="xl" pos="relative">
                  <LoadingOverlay visible />
                  <Stack gap="sm">
                    <Title order={4}>Chargement du profil</Title>
                    <Text size="sm" c="dimmed">
                      Merci de patienter pendant la récupération de vos autorisations.
                    </Text>
                  </Stack>
                </Paper>
              ) : profileError ? (
                <Alert color="red">
                  {profileError}
                </Alert>
              ) : allowedSections.length === 0 ? (
                <Paper radius="lg" p="xl">
                  <Stack gap="sm">
                    <Title order={4}>Aucune section disponible</Title>
                    <Text size="sm" c="dimmed">
                      Votre profil ne dispose d'aucune autorisation sur cette console. Merci de contacter un administrateur.
                    </Text>
                  </Stack>
                </Paper>
              ) : (
                renderSection()
              )}
          </Container>
        </AppShell.Main>
      </AppShell>
    </>
    </MantineProvider>
  );
};
const CoursesTab: React.FC = () => {
  const [courses, setCourses] = React.useState<CourseAdminListItem[]>([]);
  const [loading, setLoading] = React.useState(false);
  const [feedback, setFeedback] = React.useState<Feedback>(null);
  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [deleteOpened, { open: openDelete, close: closeDelete }] = useDisclosure(false);
  const [modalBusy, setModalBusy] = React.useState(false);
  const [deleteBusy, setDeleteBusy] = React.useState(false);
  const [editing, setEditing] = React.useState<CourseAdminDetail | null>(null);
  const [deleteTarget, setDeleteTarget] = React.useState<CourseAdminListItem | null>(null);
  const [formError, setFormError] = React.useState<string | null>(null);
  const [form, setForm] = React.useState({
    title: "",
    shortDescription: "",
    longDescriptionMarkdown: "",
    longDescriptionHtml: "",
    audience: "",
    deliveryMode: "",
  });
  const [descriptionTab, setDescriptionTab] = React.useState<"markdown" | "preview">("markdown");
  const callApi = useAdminApi();
  const { requireLogin } = useAdminAuth();
  const theme = useMantineTheme();
  const colorScheme = useComputedColorScheme("light", { getInitialValueInEffect: true });

  const resetForm = React.useCallback(() => {
    setForm({
      title: "",
      shortDescription: "",
      longDescriptionMarkdown: "",
      longDescriptionHtml: "",
      audience: "",
      deliveryMode: "",
    });
    setDescriptionTab("markdown");
    setFormError(null);
    setEditing(null);
  }, []);

  const markdownPreviewHtml = React.useMemo(() => {
    if (!form.longDescriptionMarkdown?.trim()) {
      return "";
    }
    const parsed = marked.parse(form.longDescriptionMarkdown);
    return typeof parsed === "string" ? sanitizeHtml(parsed) : "";
  }, [form.longDescriptionMarkdown]);

  const loadCourses = React.useCallback(async () => {
    setLoading(true);
    setFeedback(null);
    try {
      const data = await callApi<CourseAdminListItem[]>("/_api/admin/courses");
      setCourses(data);
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setLoading(false);
    }
  }, [callApi]);

  React.useEffect(() => {
    if (requireLogin) {
      setLoading(false);
      return;
    }
    void loadCourses();
  }, [loadCourses, requireLogin]);

  const handleCreate = () => {
    resetForm();
    openModal();
  };

  const handleEdit = async (id: number) => {
    setModalBusy(true);
    setFormError(null);
    try {
      const detail = await callApi<CourseAdminDetail>(`/_api/admin/courses/${id}`);
      setEditing(detail);
      setForm({
        title: detail.title,
        shortDescription: detail.shortDescription ?? "",
        longDescriptionMarkdown: detail.longDescriptionMarkdown ?? "",
        longDescriptionHtml: detail.longDescriptionHtml ?? "",
        audience: detail.audience,
        deliveryMode: detail.deliveryMode,
      });
      setDescriptionTab(detail.longDescriptionMarkdown ? "markdown" : "preview");
      openModal();
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setModalBusy(false);
    }
  };

  const validateCourseForm = () => {
    if (!form.title.trim()) {
      setFormError("Veuillez renseigner un titre.");
      return false;
    }
    if (!form.audience) {
      setFormError("Choisissez une audience.");
      return false;
    }
    if (!form.deliveryMode) {
      setFormError("Choisissez un mode de diffusion.");
      return false;
    }
    setFormError(null);
    return true;
  };

  const submitCourse = async () => {
    if (!validateCourseForm()) return;
    setModalBusy(true);
    try {
      const payload = {
        title: form.title.trim(),
        shortDescription: form.shortDescription?.trim() || null,
        longDescriptionMarkdown: form.longDescriptionMarkdown?.trim() || null,
        longDescriptionHtml: form.longDescriptionHtml?.trim() || null,
        audience: form.audience,
        deliveryMode: form.deliveryMode,
      };

      if (editing) {
        await callApi(`/_api/admin/courses/${editing.id}`, {
          method: "PUT",
          body: JSON.stringify(payload),
        });
        setFeedback({ type: "success", text: "Cours mis à jour." });
      } else {
        await callApi("/_api/admin/courses", {
          method: "POST",
          body: JSON.stringify(payload),
        });
        setFeedback({ type: "success", text: "Cours créé." });
      }

      closeModal();
      resetForm();
      await loadCourses();
    } catch (error) {
      setFormError((error as Error).message);
    } finally {
      setModalBusy(false);
    }
  };

  const confirmDelete = (course: CourseAdminListItem) => {
    setDeleteTarget(course);
    openDelete();
  };

  const performDelete = async () => {
    if (!deleteTarget) return;
    setDeleteBusy(true);
    try {
      await callApi(`/_api/admin/courses/${deleteTarget.id}`, { method: "DELETE" });
      setFeedback({ type: "success", text: "Cours supprimé." });
      await loadCourses();
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setDeleteBusy(false);
      setDeleteTarget(null);
      closeDelete();
    }
  };

  const handleDeleteModalClose = () => {
    if (deleteBusy) return;
    closeDelete();
    setDeleteTarget(null);
  };

  const handleCloseModal = () => {
    if (modalBusy) return;
    closeModal();
    resetForm();
  };
  const summaryItems = React.useMemo(
    () => [
      {
        label: "Cours référencés",
        value: courses.length.toString(),
        description: "Supports disponibles",
      },
      {
        label: "Audiences couvertes",
        value: new Set(courses.map((c) => c.audience)).size.toString(),
        description: "Segments actifs",
      },
      {
        label: "Modalités proposées",
        value: new Set(courses.map((c) => c.deliveryMode)).size.toString(),
        description: "Formats de diffusion",
      },
    ],
    [courses]
  );

  return (
    <>
      <Stack gap="lg">
        <Paper radius="md" shadow="sm" p="lg">
          <Stack gap="lg">
            <Stack gap={4}>
              <Title order={4}>Catalogue des cours</Title>
              <Text size="sm" c="dimmed">
                Créez ou mettez à jour les contenus disponibles pour les équipes formation et sales.
              </Text>
            </Stack>

            <SimpleGrid cols={{ base: 1, sm: 3 }}>
              {summaryItems.map((item) => (
                <Paper key={item.label} withBorder radius="md" shadow="xs" p="md">
                  <Text size="xs" c="dimmed" fw={600} tt="uppercase">
                    {item.label}
                  </Text>
                  <Text fz={26} fw={700}>
                    {item.value}
                  </Text>
                  <Text size="xs" c="dimmed">
                    {item.description}
                  </Text>
                </Paper>
              ))}
            </SimpleGrid>
          </Stack>
        </Paper>

        {feedback && (
          <Alert color={feedback.type === "error" ? "red" : "green"}>{feedback.text}</Alert>
        )}

        <Paper withBorder radius="md" shadow="sm" p="lg" pos="relative">
          <LoadingOverlay visible={loading} />
          <Group justify="space-between" mb="md">
            <div>
              <Text fw={600}>Liste des cours</Text>
              <Text size="xs" c="dimmed">
                {courses.length} résultats
              </Text>
            </div>
            <Button leftSection={<IconPlus size={16} />} onClick={handleCreate}>
              Nouveau cours
            </Button>
          </Group>

          <AdminDataTable minWidth={720}>
            <Table
              miw={720}
              striped="odd"
              highlightOnHover
              withColumnBorders
              withRowBorders
              horizontalSpacing="md"
              verticalSpacing="sm"
              stickyHeader
            >
              <Table.Thead>
                <Table.Tr>
                  <Table.Th>Titre</Table.Th>
                  <Table.Th>Audience</Table.Th>
                  <Table.Th>Mode</Table.Th>
                  <Table.Th style={{ width: 140 }}>Actions</Table.Th>
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>
                {courses.length === 0 && (
                  <Table.Tr>
                    <Table.Td colSpan={4}>
                      <Text c="dimmed">Aucun cours pour le moment.</Text>
                    </Table.Td>
                  </Table.Tr>
                )}
                {courses.map((course) => {
                  const audience = getAudienceMeta(course.audience);
                  const mode = getModeMeta(course.deliveryMode);
                  return (
                    <Table.Tr key={course.id}>
                      <Table.Td>
                        <Text fw={600}>{course.title}</Text>
                      </Table.Td>
                      <Table.Td>
                        <Badge variant="light" color={audience.color}>
                          {audience.label}
                        </Badge>
                      </Table.Td>
                      <Table.Td>
                        <Badge variant="light" color={mode.color}>
                          {mode.label}
                        </Badge>
                      </Table.Td>
                      <Table.Td>
                        <Group gap="xs" justify="flex-start">
                          <Tooltip label="Modifier">
                            <ActionIcon
                              variant="subtle"
                              color="blue"
                              aria-label="Modifier"
                              onClick={() => void handleEdit(course.id)}
                            >
                              <IconEdit size={16} />
                            </ActionIcon>
                          </Tooltip>
                          <Tooltip label="Supprimer">
                            <ActionIcon
                              variant="subtle"
                              color="red"
                              aria-label="Supprimer"
                              onClick={() => confirmDelete(course)}
                            >
                              <IconTrash size={16} />
                            </ActionIcon>
                          </Tooltip>
                        </Group>
                      </Table.Td>
                    </Table.Tr>
                  );
                })}
              </Table.Tbody>
            </Table>
          </AdminDataTable>
        </Paper>
      </Stack>

      <Modal
        opened={modalOpened}
        onClose={handleCloseModal}
        title={editing ? "Modifier le cours" : "Nouveau cours"}
        size="lg"
        centered
      >
        <Stack gap="md">
          {formError && <Alert color="red">{formError}</Alert>}
          <SimpleGrid cols={{ base: 1, sm: 2 }}>
            <TextInput
              label="Titre"
              placeholder="Nom du cours"
              value={form.title}
              onChange={(event) => setForm((prev) => ({ ...prev, title: event.currentTarget.value }))}
              required
            />
            <Select
              label="Audience"
              placeholder="Sélectionnez"
              data={audienceOptions}
              value={form.audience}
              onChange={(value) => setForm((prev) => ({ ...prev, audience: value ?? "" }))}
              required
            />
          </SimpleGrid>
          <Select
            label="Mode de diffusion"
            placeholder="Sélectionnez"
            data={modeOptions}
            value={form.deliveryMode}
            onChange={(value) => setForm((prev) => ({ ...prev, deliveryMode: value ?? "" }))}
            required
          />
          <TextInput
            label="Description courte"
            value={form.shortDescription}
            onChange={(event) =>
              setForm((prev) => ({ ...prev, shortDescription: event.currentTarget.value }))
            }
          />
          <Tabs
            value={descriptionTab}
            onChange={(value) => setDescriptionTab((value as "markdown" | "preview") ?? "markdown")}
            keepMounted={false}
          >
            <Tabs.List mb="xs">
              <Tabs.Tab value="markdown">Markdown</Tabs.Tab>
              <Tabs.Tab value="preview">Preview</Tabs.Tab>
            </Tabs.List>
            <Tabs.Panel value="markdown">
              <Textarea
                label="Description longue (Markdown)"
                description="Préférez ce champ : il sera converti automatiquement en HTML."
                minRows={6}
                value={form.longDescriptionMarkdown}
                onChange={(event) =>
                  setForm((prev) => ({
                    ...prev,
                    longDescriptionMarkdown: event.currentTarget.value,
                  }))
                }
              />
            </Tabs.Panel>
            <Tabs.Panel value="preview">
              <Text size="sm" fw={500}>
                Aperçu HTML
              </Text>
              <Paper
                withBorder
                radius="sm"
                p="sm"
                mt={4}
                style={{
                  minHeight: 80,
                  backgroundColor: colorScheme === "dark" ? theme.colors.dark[6] : theme.colors.gray[0],
                }}
              >
                {markdownPreviewHtml ? (
                  <div dangerouslySetInnerHTML={{ __html: markdownPreviewHtml }} />
                ) : (
                  <Text size="sm" c="dimmed">
                    Saisissez du Markdown pour afficher un aperçu en direct.
                  </Text>
                )}
              </Paper>
            </Tabs.Panel>
          </Tabs>
          <Textarea
            label="Description longue (HTML - legacy)"
            description="Optionnel : utilisez uniquement si vous devez saisir du HTML existant."
            minRows={4}
            value={form.longDescriptionHtml}
            onChange={(event) =>
              setForm((prev) => ({ ...prev, longDescriptionHtml: event.currentTarget.value }))
            }
          />
          <Divider />
          <Group justify="flex-end">
            <Button variant="light" onClick={handleCloseModal} disabled={modalBusy}>
              Annuler
            </Button>
            <Button onClick={() => void submitCourse()} loading={modalBusy}>
              {editing ? "Mettre à jour" : "Créer"}
            </Button>
          </Group>
        </Stack>
      </Modal>

      <Modal
        opened={deleteOpened}
        onClose={handleDeleteModalClose}
        title="Confirmer la suppression"
        centered
      >
        <Text size="sm" mb="md">
          Confirmez-vous la suppression du cours "{deleteTarget?.title}" ?
        </Text>
        <Group justify="flex-end">
          <Button variant="light" onClick={handleDeleteModalClose} disabled={deleteBusy}>
            Annuler
          </Button>
          <Button color="red" onClick={() => void performDelete()} loading={deleteBusy}>
            Supprimer
          </Button>
        </Group>
      </Modal>
    </>
  );
};
const TrainersTab: React.FC = () => {
  const [trainers, setTrainers] = React.useState<TrainerAdminListItem[]>([]);
  const [loading, setLoading] = React.useState(false);
  const [feedback, setFeedback] = React.useState<Feedback>(null);
  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [deleteOpened, { open: openDelete, close: closeDelete }] = useDisclosure(false);
  const [modalBusy, setModalBusy] = React.useState(false);
  const [deleteBusy, setDeleteBusy] = React.useState(false);
  const [editing, setEditing] = React.useState<TrainerAdminDetail | null>(null);
  const [deleteTarget, setDeleteTarget] = React.useState<TrainerAdminListItem | null>(null);
  const [formError, setFormError] = React.useState<string | null>(null);
  const [form, setForm] = React.useState({ firstName: "", lastName: "", email: "" });
  const callApi = useAdminApi();
  const { requireLogin } = useAdminAuth();

  const resetForm = () => {
    setForm({ firstName: "", lastName: "", email: "" });
    setFormError(null);
    setEditing(null);
  };

  const loadTrainers = React.useCallback(async () => {
    setLoading(true);
    setFeedback(null);
    try {
      const data = await callApi<TrainerAdminListItem[]>("/_api/admin/trainers");
      setTrainers(data);
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setLoading(false);
    }
  }, [callApi]);

  React.useEffect(() => {
    if (requireLogin) {
      setLoading(false);
      return;
    }
    void loadTrainers();
  }, [loadTrainers, requireLogin]);

  const handleCreate = () => {
    resetForm();
    openModal();
  };

  const handleEdit = async (id: number) => {
    setModalBusy(true);
    try {
      const detail = await callApi<TrainerAdminDetail>(`/_api/admin/trainers/${id}`);
      setEditing(detail);
      setForm({ firstName: detail.firstName, lastName: detail.lastName, email: detail.email });
      openModal();
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setModalBusy(false);
    }
  };

  const validateTrainerForm = () => {
    if (!form.firstName.trim() || !form.lastName.trim()) {
      setFormError("Veuillez renseigner un prénom et un nom.");
      return false;
    }
    if (!form.email.trim()) {
      setFormError("Veuillez renseigner une adresse e-mail.");
      return false;
    }
    if (!form.email.includes("@")) {
      setFormError("L'email est invalide.");
      return false;
    }
    setFormError(null);
    return true;
  };

  const submitTrainer = async () => {
    if (!validateTrainerForm()) return;
    setModalBusy(true);
    try {
      const payload = {
        firstName: form.firstName.trim(),
        lastName: form.lastName.trim(),
        email: form.email.trim(),
      };
      if (editing) {
        await callApi(`/_api/admin/trainers/${editing.id}`, {
          method: "PUT",
          body: JSON.stringify(payload),
        });
        setFeedback({ type: "success", text: "Formateur mis à jour." });
      } else {
        await callApi("/_api/admin/trainers", {
          method: "POST",
          body: JSON.stringify(payload),
        });
        setFeedback({ type: "success", text: "Formateur créé." });
      }
      closeModal();
      resetForm();
      await loadTrainers();
    } catch (error) {
      setFormError((error as Error).message);
    } finally {
      setModalBusy(false);
    }
  };

  const confirmDelete = (trainer: TrainerAdminListItem) => {
    setDeleteTarget(trainer);
    openDelete();
  };

  const performDelete = async () => {
    if (!deleteTarget) return;
    setDeleteBusy(true);
    try {
      await callApi(`/_api/admin/trainers/${deleteTarget.id}`, { method: "DELETE" });
      setFeedback({ type: "success", text: "Formateur supprimé." });
      await loadTrainers();
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setDeleteBusy(false);
      setDeleteTarget(null);
      closeDelete();
    }
  };

  const handleModalClose = () => {
    if (modalBusy) return;
    closeModal();
    resetForm();
  };

  const handleDeleteModalClose = () => {
    if (deleteBusy) return;
    closeDelete();
    setDeleteTarget(null);
  };
  const summaryItems = React.useMemo(
    () => [
      {
        label: "Formateurs en base",
        value: trainers.length.toString(),
        description: "Profils disponibles",
      },
      {
        label: "Contacts valides",
        value: trainers.filter((trainer) => Boolean(trainer.email)).length.toString(),
        description: "Adresses e-mail",
      },
      {
        label: "Initiales uniques",
        value: new Set(trainers.map((trainer) => trainer.lastName?.[0]?.toUpperCase() ?? "")).size.toString(),
        description: "Diversité des profils",
      },
    ],
    [trainers]
  );

  return (
    <>
      <Stack gap="lg">
        <Paper radius="md" shadow="sm" p="lg">
          <Stack gap="lg">
            <Stack gap={4}>
              <Title order={4}>Formateurs</Title>
              <Text size="sm" c="dimmed">
                Maintenez la liste des intervenants et leurs coordonnées de contact.
              </Text>
            </Stack>

            <SimpleGrid cols={{ base: 1, sm: 3 }}>
              {summaryItems.map((item) => (
                <Paper key={item.label} withBorder radius="md" shadow="xs" p="md">
                  <Text size="xs" c="dimmed" fw={600} tt="uppercase">
                    {item.label}
                  </Text>
                  <Text fz={26} fw={700}>
                    {item.value}
                  </Text>
                  <Text size="xs" c="dimmed">
                    {item.description}
                  </Text>
                </Paper>
              ))}
            </SimpleGrid>
          </Stack>
        </Paper>


        {feedback && (
          <Alert color={feedback.type === "error" ? "red" : "green"}>{feedback.text}</Alert>
        )}

        <Paper withBorder radius="md" shadow="sm" p="lg" pos="relative">
          <LoadingOverlay visible={loading} />
          <Group justify="space-between" mb="md">
            <div>
              <Text fw={600}>Équipe intervenante</Text>
              <Text size="xs" c="dimmed">
                {trainers.length} profils
              </Text>
            </div>
            <Button leftSection={<IconPlus size={16} />} onClick={handleCreate}>
              Nouveau formateur
            </Button>
          </Group>


          <AdminDataTable minWidth={600}>
            <Table
              miw={600}
              striped="odd"
              highlightOnHover
              withColumnBorders
              withRowBorders
              horizontalSpacing="md"
              verticalSpacing="sm"
              stickyHeader
            >
              <Table.Thead>
                <Table.Tr>
                  <Table.Th>Identité</Table.Th>
                  <Table.Th>Email</Table.Th>
                  <Table.Th style={{ width: 140 }}>Actions</Table.Th>
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>
                {trainers.length === 0 && (
                  <Table.Tr>
                    <Table.Td colSpan={3}>
                      <Text c="dimmed">Aucun formateur enregistré.</Text>
                    </Table.Td>
                  </Table.Tr>
                )}
                {trainers.map((trainer) => (
                  <Table.Tr key={trainer.id}>
                    <Table.Td>
                      <Text fw={600}>
                        {trainer.firstName} {trainer.lastName}
                      </Text>
                    </Table.Td>
                    <Table.Td>
                      <Text size="sm">{trainer.email}</Text>
                    </Table.Td>
                    <Table.Td>
                      <Group gap="xs">
                        <Tooltip label="Modifier">
                          <ActionIcon
                            variant="subtle"
                            color="blue"
                            aria-label="Modifier"
                            onClick={() => void handleEdit(trainer.id)}
                          >
                            <IconEdit size={16} />
                          </ActionIcon>
                        </Tooltip>
                        <Tooltip label="Supprimer">
                          <ActionIcon
                            variant="subtle"
                            color="red"
                            aria-label="Supprimer"
                            onClick={() => confirmDelete(trainer)}
                          >
                            <IconTrash size={16} />
                          </ActionIcon>
                        </Tooltip>
                      </Group>
                    </Table.Td>
                  </Table.Tr>
                ))}
              </Table.Tbody>
            </Table>
          </AdminDataTable>

        </Paper>
      </Stack>

      <Modal
        opened={modalOpened}
        onClose={handleModalClose}
        title={editing ? "Modifier le formateur" : "Nouveau formateur"}
        centered
      >
        <Stack gap="md">
          {formError && <Alert color="red">{formError}</Alert>}
          <SimpleGrid cols={{ base: 1, sm: 2 }}>
            <TextInput
              label="Prénom"
              value={form.firstName}
              onChange={(event) =>
                setForm((prev) => ({ ...prev, firstName: event.currentTarget.value }))
              }
              required
            />
            <TextInput
              label="Nom"
              value={form.lastName}
              onChange={(event) =>
                setForm((prev) => ({ ...prev, lastName: event.currentTarget.value }))
              }
              required
            />
          </SimpleGrid>
          <TextInput
            label="Email"
            type="email"
            value={form.email}
            onChange={(event) => setForm((prev) => ({ ...prev, email: event.currentTarget.value }))}
            required
          />
          <Divider />
          <Group justify="flex-end">
            <Button variant="light" onClick={handleModalClose} disabled={modalBusy}>
              Annuler
            </Button>
            <Button onClick={() => void submitTrainer()} loading={modalBusy}>
              {editing ? "Mettre à jour" : "Créer"}
            </Button>
          </Group>
        </Stack>
      </Modal>

      <Modal
        opened={deleteOpened}
        onClose={handleDeleteModalClose}
        title="Supprimer le formateur"
        centered
      >
        <Text size="sm" mb="md">
          Supprimer {deleteTarget?.firstName} {deleteTarget?.lastName} ?
        </Text>
        <Group justify="flex-end">
          <Button variant="light" onClick={handleDeleteModalClose} disabled={deleteBusy}>
            Annuler
          </Button>
          <Button color="red" onClick={() => void performDelete()} loading={deleteBusy}>
            Supprimer
          </Button>
        </Group>
      </Modal>
    </>
  );
};
const SessionsTab: React.FC = () => {
  const [sessions, setSessions] = React.useState<SessionAdminListItem[]>([]);
  const [courses, setCourses] = React.useState<CourseAdminListItem[]>([]);
  const [trainers, setTrainers] = React.useState<TrainerAdminListItem[]>([]);
  const [loading, setLoading] = React.useState(false);
  const [feedback, setFeedback] = React.useState<Feedback>(null);
  const [modalOpened, { open: openModal, close: closeModal }] = useDisclosure(false);
  const [deleteOpened, { open: openDelete, close: closeDelete }] = useDisclosure(false);
  const [modalBusy, setModalBusy] = React.useState(false);
  const [deleteBusy, setDeleteBusy] = React.useState(false);
  const [editing, setEditing] = React.useState<SessionAdminDetail | null>(null);
  const [deleteTarget, setDeleteTarget] = React.useState<SessionAdminListItem | null>(null);
  const [formError, setFormError] = React.useState<string | null>(null);
  const [form, setForm] = React.useState({
    courseId: "",
    trainerId: null as string | null,
    startDate: "",
    durationHours: 1,
    deliveryMode: "",
    seatsTotal: 0,
    seatsTaken: 0,
  });
  const callApi = useAdminApi();
  const { requireLogin } = useAdminAuth();

  const loadAll = React.useCallback(async () => {
    setLoading(true);
    setFeedback(null);
    try {
      const [sessionData, courseData, trainerData] = await Promise.all([
        callApi<SessionAdminListItem[]>("/_api/admin/sessions"),
        callApi<CourseAdminListItem[]>("/_api/admin/courses"),
        callApi<TrainerAdminListItem[]>("/_api/admin/trainers"),
      ]);
      setSessions(sessionData);
      setCourses(courseData);
      setTrainers(trainerData);
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setLoading(false);
    }
  }, [callApi]);

  React.useEffect(() => {
    if (requireLogin) {
      setLoading(false);
      return;
    }
    void loadAll();
  }, [loadAll, requireLogin]);

  const formatDateTime = (value: string) =>
    new Date(value).toLocaleString("fr-FR", { dateStyle: "medium", timeStyle: "short" });

  const toInputValue = (iso: string) => {
    if (!iso) return "";
    const date = new Date(iso);
    const pad = (v: number) => v.toString().padStart(2, "0");
    return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(
      date.getHours()
    )}:${pad(date.getMinutes())}`;
  };

  const startCreate = () => {
    setEditing(null);
    setForm({
      courseId: "",
      trainerId: null,
      startDate: "",
      durationHours: 1,
      deliveryMode: "",
      seatsTotal: 0,
      seatsTaken: 0,
    });
    setFormError(null);
    openModal();
  };

  const handleEdit = async (id: number) => {
    setModalBusy(true);
    try {
      const detail = await callApi<SessionAdminDetail>(`/_api/admin/sessions/${id}`);
      setEditing(detail);
      setForm({
        courseId: detail.courseId.toString(),
        trainerId: detail.trainerId ? detail.trainerId.toString() : null,
        startDate: toInputValue(detail.startDate),
        durationHours: detail.durationHours,
        deliveryMode: detail.deliveryMode,
        seatsTotal: detail.seatsTotal,
        seatsTaken: detail.seatsTaken,
      });
      setFormError(null);
      openModal();
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setModalBusy(false);
    }
  };

  const validateSessionForm = () => {
    if (!form.courseId) {
      setFormError("Veuillez sélectionner un cours.");
      return false;
    }
    if (!form.startDate) {
      setFormError("Veuillez sélectionner une date de début.");
      return false;
    }
    if (!form.deliveryMode) {
      setFormError("Veuillez sélectionner un mode de diffusion.");
      return false;
    }
    if (form.durationHours <= 0) {
      setFormError("La durée doit être positive.");
      return false;
    }
    if (form.seatsTotal < 0) {
      setFormError("Le nombre de places doit être positif.");
      return false;
    }
    if (editing && (form.seatsTaken < 0 || form.seatsTaken > form.seatsTotal)) {
      setFormError("Les places réservées doivent être comprises entre 0 et le total.");
      return false;
    }
    setFormError(null);
    return true;
  };

  const submitSession = async () => {
    if (!validateSessionForm()) return;
    setModalBusy(true);
    try {
      const payload = {
        courseId: Number(form.courseId),
        trainerId: form.trainerId ? Number(form.trainerId) : null,
        startDate: new Date(form.startDate).toISOString(),
        durationHours: form.durationHours,
        deliveryMode: form.deliveryMode,
        seatsTotal: form.seatsTotal,
        ...(editing ? { seatsTaken: form.seatsTaken } : {}),
      };

      if (editing) {
        await callApi(`/_api/admin/sessions/${editing.id}`, {
          method: "PUT",
          body: JSON.stringify(payload),
        });
        setFeedback({ type: "success", text: "Session mise à jour." });
      } else {
        await callApi("/_api/admin/sessions", {
          method: "POST",
          body: JSON.stringify(payload),
        });
        setFeedback({ type: "success", text: "Session créée." });
      }
      closeModal();
      setEditing(null);
      await loadAll();
    } catch (error) {
      setFormError((error as Error).message);
    } finally {
      setModalBusy(false);
    }
  };

  const confirmDelete = (session: SessionAdminListItem) => {
    setDeleteTarget(session);
    openDelete();
  };

  const performDelete = async () => {
    if (!deleteTarget) return;
    setDeleteBusy(true);
    try {
      await callApi(`/_api/admin/sessions/${deleteTarget.id}`, { method: "DELETE" });
      setFeedback({ type: "success", text: "Session supprimée." });
      await loadAll();
    } catch (error) {
      setFeedback({ type: "error", text: (error as Error).message });
    } finally {
      setDeleteBusy(false);
      setDeleteTarget(null);
      closeDelete();
    }
  };

  const handleCloseModal = () => {
    if (modalBusy) return;
    closeModal();
    setEditing(null);
    setFormError(null);
  };

  const handleDeleteModalClose = () => {
    if (deleteBusy) return;
    closeDelete();
    setDeleteTarget(null);
  };
  const summaryItems = React.useMemo(
    () => [
      {
        label: "Sessions planifiées",
        value: sessions.length.toString(),
        description: "Événements à venir",
      },
      {
        label: "Cours couverts",
        value: new Set(sessions.map((s) => s.courseId)).size.toString(),
        description: "Thèmes différents",
      },
      {
        label: "Formateurs impliqués",
        value: new Set(sessions.map((s) => s.trainerId ?? "none")).size.toString(),
        description: "Intervenants associés",
      },
    ],
    [sessions]
  );
  return (
    <>
      <Stack gap="lg">
        <Paper radius="md" shadow="sm" p="lg">
          <Stack gap="lg">
            <Stack gap={4}>
              <Title order={4}>Sessions</Title>
              <Text size="sm" c="dimmed">
                Planifiez les prochaines sessions et ajustez les capacités.
              </Text>
            </Stack>

            <SimpleGrid cols={{ base: 1, sm: 3 }}>
              {summaryItems.map((item) => (
                <Paper key={item.label} withBorder radius="md" shadow="xs" p="md">
                  <Text size="xs" c="dimmed" fw={600} tt="uppercase">
                    {item.label}
                  </Text>
                  <Text fz={26} fw={700}>
                    {item.value}
                  </Text>
                  <Text size="xs" c="dimmed">
                    {item.description}
                  </Text>
                </Paper>
              ))}
            </SimpleGrid>
          </Stack>
        </Paper>


        {feedback && (
          <Alert color={feedback.type === "error" ? "red" : "green"}>{feedback.text}</Alert>
        )}

        <Paper withBorder radius="md" shadow="sm" p="lg" pos="relative">
          <LoadingOverlay visible={loading} />
          <Group justify="space-between" mb="md">
            <div>
              <Text fw={600}>Calendrier des sessions</Text>
              <Text size="xs" c="dimmed">
                {sessions.length} programmations
              </Text>
            </div>
            <Button leftSection={<IconPlus size={16} />} onClick={startCreate}>
              Nouvelle session
            </Button>
          </Group>


          <AdminDataTable minWidth={760}>
            <Table
              miw={760}
              striped="odd"
              highlightOnHover
              withColumnBorders
              withRowBorders
              horizontalSpacing="md"
              verticalSpacing="sm"
              stickyHeader
            >
              <Table.Thead>
                <Table.Tr>
                  <Table.Th>Cours</Table.Th>
                  <Table.Th>Formateur</Table.Th>
                  <Table.Th>Début</Table.Th>
                  <Table.Th>Mode</Table.Th>
                  <Table.Th>Places</Table.Th>
                  <Table.Th style={{ width: 140 }}>Actions</Table.Th>
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>
                {sessions.length === 0 && (
                  <Table.Tr>
                    <Table.Td colSpan={6}>
                      <Text c="dimmed">Aucune session programmée.</Text>
                    </Table.Td>
                  </Table.Tr>
                )}
                {sessions.map((session) => {
                  const mode = getModeMeta(session.deliveryMode);
                  const seatsLeft = session.seatsTotal - session.seatsTaken;
                  const seatColor = seatsLeft <= 0 ? "red" : seatsLeft <= 3 ? "orange" : "green";
                  return (
                    <Table.Tr key={session.id}>
                      <Table.Td>
                        <Text fw={600}>{session.courseTitle}</Text>
                      </Table.Td>
                      <Table.Td>
                        <Text size="sm">{session.trainerName ?? "Non assigné"}</Text>
                      </Table.Td>
                      <Table.Td>
                        <Text size="sm">{formatDateTime(session.startDate)}</Text>
                      </Table.Td>
                      <Table.Td>
                        <Badge variant="light" color={mode.color}>
                          {mode.label}
                        </Badge>
                      </Table.Td>
                      <Table.Td>
                        <Stack gap={2}>
                          <Text size="sm">
                            {session.seatsTaken}/{session.seatsTotal}
                          </Text>
                          <Badge color={seatColor} variant="light">
                            {seatsLeft} libres
                          </Badge>
                        </Stack>
                      </Table.Td>
                      <Table.Td>
                        <Group gap="xs">
                          <Tooltip label="Modifier">
                            <ActionIcon
                              variant="subtle"
                              color="blue"
                              aria-label="Modifier"
                              onClick={() => void handleEdit(session.id)}
                            >
                              <IconEdit size={16} />
                            </ActionIcon>
                          </Tooltip>
                          <Tooltip label="Supprimer">
                            <ActionIcon
                              variant="subtle"
                              color="red"
                              aria-label="Supprimer"
                              onClick={() => confirmDelete(session)}
                            >
                              <IconTrash size={16} />
                            </ActionIcon>
                          </Tooltip>
                        </Group>
                      </Table.Td>
                    </Table.Tr>
                  );
                })}
              </Table.Tbody>
            </Table>
          </AdminDataTable>

        </Paper>
      </Stack>

      <Modal
        opened={modalOpened}
        onClose={handleCloseModal}
        title={editing ? "Modifier la session" : "Nouvelle session"}
        size="lg"
        centered
      >
        <Stack gap="md">
          {formError && <Alert color="red">{formError}</Alert>}
          <Select
            label="Cours"
            placeholder="Sélectionnez"
            data={courses.map((course) => ({ value: course.id.toString(), label: course.title }))}
            value={form.courseId}
            onChange={(value) => setForm((prev) => ({ ...prev, courseId: value ?? "" }))}
            required
          />
          <Select
            label="Formateur"
            placeholder="Aucun"
            data={trainers.map((trainer) => ({
              value: trainer.id.toString(),
              label: `${trainer.firstName} ${trainer.lastName}`,
            }))}
            value={form.trainerId}
            onChange={(value) => setForm((prev) => ({ ...prev, trainerId: value ?? null }))}
            clearable
          />
          <SimpleGrid cols={{ base: 1, sm: 2 }}>
            <TextInput
              type="datetime-local"
              label="Date de début"
              value={form.startDate}
              onChange={(event) => setForm((prev) => ({ ...prev, startDate: event.currentTarget.value }))}
              required
            />
            <Select
              label="Mode"
              data={modeOptions}
              value={form.deliveryMode}
              onChange={(value) => setForm((prev) => ({ ...prev, deliveryMode: value ?? "" }))}
              required
            />
          </SimpleGrid>
          <SimpleGrid cols={{ base: 1, sm: 3 }}>
            <NumberInput
              label="Durée (heures)"
              min={1}
              value={form.durationHours}
              onChange={(value) =>
                setForm((prev) => ({
                  ...prev,
                  durationHours: typeof value === "number" ? value : Number(value ?? 1),
                }))
              }
            />
            <NumberInput
              label="Places totales"
              min={0}
              value={form.seatsTotal}
              onChange={(value) =>
                setForm((prev) => ({
                  ...prev,
                  seatsTotal: typeof value === "number" ? value : Number(value ?? 0),
                }))
              }
            />
            <NumberInput
              label="Places réservées"
              min={0}
              value={form.seatsTaken}
              disabled={!editing}
              onChange={(value) =>
                setForm((prev) => ({
                  ...prev,
                  seatsTaken: typeof value === "number" ? value : Number(value ?? 0),
                }))
              }
            />
          </SimpleGrid>
          <Divider />
          <Group justify="flex-end">
            <Button variant="light" onClick={handleCloseModal} disabled={modalBusy}>
              Annuler
            </Button>
            <Button onClick={() => void submitSession()} loading={modalBusy}>
              {editing ? "Mettre à jour" : "Créer"}
            </Button>
          </Group>
        </Stack>
      </Modal>

      <Modal
        opened={deleteOpened}
        onClose={handleDeleteModalClose}
        title="Supprimer la session"
        centered
      >
        <Text size="sm" mb="md">
          Confirmez-vous la suppression de la session du {deleteTarget && formatDateTime(deleteTarget.startDate)} ?
        </Text>
        <Group justify="flex-end">
          <Button variant="light" onClick={handleDeleteModalClose} disabled={deleteBusy}>
            Annuler
          </Button>
          <Button color="red" onClick={() => void performDelete()} loading={deleteBusy}>
            Supprimer
          </Button>
        </Group>
      </Modal>
    </>
  );
};

const ParticipantsTab: React.FC = () => {
  const [participants, setParticipants] = React.useState<ParticipantAdminListItem[]>([]);
  const [loading, setLoading] = React.useState(false);
  const [error, setError] = React.useState<string | null>(null);
  const [selectedId, setSelectedId] = React.useState<number | null>(null);
  const [detail, setDetail] = React.useState<ParticipantAdminDetail | null>(null);
  const [detailLoading, setDetailLoading] = React.useState(false);
  const [modalError, setModalError] = React.useState<string | null>(null);
  const [noteDraft, setNoteDraft] = React.useState("");
  const [noteSaving, setNoteSaving] = React.useState(false);
  const [detailOpened, { open: openDetailModal, close: closeDetailModal }] = useDisclosure(false);
  const callApi = useAdminApi();
  const { requireLogin } = useAdminAuth();

  const formatDateTime = React.useCallback((value?: string | null) => {
    if (!value) {
      return "—";
    }
    return new Date(value).toLocaleString("fr-FR", {
      dateStyle: "medium",
      timeStyle: "short",
    });
  }, []);

  const loadParticipants = React.useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await callApi<ParticipantAdminListItem[]>("/_api/admin/participants");
      setParticipants(data);
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  }, [callApi]);

  const fetchDetail = React.useCallback(
    async (id: number) => {
      const data = await callApi<ParticipantAdminDetail>(`/_api/admin/participants/${id}`);
      return data;
    },
    [callApi]
  );

  React.useEffect(() => {
    if (requireLogin) {
      setLoading(false);
      return;
    }
    void loadParticipants();
  }, [loadParticipants, requireLogin]);

  const openParticipantDetail = React.useCallback(
    async (id: number) => {
      setSelectedId(id);
      setDetail(null);
      setModalError(null);
      setDetailLoading(true);
      openDetailModal();
      try {
        const participant = await fetchDetail(id);
      setDetail(participant);
      setNoteDraft(participant.adminNote ?? "");
      } catch (err) {
        setModalError((err as Error).message);
      } finally {
        setDetailLoading(false);
      }
    },
    [fetchDetail, openDetailModal]
  );

  const closeParticipantDetail = () => {
    closeDetailModal();
    setSelectedId(null);
    setDetail(null);
    setModalError(null);
    setNoteDraft("");
  };

  const handleSaveNote = async () => {
    if (!selectedId) return;
    const payload = { note: noteDraft.trim() ? noteDraft.trim() : null };
    setNoteSaving(true);
    setModalError(null);
    try {
      await callApi(`/_api/admin/participants/${selectedId}/note`, {
        method: "PUT",
        body: JSON.stringify(payload),
      });
      const updatedAt = new Date().toISOString();
      setDetail((prev) => (prev ? { ...prev, adminNote: payload.note, updatedAt } : prev));
      setParticipants((items) =>
        items.map((item) =>
          item.id === selectedId ? { ...item, adminNote: payload.note ?? null, updatedAt } : item
        )
      );
    } catch (err) {
      setModalError((err as Error).message);
    } finally {
      setNoteSaving(false);
    }
  };

  return (
    <>
      <Stack gap="lg">
        <Paper radius="md" shadow="sm" p="lg" withBorder>
          <Stack gap="xs">
            <Title order={4}>Suivi des participants</Title>
            <Text size="sm" c="dimmed">
              Consultez et annotez les personnes inscrites. Utilisez le lien mailto pour leur écrire directement.
            </Text>
          </Stack>
        </Paper>

        <Paper withBorder radius="md" shadow="sm" p="lg" pos="relative">
          <LoadingOverlay visible={loading} />
          <Group justify="space-between" mb="md">
            <div>
              <Text fw={600}>Inscriptions confirmées</Text>
              <Text size="xs" c="dimmed">
                {participants.length} participant{participants.length > 1 ? "s" : ""}
              </Text>
            </div>
            <Button
              variant="light"
              leftSection={<IconRefresh size={16} />}
              onClick={() => void loadParticipants()}
              disabled={loading}
            >
              Rafraîchir
            </Button>
          </Group>
          {error && (
            <Alert color="red" mb="md">
              {error}
            </Alert>
          )}
          <AdminDataTable minWidth={720}>
            <Table
              miw={720}
              striped="odd"
              highlightOnHover
              withColumnBorders
              withRowBorders
              horizontalSpacing="md"
              verticalSpacing="sm"
              stickyHeader
            >
              <Table.Thead>
                <Table.Tr>
                  <Table.Th>Participant</Table.Th>
                  <Table.Th>Entreprise</Table.Th>
                  <Table.Th>Inscriptions</Table.Th>
                  <Table.Th style={{ width: 120 }}>Actions</Table.Th>
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>
                {participants.length === 0 && (
                  <Table.Tr>
                    <Table.Td colSpan={5}>
                      <Text c="dimmed">Aucun participant enregistré pour le moment.</Text>
                    </Table.Td>
                  </Table.Tr>
                )}
                {participants.map((participant) => (
                  <Table.Tr key={participant.id}>
                    <Table.Td>
                      <Text fw={600}>
                        {participant.firstName} {participant.lastName}
                      </Text>
                      <Text size="xs" c="dimmed">
                        {participant.email}
                      </Text>
                    </Table.Td>
                    <Table.Td>
                      <Text size="sm">{participant.companyName?.trim() || "—"}</Text>
                    </Table.Td>
                    <Table.Td>
                      <Text size="sm">{participant.enrollmentCount}</Text>
                      {participant.lastSessionTitle && (
                        <Text size="xs" c="dimmed">
                          {participant.lastSessionTitle}
                        </Text>
                      )}
                    </Table.Td>
                    <Table.Td>
                      <Group gap="xs" justify="flex-start">
                        <Button
                          size="xs"
                          variant="light"
                          onClick={() => void openParticipantDetail(participant.id)}
                        >
                          Détails
                        </Button>
                        <Button
                          size="xs"
                          variant="subtle"
                          component="a"
                          href={`mailto:${participant.email}`}
                          target="_blank"
                          rel="noreferrer"
                        >
                          Email
                        </Button>
                      </Group>
                    </Table.Td>
                  </Table.Tr>
                ))}
              </Table.Tbody>
            </Table>
          </AdminDataTable>
        </Paper>
      </Stack>

      <Modal opened={detailOpened} onClose={closeParticipantDetail} title="Fiche participant" size="lg" centered>
        <Box pos="relative">
          <LoadingOverlay visible={detailLoading} />
          <Stack gap="md">
            {modalError && <Alert color="red">{modalError}</Alert>}
            {detail && (
              <>
                <Group justify="space-between" align="flex-start">
                  <div>
                    <Title order={4}>
                      {detail.firstName} {detail.lastName}
                    </Title>
                    <Text size="sm" c="dimmed">
                      {detail.companyName?.trim() || "Entreprise non précisée"}
                    </Text>
                  </div>
                  <Group gap="xs">
                    <Button
                      variant="light"
                      component="a"
                      href={`mailto:${detail.email}`}
                      target="_blank"
                      rel="noreferrer"
                    >
                      Contacter
                    </Button>
                    <Button variant="subtle" onClick={closeParticipantDetail}>
                      Fermer
                    </Button>
                  </Group>
                </Group>

                <SimpleGrid cols={{ base: 1, sm: 2 }}>
                  <Paper p="sm" withBorder>
                    <Text size="xs" c="dimmed">
                      Inscriptions
                    </Text>
                    <Text fw={600}>{detail.enrollmentCount}</Text>
                    <Text size="xs" c="dimmed">
                      Dernière : {detail.lastSessionTitle ?? "—"}
                    </Text>
                  </Paper>
                  <Paper p="sm" withBorder>
                    <Text size="xs" c="dimmed">
                      Créé le
                    </Text>
                    <Text fw={600}>{formatDateTime(detail.createdAt)}</Text>
                    <Text size="xs" c="dimmed">
                      Dernière mise à jour : {formatDateTime(detail.updatedAt)}
                    </Text>
                  </Paper>
                </SimpleGrid>

                <Stack gap="xs">
                  <Text fw={500}>Remarque interne</Text>
                  <Textarea
                    minRows={3}
                    value={noteDraft}
                    onChange={(event) => setNoteDraft(event.currentTarget.value)}
                    placeholder="Ajoutez un commentaire interne visible par l'équipe."
                  />
                  <Group justify="flex-end">
                    <Button variant="light" onClick={() => setNoteDraft(detail.adminNote ?? "")}>
                      Réinitialiser
                    </Button>
                    <Button onClick={() => void handleSaveNote()} loading={noteSaving}>
                      Enregistrer
                    </Button>
                  </Group>
                </Stack>

                <Stack gap="sm">
                  <Text fw={500}>Historique des sessions</Text>
                  <AdminDataTable minWidth={500}>
                    <Table
                      miw={500}
                      striped="odd"
                      highlightOnHover
                      horizontalSpacing="md"
                      verticalSpacing="sm"
                    >
                      <Table.Thead>
                        <Table.Tr>
                          <Table.Th>Session</Table.Th>
                          <Table.Th>Date</Table.Th>
                          <Table.Th>Mode</Table.Th>
                        </Table.Tr>
                      </Table.Thead>
                      <Table.Tbody>
                        {detail.enrollments.length === 0 && (
                          <Table.Tr>
                            <Table.Td colSpan={3}>
                              <Text c="dimmed">Aucune session suivie pour le moment.</Text>
                            </Table.Td>
                          </Table.Tr>
                        )}
                        {detail.enrollments.map((enrollment) => {
                          const mode = getModeMeta(enrollment.deliveryMode);
                          return (
                            <Table.Tr key={`${enrollment.sessionId}-${enrollment.startDate}`}>
                              <Table.Td>{enrollment.courseTitle}</Table.Td>
                              <Table.Td>{formatDateTime(enrollment.startDate)}</Table.Td>
                              <Table.Td>
                                <Badge variant="light" color={mode.color}>
                                  {mode.label}
                                </Badge>
                              </Table.Td>
                            </Table.Tr>
                          );
                        })}
                      </Table.Tbody>
                    </Table>
                  </AdminDataTable>
                </Stack>
              </>
            )}
          </Stack>
        </Box>
      </Modal>
    </>
  );
};

const rootElement = document.getElementById("react-app");
if (rootElement) {
  const root = ReactDOM.createRoot(rootElement);
  root.render(<AdminApp />);
}




