/* eslint-disable @typescript-eslint/no-explicit-any */
import { fileURLToPath, URL } from 'node:url';

import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';
import fs from 'fs';
import path from 'path';
import child_process from 'child_process';

const baseFolder = process.env.APPDATA !== undefined && process.env.APPDATA !== '' ? `${process.env.APPDATA}/ASP.NET/https` : `${process.env.HOME}/.aspnet/https`;
//console.log({ baseFolder })
const certificateArg: any = process.argv.map(arg => arg.match(/--name=(?<value>.+)/i)).filter(Boolean)[0];
//const certificateArg = process.argv
//	.map(arg => {
//		const match = arg.match(/--name=(.+)/i);
//		return match ? {
//			value: match[1], groups: '' } : null;
//	})
//	.filter(Boolean)[0];
const certificateName = certificateArg ? certificateArg.groups.value : "reactapp.client";
//console.log({ baseFolder }, { certificateName })
if (!certificateName) {
	console.error('Invalid certificate name. Run this script in the context of an npm/yarn script or pass --name=<<app>> explicitly.')
	process.exit(-1);
}

const certFilePath = path.join(baseFolder, `${certificateName}.pem`);
const keyFilePath = path.join(baseFolder, `${certificateName}.key`);

if (!fs.existsSync(certFilePath) || !fs.existsSync(keyFilePath)) {
	if (0 !== child_process.spawnSync('dotnet',
		['dev-certs', 'https', '--export-path', certFilePath, '--format', 'Pem', '--no-password',],
		{ stdio: 'inherit', }).status) {
		throw new Error("Could not create certificate.");
	}
}
const api = { target: 'https://localhost:7269/', secure: false }// https://vitejs.dev/config/
export default defineConfig({
	build: {
		target: 'esnext', // Ensure the target is ESNext to support top-level await
		outDir: 'dist',
		sourcemap: true, commonjsOptions: { include: ["tailwind.config.js", "node_modules/**"], },
	},
	optimizeDeps: { include: ["tailwind-config"], },
	plugins: [plugin()],
	resolve: { alias: { "tailwind-config": path.resolve(__dirname, "./tailwind.config.js"), '@': fileURLToPath(new URL('./src', import.meta.url)) } },
	server: { proxy: { '^/Uploads/*': api, '^/api/*': api, '^/login': api, }, port: 5173, https: { key: fs.readFileSync(keyFilePath), cert: fs.readFileSync(certFilePath), } }
})