import { useEffect, useState } from "react";
import { Card, Text, Select, Group, Button, Stack } from "@mantine/core";
import { DatePickerInput } from "@mantine/dates";
import { useNavigate } from "react-router-dom";
import dayjs from "dayjs";
import { SessionService } from "../services/sessionService";
import { Session } from "../types/Session";

export default function SessionList() {
    const [sessions, setSessions] = useState<Session[]>([]);
    const [filters, setFilters] = useState({
        population: "",
        mode: "",
        startDateMin: null as Date | null,
        startDateMax: null as Date | null,
    });
    const navigate = useNavigate();

    const load = async () => {
        const params = new URLSearchParams();
        if (filters.population) params.append("population", filters.population);
        if (filters.mode) params.append("mode", filters.mode);
        if (filters.startDateMin)
            params.append("startDateMin", filters.startDateMin.toISOString());
        if (filters.startDateMax)
            params.append("startDateMax", filters.startDateMax.toISOString());

        setSessions(await SessionService.getAll(params.toString()));
    };

    useEffect(() => {
        load();
    }, []);

    return (
        <Stack>
            <Group grow>
                <Select
                    label="Population cible"
                    data={
                        [
                            { label: "Élus", value: "Elu" },
                            { label: "Présidents de CSE", value: "PresidentCSE" },
                        ]}
                    value={filters.population}
                    onChange={(v) => setFilters({ ...filters, population: v || "" })
                    }
                />
                < Select
                    label="Mode"
                    data={
                        [
                            { label: "Présentiel", value: "Presentiel" },
                            { label: "À distance", value: "Distance" },
                        ]}
                    value={filters.mode}
                    onChange={(v) => setFilters({ ...filters, mode: v || "" })}
                />
                < DatePickerInput
                    label="Date après"
                    value={filters.startDateMin}
                    onChange={(d) => setFilters({ ...filters, startDateMin: d })}
                />
                < DatePickerInput
                    label="Date avant"
                    value={filters.startDateMax}
                    onChange={(d) => setFilters({ ...filters, startDateMax: d })}
                />
            </Group>

            <Button onClick={load}> Filtrer </Button>

            {
                sessions.map((s) => (
                    <Card key={s.id} withBorder shadow="sm" mt="sm" >
                        <Text fw={700} > {s.courseName} </Text>
                        < Text > Date de début : {dayjs(s.startDate).format("DD/MM/YYYY")} </Text>
                        < Text > Mode : {s.mode} </Text>
                        < Text > Places restantes: {s.remainingSeats} </Text>
                        < Button mt="sm" onClick={() => navigate(`/session/${s.id}`)}>
                            Détails
                        </Button>
                    </Card>
                ))}
        </Stack>
    );
}
