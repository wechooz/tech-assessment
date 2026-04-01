import React, { useState, useEffect } from "react";
import {
  Button,
  Group,
  Stack,
  Text,
  TextInput,
} from "@mantine/core";
import type { Participant } from "../types";

interface ParticipantFormValues {
  nom: string;
  prenom: string;
  email: string;
  nomEntreprise: string;
}

interface ParticipantFormProps {
  initial?: Participant;
  onSubmit: (values: ParticipantFormValues) => Promise<void>;
  onCancel: () => void;
}

export function ParticipantForm({
  initial,
  onSubmit,
  onCancel,
}: ParticipantFormProps) {
  const [nom, setNom] = useState(initial?.nom ?? "");
  const [prenom, setPrenom] = useState(initial?.prenom ?? "");
  const [email, setEmail] = useState(initial?.email ?? "");
  const [nomEntreprise, setNomEntreprise] = useState(
    initial?.nomEntreprise ?? ""
  );
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (initial) {
      setNom(initial.nom);
      setPrenom(initial.prenom);
      setEmail(initial.email);
      setNomEntreprise(initial.nomEntreprise);
    }
  }, [initial]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    if (!email.trim()) {
      setError("L'email est obligatoire.");
      return;
    }
    setLoading(true);
    try {
      await onSubmit({ nom, prenom, email, nomEntreprise });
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
          label="Prénom"
          required
          value={prenom}
          onChange={(e) => setPrenom(e.currentTarget.value)}
        />
        <TextInput
          label="Email"
          type="email"
          required
          value={email}
          onChange={(e) => setEmail(e.currentTarget.value)}
        />
        <TextInput
          label="Entreprise"
          required
          value={nomEntreprise}
          onChange={(e) => setNomEntreprise(e.currentTarget.value)}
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
