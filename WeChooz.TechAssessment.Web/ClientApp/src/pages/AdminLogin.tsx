import React from "react";
import { Button, Group, Title } from "@mantine/core";
import { useAuth } from "../admin/AuthContext";

export default function AdminLogin() {
    const { loginAs } = useAuth();

    return (
        <Group justify="center" mt="xl">
            <Title order={3}>Connexion a l'administration</Title>
            <Button onClick={() => loginAs("formation")}>Se connecter comme Formation</Button>
            <Button onClick={() => loginAs("sales")} color="teal">Se connecter comme Sales</Button>
        </Group>
    );
}
