import React, { useState, useEffect } from "react";
import {
  Button,
  Group,
  NumberInput,
  Select,
  Stack,
  Text,
  Textarea,
  TextInput,
} from "@mantine/core";
import type { Cours } from "../types";
import { PopulationCible } from "../types";

interface CoursFormValues {
  nom: string;
  chapo: string;
  description: string;
  duree: number;
  populationCible: PopulationCible;
  capaciteMaximale: number;
  formateurNom: string;
  formateurPrenom: string;
}

interface CoursFormProps {
  initial?: Cours;
  onSubmit: (values: CoursFormValues) => Promise<void>;
  onCancel: () => void;
}

export function CoursForm({ initial, onSubmit, onCancel }: CoursFormProps) {
  const [nom, setNom] = useState(initial?.nom ?? "");
  const [chapo, setChapo] = useState(initial?.chapo ?? "");
  const [description, setDescription] = useState(initial?.description ?? "");
  const [duree, setDuree] = useState<number>(initial?.duree ?? 1);
  const [populationCible, setPopulationCible] = useState<string>(
    String(initial?.populationCible ?? PopulationCible.EluCSE)
  );
  const [capaciteMaximale, setCapaciteMaximale] = useState<number>(
    initial?.capaciteMaximale ?? 10
  );
  const [formateurNom, setFormateurNom] = useState(initial?.formateurNom ?? "");
  const [formateurPrenom, setFormateurPrenom] = useState(
    initial?.formateurPrenom ?? ""
  );
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (initial) {
      setNom(initial.nom);
      setChapo(initial.chapo);
      setDescription(initial.description);
      setDuree(initial.duree);
      setPopulationCible(String(initial.populationCible));
      setCapaciteMaximale(initial.capaciteMaximale);
      setFormateurNom(initial.formateurNom);
      setFormateurPrenom(initial.formateurPrenom);
    }
  }, [initial]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    if (!nom.trim()) {
      setError("Le nom est obligatoire.");
      return;
    }
    setLoading(true);
    try {
      await onSubmit({
        nom,
        chapo,
        description,
        duree,
        populationCible: Number(populationCible) as PopulationCible,
        capaciteMaximale,
        formateurNom,
        formateurPrenom,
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
        <TextInput
          label="Nom"
          required
          value={nom}
          onChange={(e) => setNom(e.currentTarget.value)}
        />
        <TextInput
          label="Chapo (description courte)"
          required
          value={chapo}
          onChange={(e) => setChapo(e.currentTarget.value)}
        />
        <Textarea
          label="Description (Markdown)"
          required
          autosize
          minRows={4}
          value={description}
          onChange={(e) => setDescription(e.currentTarget.value)}
        />
        <NumberInput
          label="Durée (jours)"
          required
          min={1}
          value={duree}
          onChange={(v) => setDuree(Number(v))}
        />
        <Select
          label="Population cible"
          required
          data={[
            { value: String(PopulationCible.EluCSE), label: "Élu CSE" },
            {
              value: String(PopulationCible.PresidentCSE),
              label: "Président CSE",
            },
          ]}
          value={populationCible}
          onChange={(v) => setPopulationCible(v ?? String(PopulationCible.EluCSE))}
        />
        <NumberInput
          label="Capacité maximale"
          required
          min={1}
          value={capaciteMaximale}
          onChange={(v) => setCapaciteMaximale(Number(v))}
        />
        <TextInput
          label="Nom du formateur"
          required
          value={formateurNom}
          onChange={(e) => setFormateurNom(e.currentTarget.value)}
        />
        <TextInput
          label="Prénom du formateur"
          required
          value={formateurPrenom}
          onChange={(e) => setFormateurPrenom(e.currentTarget.value)}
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
