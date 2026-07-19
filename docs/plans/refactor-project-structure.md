## Problem Statement

The solution has 13 csproj files for what is effectively an empty Umbraco scaffold. The per-module Domain/Application/Infrastructure tri-split and the 4-project SharedKernel split (Abstractions/Domain/Application/Infrastructure) create project sprawl with zero payoff: every module project and every shared kernel project except `SharedKernel.Application` is a placeholder with no code. The `Result`/`Maybe` functional abstractions library (~90 files) lives in a project that nothing references yet. `ModuleName` is a placeholder module with three empty sub-projects. Three test projects exist with no test files.

This structure makes navigation noisy, IDE loading slow, and establishes a heavy template every new module must copy — three projects per module plus the shared kernel quartet — before writing a single line of business logic. The layering the projects enforce is purely structural; it doesn't encode module encapsulation (other modules can reference any layer) and doesn't prevent cross-module coupling.

The developer wants fewer projects, compiler-enforced module encapsulation via a public-API/implementation split, and architecture tests (NetArchTest) to enforce layering and module boundaries that project structure alone doesn't cover. The `Result`/`Maybe` abstractions should be retained and live in a single merged SharedKernel project with arch-test-enforced layering.

## Solution

**Project structure:** Each module becomes two projects — `<Module>.PublicAPI` (public contracts: interfaces, DTOs, domain abstractions, integration events) and `<Module>` (implementation with `Domain`/`Application`/`Infrastructure`/`Presentation` namespaces as folders). Other modules reference only the PublicAPI project; the Web host references the impl project for DI wiring. The Milan Jovanovic layer convention (Domain → Application → Infrastructure → Presentation) lives as namespaces inside each module's impl project, enforced by architecture tests rather than separate projects.

**Shared kernel:** The four SharedKernel projects collapse into one `SharedKernel` project with the same folder/namespace layering convention (`Abstractions`/`Domain`/`Application`/`Infrastructure`). The `Result`/`Maybe`/`RuntimeError`/`DomainError` abstractions are restored here under the `Application` namespace. Layering is enforced by architecture tests.

**Testing:** Per-module unit test projects (`<Module>.UnitTests`), one integration test project (`UmbracoMonolith.IntegrationTests`), and one architecture test project (`UmbracoMonolith.ArchitectureTests`) using NetArchTest. The orphaned `SharedKernel.Domain.UnitTests` is renamed to `SharedKernel.UnitTests` and targets the merged SharedKernel project.

**Placeholder cleanup:** The `ModuleName` placeholder module is deleted. The `Content` placeholder module is restructured into the 2-project pattern as the worked example. A `dotnet new` template for scaffolding new modules is filed as a follow-up issue (out of scope here). The `Migrations` placeholder stays.

**End state:** 11 projects (down from 13), but with meaningful structure: 2 module projects with a real encapsulation boundary, 1 shared kernel, arch tests enforcing both layer and module boundaries, and no empty placeholder modules.

## Commits

**Starting point:** Clean checkout of `main` at commit `1c05384`. Discard or stash the current uncommitted working-tree changes — they represent an earlier incomplete experiment that this plan supersedes. Every commit below leaves the solution building and all tests passing.

### Commit 1 — `refactor: merge four SharedKernel projects into one SharedKernel project`

Create `src/shared/SharedKernel/SharedKernel.csproj` as a single class library. Move all source files (`.cs` and `.editorconfig`) from the four existing projects into the new project directory, preserving the internal folder structure: `Abstractions/`, `Domain/`, `Application/` (containing `Result/`, `Maybe/`, `Error/` subfolders), and `Infrastructure/`. Keep the existing namespaces (`SharedKernel.Abstractions`, `SharedKernel.Domain`, `SharedKernel.Application`, `SharedKernel.Infrastructure`) — they become namespace-only layer markers inside the single project, matching the folder layout.

The new `SharedKernel.csproj` carries the union of package references from the four old projects: `Microsoft.Extensions.Configuration.Abstractions` and `Microsoft.Extensions.DependencyInjection.Abstractions` (from Infrastructure). The `Placeholder.cs` files in the old Domain and Infrastructure projects are dropped — the merged project has real code (Result/Maybe) so it compiles without them; empty folders are fine.

Delete the four old project directories entirely (`SharedKernel.Abstractions/`, `SharedKernel.Domain/`, `SharedKernel.Application/`, `SharedKernel.Infrastructure/`), including their `.csproj` and `packages.lock.json` files.

Update every project reference that pointed at any of the four old projects to point at the new `SharedKernel.csproj`: `Content.Application`, `Content.Infrastructure`, `ModuleName.Infrastructure` (and any other `ModuleName.*` sub-projects in the committed state), and `test/unit/SharedKernel.Domain.UnitTests`.

Update `UmbracoMonolith.slnx`: remove the four old SharedKernel project entries, add one entry for the new `SharedKernel` project under the `/src/shared/` solution folder.

Run `dotnet restore` to regenerate `packages.lock.json` for the new project. Run `dotnet build UmbracoMonolith.slnx -c Release` — build must succeed (all consumers are empty placeholder projects, so namespace changes are invisible to compilation; only project reference paths need to resolve). Run `dotnet test UmbracoMonolith.slnx` — passes (no test files exist yet, just empty test project scaffolds).

### Commit 2 — `refactor: collapse Content module from three projects to PublicAPI and impl`

Create `src/modules/Content/Content.PublicAPI/Content.PublicAPI.csproj` — a class library referencing `SharedKernel`. This project will hold public contracts (interfaces, DTOs, domain abstractions). Create the folder `src/modules/Content/Content.PublicAPI/Domain/`, `Application/` as empty namespace anchors (no files needed; folders establish the convention).

Create `src/modules/Content/Content/Content.csproj` — a class library referencing `SharedKernel` and `Content.PublicAPI`. This is the implementation project. Create folders `Domain/`, `Application/`, `Infrastructure/`, `Presentation/` as empty namespace anchors.

Delete the three old Content project directories: `Content.Domain/`, `Content.Application/`, `Content.Infrastructure/` (including `.csproj` and `packages.lock.json`).

Update `src/presentation/UmbracoMonolith.Web/UmbracoMonolith.Web.csproj`: replace the `Content.Infrastructure` project reference with a reference to `Content` (the impl project). The Web host wires module DI via the impl project's `DependencyInjection` extension class (to be added when real code arrives).

Update `test/unit/Content.UnitTests/Content.UnitTests.csproj`: replace the `Content.Application` reference with a reference to `Content` (impl). Unit tests target domain and application behavior, which lives in the impl project.

Update `UmbracoMonolith.slnx`: remove the three old Content project entries. Add `Content.PublicAPI` and `Content` under the `/src/modules/Content/` solution folder.

Run `dotnet restore` and `dotnet build UmbracoMonolith.slnx -c Release` — build succeeds. Run `dotnet test` — passes.

### Commit 3 — `refactor: delete ModuleName placeholder module`

Delete the entire `src/modules/ModuleName/` directory (all sub-projects and files). This placeholder has no code and no tests; it exists only as a structural example. The Content module (now restructured in Commit 2) serves as the worked example of the 2-project pattern. A `dotnet new` template for scaffolding new modules will be filed as a separate follow-up issue.

Remove all `ModuleName.*` entries from `UmbracoMonolith.slnx`. Remove the `/src/modules/ModuleName/` solution folder if present.

Run `dotnet restore` and `dotnet build UmbracoMonolith.slnx -c Release` — build succeeds (nothing referenced ModuleName except possibly the old SharedKernel projects, now merged). Run `dotnet test` — passes.

### Commit 4 — `refactor: rename SharedKernel.Domain.UnitTests to SharedKernel.UnitTests`

Rename the project directory `test/unit/SharedKernel.Domain.UnitTests/` to `test/unit/SharedKernel.UnitTests/` via `git mv` (preserves history). Rename the `.csproj` file inside to `SharedKernel.UnitTests.csproj`. Update the `<Project>` element and any assembly name inside the csproj to match.

The project already references the merged `SharedKernel` project (from Commit 1). Its purpose broadens: it now tests the entire SharedKernel surface — `Result`/`Maybe` behavior, `RuntimeError`/`DomainError` construction, and any future shared domain/application logic.

Update `UmbracoMonolith.slnx`: replace the `SharedKernel.Domain.UnitTests` entry with `SharedKernel.UnitTests` under `/test/unit/`.

Run `dotnet restore` and `dotnet build` — succeeds. Run `dotnet test` — passes (still no test files, just the scaffold).

### Commit 5 — `test: add UmbracoMonolith.ArchitectureTests project with NetArchTest`

Create `test/architecture/UmbracoMonolith.ArchitectureTests/UmbracoMonolith.ArchitectureTests.csproj` — a test project using xUnit, AwesomeAssertions, and `NetArchTest` (add the `NetArchTest.Rules` package version to `Directory.Packages.props`). Add the standard test SDK packages matching the existing test projects.

Add project references to all `src/` projects: `SharedKernel`, `Content.PublicAPI`, `Content`, and `UmbracoMonolith.Web`. The arch tests need visibility into all assemblies whose boundaries they assert.

Add a single sanity-check test file: a test asserting the solution has no circular project references (using NetArchTest's `Types.In_CURRENT_ASSEMBLY` or assembly-scanning predicates). This proves the project is wired correctly and NetArchTest is functional.

Update `UmbracoMonolith.slnx`: add a `/test/architecture/` solution folder and the new project entry.

Run `dotnet restore`, `dotnet build`, `dotnet test` — the sanity test passes.

### Commit 6 — `test: add module boundary architecture tests`

Add test classes to `UmbracoMonolith.ArchitectureTests` asserting module encapsulation rules:

- **Modules must not reference another module's implementation project.** Each module's impl project (`Content`) must not depend on any other module's impl project. Enforced by checking that types in `Content.*` namespaces do not depend on types in other module impl namespaces. Since there's currently only one module, this test asserts the rule structurally and will catch violations when a second module is added.

- **Modules may only reference another module's PublicAPI project.** Types in a module's impl namespace may depend on types in another module's `*.PublicAPI` namespace. This is the allowed cross-module coupling path.

- **The Web host may reference module impl projects** (for DI wiring) but module impl projects must not reference the Web host.

- **Module impl projects must reference their own PublicAPI project.** `Content` references `Content.PublicAPI`.

Each rule is a separate test method with a descriptive `Method_Should_ExpectedBehavior` name. Tests use NetArchTest predicate chains and AwesomeAssertions `.Should().Satisfy(...)` or `.Should().BeEmpty()` on the violating-types list.

Run `dotnet test` — all arch tests pass (no violations exist in the current empty-module state; the tests establish the rules for future code).

### Commit 7 — `test: add layer boundary architecture tests`

Add test classes asserting the Milan Jovanovic layer convention inside each module and inside SharedKernel:

- **Domain must not depend on Application, Infrastructure, or Presentation.** Types in `*.Domain` namespaces must not reference types in `*.Application`, `*.Infrastructure`, or `*.Presentation` namespaces.

- **Application must not depend on Infrastructure or Presentation.** Types in `*.Application` may depend on `*.Domain` and `*.Abstractions` but not `*.Infrastructure` or `*.Presentation`.

- **Infrastructure may not depend on Presentation.** Types in `*.Infrastructure` may depend on `*.Application` and `*.Domain` but not `*.Presentation`.

- **Presentation may depend on Application and Domain but not Infrastructure internals.** (Adjust based on whether you want Presentation→Infrastructure coupling allowed; Milan's pattern typically forbids it.)

- **SharedKernel layering:** The same rules apply inside `SharedKernel.*` namespaces — `SharedKernel.Domain` must not depend on `SharedKernel.Application` or `SharedKernel.Infrastructure`; `SharedKernel.Application` (where Result/Maybe live) must not depend on `SharedKernel.Infrastructure`.

Each rule is parameterized over all modules (currently just `Content` and `SharedKernel`) so adding a module automatically extends coverage. Use NetArchTest namespace-filter predicates.

Run `dotnet test` — all arch tests pass.

### Commit 8 — `docs: update AGENTS.md and README for new project structure`

Update `AGENTS.md`:
- **Repository Layout** section: replace the per-module Domain/Application/Infrastructure description with the 2-project-per-module pattern (`<Module>.PublicAPI` + `<Module>`). Update the `src/shared/*` description to reflect the single merged `SharedKernel` project. Remove references to `ModuleName`. Add `test/architecture/*` to the test layout.
- **Architecture and Dependency Guidelines** section: update the layering rule to describe namespace-based layering inside module impl projects, enforced by architecture tests. Add a rule: "Other modules reference only a module's PublicAPI project; never its impl project." Add: "Module layering (Domain → Application → Infrastructure → Presentation) is namespace-based and enforced by NetArchTest rules in `test/architecture/UmbracoMonolith.ArchitectureTests`."
- **Test** section: add the architecture test project to the test commands. Note that architecture tests run as part of `dotnet test UmbracoMonolith.slnx`.

Update `README.md`:
- **Structure** section: reflect the new 2-project-per-module layout, single SharedKernel project, and architecture test project. Remove the "Domain/Application/Infrastructure" split description.

No code changes. Run `dotnet build` — succeeds. Run `dotnet test` — passes.

---

After all commits: run the agent workflow checklist from `AGENTS.md`:
1. `dotnet csharpier check .`
2. `dotnet build UmbracoMonolith.slnx -c Release`
3. `dotnet test UmbracoMonolith.slnx`

File a follow-up GitHub issue for the `dotnet new` module template (separate from this refactor).

## Decision Document

- **Module structure — 2 projects per module (`<Module>.PublicAPI` + `<Module>`).** The PublicAPI project holds public contracts (interfaces, DTOs, domain abstractions, integration events). The impl project holds Domain/Application/Infrastructure/Presentation as namespaces/folders. Other modules reference only PublicAPI; the Web host references impl for DI wiring. This gives compiler-enforced module encapsulation (the primary goal) while reducing projects from 3 per module to 2.

- **SharedKernel — single merged project, no PublicAPI/impl split.** The four old projects (Abstractions/Domain/Application/Infrastructure) merge into one `SharedKernel` project with the same four namespaces as folder/layer markers. SharedKernel is cross-cutting, not a module — the API/impl split doesn't map cleanly, and it's currently just the Result/Maybe library. One project, arch-test-enforced layering inside.

- **Layer convention — namespaces, not projects.** The Milan Jovanovic layer pattern (Domain → Application → Infrastructure → Presentation) lives as namespaces inside each module's impl project and inside SharedKernel. Architecture tests (NetArchTest) enforce the dependency direction: Domain → Application → Infrastructure → Presentation, no back-references. This replaces the old project-per-layer enforcement.

- **Result/Maybe library — fully restored into SharedKernel.Application namespace.** All ~90 files (Result, Result\<T\>, Maybe, Maybe\<T\>, RuntimeError, DomainError, Success, Failure, Some, None, and all combinator extensions) are moved from the old `SharedKernel.Application` project into the merged `SharedKernel` project under the `Application/` folder with namespace `SharedKernel.Application`. Architecture tests layer-lock them: domain code may use `SharedKernel.Application` Result types; infrastructure may not leak into domain, etc.

- **ModuleName placeholder — deleted.** No code, no tests, no purpose once Content serves as the worked example. A `dotnet new` template for new-module scaffolding is filed as a follow-up issue (out of scope here).

- **Content module — kept and restructured.** Becomes the worked example of the 2-project pattern. Both projects are empty shells (no business code yet) but establish the convention for future modules.

- **Migrations placeholder — kept.** Referenced by AppHost with `IsAspireProjectResource="false"`. It's the designated home for EF Core migrations. Removing it now means re-adding it later.

- **Test project naming — `<Module>.UnitTests` + `UmbracoMonolith.IntegrationTests` + `UmbracoMonolith.ArchitectureTests`.** Per-module unit test projects mirror module structure. `SharedKernel.Domain.UnitTests` renamed to `SharedKernel.UnitTests` (broader scope: tests the whole SharedKernel surface, not just domain). Architecture tests in a dedicated project under `test/architecture/`.

- **Unit test project references — impl project, not PublicAPI.** `Content.UnitTests` references `Content` (impl) to test domain and application behavior directly. Tests assert through public API surfaces where possible but have impl access for internal behavior. `SharedKernel.UnitTests` references `SharedKernel`.

- **Architecture test tool — NetArchTest.Rules.** Lightweight predicate-based architecture testing library that integrates with xUnit. Asserts namespace dependency rules, layer invariants, and module isolation. No test runner changes needed.

- **Architecture test project references — all src projects.** The arch test project references `SharedKernel`, `Content.PublicAPI`, `Content`, and `UmbracoMonolith.Web` to scan their assemblies for boundary violations.

- **No behavior changes — pure structural refactor.** No runtime, API, or Umbraco configuration changes. The RazorCompileOnBuild/appsettings/AppHost tweaks present in the working-tree experiment are out of scope (orthogonal to structure).

- **Git history — moves over delete-and-recreate.** Use `git mv` for file/directory relocations so renames track in history. Applies to the SharedKernel file migration and the test project rename.

## Testing Decisions

- **What makes a good test here:** Architecture tests assert structural invariants (namespace dependency direction, module encapsulation, no circular references) — they test the *rules of the codebase*, not implementation details. They fail when a developer adds a forbidden dependency (e.g., Domain referencing Infrastructure, or one module referencing another's impl). Unit tests for SharedKernel (Result/Maybe) test external behavior: success/failure construction, mapping, matching, unwrapping, error propagation — not internal state machines.

- **Modules tested:** `SharedKernel.UnitTests` tests the Result/Maybe/RuntimeError/DomainError public API. `Content.UnitTests` will test Content domain and application behavior once business code exists (currently empty scaffold). `UmbracoMonolith.IntegrationTests` verifies Web host wiring and Umbraco runtime behavior. `UmbracoMonolith.ArchitectureTests` enforces layer and module boundaries across all src projects.

- **Prior art in the codebase:** None — all three existing test projects are empty scaffolds (csproj + packages.lock.json, no `.cs` files). The test project structure (xUnit + AwesomeAssertions + coverlet.collector + Microsoft.NET.Test.Sdk) is established in the existing csproj files and is reused verbatim for the new architecture test project, with NetArchTest.Rules added.

- **Architecture test granularity:** Each boundary rule is a separate test method with `Method_Should_ExpectedBehavior` naming, matching the convention in `AGENTS.md`. Rules are parameterized over modules so adding a module extends coverage automatically. Tests produce a list of violating types on failure (via NetArchTest predicates + AwesomeAssertions), making failures actionable.

## Out of Scope

- **`dotnet new` module template.** Converting the example module into a reusable `dotnet new` template (template.json, parameter substitution, packing) is a separate piece of work. File a follow-up issue after this refactor lands.

- **RazorCompileOnBuild / RazorCompileOnPublish config changes.** The working-tree experiment flipped these from `false` to `true` and added Umbraco Runtime mode settings to appsettings. These are deployment/runtime concerns orthogonal to project structure. Handle in a separate change.

- **AppHost `ContainerLifetime.Persistent` removal.** Present in the working tree but unrelated to structural refactor.

- **Writing actual Result/Maybe unit tests.** The refactor restructures the projects and adds the test project scaffold. Writing comprehensive tests for the Result/Maybe library is the first task after the refactor lands — it's real test work, not structural scaffolding. The `SharedKernel.UnitTests` project is ready to receive them.

- **Writing Content module business code.** The Content module remains an empty shell establishing the 2-project pattern. Real domain/application code is a separate effort.

- **Adding a second module.** The architecture tests are written to cover multiple modules, but only Content exists. A second module will validate the arch test rules in practice.

## Further Notes

- **Starting state:** The working tree currently has 94 uncommitted changes representing an incomplete earlier experiment (deletes Content tri-split, deletes ModuleName, deletes all Result/Maybe files). This plan supersedes that experiment. Execute from a clean checkout of `main` at `1c05384` — stash or discard the current working-tree changes first.

- **Lock files:** `RestorePackagesWithLockFile=true` is set in `Directory.Build.props`. After each structural commit, run `dotnet restore` to regenerate `packages.lock.json` for new/changed projects and delete stale lock files for removed projects. Commit the regenerated lock files.

- **NetArchTest package version:** Add `<PackageVersion Include="NetArchTest.Rules" Version="..." />` to `Directory.Packages.props` in Commit 5. Pick the latest stable version at execution time.

- **Project count:** 13 → 11. The reduction is modest in raw numbers, but the structural improvement is significant: compiler-enforced module encapsulation (PublicAPI/impl split), no empty placeholder modules, no 4-project shared kernel sprawl, and architecture tests covering both layer and module boundaries that the old project structure didn't enforce at all.
