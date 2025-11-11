import React, { useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { Card, TextInput, Button, Title } from "@mantine/core";
import { ParticipantService } from "../services/participantService";

export default function SubscribeForm() {
    const { id } = useParams();
    const navigate = useNavigate();
    const [form, setForm] = useState({ firstName: "", lastName: "", email: "", companyName: "" });

    const handleSubmit = async () => {
        await ParticipantService.create({ ...form, sessionId: Number(id) });
        alert("Inscription réussie !");
        navigate("/");
    };

    return (
        <Card withBorder shadow="md" mt="lg">
            <Title order={3}>Inscription à la session</Title>
            <TextInput label="Prénom" value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} />
            <TextInput label="Nom" value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} />
            <TextInput label="Email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
            <TextInput label="Entreprise" value={form.companyName} onChange={(e) => setForm({ ...form, companyName: e.target.value })} />
            <Button mt="md" onClick={handleSubmit}>Valider l’inscription</Button>
        </Card>
    );
}
