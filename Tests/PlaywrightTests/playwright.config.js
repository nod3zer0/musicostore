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

  // Start the MVC app locally; CI starts it as a separate workflow service.
  ...(process.env.CI ? {} : {
    webServer: {
      command: `dotnet run --project "${__dirname}/../../MusicoStore.Web"`,
      url: 'http://localhost:5085',
      reuseExistingServer: true,
      timeout: 120000,
    },
  }),
});
