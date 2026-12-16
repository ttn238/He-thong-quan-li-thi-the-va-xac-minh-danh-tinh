import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';

export default defineConfig({
    plugins: [react(), tailwindcss()],
    server: {
        port: 5173,
        proxy: {
            '/api/v1/identification/images': 'http://localhost:5001',
            '/api': 'http://localhost:5000',
        },
    },
});
