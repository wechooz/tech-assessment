import React, { useState } from "react";
import { Modal, TextInput, Button, Select, NumberInput, Textarea, Stack } from "@mantine/core";
import { Course } from "../types/Course";
import { CourseService } from "../services/courseService";

export default function CourseFormModal({ course, onClose }: { course: Course, onClose: () => void }) {
    const [form, setForm] = useState<Course>(course);

    const handleSave = async () => {
        if (form.id)
            await CourseService.update(form.id, form);
        else
            await CourseService.create(form);
        onClose();
    };

    return (
        <Modal opened={true} onClose={onClose} title={form.id ? "Modifier cours" : "Nouveau cours"}>
            <Stack>
                <TextInput label="Nom" value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} />
                <TextInput label="Chapo" value={form.shortDescription} onChange={e => setForm({ ...form, shortDescription: e.target.value })} />
                <Textarea label="Description longue (Markdown)" value={form.longDescription} onChange={e => setForm({ ...form, longDescription: e.target.value })} />
                <NumberInput label="Durée (jours)" value={form.durationDays} onChange={v => setForm({ ...form, durationDays: v || 1 })} />
                <Select label="Population cible" data={["Elu", "PresidentCSE"]} value={form.targetAudience} onChange={(v) => setForm({ ...form, targetAudience: v! })} />
                <NumberInput label="Capacité max" value={form.maxCapacity} onChange={v => setForm({ ...form, maxCapacity: v || 0 })} />
                <TextInput label="Formateur" value={form.trainerFullName} onChange={e => setForm({ ...form, trainerFullName: e.target.value })} />
                <Button onClick={handleSave}>Enregistrer</Button>
            </Stack>
        </Modal>
    );
}
