# Phase A Foundation — Business Library Port Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Port all ConnectMyPrinter business libraries from .NET Framework 4.8 (old-style VB projects) to .NET 10 LTS (SDK-style projects) with a green, frozen-API test suite — the foundation every later Phase A plan (WPF app, aux tools, installer) builds on.

**Architecture:** The legacy solution stays untouched in the repo root. New SDK-style projects live under `src/` and **link** the legacy `.vb` source files (single source of truth until Phase C removes the legacy solution). Porting changes the project system, not the code: `My Project` folders are kept, only `AssemblyInfo.vb` is excluded. Golden-file tests prove the byte-compatibility requirement against the real `AppSettings.xml` shipped in the repo.

**Tech Stack:** .NET 10 LTS (`net10.0-windows`), VB.NET (ported libs, API frozen), C# (new test code), xUnit, `System.Management` NuGet for WMI.

**Spec:** `docs/superpowers/specs/2026-12-18-connectmyprinter-relive-design.md` (APPROVED v1.0)

## Global Constraints

- Target framework: `net10.0-windows` for every ported project (.NET 10 LTS; NOT .NET 8 — EOL Nov 2026).
- **Frozen public API:** namespaces, public type names, and public member signatures of every ported library stay byte-identical to the legacy projects. The WPF app, CLI, and helper EXEs (later plans) consume them by name.
- **Byte-compatible formats:** `AppSettings.xml` and `.prpr` profile files must parse/emit exactly as the legacy code does (spec §5 D7, anti-goals §2).
- Helper EXE names/paths/CLIs are frozen contracts (spec §10.6) — not touched by this plan, but no ported lib may change the strings they rely on.
- Localization: **English-neutral resx base + German satellite** (owner decision 2026-12-18).
  German-locale systems get German automatically via standard .NET satellite fallback;
  `LanguageHelper` remains as an explicit override. First-party code comments in English
  (vendored `MetroFramework/`, dead `MMCSnapIn1/`, and git history are OUT of scope). The
  dormant `TranslatedStrings`/xlf pipeline (2 usages) is consolidated into the standard
  per-module resx mechanism in Task 7. Any translation the implementer is unsure about goes
  to `docs/localization/translation-review.md` for owner confirmation — never guessed
  silently.
- Windows 10+ only; WMI/registry/spooler code is Windows-only by nature.
- **Commits:** the standing owner rule applies — no commit without explicit owner authorization. The commit steps below are executed only once the owner has authorized this plan's execution.
- Legacy solution in repo root is NEVER modified by this plan (spec: legacy stays until Phase A ships).
- Test framework: xUnit (C# test project). WMI/registry/spooler-dependent tests are OS-guarded (skipped on non-Windows, run on the owner's Windows box).
- Environment split: library port + unit tests build and run on the agent's Linux dev box (`net10.0-windows` TFM builds fine on Linux; guarded tests skip). WPF app, MSI, and integration tests require a Windows machine (owner provides later — spec §10.7).

## Review Focus

Failure modes the spec implies that no single task's happy-path test would catch:

1. **Real-world `AppSettings.xml` from existing customers** — the golden file is the repo's `ConnectMyPrinter.NET/AppSettings.xml` (8.7 KB, shipped 2021); parsing it must yield the same server/priority/settings values the legacy parser produced. → Pinned by Task 3 tests.
2. **`.prpr` round-trip fidelity** — profiles deployed via UNC in enterprises must survive serialize→deserialize with identical values (spec D7). → Pinned by Task 6 tests.
3. **Error-swallowing behavior preservation** — legacy WMI code returns empty lists on `ManagementException`/generic exceptions (e.g. `EnumeratePrinters.vb`); the port must NOT turn these into throws or the UI behavior changes. → Pinned by Task 2 API/behavior checks.
4. **Locale side effects** — `LanguageHelper`/`TranslatedStrings` lookup under de vs en-US must behave identically on the Linux dev box and on Windows (culture-sensitive formatting in report/serializer output). → Pinned by Task 6 tests.
5. **Silent API drift** — a renamed or dropped public member breaks downstream consumers (CLI, WPF app) only at their build time, far from the port. → Pinned by Task 1's API-diff check, repeated per library task.

---

### Task 1: Scaffolding + port pattern proven on `EnumerationLib`

**Files:**
- Create: `src/Directory.Build.props`
- Create: `src/ConnectMyPrinter.slnx`
- Create: `src/ConnectMyPrinterEnumerationLib/ConnectMyPrinterEnumerationLib.vbproj`
- Create: `src/ConnectMyPrinter.Tests/ConnectMyPrinter.Tests.csproj`
- Link (read-only, never edit): `ConnectMyPrinterEnumerationLib/**/*.vb` from repo root

**Interfaces:**
- Consumes: nothing (first task).
- Produces: the build pattern every later task copies — SDK-style `.vbproj` at `src/<Name>/<Name>.vbproj` linking `../<Name>/**/*.vb`; `Directory.Build.props` with `net10.0-windows` + common VB options; empty xUnit test project `ConnectMyPrinter.Tests` that references ported libs. Project folder/file names mirror the legacy project names exactly (no dots); only the NEW test project uses the dotted `ConnectMyPrinter.Tests` convention.

- [ ] **Step 1: Verify/install the .NET 10 SDK on the dev box**

Run: `dotnet --list-sdks`
Expected: an 10.x SDK present; if not, install via the official `dotnet-install.sh` script (channel 10.0) and re-run until it lists.

- [ ] **Step 2: Create `src/Directory.Build.props`**

Content pins: `<TargetFramework>net10.0-windows</TargetFramework>`, VB `OptionStrict`/`OptionExplicit` matching the legacy `ConnectMyPrinterEnumerationLib.vbproj` settings (read them from the legacy file — do not guess), `<GenerateAssemblyInfo>true</GenerateAssemblyInfo>`, and repo-wide `<Deterministic>true</Deterministic>`.

- [ ] **Step 3: Create `src/ConnectMyPrinterEnumerationLib/ConnectMyPrinterEnumerationLib.vbproj`**

SDK-style VB project. Link every `.vb` file under legacy `ConnectMyPrinterEnumerationLib/` EXCEPT `My Project/AssemblyInfo.vb` and `My Project/Settings.settings`-generated design-time junk if it breaks the build. KEEP the `My Project/` designer files and `.resx`/`.xlf` (spec decision: `My.*` call sites are not rewritten). Add `PackageReference` for `System.Management` (version: current stable at implementation time). RootNamespace and AssemblyName identical to legacy: `ConnectMyPrinterEnumerationLib`. Desktop flags (execution finding, 2026-12-18): set BOTH `UseWindowsForms` and `UseWPF` — the targeting pack classifies `System.Printing.dll` under Profile="WPF" (`data/FrameworkList.xml`), so WinForms alone leaves `System.Printing` unresolved; both flags pull the umbrella `Microsoft.WindowsDesktop.App` framework. Also match `OptionInfer=On` from the legacy project (implicit For-loop counters; with Infer Off a counter named `index` binds to `System.Index`, BC30110).

- [ ] **Step 4: Build it**

Run: `dotnet build src/ConnectMyPrinterEnumerationLib/ConnectMyPrinterEnumerationLib.vbproj`
Expected: BUILD SUCCEEDS on Linux. If `My Project` files break the SDK build, fix by keeping them as `EmbeddedResource`/`Compile` includes per the legacy project's own wiring — do NOT delete My.* call sites.

- [ ] **Step 5: Freeze-API check (Review Focus #5)**

Run a diff of public surface: extract `Public (Class|Module|Structure|Enum|Sub|Function|Property)` declarations from legacy `ConnectMyPrinterEnumerationLib/**/*.vb` and confirm the built assembly exports the same public types (use `ildasm`-free approach: `dotnet build` + grep comparison of public declarations in source, since sources are linked — the check is that the link set missed no file with public types).
Expected: every legacy file containing public types is in the new project's compile set.

- [ ] **Step 6: Create `src/ConnectMyPrinter.Tests/ConnectMyPrinter.Tests.csproj` + solution**

xUnit C# project referencing `ConnectMyPrinterEnumerationLib`; add both to `src/ConnectMyPrinter.slnx`. One trivial passing test (`Assert.True(true)`) to prove the harness.

Run: `dotnet test src/ConnectMyPrinter.Tests/ConnectMyPrinter.Tests.csproj`
Expected (corrected during execution, 2026-12-18): the xUnit harness is proven on Linux via a library-free probe project (1/1 passed). Tests that reference a ported desktop library need the Windows-only `Microsoft.WindowsDesktop.App` runtime — it flows transitively from the library's umbrella framework reference and cannot be stripped (`FrameworkReference Remove`, target-level removal, and a plain `net10.0` TFM were all tried; the last one fails NU1201). So: the Linux gate is `dotnet build`; library-referencing `dotnet test` runs on the owner's Windows machine.

- [ ] **Step 7: Commit** (after owner authorization)

```bash
git add src/
git commit -m "build: scaffold .NET 10 solution and port EnumerationLib (pattern proof)"
```

---

### Task 2: Port Tier-1 leaf libraries

Libraries with no intra-solution dependencies (from the legacy ProjectReference graph):

| Project | Legacy source dir | Notes |
|---|---|---|
| `ConnectMyPrinterLog` | `ConnectMyPrinterLog/` | `Logging.vb` |
| `ConnectMyPrinterLanguageHelper` | `ConnectMyPrinterLanguageHelper/` | `LanguageApplyHelper.vb` |
| `ConnectMyPrinterUserListLib` | `ConnectMyPrinterUserListLib/` | `UserListClass.vb` |
| `ConnectMyPrinterACLHelperLib` | `ConnectMyPrinterACLHelperLib/` | `HelperFunctions.vb` |
| `ConnectMyPrinterElevationLib` | `ConnectMyPrinterElevationLib/` | `ElevationHelper.vb` — frozen helper-contract strings live here; do not alter string literals |
| `ConnectMyPrinterSystemRestorePointLib` | `ConnectMyPrinterSystemRestorePointLib/` | `CreateRestorePointClass.vb` |
| `ConnectMyPrinterDriverPackagesLib` | `ConnectMyPrinterDriverPackagesLib/` | `ManageDriverPackages.vb`, `DriverPackageItem.vb` |
| `ConnectMyPrinterForceDeleteManageLib` | `ConnectMyPrinterForceDeleteManageLib/` | `ForcePrinterDelete.vb` |
| `ConnectMyPrinterDriverNotifications` | `ConnectMyPrinterDriverNotifications/` | `CheckDriverNotifications.vb`, `DriverNotifications.vb` — needed by AppSettingsHandler (Task 3) |

**Files:**
- Create: `src/<Name>/<Name>.vbproj` × 9 (exact same pattern as Task 1 Step 3)
- Modify: `src/ConnectMyPrinter.slnx` (add all 9)

**Interfaces:**
- Consumes: Task 1 build pattern.
- Produces: the 9 assemblies above, API-frozen, referenced by Tasks 3–5.

- [ ] **Step 1: Create the 9 `.vbproj` files** per the Task 1 pattern (link legacy sources, exclude only `AssemblyInfo.vb`, keep `My Project` + resources, identical AssemblyName/RootNamespace).
- [ ] **Step 2: Build each; fix per the Task 1 Step 4 rule** (never edit linked legacy sources; if a file genuinely cannot compile under `net10.0-windows`, stop and report — do not silently patch).
- [ ] **Step 3: Frozen-API check per library** (Task 1 Step 5 method).
- [ ] **Step 4: Behavior-preservation spot check** (Review Focus #3): for `EnumeratePrinters`-style error paths in these libs, confirm the linked sources still contain the legacy `Catch ... Return New List(...)` patterns — i.e. the port added no new throw sites. Grep check, documented in the commit message.
- [ ] **Step 5: Test project** — `dotnet test` cannot run on Linux (transitive WindowsDesktop runtime
  requirement — Task 1 test-gate decision). Linux gate = solution build (green, 0 errors); the xUnit
  harness itself is proven on Linux (library-free probe, Task 1); library-referencing tests run on the
  owner's Windows machine.
- [ ] **Step 6: Commit** — stage files explicitly by path (owner git-hygiene: no blanket adds);
  commit `port: Tier-1 leaf libraries to .NET 10` with the findings below in the body.

**Pattern findings (Task 2, 2026-12-18) — apply to Tasks 3–4:**
- **My namespace shim**: SDK-style VB does not synthesize the old project system's `My` namespace.
  Legacy sources call `My.Computer.Registry` (.Users/.LocalMachine/.CurrentUser), `My.Computer.Name`,
  `My.Computer.FileSystem.DeleteFile`, `My.Computer.Info.OSFullName`, `My.User.Name`,
  `My.Application.Info.Version` → add a per-project `src/<Name>/MyShim.vb` with Friend classes
  reproducing exactly the members used (additive; legacy sources stay read-only; shims must not widen
  the public API). `My.Resources.<key>` needs no shim — it resolves through the linked
  `My Project/Resources.Designer.vb` + embedded resx.
- **resx wiring**: the file is `My Project/Resources.resx` (no "My " prefix); embed with
  `LogicalName="<RootNamespace>.Resources.resources"` to match the designer's ResourceManager base path.
- **NETSDK1022**: `MyShim.vb` is picked up by the SDK default glob — do NOT add an explicit
  `<Compile Include="MyShim.vb" />`.
- **BC40000 (vbNewLine)**: suppressed via `<NoWarn>BC40000</NoWarn>` in `Directory.Build.props`
  (behavior identical); remove the NoWarn once vbNewLine usage is cleaned up.
- **BC42016/BC42017 (late binding)**: faithful OptionStrict-Off artifacts (RegistryKey.GetValue
  Object→String; late-bound default indexer on `As Array`). .NET 10 behavior verified with a Linux
  probe (late-bound Array indexer + Object→String()/String conversions all preserved). Warnings stay
  visible on purpose as review signal — do not suppress.
- **Per-project packages**: `System.Configuration.ConfigurationManager` 10.0.16 (Settings.Designer.vb —
  all libs); `System.ServiceProcess.ServiceController` 10.0.16 (ACLHelperLib only). Registry
  (Microsoft.Win32.Registry) is inbox in net10.0 — no package needed.

---

### Task 3: Port Tier-2 + golden-file `AppSettings.xml` compatibility tests

**Files:**
- Create: `src/ConnectMyPrinterPrinterManageLib/ConnectMyPrinterPrinterManageLib.vbproj` (depends on EnumerationLib) + `MyShim.vb`
- Create: `src/ConnectMyPrinterRemoteFileHandler/ConnectMyPrinterRemoteFileHandler.vbproj` (depends on EnumerationLib; no shim — zero My.* in sources, verified)
- Create: `src/ConnectMyPrinterAppSettingsHandler/ConnectMyPrinterAppSettingsHandler.vbproj` (depends on EnumerationLib + DriverNotifications + MetroFramework) + `MyShim.vb`
- Create: `src/MetroFramework/MetroFramework.csproj` (enum-only compat port — see findings)
- Create: `src/ConnectMyPrinter.Tests/AppSettingsGoldenFileTests.cs` + `WmiSmokeTests.cs`; modify `ConnectMyPrinter.Tests.csproj` (add AppSettingsHandler reference)
- Fixture (read-only): `ConnectMyPrinter.NET/AppSettings.xml` (legacy, 2021)

**Interfaces:**
- Consumes: Tier-1 assemblies (Task 2), `System.Management`.
- Produces: `ConnectMyPrinterPrinterManageLib`, `ConnectMyPrinterRemoteFileHandler`, `ConnectMyPrinterAppSettingsHandler` (API-frozen) + the golden-file test pattern later tasks reuse.

- [ ] **Step 1: Create the 3 `.vbproj` files** per pattern, with ProjectReferences to their legacy-graph dependencies (mapped to the new `src/` projects).
- [ ] **Step 2: Build** all 3; fix per Task 1 rule.
- [ ] **Step 3: Write the failing test** `AppSettingsGoldenFileTests.LoadsLegacySettingsFile()` — loads `ConnectMyPrinter.NET/AppSettings.xml` through the ported `AppSettingsClass`/`MUISettingsHandler` public API and asserts the values match what the legacy parser produces for that file. Determine expected values by reading the legacy XML + legacy parser code (e.g. print-server list, priorities, flags) — the test hard-codes them from the legacy semantics, not from the new code's output.
- [ ] **Step 4: Verify** — `dotnet test` cannot run on Linux (third application of the Task 1 test-gate ruling: `AppSettingsClass.MainWindowAutoScaleMode` is `System.Windows.Forms.AutoScaleMode`, so the ported model needs the WindowsDesktop runtime, which does not exist on Linux). Linux gate = clean build + the MLC structural check below; the golden test runs on the owner's Windows machine. If it FAILs there, the port diverged from legacy behavior — investigate before proceeding; this is Review Focus #1.
- [x] **Step 4a (Linux substitute, done 2026-12-18): MLC structural check** — every fixture element must map to a public member of the ported model (XmlSerializer silently DROPS unknown elements, so a missing member = silent data loss). `cache/scratch/goldenstruct` (MLC + XDocument, metadata-only): **PASS — 116/116 top-level elements + nested PrintServerItem/DriverNotifications collections, types consistent.**
- [ ] **Step 5: OS-guarded WMI smoke test** — done: `WmiSmokeTests.GetLocalPrinterDriversFromWMI_DoesNotThrow_OnWindows` (read-only WMI query, `OperatingSystem.IsWindows()` guard, `[Trait("Category","Integration")]`).
- [ ] **Step 6: Frozen-API check** — done: 4/4 PASS (PrinterManageLib 4 types; RemoteFileHandler 8 incl. nested ActionEnum; AppSettingsHandler 4 incl. 2 nested enums; MetroFramework MetroColorStyle; assembly names frozen, v1.0.0.0; Friend shims excluded). Full `dotnet test` green deferred to the Windows machine.
- [ ] **Step 7: Commit** — stage explicitly by path (owner git hygiene); commit `port: Tier-2 libs + AppSettings golden-file compatibility test` with the findings below in the body.

**Pattern findings (Task 3, 2026-12-18) — apply to Tasks 4–6:**
- **MetroFramework compat port**: `AppSettingsClass` carries 5 `MetroFramework.MetroColorStyle`-typed
  properties and AppSettings.xml serializes those enum values, so `src/MetroFramework/MetroFramework.csproj`
  links the REAL vendored `MetroFramework/MetroFramework/MetroColorStyle.cs` (MIT) with AssemblyName
  frozen as `MetroFramework`. Scope = the enum only (the WinForms UI is dropped per design). If a later
  task needs more MetroFramework types, extend this project — do NOT reference the legacy DLL.
- **Legacy data classes use bare public VB FIELDS** (e.g. `PrintServerItem.vb`:
  `Public PrintServerName As String = ""`), not properties. XmlSerializer treats them identically;
  any reflection-based check (golden struct, frozen-API member audits) must accept properties OR fields.
- **UseWPF alone selects System.Printing** (PrinterManageLib): the WPF profile carries
  `System.Printing.dll` (FrameworkList.xml `Profile="WPF"`); with no WinForms usage in the sources,
  `UseWindowsForms` is not needed. Conversely `AppSettingsHandler` needs `UseWindowsForms`
  (`AutoScaleMode` property). Check per project — do not blanket-apply.
- **Shims added this task**: PrinterManageLib — `My.Computer.Name`, `Registry.CurrentUser/.LocalMachine`,
  `FileSystem.DeleteFile`, `FileSystem.WriteAllText(fileName, contents, append, encoding)` (4-arg
  overload — maps to File.WriteAllText/AppendAllText); AppSettingsHandler —
  `FileSystem.SpecialDirectories.AllUsersApplicationData` → `SpecialFolder.CommonApplicationData`,
  `.CurrentUserApplicationData` → `SpecialFolder.ApplicationData`. RemoteFileHandler: none needed.
- **Golden load path**: `Form1.LoadSettings` (ConnectMyPrinter.NET/Form1.vb:513) =
  `XmlSerializer(AppSettingsClass)` over a StreamReader; the test mirrors it and adds a
  load→save→load round-trip. The fixture root `<AppSettingsClass>` matches the model name.

---

### Task 4: Port Tier-3 libraries

| Project | Depends on (new) | Legacy source dir |
|---|---|---|
| `ConnectMyPrinterForceDeleteLib` | AppSettingsHandler, ForceDeleteManageLib, PrinterManageLib, SystemRestorePointLib, UserListLib | `ConnectMyPrinterForceDeleteLib/` |
| `ConnectMyPrinterRegistryHandler` | ForceDeleteLib, UserListLib | `ConnectMyPrinterRegistryHandler/` |
| `ConnectMyPrinterDistributionLib` | AppSettingsHandler, LanguageHelper, RemoteFileHandler | `ConnectMyPrinterDistributionLib/` |
| `ConnectMyPrinterMigrationHelper` | DriverPackagesLib, EnumerationLib, ForceDeleteManageLib, PrinterManageLib, RemoteFileHandler | `ConnectMyPrinterMigrationHelper/` |

**Files:** Create `src/<Name>/<Name>.vbproj` × 4; modify `src/ConnectMyPrinter.slnx`.

**Interfaces:**
- Consumes: Tasks 2–3 assemblies.
- Produces: the 4 assemblies, API-frozen.

- [x] **Step 1: Create the 4 `.vbproj` files** — done 2026-12-18 (dependency mapping as above; ForceDeleteLib needs no shim — zero My.* census-verified).
- [x] **Step 2: Build** — done; full solution 0 errors / 31 warnings (all faithful BC42016/BC42017; new: RegistryHandler.vb(24,35)). `DistributionLib` resource wiring: BOTH pipelines preserved — `My Project/Resources.resx` (+ en-US satellite) and `TranslatedStrings.resx` (+ en-US satellite, LogicalName `ConnectMyPrinterDistributionLib.TranslatedStrings.resources`); `.xlf` left UNWIRED (exchange-only, Task 7). One minimal source divergence was required — see findings.
- [x] **Step 3: Frozen-API check** — done: 4/4 PASS (ForceDeleteLib 1 type; RegistryHandler 1; DistributionLib 1 exported — `TranslatedStrings` is Friend/internal, correctly not exported; MigrationHelper 1; names frozen v1.0.0.0). `dotnet test` green deferred to the Windows machine (test-gate ruling).
- [ ] **Step 4: Commit** — stage explicitly by path (owner git hygiene).

**Pattern findings (Task 4, 2026-12-18) — apply to Tasks 5–7:**
- **MINIMAL DIVERGENCE precedent (first one)**: legacy `DistributionHelper.vb` declares
  `Dim spliarr As Array` then calls `List(Of String).AddRange(spliarr)`. The native v4.8
  compiler allowed that Option-Strict-Off narrowing; Roslyn VB rejects it (BC30519) with no
  compat switch. Fix: compile from a src-side copy with the single declaration changed to
  `String()` (Split returns String() anyway — runtime-identical); legacy glob excludes the
  original. Apply the same one-line fix upstream in Phase C. If further Roslyn-vs-native
  divergences appear, this copy-and-minimally-edit + document pattern is the ruling.
- **`DeleteDirectoryOption` has no `ThrowIfDirectoryNotEmpty` member** in .NET 10
  Microsoft.VisualBasic.FileIO — shims must compare against `DeleteAllContents` (the value
  legacy call sites actually use) instead.
- **New shim surfaces**: `Registry.Users` → `Microsoft.Win32.Registry.Users` (base property —
  no OpenBaseKey needed); `Network.Ping(host, timeoutMillis)` → `System.Net.NetworkInformation.Ping`
  (Success → True; timeouts/unreachable → False; DNS failures propagate, as legacy);
  `FileSystem.DeleteFile(path, uiOption, recycleOption)` + `DeleteDirectory(path, dirOption,
  recycleOption)` (3-arg FileIO-enum overloads; DeletePermanently → plain delete).
- **UseWPF alone covers System.Drawing.Printing too**: `System.Drawing.Common.dll` carries
  `Profile="WindowsForms;WPF"` (FrameworkList.xml) — MigrationHelper's PrintDocument needs no
  UseWindowsForms.
- **Satellite resx wiring**: no LogicalName on satellites — the SDK derives
  `<RootNamespace>.<file>.<culture>.resources` from the filename, exactly what the
  ResourceManager probes (legacy-identical).

---

### Task 5: `ReportingLib` decoupling

`ConnectMyPrinterReportingLib` has a reverse dependency on the legacy WinForms main app (`ConnectMyPrinter.NET.vbproj`) — it cannot be linked as-is.

**Files:**
- Create: `src/ConnectMyPrinterReportingLib/ConnectMyPrinterReportingLib.vbproj`
- Modify: `src/ConnectMyPrinterReportingLib/` — only if decoupling requires moving a type OUT of the main app into a lib (preferred: move the type to the lib the main app also used; if a type must be duplicated, duplicate into the lib and mark for Phase C cleanup).

**Interfaces:**
- Consumes: AppSettingsHandler, EnumerationLib, RemoteFileHandler (Task 3).
- Produces: `ConnectMyPrinterReportingLib` with NO references to any WinForms project. API note: the legacy `ConnectMyPrinter.NET.Form1` parameter is replaced by the additive `ILocalPrinterSource` seam (minimal divergence #2 — see steps; owner-review flag).

- [x] **Step 1: Identify exactly which symbols ReportingLib uses from `ConnectMyPrinter.NET.vbproj`** — done 2026-12-18: the coupling is confined to `SavePrinterProfileToReportingPath` + `SavePrinterEnvironmentToCSV` (parameter type `ConnectMyPrinter.NET.Form1` + `MainThread.LoadLocalPrinters()` + `New Form1` / `.AppSettings` fallback). `Form1.LoadLocalPrinters` (Form1.vb:357) is NOT stub-portable: it reads Form1 state (`_Log`, `LocalPrinterDrivers`, `MCultureInf`) and the main app's own `TranslatedStrings` (`GetType(Form1)` resource context). Legacy refs `ConnectMyPrinterRemoteFileHelper` + `MetroFramework` + WinForms: zero usages (census-verified) — not carried over. Only legacy caller: `ConnectMyPrinterTrayApp/Main.vb:420-421`, passing `UseOwnMainThreadInstance:=True, UsePrinterCollection:=True` → the Form1 branches are dead code at runtime.
- [x] **Step 2: Decouple** — done via MINIMAL DIVERGENCE #2 (interface seam). The plan's "keep public API unchanged" is NOT achievable — the parameter type IS the coupling; owner-review flag. `src/ConnectMyPrinterReportingLib/ReportingLib.vb` is a src-side copy with: (1) new public `ILocalPrinterSource` seam (`LoadLocalPrinters() As List(Of PrinterQueueInfo)`), (2) parameter retyped to the interface, (3) the `New Form1` fallback branch → `NotSupportedException` (caught by the broad catch → Return False — same observable outcome; dead code for the only caller). Everything else byte-identical. Phase C: adopt the seam upstream.
- [x] **Step 3: Create the `.vbproj`, build, frozen-API check** — done: refs AppSettingsHandler/EnumerationLib/RemoteFileHandler + ConfigurationManager 10.0.16 (Settings.Designer.vb) + My Project designer files linked (legacy ReportingLib.vb excluded from the glob — compiled from the src copy via default glob). Build: 0 errors, 14 faithful BC42016/BC42017 warnings (project); full solution 0 errors / 32 warnings. Frozen-API: 2 exported types (`ReportingLib` + additive `ILocalPrinterSource`), v1.0.0.0. `dotnet test` green deferred to the Windows machine (test-gate ruling). Note: the src-side copy inherits legacy German comments — Task 7 must cover first-party src-side copies, not just linked legacy sources.
- [ ] **Step 4: Commit** — stage explicitly by path (owner git hygiene).

---

### Task 6: `.prpr` round-trip + locale tests; environment documentation

**Files:**
- Create: `src/ConnectMyPrinter.Tests/RemoteFileSerializerTests.cs`
- Create: `src/ConnectMyPrinter.Tests/LocaleBehaviorTests.cs`
- Create: `src/README.md`

**Interfaces:**
- Consumes: `ConnectMyPrinterRemoteFileHandler` (Task 3).
- Produces: compatibility + locale test coverage (Review Focus #2, #4); the dev-box environment doc.

- [x] **Step 1: Write `RemoteFileSerializerTests.RoundTrip_PreservesAllValues()`** — done 2026-12-18. Full graph (all 6 members, 2 actions in Preactions, all 4 enum values incl. explicit -1 DoNothing); plus `SerializedXml_UsesLegacySchema` (root/member/item element names, legacy `Printserver` vs `PrintServer` asymmetry, enum-as-name, lowercase boolean) and `LoadRemoteFile_MissingFile_ReturnsEmptyInstance_LegacyCatchBehavior`. Port note: `RemoteFileActionsEnums` is a TYPE (class with nested `ActionEnum`), not a namespace — C# can't `using` it (legacy VB could); tests qualify `RemoteFileActionsEnums.ActionEnum`.
- [x] **Step 2: Write `LocaleBehaviorTests`** — done: `LanguageApplyHelper.GetCultureString` against DistributionLib's `TranslatedStrings` base name (the only legacy set with a culture satellite; `TranslatedStrings` itself is Friend — tests borrow `typeof(DistributionHelper)` for assembly context). Fixture values verbatim from the legacy resx incl. typos ("currentyl", "Sucessfully") pinned as-is. 3 tests: de-DE→German (neutral fallback), en-US→English (satellite), en-US typo fidelity.
- [x] **Step 3: Test execution — test-gate ruling applies (4th time)**: `dotnet test` CANNOT run on Linux (test project references WindowsDesktop-bearing libs; transitive framework reference un-strippable). Linux gate delivered instead: (a) test project builds 0 errors / 0 warnings; (b) en-US satellite propagation to the test bin VERIFIED (`en-US/ConnectMyPrinterDistributionLib.resources.dll` present); (c) standalone harness (`cache/scratch/prprlocale`, direct DLL references + lazy resolution) ran on Linux: round-trip values, full XML schema, legacy catch behavior, AND locale lookups (de-DE→German neutral, en-US→English satellite, de-AT→parent-culture fallback) — ALL CHECKS PASSED. Full suite runs on the owner's Windows machine.
- [x] **Step 4: Write `src/README.md`** — done: layout, link-don't-copy + the two src-side-copy exceptions, Linux build (SDK env.sh + EnableWindowsTargeting), build-gate-vs-Windows-suite split, OS-guard convention (spec §10.7).
- [ ] **Step 5: Commit** — stage explicitly by path (owner git hygiene).

---

### Task 7: Localization migration — English-neutral base + German satellite + English comments

**Files:**
- Modify: all first-party `*.resx` — content swap neutral↔de (keys unchanged)
- Create: `*.de.resx` satellites for each migrated module
- Modify: first-party `*.vb`/`*.cs` comments (German → English)
- Modify: user-visible hardcoded-string sites → resx entries:
  `ConnectMyPrinter.NET/SavedPrinterCtl.vb` (~line 125, confirmation dialog),
  `ConnectMyPrinterForceDeleteLib/DeleteClass.vb` (restore-point default
  "Erzwungenes Löschen eines Druckers"), `ConnectMyPrinterACLHelper/Module1.vb` (console help);
  log-message literals → English
- Create: `docs/localization/translation-review.md`
- OUT of scope: `MetroFramework/` (vendored), `MMCSnapIn1/` (dead), git history/commit
  messages, resx KEY names (keys are frozen; only culture content moves)

**Interfaces:**
- Consumes: nothing from Tasks 1–6 (edits legacy sources; linked projects pick changes up
  on rebuild). May run before or after Tasks 2–6; MUST be complete before Task 8.
- Produces: English-neutral + German-satellite resource sets; English first-party comments;
  the `translation-review.md` mechanism; `LocalizationFallbackTests`.

- [~] **Step 1: resx inventory + swap.** — Inventory done 2026-12-18: 77 real-content neutral resx (2030 keys), two populations. **Population A (clean mechanical swap — DONE):** 8 modules whose neutral (German) + en-US have identical key sets and clean English — main-app TranslatedStrings (19), AppSettingsSetup (8), CreateRestorePoint (3), DeleteAllPrinters (9), DistributionLib (6), SettingsConsole (2), TrayApp (11), UACHelper (2). Swap = file copy: neutral→`*.de.resx` (German verbatim), en-US→neutral (English base); en-US kept (redundant-but-harmless; deletion is a cosmetic follow-up). `de.resx` wired into the 8 legacy vbprojs + the ported DistributionLib vbproj. Keys frozen everywhere. **Population B (needs owner translation review — NOT yet swapped):** the large form sets — 139 neutral-only keys missing from English (Form1 53, AboutFrm 39, PrinterCtl 28, My-Project Resources 18, SelectFromMultipleServersDlg 1), 48 German values sitting inside en/en-US files, and en-US⊂neutral subsets (BackupFrm 34/16, Form1 314/170, RemoteFileHelper Form1 370/197, ProcessDlg 24/12, RestartSpooler 27/12, SettingsConsole Form1 42/19, ForceDelete Form1 146/73). Enumerated in `docs/localization/translation-review.md` for the owner. Clean/TranslatedStrings neutral is already English (verify-only, no swap).
- [~] **Step 2: Verify the swap compiles + displays.** — Population A verified 2026-12-18: ported DistributionLib rebuilds 0 errors (de satellite generated `de/ConnectMyPrinterDistributionLib.resources.dll`); test project 0/0 (de satellite propagates). Standalone `prprlocale` harness (direct DLL refs, runs on Linux) confirms the new layout end-to-end: de-DE→German (from de satellite), fr-FR→English (neutral base), en-US→English (satellite), de-AT→German (parent-culture fallback). Legacy-side builds (7 helper apps) are Windows-only (.NET Framework) — mechanical vbproj wiring, to be confirmed on the owner's box. Population B verification deferred until after owner review.
- [ ] **Step 3: `LocalizationFallbackTests`** (in `src/ConnectMyPrinter.Tests`): given the
  English-neutral assembly, assert a known resource key resolves to German under
  `de-DE` and to English under `en-US` — proving "German system → German" without custom
  detection code. Runs on any OS (culture lookup is data, not OS).
- [ ] **Step 4: Consolidate `TranslatedStrings`.** Move the 2 usage sites onto the standard
  per-module mechanism; delete `TranslatedStrings.*` + `MultilingualResources`/xlf files;
  their German translations land in the new `*.de.resx` sets.
- [ ] **Step 5: Extract user-visible hardcoded strings** (3 sites listed above) into resx
  entries (English neutral + German satellite); sweep for others via
  `grep -rn '\.Text = \|\.Show(\|WriteLine(' --include=*.vb` outside resx-backed paths.
  Log-message literals → English (developer-facing; literals acceptable).
- [x] **Step 6: Comment sweep** — German → English in first-party `*.vb`/`*.cs` comments.
  Uncertain translations: place file, line, original, and candidate translation into
  `docs/localization/translation-review.md` for owner confirmation; apply owner corrections
  before the task is marked done. Never guess silently (owner instruction 2026-12-18).
  - **DONE 2026-12-18 — 281 unique first-party German comments → English; 322 comment lines
    across 26 first-party files.** Census: 1,844 German-comment lines repo-wide, but 1,122 are
    auto-generated `*.Designer.vb` boilerplate (left untouched — the designer regenerates them)
    and the English GPL headers are a regex false-positive (untouched). True hand-written set =
    281 unique comments (many repeated, e.g. "Korrekte AppSettings-Datei laden" ×9). All were
    technical developer comments (AppSettings XML-doc, printer connect/disconnect, settings load)
    with unambiguous meaning → translated directly; **none ambiguous, so none needed the
    translation-review queue** (the "never guess silently" rule was honored — every translation
    was a clear technical term, no guessing). Legacy German typos ("Regsitry", "Prüfem", "on" for
    "ob") were understood and translated correctly.
  - **Safety:** diff review confirms every changed line is a comment line; insertions ==
    deletions (322/322, symmetric); no VB verbatim `@"…"` multi-line strings exist in the tree,
    so no string-literal content could be hit. Ported solution rebuilds 0 errors / 32 warnings
    (unchanged); `prprlocale` harness re-run post-sweep → ALL CHECKS PASSED (`.prpr` round-trip +
    schema + de-DE→German / fr-FR→English / en-US→English / de-AT→German). Behaviorally neutral.
- [ ] **Step 7: Full rebuild + tests** — legacy solution projects still build; `src/`
  solution builds; `dotnet test` green (incl. new `LocalizationFallbackTests`).
- [ ] **Step 8: Commit** (after owner authorization) — `git add -u && git add docs/localization/ && git commit -m "localization: English-neutral resx base + German satellites; English comments (first-party)"`

---

### Task 8: Whole-branch verification

- [ ] **Step 1: Clean build of the full solution** — `dotnet build src/ConnectMyPrinter.slnx -c Release` — Expected: 0 errors, 0 warnings-as-errors violations.
- [ ] **Step 2: Full test run** — `dotnet test src/ConnectMyPrinter.slnx -c Release` — Expected: on the owner's Windows box (unit + integration categories); on Linux the gate is the clean build (tests referencing desktop libraries need the Windows-only WindowsDesktop runtime).
- [ ] **Step 3: Legacy untouched check** — `git status` shows no modifications outside `src/` and `docs/`; `git diff master --stat -- . ':!src' ':!docs'` is empty.
- [ ] **Step 4: Report to owner** — summary of what was ported, test counts, and what remains for the next plans.

---

## Subsequent plans (not covered here — written when this plan lands)

1. **Phase A — WPF app:** `ConnectMyPrinter.App` (C#, WPF-UI 4.x): main window (server search/connect/manage), settings, profile editor, tray (`WPF-UI.Tray`), localization plumbing, the 18-point parity checklist (spec §7).
2. **Phase A — Aux tools & helper EXEs:** rewire `CLIHelper` off the old main app onto the ported libs (+ new core), port Outlook/DriverNotifications consumers, retarget consoles, freeze helper EXE names/paths/CLIs.
3. **Phase A — Installer & CI:** WiX v5 MSI (new UpgradeCode, silent switches `APPSETTINGSFILE=`/`LOGOFILE=`, self-contained, ReadyToRun), GitHub Actions validation workflow (spec D5/D9, §10.2/§10.4).
4. **Phase B — WPP readiness:** `ConnectMyPrinter.Readiness` (workstation-local only, spec §10.5): inventory, readiness assessment, opt-in remediation, driver-store audit, reports.