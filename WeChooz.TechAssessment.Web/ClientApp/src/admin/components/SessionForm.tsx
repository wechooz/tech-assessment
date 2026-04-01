import React, { useState, useEffect } from "react";
import {
  Button,
  Group,
  Select,
  Stack,
  Text,
} from "@mantine/core";
import { DatePickerInput } from "@mantine/dates";
import type { Cours, Session } from "../types";
import { ModeDelivrance } from "../types";

interface SessionFormValues {
  coursId: string;
  dateDebut: string;
  modeDelivrance: ModeDelivrance;
}

interface SessionFormProps {
  initial?: Session;
  coursList: Cours[];
  onSubmit: (values: SessionFormValues) => Promise<void>;
  onCancel: () => void;
}

export function SessionForm({
  initial,
  coursList,
  onSubmit,
  onCancel,
}: SessionFormProps) {
  const [coursId, setCoursId] = useState<string | null>(
    initial?.coursId ?? null
  );
  const [dateDebut, setDateDebut] = useState<string | null>(
    initial ? initial.dateDebut.slice(0, 10) : null
  );
  const [modeDelivrance, setModeDelivrance] = useState<string>(
    String(initial?.modeDelivrance ?? ModeDelivrance.Presentiel)
  );
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (initial) {
      setCoursId(initial.coursId);
      setDateDebut(initial.dateDebut.slice(0, 10));
      setModeDelivrance(String(initial.modeDelivrance));
    }
  }, [initial]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    if (!coursId) {
      setError("Le cours est obligatoire.");
      return;
    }
    if (!dateDebut) {
      setError("La date de début est obligatoire.");
      return;
    }
    setLoading(true);
    try {
      await onSubmit({
        coursId,
        dateDebut: new Date(dateDebut).toISOString(),
        modeDelivrance: Number(modeDelivrance) as ModeDelivrance,
      });
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Erreur inconnue.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <form onSubmit={(e) => void handleSubmit(e)}>
      <Stack>
        <Select
          label="Cours"
          required
          data={coursList.map((c) => ({ value: c.id, label: c.nom }))}
          value={coursId}
          onChange={(v) => setCoursId(v)}
          searchable
          placeholder="Sélectionner un cours"
        />
        <DatePickerInput
          label="Date de début"
          required
          value={dateDebut}
          onChange={(v) => setDateDebut(v)}
          placeholder="Choisir une date"
          valueFormat="DD/MM/YYYY"
        />
        <Select
          label="Mode de délivrance"
          required
          data={[
            { value: String(ModeDelivrance.Presentiel), label: "Présentiel" },
            { value: String(ModeDelivrance.ADistance), label: "À distance" },
          ]}
          value={modeDelivrance}
          onChange={(v) =>
            setModeDelivrance(v ?? String(ModeDelivrance.Presentiel))
          }
        />
        {error && (
          <Text c="red" size="sm">
            {error}
          </Text>
        )}
        <Group justify="flex-end">
          <Button variant="default" onClick={onCancel}>
            Annuler
          </Button>
          <Button type="submit" loading={loading}>
            Enregistrer
          </Button>
        </Group>
      </Stack>
    </form>
  );
}
