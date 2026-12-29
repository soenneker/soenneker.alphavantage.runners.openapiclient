[![](https://img.shields.io/github/actions/workflow/status/soenneker/Soenneker.AlphaVantage.Runners.OpenApiClient/build-and-test.yml?style=for-the-badge)](https://github.com/soenneker/Soenneker.AlphaVantage.Runners.OpenApiClient/actions/workflows/build-and-test.yml)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/Soenneker.AlphaVantage.Runners.OpenApiClient/daily-automatic-update.yml?style=for-the-badge&label=Daily%20Update)](https://github.com/soenneker/Soenneker.AlphaVantage.Runners.OpenApiClient/actions/workflows/daily-automatic-update.yml)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.AlphaVantage.Runners.OpenApiClient
### A runner that regenerates and updates Soenneker.AlphaVantage.OpenApiClient.

This runner executes a GitHub action that updates another project. It's not meant for consumption.

## Regeneration

The runner uses Soenneker.OpenApi.Converters.Mcp to convert Alpha Vantage tool schemas into OpenAPI 3.1, then runs Kiota. The scheduled workflow reads the ALPHAVANTAGE__APIKEY repository secret. Discovery lists tools without executing them.

For a local build, install Kiota and set AlphaVantage__OutputDirectory to a checkout of soenneker.alphavantage.openapiclient. This mode writes generated files and builds the client without committing or pushing. Set AlphaVantage__ToolsFile to a saved tools/list JSON response for offline discovery, or set AlphaVantage__ApiKey for hosted discovery.
