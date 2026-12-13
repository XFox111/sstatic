import { griffel } from "@griffel/vite-plugin";
import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
	plugins: [
		react(),
		griffel({
			include: [/src\//, /node_modules\/@fluentui\//]
		})
	],
	build: {
		chunkSizeWarningLimit: 1000
	},
	base: "./"
});
