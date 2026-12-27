import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import packageJson from './package.json'

// https://vite.dev/config/
export default defineConfig(({ command, mode }) => {
  const env = loadEnv(mode, '.', '')
  const basePath = command === 'build'
    ? env.VITE_APP_BASE_PATH || '/controlepessoal/'
    : '/controlepessoal/'
  const appVersion = packageJson.version
  const buildTimestamp = env.BUILD_TIME?.trim() || new Date().toISOString()

  return {
    plugins: [
      {
        name: 'app-version-asset',
        generateBundle() {
          this.emitFile({
            type: 'asset',
            fileName: 'version.json',
            source: JSON.stringify(
              {
                version: appVersion,
                buildTime: buildTimestamp,
              },
              null,
              2,
            ),
          })
        },
      },
      react(),
    ],
    base: basePath,
  }
})
