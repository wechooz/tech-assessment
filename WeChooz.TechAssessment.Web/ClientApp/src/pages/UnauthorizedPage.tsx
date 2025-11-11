import React from "react";
import { Card, Title, Text, Button } from "@mantine/core";
import { useNavigate } from "react-router-dom";

export default function UnauthorizedPage() {
    const navigate = useNavigate();

    return (
        <Card w={500} mx="auto" mt="xl" shadow="md" withBorder>
            <Title order={3} color="red">Accès refusé</Title>
            <Text mt="md">
                Vous n’avez pas les droits necessaires pour acceder a cette page ou votre session a expire.
            </Text>
            <Button mt="lg" onClick={() => navigate("/")}>
                Revenir a la connexion
            </Button>
        </Card>
    );
}
