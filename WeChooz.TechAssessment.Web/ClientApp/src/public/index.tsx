import React from "react";
import ReactDOM, { Container } from "react-dom/client";
import { Container as MantineContainer, MantineProvider, Title } from "@mantine/core";
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import SessionList from "../pages/SessionList";
import SessionDetail from "../pages/SessionDetail";
import SubscribeForm from "../pages/SubscribeForm";

const root = ReactDOM.createRoot(document.getElementById("react-app") as Container);
root.render(
    <React.StrictMode>
        <MantineProvider>
            <BrowserRouter basename="/">
                <MantineContainer mt="md">
                    <Title order={2}>Catalogue des sessions disponibles au public</Title>
                    <Routes>
                        <Route path="/" element={<SessionList />} />
                        <Route path="session/:id" element={<SessionDetail />} />
                        <Route path="subscribe/:id" element={<SubscribeForm />} />
                        <Route path="/index.html" element={<Navigate to="/" replace />} />
                    </Routes>
                </MantineContainer>
            </BrowserRouter>
        </MantineProvider>
    </React.StrictMode>
);
