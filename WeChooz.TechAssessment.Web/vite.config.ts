import react from "@vitejs/plugin-react";
import { spawn } from "child_process";
import fs from "fs";
import path from "path";
import * as process from "process";
import { defineConfig, type UserConfig } from "vite";
import viteTsconfigPaths from "vite-tsconfig-paths";

const baseFolder =
    process.env.APPDATA !== undefined && process.env.APPDATA !== "" ? `${process.env.APPDATA}/ASP.NET/https` : `${process.env.HOME}/.aspnet/https`;

const certificateName = process.env.npm_package_name;

const certFilePath = path.join(baseFolder, `${certificateName}.pem`);

const keyFilePath = path.join(baseFolder, `${certificateName}.key`);

const cssPattern = /\.css$/;

const imagePattern = /\.(png|jpe?g|gif|svg|webp|avif)$/;
const viteDevServerPort = 5180;

export default defineConfig(async () => {

    if (!fs.existsSync(certFilePath) || !fs.existsSync(keyFilePath)) {
        if (!fs.existsSync(baseFolder)) {
            fs.mkdir(baseFolder, { recursive: true, mode: "0777" }, (err) => console.log(err));
        }

        await new Promise<void>((resolve) => {
            spawn("dotnet", ["dev-certs", "https", "--export-path", certFilePath, "--format", "Pem", "--no-password"], { stdio: "inherit" }).on(
                "exit",
                (code: any) => {
                    resolve();
                    if (code) {
                        process.exit(code);
                    }
                },
            );
        });
    }

    const config: UserConfig = {
        plugins: [
            react({
                include: "**