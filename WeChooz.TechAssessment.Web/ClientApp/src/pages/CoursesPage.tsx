import React, { useEffect, useState } from "react";
import { Button, Table, Group } from "@mantine/core";
import { CourseService } from "../services/courseService";
import { Course } from "../types/Course";
import CourseFormModal from "../components/CourseFormModal";

export default function CoursesPage() {
    const [courses, setCourses] = useState<Course[]>([]);
    const [editing, setEditing] = useState<Course | null>(null);

    const load = async () => setCourses(await CourseService.getAll());

    useEffect(() => { load(); }, []);

    const handleDelete = async (id: number) => {
        if (confirm("Supprimer ce cours ?")) {
            await CourseService.delete(id);
            load();
        }
    };

    return (
        <>
            <Group position="apart" mb="sm">
                <h3>Cours</h3>
                <Button onClick={() => setEditing({} as Course)}>Nouveau cours</Button>
            </Group>

            <Table>
                <thead>
                    <tr>
                        <th>Nom</th><th>Durée</th><th>Population</th><th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {courses.map(c => (
                        <tr key={c.id}>
                            <td>{c.name}</td>
                            <td>{c.durationDays} jours</td>
                            <td>{c.targetAudience}</td>
                            <td>
                                <Button size="xs" onClick={() => setEditing(c)}>Modifier</Button>
                                <Button size="xs" color="red" onClick={() => handleDelete(c.id!)}>Supprimer</Button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </Table>

            {editing && <CourseFormModal course={editing} onClose={() => { setEditing(null); load(); }} />}
        </>
    );
}
