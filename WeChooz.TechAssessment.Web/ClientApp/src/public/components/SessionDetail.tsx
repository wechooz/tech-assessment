import React, { useState, useEffect } from 'react';
import {
    Stack,
    Card,
    Text,
    Badge,
    Button,
    Group,
    Title,
    Loader,
    Alert,
    Divider,
    Flex,
    Paper,
    List,
    ThemeIcon,
    Grid,
} from '@mantine/core';
import {
    IconArrowLeft,
    IconCalendar,
    IconUsers,
    IconMapPin,
    IconClock,
    IconAlertCircle,
    IconUser,
    IconBuildingCommunity,
    IconCheck,
} from '@tabler/icons-react';
import { Session, Audience, SessionMode } from '../types/types';
import { ApiService } from '../services/api';

interface SessionDetailProps {
    sessionId: number;
    onBack: () => void;
}

const SessionDetail: React.FC<SessionDetailProps> = ({ sessionId, onBack }) => {
    const [session, setSession] = useState<Session | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const loadSession = async () => {
            try {
                setLoading(true);
                setError(null);
                const data = await ApiService.getSessionById(sessionId);
                setSession(data);
            } catch (err) {
                setError('Erreur lors du chargement de la session');
                console.error('Error loading session:', err);
            } finally {
                setLoading(false);
            }
        };

        loadSession();
    }, [sessionId]);

    const formatDate = (dateString: string) => {
        return new Date(dateString).toLocaleDateString('fr-FR', {
            weekday: 'long',
            day: 'numeric',
            month: 'long',
            year: 'numeric',
        });
    };

    const getAudienceLabel = (audience: Audience) => {
        return audience === Audience.Presidents ? 'Présidents CSE' : 'élus CSE';
    };

    const getModeLabel = (mode: SessionMode) => {
        switch (mode) {
            case SessionMode.InPerson:
                return 'Présentiel';
            case SessionMode.Online:
                return 'à distance';
            case SessionMode.Hybrid:
                return 'Hybride';
            default:
                return 'Non défini';
        }
    };

    const getModeColor = (mode: SessionMode) => {
        switch (mode) {
            case SessionMode.InPerson:
                return 'blue';
            case SessionMode.Online:
                return 'green';
            case SessionMode.Hybrid:
                return 'orange';
            default:
                return 'gray';
        }
    };

    const renderMarkdown = (markdown: string) => {
        if (!markdown) return '';

        let html = markdown
            // Headers
            .replace(/^### (.*$)/gim, '<h3>$1</h3>')
            .replace(/^## (.*$)/gim, '<h2>$1</h2>')
            .replace(/^# (.*$)/gim, '<h1>$1</h1>')
            // Bold
            .replace(/\*\*(.*)\*\*/g, '<strong>$1</strong>')
            // Italic
            .replace(/\*(.*)\*/g, '<em>$1</em>')
            // Line breaks
            .replace(/\n/g, '<br>');

        return html;
    };

    if (loading) {
        return (
            <Flex justify="center" align="center" style={{ minHeight: 400 }}>
                <Loader size="lg" />
            </Flex>
        );
    }

    if (error || !session) {
        return (
            <Stack gap="md">
                <Button variant="subtle" leftSection={<IconArrowLeft size={16} />} onClick={onBack}>
                    Retour à la liste
                </Button>
                <Alert icon={<IconAlertCircle size={16} />} color="red">
                    {error || 'Session introuvable'}
                </Alert>
            </Stack>
        );
    }

    return (
        <Stack gap="xl">
            <Button variant="subtle" leftSection={<IconArrowLeft size={16} />} onClick={onBack}>
                Retour à la liste
            </Button>

            <Card withBorder shadow="sm" p="xl">
                <Stack gap="xl">
                    {/* Header */}
                    <div>
                        <Title order={1} size="h2" mb="sm">
                            {session.course?.name || 'Cours non défini'}
                        </Title>
                        <Text size="lg" c="dimmed">
                            {session.course?.shortDescription}
                        </Text>
                    </div>

                    {/* Session Info */}
                    <Paper withBorder p="md" bg="gray.0">
                        <Title order={3} size="h4" mb="md">
                            Informations de la session
                        </Title>
                        <Grid>
                            <Grid.Col span={{ base: 12, md: 6 }}>
                                <Group gap="xs" mb="sm">
                                    <IconCalendar size={18} color="blue" />
                                    <div>
                                        <Text size="sm" c="dimmed">Date de début</Text>
                                        <Text fw={500}>{formatDate(session.startDate)}</Text>
                                    </div>
                                </Group>

                                <Group gap="xs" mb="sm">
                                    <IconClock size={18} color="blue" />
                                    <div>
                                        <Text size="sm" c="dimmed">Durée</Text>
                                        <Text fw={500}>
                                            {session.course?.durationDays} jour{session.course?.durationDays && session.course.durationDays > 1 ? 's' : ''}
                                        </Text>
                                    </div>
                                </Group>
                            </Grid.Col>

                            <Grid.Col span={{ base: 12, md: 6 }}>
                                <Group gap="xs" mb="sm">
                                    <IconMapPin size={18} color="blue" />
                                    <div>
                                        <Text size="sm" c="dimmed">Mode de délivrance</Text>
                                        <Badge color={getModeColor(session.mode)} variant="light">
                                            {getModeLabel(session.mode)}
                                        </Badge>
                                    </div>
                                </Group>

                                <Group gap="xs" mb="sm">
                                    <IconUsers size={18} color="blue" />
                                    <div>
                                        <Text size="sm" c="dimmed">Population cible</Text>
                                        <Text fw={500}>
                                            {session.course ? getAudienceLabel(session.course.targetAudience) : 'Non défini'}
                                        </Text>
                                    </div>
                                </Group>
                            </Grid.Col>
                        </Grid>
                    </Paper>

                    {/* Availability */}
                    <Paper withBorder p="md" bg={session.isFull ? "red.0" : "green.0"}>
                        <Group justify="space-between" align="center">
                            <div>
                                <Text fw={500} size="lg">
                                    Places disponibles
                                </Text>
                                <Text c="dimmed">
                                    {session.availableSpots} places restantes sur {session.course?.maxCapacity || 0}
                                </Text>
                            </div>
                            <div>
                                {session.isFull ? (
                                    <Badge color="red" size="lg">Session complète</Badge>
                                ) : (
                                    <Badge color="green" size="lg">{session.availableSpots} places</Badge>
                                )}
                            </div>
                        </Group>
                    </Paper>

                    {/* Trainer Info */}
                    {session.course?.trainer && (
                        <Paper withBorder p="md">
                            <Title order={3} size="h4" mb="sm">
                                Formateur
                            </Title>
                            <Group gap="xs">
                                <ThemeIcon color="blue" variant="light">
                                    <IconUser size={18} />
                                </ThemeIcon>
                                <Text fw={500}>
                                    {session.course.trainer.firstName} {session.course.trainer.lastName}
                                </Text>
                            </Group>
                        </Paper>
                    )}

                    {/* Course Description */}
                    {session.course?.longDescriptionMarkdown && (
                        <div>
                            <Title order={3} size="h4" mb="md">
                                Description détaillée
                            </Title>
                            <Paper withBorder p="md">
                                <div
                                    style={{ lineHeight: 1.6 }}
                                    dangerouslySetInnerHTML={{
                                        __html: renderMarkdown(session.course.longDescriptionMarkdown)
                                    }}
                                />
                            </Paper>
                        </div>
                    )}

                    {/* Participants List (if any) */}
                    {session.participants && session.participants.length > 0 && (
                        <div>
                            <Title order={3} size="h4" mb="md">
                                Participants inscrits ({session.participants.length})
                            </Title>
                            <Paper withBorder p="md">
                                <List
                                    spacing="xs"
                                    size="sm"
                                    center
                                    icon={
                                        <ThemeIcon color="green" size={16} radius="xl">
                                            <IconCheck size={10} />
                                        </ThemeIcon>
                                    }
                                >
                                    {session.participants.map((participant) => (
                                        <List.Item key={participant.id}>
                                            <Group gap="xs">
                                                <Text>
                                                    {participant.firstName} {participant.lastName}
                                                </Text>
                                                <Group gap={4}>
                                                    <IconBuildingCommunity size={14} color="gray" />
                                                    <Text size="sm" c="dimmed">
                                                        {participant.company}
                                                    </Text>
                                                </Group>
                                            </Group>
                                        </List.Item>
                                    ))}
                                </List>
                            </Paper>
                        </div>
                    )}

                    {/* Contact/Registration Info */}
                    <Paper withBorder p="md" bg="blue.0">
                        <Title order={3} size="h4" mb="sm">
                            Intéressé par cette formation ?
                        </Title>
                        <Text mb="md">
                            Pour vous inscrire à cette session ou obtenir plus d'informations,
                            contactez notre équipe commerciale.
                        </Text>
                        <Button color="blue" disabled={session.isFull}>
                            {session.isFull ? 'Session complète' : 'Demander des informations'}
                        </Button>
                    </Paper>
                </Stack>
            </Card>
        </Stack>
    );
};

export default SessionDetail;