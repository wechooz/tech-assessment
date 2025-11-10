import React, { ReactNode, useEffect, useMemo, useRef, useState } from "react";
import ReactDOM from "react-dom/client";
import "@mantine/core/styles.css";
import {
  ActionIcon,
  Alert,
  AppShell,
  Badge,
  Box,
  Button,
  Center,
  Container,
  Divider,
  Drawer,
  Flex,
  Group,
  Kbd,
  LoadingOverlay,
  MantineProvider,
  Modal,
  Pagination,
  Paper,
  rem,
  ScrollArea,
  SegmentedControl,
  Skeleton,
  Stack,
  Table,
  Text,
  TextInput,
  Title,
  Tooltip,
  UnstyledButton,
} from "@mantine/core";
import { useDebouncedValue, useDisclosure, useHotkeys, useLocalStorage } from "@mantine/hooks";

type IconProps = React.ComponentPropsWithoutRef<"svg"> & { size?: number };

function SvgIcon({ size = 16, children, ...rest }: IconProps & { children: React.ReactNode }) {
  return (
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
}

const IconRefresh = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M4 7a8 8 0 0 1 12-3" />
    <path d="M16 4v4h-4" />
    <path d="M20 17a8 8 0 0 1-12 3" />
    <path d="M8 20v-4h4" />
  </SvgIcon>
);

const IconSearch = (props: IconProps) => (
  <SvgIcon {...props}>
    <circle cx="11" cy="11" r="6" />
    <path d="M16 16l5 5" />
  </SvgIcon>
);

const IconX = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M5 5l14 14" />
    <path d="M19 5l-14 14" />
  </SvgIcon>
);

const IconAlertCircle = (props: IconProps) => (
  <SvgIcon {...props}>
    <circle cx="12" cy="12" r="9" />
    <path d="M12 8v5" />
    <path d="M12 16h.01" />
  </SvgIcon>
);

const IconArrowsSort = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M8 4l-3 3 3 3" />
    <path d="M5 7h8" />
    <path d="M16 20l3-3-3-3" />
    <path d="M11 17h8" />
  </SvgIcon>
);

const IconSun = (props: IconProps) => (
  <SvgIcon {...props}>
    <circle cx="12" cy="12" r="4" />
    <path d="M12 2v2" />
    <path d="M12 20v2" />
    <path d="M4.93 4.93l1.41 1.41" />
    <path d="M17.66 17.66l1.41 1.41" />
    <path d="M2 12h2" />
    <path d="M20 12h2" />
    <path d="M4.93 19.07l1.41-1.41" />
    <path d="M17.66 6.34l1.41-1.41" />
  </SvgIcon>
);

const IconMoon = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M21 14.5A8.5 8.5 0 0 1 9.5 3a7 7 0 1 0 11.5 11.5z" />
  </SvgIcon>
);

const IconSettings = (props: IconProps) => (
  <SvgIcon {...props}>
    <circle cx="12" cy="12" r="3" />
    <path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-4 0v-.09a1.65 1.65 0 0 0-1-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1 0-4h.09a1.65 1.65 0 0 0 1.51-1 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z" />
  </SvgIcon>
);

/** ---------------- Types ---------------- **/
type SessionListItemDto = {
  id: number;
  title: string;
  shortDescription?: string | null;
  audience: string;
  startDate: string;
  durationHours: number;
  deliveryMode: string;
  seatsLeft: number;
  trainerName?: string | null;
};

type PagedSessionsResponse = {
  items: SessionListItemDto[];
  total: number;
  page: number;
  pageSize: number;
};

type SessionDetailDto = {
  id: number;
  courseId: number;
  title: string;
  shortDescription?: string | null;
  longDescriptionHtml?: string | null;
  audience: string;
  startDate: string;
  durationHours: number;
  deliveryMode: string;
  seatsTotal: number;
  seatsTaken: number;
  seatsLeft: number;
  trainerId?: number | null;
  trainerFirstName?: string | null;
  trainerLastName?: string | null;
  trainerEmail?: string | null;
};

type SortKey = "startDate" | "title";
type DateRange = [Date | null, Date | null];
type ThemeColorScheme = "light" | "dark";

/** ---------------- Constants ---------------- **/
const dateFormatter = new Intl.DateTimeFormat("fr-FR", {
  dateStyle: "medium",
  timeStyle: "short",
});

const audienceLabel: Record<string, string> = {
  elu: "Elus",
  president: "Presidents",
};

const modeLabel: Record<string, string> = {
  presentiel: "Presentiel",
  distance: "A distance",
};

const audienceOptions = [
  { label: "Tous", value: "all" },
  { label: "Elus", value: "elu" },
  { label: "Presidents", value: "president" },
];

const modeOptions = [
  { label: "Tous", value: "all" },
  { label: "Presentiel", value: "presentiel" },
  { label: "A distance", value: "distance" },
];

const stickyHeaderStyle: React.CSSProperties = {
  position: "sticky",
  top: 0,
  zIndex: 2,
  backgroundColor: "var(--mantine-color-body)",
};

const appTheme = {
  primaryColor: "indigo",
  defaultRadius: "md",
  components: {
    Paper: {
      defaultProps: {
        p: "md",
        shadow: "xs",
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
        striped: true,
      },
    },
  },
} as const;

function toRangeIso(date: Date, boundary: "start" | "end") {
  return new Date(
    Date.UTC(
      date.getFullYear(),
      date.getMonth(),
      date.getDate(),
      boundary === "start" ? 0 : 23,
      boundary === "start" ? 0 : 59,
      boundary === "start" ? 0 : 59,
      boundary === "start" ? 0 : 999
    )
  ).toISOString();
}

function seatColor(seatsLeft: number) {
  if (seatsLeft <= 0) return "red";
  if (seatsLeft <= 5) return "yellow";
  return "teal";
}

function seatLabel(seatsLeft: number) {
  return seatsLeft > 0 ? `${seatsLeft} place${seatsLeft > 1 ? "s" : ""}` : "Complet";
}

function formatAudience(value: string) {
  return audienceLabel[value] ?? value;
}

function formatMode(value: string) {
  return modeLabel[value] ?? value;
}

/** ---------------- Utils ---------------- **/
function buildQuery(base: string, params: Record<string, unknown>) {
  const usp = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value === undefined || value === null || value === "") return;
    usp.set(key, String(value));
  });
  const qs = usp.toString();
  return qs ? `${base}?${qs}` : base;
}

async function fetchJson<T>(url: string, init?: RequestInit): Promise<T> {
  const res = await fetch(url, { ...(init ?? {}), credentials: "include" });
  if (!res.ok) {
    const text = await res.text().catch(() => "");
    throw new Error(`${res.status} ${res.statusText} ${text}`.trim());
  }
  return res.json() as Promise<T>;
}

function sanitizeHtml(input?: string | null): string {
  if (!input) return "";
  const tmp = document.createElement("div");
  tmp.innerHTML = input;
  tmp.querySelectorAll("script, style").forEach((node) => node.remove());

  const allowedTags = new Set(["A", "P", "UL", "OL", "LI", "B", "I", "STRONG", "EM", "BR", "H1", "H2", "H3", "H4"]);
  const allowedAttrs: Record<string, Set<string>> = {
    A: new Set(["href", "title", "target", "rel"]),
  };

  const walker = document.createTreeWalker(tmp, NodeFilter.SHOW_ELEMENT);
  const nodesToRemove: Element[] = [];
  while (walker.nextNode()) {
    const el = walker.currentNode as Element;
    if (!allowedTags.has(el.tagName)) {
      while (el.firstChild) {
        el.parentNode?.insertBefore(el.firstChild, el);
      }
      nodesToRemove.push(el);
      continue;
    }
    Array.from(el.attributes).forEach((attr) => {
      const allowed = allowedAttrs[el.tagName];
      if (!allowed || !allowed.has(attr.name.toLowerCase())) {
        el.removeAttribute(attr.name);
      }
    });
    if (el.tagName === "A") {
      if (!el.getAttribute("target")) el.setAttribute("target", "_blank");
      el.setAttribute("rel", "noopener noreferrer");
    }
  }
  nodesToRemove.forEach((node) => node.remove());
  return tmp.innerHTML;
}

function formatInputDate(value: Date | null) {
  if (!value) return "";
  const year = value.getFullYear();
  const month = `${value.getMonth() + 1}`.padStart(2, "0");
  const day = `${value.getDate()}`.padStart(2, "0");
  return `${year}-${month}-${day}`;
}

function parseInputDate(value: string) {
  if (!value) return null;
  const [year, month, day] = value.split("-").map(Number);
  if (!year || !month || !day) return null;
  return new Date(Date.UTC(year, month - 1, day));
}

function isTypingInInput(event: KeyboardEvent) {
  const target = event.target as HTMLElement | null;
  if (!target) {
    return false;
  }
  if (target.isContentEditable) {
    return true;
  }
  const tagName = target.tagName;
  return tagName === "INPUT" || tagName === "TEXTAREA" || tagName === "SELECT";
}

/** ---------------- Drawer Meta Row ---------------- **/
function MetaRow({ label, value }: { label: string; value: ReactNode }) {
  return (
    <Stack gap={2}>
      <Text size="sm" c="dimmed">
        {label}
      </Text>
      <Text>{value}</Text>
    </Stack>
  );
}

type DateRangeInputsProps = {
  value: DateRange;
  onChange: (value: DateRange) => void;
  style?: React.CSSProperties;
};

function DateRangeInputs({ value, onChange, style }: DateRangeInputsProps) {
  const [start, end] = value;
  const startString = formatInputDate(start);
  const endString = formatInputDate(end);
  const hasValue = Boolean(startString || endString);

  function update(index: 0 | 1, next: string) {
    const nextValue: DateRange = [value[0], value[1]];
    nextValue[index] = parseInputDate(next);
    onChange(nextValue);
  }

  function clear() {
    onChange([null, null]);
  }

  return (
    <Stack gap={4} style={style}>
      <Group justify="space-between" align="center">
        <Text size="xs" fw={600} c="dimmed">
          Periode
        </Text>
        {hasValue && (
          <Button variant="subtle" size="compact-xs" onClick={clear}>
            Effacer
          </Button>
        )}
      </Group>
      <Flex gap="xs" wrap="wrap" align="center">
        <TextInput
          type="date"
          value={startString}
          onChange={(event) => update(0, event.currentTarget.value)}
          size="sm"
          aria-label="Date de début"
          style={{ flex: "1 1 150px" }}
        />
        <Text size="sm" c="dimmed">
          -
        </Text>
        <TextInput
          type="date"
          value={endString}
          onChange={(event) => update(1, event.currentTarget.value)}
          size="sm"
          aria-label="Date de fin"
          style={{ flex: "1 1 150px" }}
        />
      </Flex>
    </Stack>
  );
}

/** ---------------- Component ---------------- **/
function PublicCatalogue({
  colorScheme,
  onToggleColorScheme,
}: {
  colorScheme: ThemeColorScheme;
  onToggleColorScheme: () => void;
}) {
  const searchInputRef = useRef<HTMLInputElement | null>(null);
  // Filters
  const [audience, setAudience] = useState<string | null>(null);
  const [mode, setMode] = useState<string | null>(null);
  const [range, setRange] = useState<DateRange>([null, null]);
  const [search, setSearch] = useState("");
  const [searchDebounced] = useDebouncedValue(search.trim(), 250);

  // Sorting & pagination
  const [sortBy, setSortBy] = useState<SortKey>("startDate");
  const [sortDir, setSortDir] = useState<"asc" | "desc">("asc");
  const [page, setPage] = useState(1);
  const pageSize = 5;

  // Data
  const [apiItems, setApiItems] = useState<SessionListItemDto[]>([]);
  const [apiTotal, setApiTotal] = useState(0);
  const [apiPage, setApiPage] = useState(1);
  const [apiPageSize, setApiPageSize] = useState(pageSize);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [refreshTick, setRefreshTick] = useState(0);

  // Detail drawer
  const [drawerOpened, { open: openDrawer, close: closeDrawer }] = useDisclosure(false);
  const [detail, setDetail] = useState<SessionDetailDto | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);
  const [detailError, setDetailError] = useState<string | null>(null);
  const detailAbort = useRef<AbortController | null>(null);
  const [adminModalOpened, { open: openAdminModal, close: closeAdminModal }] = useDisclosure(false);
  const [adminLogin, setAdminLogin] = useState("");
  const [adminBusy, setAdminBusy] = useState(false);
  const [adminError, setAdminError] = useState<string | null>(null);

  const tableSpacing = "sm";
  const rowPx = 34;
  const tableVerticalSpacing = "xs";
  const tableDensityStyle = useMemo(
    () =>
      ({
        "--table-tr-height": `${rowPx}px`,
      }) as React.CSSProperties,
    [rowPx]
  );
  const isDark = colorScheme === "dark";

  useEffect(() => () => detailAbort.current?.abort(), []);

  const startFromIso = range[0] ? toRangeIso(range[0], "start") : undefined;
  const startToIso = range[1] ? toRangeIso(range[1], "end") : undefined;

  const listUrl = useMemo(
    () =>
      buildQuery("/_api/public/sessions.paged", {
        audience: audience ?? undefined,
        mode: mode ?? undefined,
        startFrom: startFromIso,
        startTo: startToIso,
        page,
        pageSize,
        sortBy,
        sortDir,
      }),
    [audience, mode, page, pageSize, sortBy, sortDir, startFromIso, startToIso]
  );

  useEffect(() => {
    const controller = new AbortController();
    setLoading(true);
    setError(null);

    fetchJson<PagedSessionsResponse>(listUrl, { signal: controller.signal })
      .then((data) => {
        if (controller.signal.aborted) return;
        setApiItems(data.items ?? []);
        setApiTotal(typeof data.total === "number" ? data.total : 0);
        setApiPage((prev) => (typeof data.page === "number" ? data.page : prev));
        setApiPageSize((prev) => (typeof data.pageSize === "number" ? data.pageSize : prev));
      })
      .catch((err: any) => {
        if (controller.signal.aborted || err?.name === "AbortError") return;
        setError(err?.message ?? "Impossible de charger les sessions.");
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      });

    return () => controller.abort();
  }, [listUrl, refreshTick]);

  useEffect(() => {
    setPage((current) => (current === 1 ? current : 1));
  }, [searchDebounced]);

  useEffect(() => {
    setPage((current) => (current === 1 ? current : 1));
  }, [audience, mode, sortBy, sortDir, startFromIso, startToIso]);

  const filtered = useMemo(() => {
    const query = searchDebounced.toLowerCase();
    return query ? apiItems.filter((item) => item.title.toLowerCase().includes(query)) : apiItems;
  }, [apiItems, searchDebounced]);

  const sorted = useMemo(() => {
    const arr = [...filtered];
    arr.sort((a, b) => {
      let valueA: string | number = "";
      let valueB: string | number = "";
      if (sortBy === "startDate") {
        valueA = new Date(a.startDate).getTime();
        valueB = new Date(b.startDate).getTime();
      } else {
        valueA = a.title.toLowerCase();
        valueB = b.title.toLowerCase();
      }
      const comparison = valueA < valueB ? -1 : valueA > valueB ? 1 : 0;
      return sortDir === "asc" ? comparison : -comparison;
    });
    return arr;
  }, [filtered, sortBy, sortDir]);

  const totalItems = apiTotal;
  const totalPages = Math.max(1, Math.ceil(Math.max(0, totalItems) / pageSize));

  useEffect(() => {
    setPage((current) => Math.min(current, totalPages));
  }, [totalPages]);

  const currentPageForDisplay = Math.max(1, apiPage || page);
  const effectivePageSize = Math.max(1, apiPageSize || pageSize);
  const startIndex = (currentPageForDisplay - 1) * effectivePageSize;
  const pageItems = sorted;

  const showOverlay = loading && apiItems.length > 0;
  const showSkeletonRows = loading && apiItems.length === 0 && !error;
  const emptyState = !loading && !error && pageItems.length === 0;

  const activeFilterCount =
    (audience ? 1 : 0) + (mode ? 1 : 0) + (range[0] || range[1] ? 1 : 0) + (searchDebounced ? 1 : 0);
  const filtersLabel = activeFilterCount
    ? `${activeFilterCount} filtre${activeFilterCount > 1 ? "s" : ""} actifs`
    : "Aucun filtre actif";
  const rangeLabel =
    pageItems.length > 0 && totalItems > 0
      ? `${startIndex + 1}-${Math.min(totalItems, startIndex + pageItems.length)} sur ${totalItems}`
      : "0 formation";
  const themeTooltip = isDark ? "Passer en mode clair" : "Passer en mode sombre";

  const focusSearchInput = () => {
    searchInputRef.current?.focus();
  };

  useHotkeys([
    [
      "mod+K",
      (event) => {
        event.preventDefault();
        focusSearchInput();
      },
    ],
    [
      "/",
      (event) => {
        if (isTypingInInput(event)) {
          return;
        }
        event.preventDefault();
        focusSearchInput();
      },
    ],
    [
      "R",
      (event) => {
        if (isTypingInInput(event)) {
          return;
        }
        event.preventDefault();
        clearFilters();
      },
    ],
    [
      "ArrowLeft",
      (event) => {
        if (isTypingInInput(event)) {
          return;
        }
        event.preventDefault();
        setPage((value) => Math.max(1, value - 1));
      },
    ],
    [
      "ArrowRight",
      (event) => {
        if (isTypingInInput(event)) {
          return;
        }
        event.preventDefault();
        setPage((value) => Math.min(totalPages, value + 1));
      },
    ],
  ]);

  function toggleSort(next: SortKey) {
    if (sortBy !== next) {
      setSortBy(next);
      setSortDir("asc");
      return;
    }
    setSortDir((dir) => (dir === "asc" ? "desc" : "asc"));
  }

  function clearFilters() {
    setAudience(null);
    setMode(null);
    setRange([null, null]);
    setSearch("");
  }

  function triggerRefresh() {
    setRefreshTick((tick) => tick + 1);
  }

  function handleDrawerClose() {
    closeDrawer();
    detailAbort.current?.abort();
    detailAbort.current = null;
    setDetailLoading(false);
  }

  async function openDetail(id: number) {
    setDetail(null);
    setDetailError(null);
    setDetailLoading(true);
    openDrawer();

    detailAbort.current?.abort();
    const controller = new AbortController();
    detailAbort.current = controller;

    try {
      const data = await fetchJson<SessionDetailDto>(`/_api/public/sessions/${id}`, {
        signal: controller.signal,
      });
      if (controller.signal.aborted) return;
      setDetail(data);
    } catch (err: any) {
      if (controller.signal.aborted || err?.name === "AbortError") return;
      setDetailError(err?.message ?? "Impossible de charger le détail.");
    } finally {
      if (!controller.signal.aborted) {
        setDetailLoading(false);
      }
      if (detailAbort.current === controller) {
        detailAbort.current = null;
      }
    }
  }

  function renderSortLabel(label: string, column: SortKey) {
    return (
      <UnstyledButton
        onClick={() => toggleSort(column)}
        style={{
          display: "flex",
          alignItems: "center",
          gap: rem(4),
          padding: 0,
          color: "inherit",
          fontWeight: 600,
          cursor: "pointer",
        }}
      >
        <Text fw={600} size="sm">
          {label}
        </Text>
        {sortBy === column && (
          <IconArrowsSort size={14} style={{ transform: sortDir === "asc" ? "rotate(0deg)" : "rotate(180deg)" }} />
        )}
      </UnstyledButton>
    );
  }

  const filterItemStyle: React.CSSProperties = {
    flex: "1 1 220px",
    minWidth: rem(220),
  };
  const handleAdminButtonClick = () => {
    setAdminError(null);
    setAdminLogin("");
    openAdminModal();
  };

  const handleAdminModalClose = () => {
    if (adminBusy) {
      return;
    }
    setAdminLogin("");
    setAdminError(null);
    closeAdminModal();
  };

  const handleAdminLogin = async (event?: React.FormEvent) => {
    event?.preventDefault();
    const loginValue = adminLogin.trim().toLowerCase();
    if (!loginValue) {
      setAdminError('Veuillez saisir "formation" ou "sales".');
      return;
    }

    setAdminBusy(true);
    setAdminError(null);
    try {
      const response = await fetch("/_api/admin/login", {
        method: "POST",
        credentials: "include",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ login: loginValue }),
      });

      if (!response.ok) {
        let message = `Erreur ${response.status}`;
        try {
          const raw = (await response.text()).trim();
          if (raw) {
            try {
              const data = JSON.parse(raw);
              if (typeof data?.message === "string") {
                message = data.message;
              } else {
                message = raw;
              }
            } catch {
              message = raw;
            }
          }
        } catch {
          // ignore
        }

        throw new Error(message);
      }

      window.location.href = "/admin";
    } catch (err) {
      setAdminError((err as Error).message);
    } finally {
      setAdminBusy(false);
    }
  };

  return (
    <AppShell header={{ height: 64 }} padding="md">
      <AppShell.Header>
        <Group h="100%" px="lg" justify="space-between" gap="md" wrap="wrap">
          <Title order={3}>Formations - Catalogue public</Title>
          <Group gap="xs" wrap="wrap">
            <Tooltip label="Ouvrir l'interface admin">
              <ActionIcon variant="subtle" size="lg" aria-label="Admin" onClick={handleAdminButtonClick}>
                <IconSettings size={18} />
              </ActionIcon>
            </Tooltip>
            <Tooltip label={themeTooltip}>
              <ActionIcon
                variant="subtle"
                aria-label={themeTooltip}
                onClick={onToggleColorScheme}
                size="lg"
              >
                {isDark ? <IconSun size={18} /> : <IconMoon size={18} />}
              </ActionIcon>
            </Tooltip>
          </Group>
        </Group>
      </AppShell.Header>

      <AppShell.Main>
        <Container size="xl" py="lg">
          <Paper withBorder radius="lg" shadow="sm" p="lg">
            <Stack gap="md">
              <Stack gap={0}>
                <Title order={4}>Catalogue public</Title>
                <Text size="sm" c="dimmed">
                  {filtersLabel}
                </Text>
              </Stack>

              <Divider />

              <Stack gap="sm">
                <Flex gap="sm" wrap="wrap" align="flex-end">
                  <Stack gap={4} style={filterItemStyle}>
                    <Text size="xs" fw={600} c="dimmed">
                      Public cible
                    </Text>
                    <SegmentedControl
                      size="sm"
                      fullWidth
                      aria-label="Filtrer par public"
                      value={audience ?? "all"}
                      onChange={(value) => setAudience(value === "all" ? null : value)}
                      data={audienceOptions}
                    />
                  </Stack>

                  <Stack gap={4} style={filterItemStyle}>
                    <Text size="xs" fw={600} c="dimmed">
                      Modalité
                    </Text>
                    <SegmentedControl
                      size="sm"
                      fullWidth
                      aria-label="Filtrer par modalité"
                      value={mode ?? "all"}
                      onChange={(value) => setMode(value === "all" ? null : value)}
                      data={modeOptions}
                    />
                  </Stack>

                  <DateRangeInputs value={range} onChange={setRange} style={filterItemStyle} />

                  <TextInput
                    ref={searchInputRef}
                    id="searchBox"
                    label="Recherche par titre"
                    placeholder="Ex. : Gestion financière"
                    value={search}
                    onChange={(event) => setSearch(event.currentTarget.value)}
                    onKeyDown={(event) => {
                      if (event.key === "Escape" && search) {
                        event.preventDefault();
                        setSearch("");
                      }
                    }}
                    size="sm"
                    leftSection={<IconSearch size={14} />}
                    rightSection={
                      search ? (
                        <Tooltip label="Effacer">
                          <ActionIcon
                            variant="subtle"
                            color="gray"
                            radius="xl"
                            aria-label="Effacer la recherche"
                            onClick={() => setSearch("")}
                          >
                            <IconX size={14} />
                          </ActionIcon>
                        </Tooltip>
                      ) : (
                        <Kbd visibleFrom="sm">Ctrl K</Kbd>
                      )
                    }
                    rightSectionWidth={search ? 36 : 64}
                    style={filterItemStyle}
                  />

                  <Group gap="xs" style={{ flex: "0 0 auto" }}>
                    <Button variant="outline" onClick={clearFilters}>
                      Reinitialiser
                    </Button>
                    <Tooltip label="Actualiser les donnees">
                      <ActionIcon
                        variant="light"
                        aria-label="Actualiser les donnees"
                        onClick={triggerRefresh}
                        disabled={loading}
                      >
                        <IconRefresh size={16} />
                      </ActionIcon>
                    </Tooltip>
                  </Group>
                </Flex>
              </Stack>

              <Divider />

              <Paper radius="md" withBorder>
                <Box pos="relative">
                  <LoadingOverlay visible={showOverlay} zIndex={5} />
                  {error ? (
                    <Alert
                      icon={<IconAlertCircle size={16} />}
                      color="red"
                      title="Erreur lors du chargement"
                      radius="md"
                      m="md"
                    >
                      <Stack gap="xs">
                        <Text size="sm">{error}</Text>
                        <Button size="xs" variant="light" onClick={triggerRefresh}>
                          Reessayer
                        </Button>
                      </Stack>
                    </Alert>
                  ) : emptyState ? (
                    <Center py="xl">
                      <Stack gap="xs" align="center">
                        <Text c="dimmed">Aucune formation ne correspond aux criteres.</Text>
                        <Button variant="subtle" onClick={clearFilters}>
                          Reinitialiser les filtres
                        </Button>
                      </Stack>
                    </Center>
                  ) : (
                    <>
                      <ScrollArea.Autosize mah={rem(560)}>
                        <Table
                          striped
                          highlightOnHover
                          horizontalSpacing={tableSpacing}
                          verticalSpacing={tableVerticalSpacing}
                          stickyHeader
                          withColumnBorders
                          style={tableDensityStyle}
                        >
                          <Table.Thead>
                            <Table.Tr>
                              <Table.Th style={{ ...stickyHeaderStyle, width: rem(160) }}>
                                {renderSortLabel("Début", "startDate")}
                              </Table.Th>
                              <Table.Th style={{ ...stickyHeaderStyle, minWidth: rem(320) }}>
                                {renderSortLabel("Titre", "title")}
                              </Table.Th>
                              <Table.Th style={{ ...stickyHeaderStyle, width: rem(140) }}>
                                <Text fw={600} size="sm">
                                  Public
                                </Text>
                              </Table.Th>
                              <Table.Th style={{ ...stickyHeaderStyle, width: rem(140) }}>
                                <Text fw={600} size="sm">
                                  Mode
                                </Text>
                              </Table.Th>
                              <Table.Th style={{ ...stickyHeaderStyle, width: rem(100), textAlign: "right" }}>
                                <Text fw={600} size="sm">
                                  Duree
                                </Text>
                              </Table.Th>
                              <Table.Th style={{ ...stickyHeaderStyle, width: rem(140), textAlign: "right" }}>
                                <Text fw={600} size="sm">
                                  Places
                                </Text>
                              </Table.Th>
                              <Table.Th style={{ ...stickyHeaderStyle, minWidth: rem(200) }}>
                                <Text fw={600} size="sm">
                                  Formateur
                                </Text>
                              </Table.Th>
                            </Table.Tr>
                          </Table.Thead>
                          <Table.Tbody>
                            {showSkeletonRows
                              ? Array.from({ length: 8 }).map((_, idx) => (
                                  <Table.Tr key={`skeleton-${idx}`} style={{ height: "var(--table-tr-height)" }}>
                                    {Array.from({ length: 7 }).map((__, cellIdx) => (
                                      <Table.Td key={`cell-${cellIdx}`}>
                                        <Skeleton height={14} radius="sm" />
                                      </Table.Td>
                                    ))}
                                  </Table.Tr>
                                ))
                              : pageItems.map((item) => (
                                  <Table.Tr
                                    key={item.id}
                                    onClick={() => openDetail(item.id)}
                                    style={{ cursor: "pointer", minHeight: "var(--table-tr-height)" }}
                                  >
                                    <Table.Td>{dateFormatter.format(new Date(item.startDate))}</Table.Td>
                                    <Table.Td>
                                      <Stack gap={2}>
                                        <Text fw={600}>{item.title}</Text>
                                        {item.shortDescription && (
                                          <Text size="sm" c="dimmed" lineClamp={2}>
                                            {item.shortDescription}
                                          </Text>
                                        )}
                                      </Stack>
                                    </Table.Td>
                                    <Table.Td>
                                      <Badge variant="light" color="blue">
                                        {formatAudience(item.audience)}
                                      </Badge>
                                    </Table.Td>
                                    <Table.Td>
                                      <Badge
                                        variant="light"
                                        color={item.deliveryMode === "presentiel" ? "grape" : "cyan"}
                                      >
                                        {formatMode(item.deliveryMode)}
                                      </Badge>
                                    </Table.Td>
                                    <Table.Td style={{ textAlign: "right" }}>{item.durationHours} h</Table.Td>
                                    <Table.Td style={{ textAlign: "right" }}>
                                      <Badge variant="light" color={seatColor(item.seatsLeft)}>
                                        {seatLabel(item.seatsLeft)}
                                      </Badge>
                                    </Table.Td>
                                    <Table.Td>{item.trainerName ?? "-"}</Table.Td>
                                  </Table.Tr>
                                ))}
                          </Table.Tbody>
                        </Table>
                      </ScrollArea.Autosize>

                      <Divider />

                      <Group justify="space-between" align="center" px="md" py="sm">
                        <Text size="sm" c="dimmed">
                          {rangeLabel}
                        </Text>
                        {totalPages > 1 && (
                          <Pagination total={totalPages} value={page} onChange={setPage} size="sm" withControls />
                        )}
                      </Group>
                    </>
                  )}
                </Box>
              </Paper>
            </Stack>
          </Paper>
        </Container>

        <Drawer
          opened={drawerOpened}
          onClose={handleDrawerClose}
          position="right"
          size="lg"
          title={
            <Text fw={600} size="lg">
              Détail de la formation
            </Text>
          }
        >
          <Box pos="relative">
            <LoadingOverlay visible={detailLoading} />
            {detailError && (
              <Alert
                icon={<IconAlertCircle size={16} />}
                color="red"
                radius="md"
                title="Impossible de charger le détail"
                mb="md"
              >
                {detailError}
              </Alert>
            )}
            {!detailLoading && !detailError && !detail && (
              <Text c="dimmed">Sélectionnez une formation pour afficher le détail.</Text>
            )}
            {!detailLoading && detail && (
              <Stack gap="md">
                <Stack gap={4}>
                  <Title order={3}>{detail.title}</Title>
                  {detail.shortDescription && <Text c="dimmed">{detail.shortDescription}</Text>}
                </Stack>

                <Group gap="xs" wrap="wrap">
                  <Badge variant="light" color="blue">
                    {formatAudience(detail.audience)}
                  </Badge>
                  <Badge variant="light" color={detail.deliveryMode === "presentiel" ? "grape" : "cyan"}>
                    {formatMode(detail.deliveryMode)}
                  </Badge>
                  <Badge variant="light">{detail.durationHours} h</Badge>
                  <Badge variant="light" color={seatColor(detail.seatsLeft)}>
                    {seatLabel(detail.seatsLeft)}
                  </Badge>
                </Group>

                <Divider />

                {detail.longDescriptionHtml ? (
                  <Paper withBorder radius="md" p="sm">
                    <Box
                      style={{ fontSize: "0.95rem", lineHeight: 1.5 }}
                      dangerouslySetInnerHTML={{ __html: sanitizeHtml(detail.longDescriptionHtml) }}
                    />
                  </Paper>
                ) : (
                  <Text c="dimmed">Aucune description détaillée n’est disponible.</Text>
                )}

                <Divider />

                <MetaRow label="Début" value={dateFormatter.format(new Date(detail.startDate))} />
                <MetaRow
                  label="Places"
                  value={`${detail.seatsTaken}/${detail.seatsTotal} occupees - ${seatLabel(detail.seatsLeft)}`}
                />
                <MetaRow
                  label="Formateur"
                  value={
                    detail.trainerFirstName || detail.trainerLastName
                      ? `${detail.trainerFirstName ?? ""} ${detail.trainerLastName ?? ""}`.trim()
                      : "Non renseigne"
                  }
                />
                {detail.trainerEmail && (
                  <Text size="sm" c="dimmed">
                    {detail.trainerEmail}
                  </Text>
                )}
              </Stack>
            )}
          </Box>
        </Drawer>
        <Modal
          opened={adminModalOpened}
          onClose={handleAdminModalClose}
          title="Acces administration"
          centered
        >
          <form onSubmit={handleAdminLogin}>
            <Stack gap="md">
              <Text size="sm" c="dimmed">
                Identifiants disponibles : <strong>formation</strong> et <strong>sales</strong>. Aucun mot de passe n'est
                demandé pour cet exercice.
              </Text>
              <TextInput
                label="Identifiant"
                placeholder="formation ou sales"
                value={adminLogin}
                onChange={(event) => setAdminLogin(event.currentTarget.value)}
                autoFocus
                required
              />
              <TextInput
                label="Mot de passe"
                value="Non requis pour ce test"
                disabled
                description="Champ grise volontairement."
              />
              {adminError && (
                <Alert color="red">
                  {adminError}
                </Alert>
              )}
              <Group justify="flex-end">
                <Button variant="light" onClick={handleAdminModalClose} disabled={adminBusy}>
                  Annuler
                </Button>
                <Button type="submit" loading={adminBusy}>
                  Acceder a l'admin
                </Button>
              </Group>
            </Stack>
          </form>
        </Modal>
      </AppShell.Main>
    </AppShell>
  );
}

function ThemedPublicCatalogue() {
  const [colorScheme, setColorScheme] = useLocalStorage<ThemeColorScheme>({
    key: "wchz-color-scheme",
    defaultValue: "light",
    getInitialValueInEffect: true,
  });

  const toggleColorScheme = () => {
    setColorScheme((current: ThemeColorScheme) => (current === "dark" ? "light" : "dark"));
  };

  return (
    <MantineProvider
      defaultColorScheme={colorScheme}
      forceColorScheme={colorScheme}
      theme={appTheme}
    >
      <PublicCatalogue colorScheme={colorScheme} onToggleColorScheme={toggleColorScheme} />
    </MantineProvider>
  );
}

export default ThemedPublicCatalogue;

const rootElement = document.getElementById("react-app");
if (rootElement) {
  ReactDOM.createRoot(rootElement).render(
    <React.StrictMode>
      <ThemedPublicCatalogue />
    </React.StrictMode>
  );
}




