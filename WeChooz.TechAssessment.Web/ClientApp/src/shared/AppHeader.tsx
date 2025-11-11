import React from "react";
import { ActionIcon, Button, Group, Stack, Text, Title, Tooltip } from "@mantine/core";

export type ThemeColorScheme = "light" | "dark";

type HeaderAction = {
  label: string;
  onClick: () => void;
  icon?: "settings" | "back";
  variant?: "filled" | "light" | "outline" | "subtle" | "default";
  hideLabel?: boolean;
  ariaLabel?: string;
  color?: string;
  tooltip?: string;
};

type AppHeaderProps = {
  title: string;
  subtitle?: React.ReactNode;
  colorScheme: ThemeColorScheme;
  onToggleColorScheme: () => void;
  action?: HeaderAction;
};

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

const IconSettings = (props: IconProps) => (
  <SvgIcon {...props}>
    <circle cx="12" cy="12" r="3" />
    <path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-4 0v-.09a1.65 1.65 0 0 0-1-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1 0-4h.09a1.65 1.65 0 0 0 1.51-1 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z" />
  </SvgIcon>
);

const IconArrowLeft = (props: IconProps) => (
  <SvgIcon {...props}>
    <path d="M5 12h14" />
    <path d="M5 12l6 6" />
    <path d="M5 12l6-6" />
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
    <path d="M21 14.5A8.5 8.5 0 0 1 9.5 3a7 7 0 1 0 11.5 11.5Z" />
  </SvgIcon>
);

const iconMap: Record<NonNullable<HeaderAction["icon"]>, React.ComponentType<IconProps>> = {
  settings: IconSettings,
  back: IconArrowLeft,
};

const AppHeader: React.FC<AppHeaderProps> = ({
  title,
  subtitle,
  colorScheme,
  onToggleColorScheme,
  action,
}) => {
  const isDark = colorScheme === "dark";
  const themeTooltip = isDark ? "Basculer vers le mode clair" : "Basculer vers le mode sombre";
  const ActionIconComponent = action?.icon ? iconMap[action.icon] : null;

  let actionNode: React.ReactNode = null;

  if (action) {
    const ariaLabel = action.ariaLabel ?? action.label;

    const baseControl = action.hideLabel ? (
      <ActionIcon
        size="lg"
        radius="md"
        variant={action.variant ?? "light"}
        color={action.color}
        aria-label={ariaLabel}
        onClick={action.onClick}
      >
        {ActionIconComponent ? <ActionIconComponent size={18} /> : action.label.slice(0, 1)}
      </ActionIcon>
    ) : (
      <Button
        variant={action.variant ?? "light"}
        color={action.color}
        leftSection={ActionIconComponent ? <ActionIconComponent size={16} /> : undefined}
        onClick={action.onClick}
      >
        {action.label}
      </Button>
    );

    actionNode = action.tooltip ? (
      <Tooltip label={action.tooltip} withArrow>
        {baseControl}
      </Tooltip>
    ) : (
      baseControl
    );
  }

  return (
    <Group h="100%" px="lg" justify="space-between" gap="md" wrap="wrap">
      <Stack gap={2} justify="center">
        <Title order={3}>{title}</Title>
        {subtitle && (
          <Text size="sm" c="dimmed">
            {subtitle}
          </Text>
        )}
      </Stack>
      <Group gap="xs">
        {actionNode}
        <Tooltip label={themeTooltip}>
          <ActionIcon variant="subtle" aria-label={themeTooltip} size="lg" onClick={onToggleColorScheme}>
            {isDark ? <IconSun size={18} /> : <IconMoon size={18} />}
          </ActionIcon>
        </Tooltip>
      </Group>
    </Group>
  );
};

export default AppHeader;
