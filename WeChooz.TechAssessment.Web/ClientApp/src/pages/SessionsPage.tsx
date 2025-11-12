import React, { useEffect, useState } from "react";
import { Button, Table, Group } from "@mantine/core";
import { SessionService } from "../services/sessionService";
import { Session } from "../types/Session";
import SessionFormModal from "../components/SessionFormModal";

export default function SessionsPage() {
    const [sessions, setSessions] = useState<Session[]>([]);
    const [editing, setEditing] = useState<Session | null>(null);

    const load = async () => setSessions(await SessionService.getAll(null));
    useEffect(() => { load(); }, []);

    const handleDelete = async (id: number) => {
        if (confirm("Supprimer cette session ?")) {
            await SessionService.delete(id);
            load();
        }
    };

    return (
        <>
            <Group position="apart" mb="sm">
                <h3>Sessions</h3>
                <Button onClick={() => setEditing({} as Session)}>Nouvelle session</Button>
            </Group>

            <Table>
                <thead>
                    <tr>
                        <th>Cours</th><th>Date début</th><th>Mode</th><th>Places restantes</th><th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {sessions.map(s => (
                        <tr key={s.id}>
                            <td>{s.courseName}</td>
                            <td>{new Date(s.startDate).toLocaleDateString()}</td>
                            <td>{s.mode}</td>
                            <td>{s.remainingSeats}</td>
                            <td>
                                <Button size="xs" onClick={() => setEditing(s)}>Modifier</Button>
                                <Button size="xs" color="red" onClick={() => handleDelete(s.id!)}>Supprimer</Button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </Table>

            {editing && <SessionFormModal session={editing} onClose={() => { setEditing(null); load(); }} />}
        </>
    );
}
