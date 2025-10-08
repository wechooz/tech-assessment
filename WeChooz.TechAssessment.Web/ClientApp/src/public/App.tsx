import React, { useState } from 'react';
import { Container, Title, Text, Stack } from '@mantine/core';
import SessionList from './components/SessionList';
import SessionDetail from './components/SessionDetail';
import { Session } from './types/types';

const App: React.FC = () => {
    const [selectedSessionId, setSelectedSessionId] = useState<number | null>(null);

    const handleSessionSelect = (sessionId: number) => {
        setSelectedSessionId(sessionId);
    };

    const handleBackToList = () => {
        setSelectedSessionId(null);
    };

    return (
        <Container size="xl" px="md" py="xl">
            <Stack gap="xl">
                <div>
                    <Title order={1} size="h1" mb="sm">
                        WeChooz - Formations CSE
                    </Title>
                    <Text size="lg" c="dimmed">
                        Découvrez nos prochaines sessions de formation en dialogue social
                    </Text>
                </div>

                {selectedSessionId ? (
                    <SessionDetail
                        sessionId={selectedSessionId}
                        onBack={handleBackToList}
                    />
                ) : (
                    <SessionList onSessionSelect={handleSessionSelect} />
                )}
            </Stack>
        </Container>
    );
};

export default App;