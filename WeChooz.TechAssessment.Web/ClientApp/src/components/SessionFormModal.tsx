import React, { useEffect, useState } from "react";
import { Modal, Select, Button, Stack } from "@mantine/core";
import { DatePickerInput } from '@mantine/dates';
import { Session } from "../types/Session";
import { SessionService } from "../services/sessionService";
import { CourseService } from "../services/courseService";

export default function SessionFormModal({ session, onClose }: { session: Session, onClose: () => void }) {
  const [form, setForm] = useState<Session>(session);
  const [courses, setCourses] = useState<{ value: string, label: string }[]>([]);

  useEffect(() => {
    CourseService.getAll().then(c => setCourses(c.map(x => ({ value: x.id!.toString(), label: x.name }))));
  }, []);

  const handleSave = async () => {
    if (form.id)
      await SessionService.update(form.id, form);
    else
      await SessionService.create(form);
    onClose();
  };

  return (
    <Modal opened={true} onClose={onClose} title={form.id ? "Modifier session" : "Nouvelle session"}>
      <Stack>
        <Select label="Cours" data={courses} value={form.courseId?.toString()} onChange={(v) => setForm({ ...form, courseId: Number(v) })} />
        <Select label="Mode" data={["Presentiel", "Distance"]} value={form.mode} onChange={(v) => setForm({ ...form, mode: v! })} />
        <DatePickerInput label="Date de début" value={new Date(form.startDate || Date.now())} onChange={(d) => setForm({ ...form, startDate: d?.toISOString() || "" })} />
        <Button onClick={handleSave}>Enregistrer</Button>
      </Stack>
    </Modal>
  );
}
