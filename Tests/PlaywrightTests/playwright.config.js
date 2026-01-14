// @ts-check
const { defineConfig, devices } = require('@playwright/test');

module.exports = defineConfig({
  testDir: './',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 2 : 0,
  workers: process.env.CI ? 1 : undefined,
  reporter: 'html',

  use: {
    baseURL: 'http://localhost:5085',
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
  },

  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
    {
      name: 'firefox',
      use: { ...devices['Desktop Firefox'] },
    },
  ],

  // WebServer config: only use locally, not in CI
  // In CI, start the server separately via .gitlab-ci.yml
  ...(process.env.CI ? {} : {
    webServer: {
      command: 'dotnet run --project MusicoStore.Web',
      url: 'http://localhost:5085',
      reuseExistingServer: true,
      timeout: 120000,
    },
  }),
});
