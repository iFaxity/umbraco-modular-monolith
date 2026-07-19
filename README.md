# UmbracoMonolith

Umbraco 17 modular monolith template on .NET 10, following a Milan Jovanovic style structure with `src/`, `test/`, and `tools/`.

## Structure

- `src/presentation` - app host layer for Umbraco web runtime.
- `src/shared/SharedKernel` - shared kernel (Abstractions/Domain/Application/Infrastructure as namespaces).
- `src/modules/Content/Content.PublicAPI` - public contracts (interfaces, DTOs, domain abstractions).
- `src/modules/Content/Content` - module implementation (Domain/Application/Infrastructure/Presentation as namespaces).
- `tools/hosting` - Aspire AppHost + ServiceDefaults.
- `tools/database` - migration project placeholder.
- `test/unit` and `test/integration` - xUnit tests with AwesomeAssertions.
- `test/architecture` - architecture tests with NetArchTest.

## Prerequisites

- .NET SDK 10.0.100
- Docker (for local SQL Server container via Aspire)

## Run

```bash
dotnet restore UmbracoMonolith.slnx
dotnet run --project tools/hosting/UmbracoMonolith.AppHost
```

Then open the Umbraco site URL shown by Aspire and complete the installer.

## Umbraco MCP server

This repository includes a project-level MCP config at `.mcp.json` that registers `umbraco-mcp` using `@umbraco-cms/mcp-dev@17.1`.

### 1) Prerequisite

- Install Node.js 22+ (required by the Umbraco MCP server).

### 2) Create an Umbraco API user

In Umbraco Backoffice, create an API user with the permissions you want the AI tool to use, then copy:

- Client ID
- Client Secret

### 3) Update `.mcp.json`

Set these values in `.mcp.json`:

- `UMBRACO_CLIENT_ID`
- `UMBRACO_CLIENT_SECRET`
- `UMBRACO_BASE_URL` (for this repo, `https://localhost:44370` when running the web profile directly)

If your local certificate is untrusted for your MCP client, keep `NODE_TLS_REJECT_UNAUTHORIZED=0` for local dev only.

### 4) Restart your MCP host

Restart your MCP-capable client (for example, Claude Code / GitHub Copilot / Cursor) so it reloads `.mcp.json`.

## Test

```bash
dotnet test UmbracoMonolith.slnx
```
