import { defineConfig } from "orval";

export default defineConfig({
	petstore: {
		output: {
			mode: "tags-split",
			target: "frontend/api/urlmonitor.ts",
			schemas: "frontend/api/model",
			client: "react-query",
			mock: true,
		},
		input: {
			target: `${process.env.BACKEND_URL || "http://localhost:6767"}/openapi/v1.json`,
		},
	},
});
