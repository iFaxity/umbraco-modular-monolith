# AGENTS.md
Guidance for coding agents operating in this repository.

## Scope
- Repo: `umbraco-modular-monolith`
- Stack: .NET 10, Umbraco 17, Aspire, xUnit, AwesomeAssertions
- Solution: `UmbracoMonolith.slnx`
- Runtime entrypoint: `tools/hosting/UmbracoMonolith.AppHost`

## Repository Layout
- `src/presentation/UmbracoMonolith.Web` - ASP.NET Core + Umbraco host
- `src/modules/Content/Content.PublicAPI` - public contracts (interfaces, DTOs, domain abstractions)
- `src/modules/Content/Content` - module implementation (Domain/Application/Infrastructure/Presentation as namespaces)
- `src/shared/SharedKernel` - shared kernel (Abstractions/Domain/Application/Infrastructure as namespaces)
- `tools/hosting/*` - Aspire AppHost + service defaults
- `tools/database/*` - migrations placeholder
- `test/unit/*` - unit tests
- `test/integration/*` - integration tests
- `test/architecture/*` - architecture tests (NetArchTest)

## Required Tooling
- .NET SDK `10.0.100` (`global.json`)
- Docker (local SQL Server through Aspire)
- Local tools from `.config/dotnet-tools.json`:
  - `husky`
  - `csharpier`
  - `dotnet-ef`

## Setup
```bash
dotnet tool restore
dotnet restore UmbracoMonolith.slnx
```

## Build/Lint/Test Commands
### Build
```bash
dotnet build UmbracoMonolith.slnx
dotnet build UmbracoMonolith.slnx -c Release
```
- Release treats warnings as errors (`Directory.Build.props`).
- Code analysis is enabled and enforced in build.

### Run
```bash
dotnet run --project tools/hosting/UmbracoMonolith.AppHost
```

### Lint/Format
```bash
dotnet csharpier check .
dotnet csharpier format .
```
- Pre-commit formats staged C# and config/project files with CSharpier.
- VS Code is configured for format-on-save with CSharpier.

### Test
Run all tests:
```bash
dotnet test UmbracoMonolith.slnx
```
Run one test project:
```bash
dotnet test test/unit/Content.UnitTests/Content.UnitTests.csproj
```
Run a single test (exact fully-qualified name):
```bash
dotnet test test/unit/Content.UnitTests/Content.UnitTests.csproj --filter "FullyQualifiedName=Content.UnitTests.ContentItemTests.Create_Should_Normalize_Slug"
```
Run all tests in one class / partial match:
```bash
dotnet test test/unit/Content.UnitTests/Content.UnitTests.csproj --filter "FullyQualifiedName~ContentItemTests"
```
List tests without running:
```bash
dotnet test test/unit/Content.UnitTests/Content.UnitTests.csproj --list-tests
```

## Architecture and Dependency Guidelines
- Keep layers: Domain -> Application -> Infrastructure -> Presentation (namespace-based inside module impl projects).
- Module layering is enforced by NetArchTest rules in `test/architecture/UmbracoMonolith.ArchitectureTests`.
- Other modules reference only a module's PublicAPI project; never its impl project.
- The Web host references module impl projects for DI wiring.
- Keep registrations in `DependencyInjection` extension classes.
- Wire modules in `src/presentation/UmbracoMonolith.Web/Program.cs`.
- Put cross-cutting concerns in `src/shared/SharedKernel`.
- Avoid circular project references.
- Prefer existing module/layer patterns over new architectural styles.

## Code Style Guidelines
### Formatting and language features
- Use CSharpier as source of truth for formatting.
- Use file-scoped namespaces.
- Keep nullable reference types enabled and respected.
- Keep implicit usings enabled unless there is a strong reason not to.
- Do not manually fight formatter output.

### Imports/usings
- Keep `using` directives at file top.
- Remove unused usings.
- Keep ordering consistent and readable.
- Do not rely on organize-imports; VS Code settings disable auto organization.

### Types and API design
- Use explicit types in public signatures and domain boundaries.
- Use `var` for obvious local assignments.
- Use `IResult`/`IResult<T>` and `Result` for success/failure flows.
- Use `IMaybe<T>` and `Maybe` for optional value flows.
- Apply `notnull` constraints where required by shared abstractions.

### Naming conventions
- PascalCase: classes, records, methods, properties.
- camelCase: locals and parameters.
- Interfaces use `I` prefix.
- Constants can use `UPPER_SNAKE_CASE`.
- Tests use `Method_Should_ExpectedBehavior` naming.

### Error handling
- Validate arguments with `ThrowIfNull` and `ThrowIfNullOrWhiteSpace`.
- Return expected failures with `Result.Failure(...)`.
- Use `Result.Execute(...)` wrappers to map exceptions to `RuntimeError`.
- Throw only for exceptional/misuse paths (invalid state, invalid unwrap).
- Preserve failure details when converting between Maybe/Result.

### Testing conventions
- Test framework: xUnit.
- Assertion library: AwesomeAssertions.
- Keep tests deterministic and isolated.
- Unit tests target domain/application behavior.
- Integration tests verify wiring/runtime behavior.

## Git Hooks and Commit Rules
- Husky is installed via build targets unless `HUSKY=0`.
- Pre-commit runs CSharpier.
- Commit message linting is enabled in `.husky/scripts/commit-lint.csx`.
- Allowed conventional commit types:
  `build|feat|ci|chore|docs|fix|perf|refactor|revert|style|test`

## Agent Workflow Checklist
Run before handoff:
1. `dotnet csharpier check .`
2. `dotnet build UmbracoMonolith.slnx -c Release`
3. `dotnet test UmbracoMonolith.slnx`
For quick iteration, run smallest affected project/test first, then full suite.

## Cursor and Copilot Rule Files
- `.cursor/rules/`: not found
- `.cursorrules`: not found
- `.github/copilot-instructions.md`: not found
If these files are added later, update this file and treat them as high-priority repository guidance.
