import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { Card, Text, Title, Button } from "@mantine/core";
import ReactMarkdown from "react-markdown";
import { SessionService } from "../services/sessionService";
import { Session } from "../types/Session";

export default function SessionDetail() {
    const { id } = useParams();
    const [session, setSession] = useState<Session | null>(null);
    const navigate = useNavigate();

    const load = async () => setSession(await SessionService.get(Number(id)))
    useEffect(() => { load(); }, [id]);

    if (!session) return <Text>Chargement...</Text>;

    return (
        <Card withBorder shadow="md" mt="lg">
            <Title order={3}> {session.courseName} </Title>
            <Text fw={600} > Formateur : {session.course.trainerFullName} </Text>
            <Text> Mode : {session.mode} </Text>
            <Text> Date : {new Date(session.startDate).toLocaleDateString()} </Text>
            <ReactMarkdown> {session.course.longDescription} </ReactMarkdown>
            <Button mt="md" onClick={() => navigate(`subscribe/${id}`)}>Subscribe</Button>

        </Card>
    );
}
