import React from "react";
import ReactDOM, { Container } from "react-dom/client";
import { MantineProvider } from "@mantine/core";
import dayjs from "dayjs";
import "dayjs/locale/fr";
import { BrowserRouter } from "react-router-dom";
import { PublicApp } from "./App";
import { publicTheme } from "./theme";
import "@mantine/core/styles.css";
import "@mantine/dates/styles.css";
import "./app.css";

dayjs.locale("fr");

const root = ReactDOM.createRoot(document.getElementById("react-app") as Container);
root.render(
	<React.StrictMode>
		<MantineProvider theme={publicTheme} defaultColorScheme="light">
			<BrowserRouter>
				<PublicApp />
			</BrowserRouter>
		</MantineProvider>
	</React.StrictMode>,
);
