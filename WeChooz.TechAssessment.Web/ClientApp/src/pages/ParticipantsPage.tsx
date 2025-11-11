import React, { useEffect, useState } from "react";
import { Button, Table, Group } from "@mantine/core";
import { ParticipantService } from "../services/participantService";
import { Participant } from "../types/Participant";
import ParticipantFormModal from "../components/ParticipantFormModal";

export default function ParticipantsPage() {
    const [participants, setParticipants] = useState<Participant[]>([]);
    const [editing, setEditing] = useState<boolean>(false);

    const load = async () => setParticipants(await ParticipantService.getAll());
    useEffect(() => { load(); }, []);

    const handleDelete = async (id: number) => {
        if (confirm("Supprimer ce participant ?")) {
            await ParticipantService.delete(id);
            load();
        }
    };

    return (
        <>
            <Group position="apart" mb="sm">
                <h3>Participants</h3>
                <Button onClick={() => setEditing(true)}>Nouveau participant</Button>
            </Group>

            <Table>
                <thead>
                    <tr><th>Nom</th><th>Email</th><th>Entreprise</th><th>Actions</th></tr>
                </thead>
                <tbody>
                    {participants.map(p => (
                        <tr key={p.id}>
                            <td>{p.firstName} {p.lastName}</td>
                            <td>{p.email}</td>
                            <td>{p.companyName}</td>
                            <td>
                                <Button size="xs" color="red" onClick={() => handleDelete(p.id!)}>Supprimer</Button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </Table>

            {editing && <ParticipantFormModal onClose={() => { setEditing(false); load(); }} />}
        </>
    );
}
