import React, { useState } from "react";
import { Modal, TextInput, Button, Stack, Select } from "@mantine/core";
import { Participant } from "../types/Participant";
import { ParticipantService } from "../services/participantService";
import { SessionService } from "../services/sessionService";

export default function ParticipantFormModal({ onClose }: { onClose: () => void }) {
  const [form, setForm] = useState<Participant>({ firstName: "", lastName: "", email: "", companyName: "" });
  const [sessions, setSessions] = useState<{ value: string; label: string }[]>([]);

  React.useEffect(() => {
    SessionService.getAll().then((data) =>
      setSessions(data.map((s) => ({ value: s.id!.toString(), label: `${s.courseName} - ${s.mode}` })))
    );
  }, []);

  const handleSave = async () => {
    await ParticipantService.create(form);
    onClose();
  };

  return (
    <Modal opened={true} onClose={onClose} title="Nouveau participant">
      <Stack>
        <TextInput label="Prénom" value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} />
        <TextInput label="Nom" value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} />
        <TextInput label="Email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
        <TextInput label="Entreprise" value={form.companyName} onChange={(e) => setForm({ ...form, companyName: e.target.value })} />
        <Select label="Session" data={sessions} onChange={(v) => setForm({ ...form, sessionId: Number(v) })} />
        <Button onClick={handleSave}>Enregistrer</Button>
      </Stack>
    </Modal>
  );
}
