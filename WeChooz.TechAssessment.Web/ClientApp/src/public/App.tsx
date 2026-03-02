import React, { useEffect, useMemo, useState } from "react";
import { api } from "../shared/api";
import { Button, Group, Modal, Select, Table, Text, Title } from "@mantine/core";
import { DatePickerInput } from "@mantine/dates";

type PublicSession = {
  sessionId: number;
  startAt: string;
  deliveryMode: number;
  remainingSeats: number;
  courseId: number;
  courseName: string;
  chapo: string;
  targetPopulation: number;
  durationDays: number;
  maxCapacity: number;
  trainerFirstName: string;
  trainerLastName: string;
};

type PublicSessionDetail = PublicSession & {
  descriptionHtml: string;
};

function toIsoDateOnly(d: Date) {
  // API expects DateTime; safest is ISO string
  return d.toISOString();
}

export default function App() {
  const [items, setItems] = useState<PublicSession[]>([]);
  const [loading, setLoading] = useState(false);

  // filters
  const [population, setPopulation] = useState<string | null>(null);
  const [mode, setMode] = useState<string | null>(null);
  const [from, setFrom] = useState<string | null>(null);
  const [to, setTo] = useState<string | null>(null);

  // details modal
  const [opened, setOpened] = useState(false);
  const [detail, setDetail] = useState<PublicSessionDetail | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);

  const queryParams = useMemo(() => {
  const p: Record<string, string> = {};
  if (population) p.population = population;
  if (mode) p.mode = mode;

  if (from && to) {
    p.from = from;
    p.to = to;
  }

  return p;
}, [population, mode, from, to]);

  async function load() {
    setLoading(true);
    try {
      const res = await api.get<PublicSession[]>("/api/public/sessions", { params: queryParams });
      setItems(res.data);
    } finally {
      setLoading(false);
    }
  }

  async function openDetails(sessionId: number) {
    setOpened(true);
    setDetail(null);
    setDetailLoading(true);
    try {
      const res = await api.get<PublicSessionDetail>(`/api/public/sessions/${sessionId}`);
      setDetail(res.data);
    } finally {
      setDetailLoading(false);
    }
  }

  useEffect(() => {
    load();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  return (
    <div style={{ maxWidth: 1100, margin: "30px auto", padding: 16 }}>
      <Title order={1} mb="md">Public Sessions</Title>

      <Group mb="md" align="end">
        <Select
          label="Population"
          placeholder="All"
          value={population}
          onChange={setPopulation}
          data={[
            { value: "0", label: "Élu" },
            { value: "1", label: "Président" },
          ]}
          w={200}
          clearable
        />

        <Select
          label="Delivery mode"
          placeholder="All"
          value={mode}
          onChange={setMode}
          data={[
            { value: "0", label: "Présentiel" },
            { value: "1", label: "À distance" },
          ]}
          w={200}
          clearable
        />

        <DatePickerInput
        label="From"
        placeholder="Start date"
        value={from}
        onChange={setFrom}
        w={200}
        clearable
        />

        <DatePickerInput
        label="To"
        placeholder="End date"
        value={to}
        onChange={setTo}
        w={200}
        clearable
        />

        <Button onClick={load} loading={loading}>
          Apply
        </Button>

        <Button
          variant="default"
          onClick={() => {
            setPopulation(null);
            setMode(null);
            setFrom(null);
            setTo(null);
            // reload without params
            setTimeout(load, 0);
          }}
        >
          Reset
        </Button>
      </Group>

      <Table striped highlightOnHover withTableBorder>
        <Table.Thead>
          <Table.Tr>
            <Table.Th>Session</Table.Th>
            <Table.Th>Course</Table.Th>
            <Table.Th>Chapo</Table.Th>
            <Table.Th>Population</Table.Th>
            <Table.Th>Start</Table.Th>
            <Table.Th>Duration</Table.Th>
            <Table.Th>Mode</Table.Th>
            <Table.Th>Seats</Table.Th>
            <Table.Th>Trainer</Table.Th>
          </Table.Tr>
        </Table.Thead>
        <Table.Tbody>
          {items.map((s) => (
            <Table.Tr key={s.sessionId} style={{ cursor: "pointer" }} onClick={() => openDetails(s.sessionId)}>
              <Table.Td>{s.sessionId}</Table.Td>
              <Table.Td>{s.courseName}</Table.Td>
              <Table.Td>{s.chapo}</Table.Td>
              <Table.Td>{s.targetPopulation === 0 ? "Élu" : "Président"}</Table.Td>
              <Table.Td>{new Date(s.startAt).toLocaleString()}</Table.Td>
              <Table.Td>{s.durationDays} day(s)</Table.Td>
              <Table.Td>{s.deliveryMode === 0 ? "Présentiel" : "À distance"}</Table.Td>
              <Table.Td>{s.remainingSeats}</Table.Td>
              <Table.Td>{s.trainerFirstName} {s.trainerLastName}</Table.Td>
            </Table.Tr>
          ))}
        </Table.Tbody>
      </Table>

      <Modal opened={opened} onClose={() => setOpened(false)} title="Session details" size="lg">
        {detailLoading && <Text>Loading…</Text>}
        {!detailLoading && detail && (
          <>
            <Title order={3} mb="xs">{detail.courseName}</Title>
            <Text mb="sm">{detail.chapo}</Text>

            <Text size="sm" c="dimmed" mb="md">
              Start: {new Date(detail.startAt).toLocaleString()} • Duration: {detail.durationDays} day(s) • Seats: {detail.remainingSeats}
            </Text>

            <div
              style={{ borderTop: "1px solid #ddd", paddingTop: 12 }}
              dangerouslySetInnerHTML={{ __html: detail.descriptionHtml }}
            />
          </>
        )}
      </Modal>
    </div>
  );
}