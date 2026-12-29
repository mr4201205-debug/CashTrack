import { resolve } from "node:path"
import tailwindcss from "@tailwindcss/vite"
import react from "@vitejs/plugin-react"
import { defineConfig } from "vite"

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    alias: {
      "@": resolve(import.meta.dirname, "./src"),
    },
    },
  server: {
        port: 5173,
        // The browser only ever talks to this dev server (one origin). Requests to /api and
        // /health are forwarded to the ASP.NET Core API. 
        proxy: {
            "/api": { target: "https://localhost:7100", secure: false },
            "/health": { target: "https://localhost:7100", secure: false },
        },
    }
})
