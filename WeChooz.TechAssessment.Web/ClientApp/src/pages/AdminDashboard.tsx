import React, { useEffect, useState } from "react";
import { AppShell, NavLink, Title, Text, Button, Group } from "@mantine/core";
import { Routes, Route, Link, Navigate } from "react-router-dom";
import CoursesPage from "./CoursesPage";
import SessionsPage from "./SessionsPage";
import ParticipantsPage from "./ParticipantsPage";
import { useAuth } from "../admin/AuthContext";
import ProtectedRoute from "../components/ProtectedRoute";

const navItems = [
    { label: "Cours", path: "courses", roles: ["formation"] },
    { label: "Sessions", path: "sessions", roles: ["formation"] },
    { label: "Participants", path: "participants", roles: ["formation", "sales"] },
];

export default function AdminDashboard() {
    const { role, logout } = useAuth();
    if (!role) return <Text>Non connecté.</Text>;
    const allowedNav = navItems.filter(item => item.roles.includes(role));

    return (
        <AppShell
            padding="md"
            header={{ height: 60 }}
            navbar={{ width: 200, breakpoint: "sm" }}
        >
            <AppShell.Header p="xs">
                <Group justify="space-between">
                    <Title order={3}>Administration des formations</Title>
                    <Group>
                        <Text size="sm" c="dimmed">Connecte en tant que <b>{role}</b></Text>
                        <Button size="xs" variant="outline" color="red" onClick={logout}>Deconnexion</Button>
                    </Group>
                </Group>
            </AppShell.Header>

            <AppShell.Navbar>
                <Text mb="sm">
                    {role === "formation"
                        ? "Gestion complete des cours, sessions et participants"
                        : "Gestion des participants uniquement"}
                </Text>
                {allowedNav.map(item => (
                    <NavLink
                        key={item.path}
                        label={item.label}
                        component={Link} 
                        to={`/${item.path}`}
                        relative="route"
                    />
                ))}
            </AppShell.Navbar>

            <AppShell.Main>
                <Title order={2}>Administration des formations</Title>
                <Routes>
                    <Route path="/" element={
                        <Navigate to={role === "sales" ? "participants" : "sessions"} replace />
                    } />
                    <Route path="courses" element={
                        <ProtectedRoute allowedRoles={["formation"]}><CoursesPage /></ProtectedRoute>
                    } />
                    <Route path="sessions" element={
                        <ProtectedRoute allowedRoles={["formation"]}><SessionsPage /></ProtectedRoute>
                    } />
                    <Route path="participants" element={
                        <ProtectedRoute allowedRoles={["formation", "sales"]}><ParticipantsPage /></ProtectedRoute>
                    } />
                </Routes>
            </AppShell.Main>
        </AppShell>
    );
}
