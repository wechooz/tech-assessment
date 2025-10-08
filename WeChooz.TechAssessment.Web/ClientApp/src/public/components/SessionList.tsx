import React, { useState, useEffect } from 'react';
import { Stack, Card, Text, Badge, Group, Grid, Loader, Alert } from '@mantine/core';
import { IconCalendar, IconUsers, IconAlertCircle } from '@tabler/icons-react';
import { Session, Audience, SessionMode } from '../types/types';
import { ApiService } from '../services/api';

interface SessionListProps {
    onSessionSelect: (sessionId: number) => void;
}

const SessionList: React.FC<SessionListProps> = ({ onSessionSelect }) => {
    const [sessions, setSessions] = useState<Session[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const loadSessions = async () => {
            try {
                setLoading(true);
                const data = await ApiService.getSessions();
                setSessions(data);
            } catch (err) {
                setError('Erreur lors du chargement des sessions');
            } finally {
                setLoading(false);
            }
        };
        loadSessions();
    }, []);

    const getAudienceLabel = (audience: Audience) => {
        return audience === Audience.Presidents ? 'Présidents CSE' : 'Élus CSE';
    };

    const getModeLabel = (mode: SessionMode) => {
        switch (mode) {
            case SessionMode.InPerson: return 'Présentiel';
            case SessionMode.Online: return 'À distance';
            case SessionMode.Hybrid: return 'Hybride';
            default: return 'Non défini';
        }
    };

    if (loading) return <Loader size="lg" />;
    if (error) return <Alert color="red" icon={<IconAlertCircle size={16} />}>{error}</Alert>;

    return (
        <Stack gap="md">
            <Text fw={600} size="lg">Sessions disponibles ({sessions.length})</Text>
            <Grid>
                {sessions.map((session) => (
                    <Grid.Col key={session.id} span={{ base: 12, md: 6, lg: 4 }}>
                        <Card
                            withBorder
                            padding="lg"
                            style={{ cursor: 'pointer' }}
                            onClick={() => onSessionSelect(session.id)}
                        >
                            <Stack gap="sm">
                                <Text fw={600}>{session.course?.name}</Text>
                                <Group gap="xs">
                                    <IconCalendar size={16} />
                                    <Text size="sm">{new Date(session.startDate).toLocaleDateString('fr-FR')}</Text>
                                </Group>
                                <Badge size="sm" color="blue">
                                {session.course?.targetAudience && getAudienceLabel(session.course.targetAudience)}
                                </Badge>
                                <Badge size="sm" color="green">
                                    {getModeLabel(session.mode)}
                                </Badge>
                            </Stack>
                        </Card>
                    </Grid.Col>
                ))}
            </Grid>
        </Stack>
    );
};

export default SessionList;