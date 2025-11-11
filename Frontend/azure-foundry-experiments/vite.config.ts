import react from '@vitejs/plugin-react';
import { defineConfig } from 'vite';

// https://vite.dev/config/
export default defineConfig(({ command }) => {
  const isProduction = command === 'build';
  const outputDir = process.env.VITE_OUTPUT_DIR || '../../AzureFoundryExperiments.Web/wwwroot';

  return {
    plugins: [react()],
    build: {
      outDir: outputDir,
      emptyOutDir: true,
      sourcemap: true,
    },
    server: isProduction
      ? undefined
      : {
          proxy: {
            '/api': {
              target: 'https://localhost:7179',
              changeOrigin: true,
              secure: false,
            },
          },
        },
  };
});
