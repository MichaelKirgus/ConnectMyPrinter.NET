# ConnectMyPrinter.NET Revival — Design

Date: 2026-12-18 · Status: APPROVED v1.0 — builder-reviewed, owner answers folded in (§10); ready for implementation planning · Author: agent (Cmp Dev) for Michael Kirgus

## 1. Intent and why

ConnectMyPrinter.NET (2017–2021, 221 commits, GPLv3) is an enterprise tool that lets users
**without admin rights** connect to and manage network printers in environments where network
discovery is disabled by GPO and several print servers exist. It searches configured print
servers for shared printers (with per-server priority), connects by share name only, manages
local/network printers and the default printer, force-removes drivers at registry level,
handles UAC elevation via separate helper processes, ships printer profiles (`.prpr`) pushable
over UNC, and includes a tray app and a spooler-ACL helper so non-admins can restart the
spooler. Silent MSI installation for enterprise rollout. German UI with en-US localization.

The project has been stale since November 2021. Meanwhile the Windows printing landscape
changed fundamentally:

- **Print Nightmare** (patches Aug 2021): Point-and-Print driver installation became
  admin-only by default (`RestrictDriverInstallationToAdministrators=1`). V3-driver users hit
  UAC prompts when connecting to shared printers; v4 drivers were unaffected.
- **End of servicing for legacy v3/v4 drivers** (announced Sept 2023; no new drivers on
  Windows Update from 15 Jan 2026; existing ones updated case-by-case only).
- **Windows Protected Print (WPP)** (released 1 Oct 2024, Windows 11 24H2 / Server 2025):
  blocks *all* third-party drivers; only the inbox **Microsoft IPP Class Driver**
  ("Windows Ready Print") is allowed. Enabling WPP is destructive: every v3/v4 queue and
  driver is deleted. GPO/MDM-controllable (`ConfigureWindowsProtectedPrint`); not default
  yet, but Microsoft has stated the default flips to Enabled around 2027.

The audience is still enterprise IT. The relive happens in two phases:
**(A)** rebuild the proven connector on a modern, Win11-compatible stack;
**(B)** add WPP/IPP migration tooling — a gap nobody currently fills.

## 2. Goals, non-goals, anti-goals

### Goals
- **G1 (Phase A):** Feature parity with the current application (see parity checklist §7),
  rebuilt on .NET 10 LTS with a Fluent WPF UI: Windows 11 look, dark mode, PerMonitorV2 DPI.
- **G2:** Enterprise deployment preserved: silent MSI (WiX v5), GPO/Intune-friendly, no
  runtime-prerequisite friction, backward-compatible configuration/profile formats.
- **G3 (Phase B):** WPP readiness tooling — fleet inventory, readiness assessment, opt-in
  remediation onto the Microsoft IPP Class Driver, driver-store audit, spooler-hardening report.
- **G4:** Modern engineering: SDK-style projects, GitHub Actions CI, testable core logic.

### Non-goals (v1)
- Cross-platform (no Avalonia/MAUI). Windows-only.
- MSIX / Microsoft Store packaging (enterprise rollout is MSI/GPO/Intune Win32).
- Bundling, downloading, or redistributing third-party printer drivers.
- Cloud services or telemetry.
- Replacing Windows' own "Add printer" flow for IPP-native devices; the tool targets the
  legacy/shared-printer world and the migration away from it.

### Anti-goals
- Do NOT ship a mode that weakens Print Nightmare / WPP protections (e.g. automatically
  setting `RestrictDriverInstallationToAdministrators=0`). Policy state may be *reported*,
  never silently changed toward unsafe settings.
- Do NOT break existing `AppSettings.xml` / `.prpr` formats — they are deployed in enterprises.
- Do NOT delete the legacy solution until Phase A is proven in production.

## 3. Constraints

- License GPLv3 (`LICENSE`). Bundled MetroFramework source (Win8-era UI lib, abandoned ~2016)
  is removed with the old UI; the new UI library (WPF-UI) is MIT.
- Localization: English-neutral base + German satellite (owner decision 2026-12-18). The
  134 `.resx` / 13 `.xlf` files are the translation source material: German content moves
  verbatim into `*.de.resx` satellites, English content becomes the neutral base — reuse,
  not retranslate. First-party code comments: English.
- Enterprise reality: offline/air-gapped networks are common. Phase B core scanning must work
  offline; Mopria-certification lookups are optional online enrichment.
- Interop stack: WMI (`System.Management` NuGet), registry, spooler APIs — Windows-only,
  supported on .NET 10.
- The UAC elevation model (separate helper processes) is a security design and must survive
  the UI rewrite; helper EXE CLIs stay stable.
- Owner working rules: no git commits without explicit authorization; stage files explicitly.

## 4. Approaches considered

### UI / framework — chose: WPF + WPF-UI on .NET 10 LTS
- **A. Stay WinForms, retarget .NET 9/10, dark mode.** Cheapest, but classic WinForms look;
  fails the "modern Win11" goal; 140 designer forms are coupled to MetroFramework and would need
  control-by-control surgery anyway.
- **B. WPF + WPF-UI (lepoco/wpfui).** Chosen. Fluent/Win11 look incl. dark mode and Mica,
  PerMonitorV2 DPI out of the box; actively maintained (v4.3.0, MIT, .NET 10 support,
  `WPF-UI.Tray` package exists); business libraries port as-is because they are UI-independent.
- **C. WinUI 3 / Windows App SDK.** Most native look, but MSIX/self-contained packaging
  collides with the MSI/GPO rollout model this tool depends on; highest effort and risk.
- **D. Avalonia / MAUI.** Cross-platform is not a requirement; adds an abstraction layer with
  no payoff for a Windows-only enterprise tool.

### Scope — chose: C (phased: connector first, then migration tooling)
- **(a) Connector only, modernized.** Stable, preserves the user base, but misses the 2027
  WPP cliff and the relive is just a refresh.
- **(b) Migration tool only.** Rides Microsoft's deadline but abandons existing users and the
  still-real connector problem (locked-down users + shared printers).
- **(c) Phased (chosen).** Phase A is mostly porting (cheap, preserves everything); Phase B is
  the differentiator that makes the relive matter. Enterprises are hybrid for years, so both
  audiences exist simultaneously.

## 5. Decisions

### Owner-confirmed
- Modern Fluent UI targeting Windows 11 (approach B above).
- Enterprise deployment remains the primary audience.
- Phased scope C: modernized connector first, WPP/migration tooling second.
- Minimum supported OS: Windows 10+ (2026-12-18).
- No in-place MSI upgrade from the legacy InstallShield package — uninstall-then-install is
  the documented migration path (2026-12-18). New UpgradeCode; no legacy state migration.
- No code signing; the owner builds and publishes release artifacts locally (2026-12-18).
- Phase A auxiliary-tool scope: port CLI + Outlook + DriverNotifications + Backup; consoles
  kept as trivial retargets; `MMCSnapIn1` dropped (2026-12-18).
- Phase B reach: workstation-local only (2026-12-18).
- Helper EXE names/paths/CLIs: treated as frozen contracts (owner raised no objection to the
  default — insurance for existing helpdesk scripts).
- **Localization (2026-12-18): English-neutral base.** resx neutral files hold English;
  German content moves verbatim into `*.de.resx` satellites. German-locale systems get
  German automatically via standard .NET satellite fallback — no custom detection code.
  First-party code comments in English. User-visible hardcoded strings (dialog text,
  restore-point names, console help) are extracted to resx during the migration task.
  **Any translation the implementer is unsure about goes to the owner for confirmation —
  never guessed silently** (tracked in `docs/localization/translation-review.md`).

### Agent calls (flagged for review in builder check / owner approval)
- **D1. Target .NET 10 LTS (`net10.0-windows`).** Not .NET 8 — it reached end of support
  November 2026; .NET 11 is STS, not LTS. Verified against Microsoft's official .NET support
  policy page (last updated 2026-12-08).
- **D2. Language split:** ported business libraries stay **VB.NET** (≈25k lines of WMI/registry
  interop — conversion risk outweighs benefit; VB is still fully supported on .NET 10). All
  **new** code (WPF UI, Phase B modules, WiX tooling) is **C#**.
- **D3. UI library:** WPF-UI 4.x (MIT, active). Tray via `WPF-UI.Tray` if mature at build time,
  else Hardcodet.NotifyIcon.Wpf.
- **D4. Repo strategy:** same repo (`MichaelKirgus/ConnectMyPrinter.NET`), history preserved.
  Legacy solution stays in-tree until Phase A ships; the new revival solution lives alongside.
- **D5. Installer:** WiX v5 MSI replaces InstallShield LE (`.isproj`, discontinued tech).
  Silent switches preserved (`APPSETTINGSFILE=`, `LOGOFILE=`, `/q /norestart`). Deployment:
  **self-contained** by default (no .NET runtime prerequisite for IT); framework-dependent as
  an optional build flavor. No in-place upgrade from the legacy package (owner decision
  2026-12-18): new UpgradeCode, uninstall-then-install migration path.
- **D6.** The old installer's NGEN native-image step is dropped (NGEN deprecated); .NET 10
  ReadyToRun is enabled instead.
- **D7.** `AppSettings.xml` and `.prpr` formats stay byte-compatible (readers/writers); versioned
  migration only if ever needed.
- **D8.** Localization: English-neutral resx base + German satellite (owner decision
  2026-12-18; supersedes the earlier German-base approach). German-locale systems get
  German via standard satellite fallback; `LanguageHelper` remains as an explicit override.
  The dormant `TranslatedStrings`/xlf pipeline (2 usages) is consolidated into the standard
  per-module resx mechanism. WPF plumbing (LocalizationManager + resx-generated XAML
  dictionaries) is specified in the WPF-app plan.
- **D9. CI:** GitHub Actions on `windows-latest` for build/test **validation only**; the owner
  builds and publishes release artifacts locally, no code signing (owner decision 2026-12-18).

## 6. Architecture

### Kept (retarget to `net10.0-windows`, stay VB)
The business logic is UI-independent and is the project's main asset:
- `ConnectMyPrinterEnumerationLib` — printer/driver enumeration (WMI)
- `ConnectMyPrinterPrinterManageLib` — connect/delete/default/driver info/export-import
- `ConnectMyPrinterRegistryHandler`, `ForceDeleteLib`, `ForceDeleteManageLib`, `DriverPackagesLib` — low-level cleanup
- `ConnectMyPrinterElevationLib` / `UACHelper`, `ACLHelperLib` — elevation + spooler ACL
- `ConnectMyPrinterLog`, `LanguageHelper`, `UserListLib`, `RemoteFileHandler`, `ReportingLib`,
  `SystemRestorePointLib`, `DistributionLib`, `AppSettingsHandler`, `MigrationHelper`,
  `BackupApp`, `BackupPrinter`

Consolidation of trivial projects is the builder's call; helper EXE contracts stay stable
wherever elevation depends on them.

### New
- **`ConnectMyPrinter.App`** (WPF, C#, WPF-UI): main window (server search / connect / manage),
  application settings, profile editor, tray. **Rebuilt, not converted** — the 140 MetroFramework
  designer forms are abandoned, not migrated.
- **Phase B — `ConnectMyPrinter.Readiness`** (C# library + CLI + UI tab; scope: workstation-local
  only — server-hosted connections are reported, never remediated, owner decision):
  - *Inventory:* all queues, drivers, driver-store entries; classify third-party v3/v4 vs
    Microsoft IPP Class Driver / Ready Print.
  - *Readiness:* what enabling WPP would delete on this machine; per-printer IPP/Mopria
    capability probing (IPP over TCP/631, WSD) — offline-first, optional online certification
    enrichment.
  - *Remediation (opt-in only):* recreate queues on the Microsoft IPP Class Driver; system
    restore point first (reuse `SystemRestorePointLib`); re-apply queue names/settings where
    possible; dry-run report before any change.
  - *Audit:* orphaned drivers; spooler-hardening checks (Point-and-Print policy state, RDITA
    value — reported, never changed; spooler service running on workstations).
  - *Export:* HTML/CSV reports for IT.

## 7. Phasing

### Phase A — Relive (connector, parity)
Port libs → WPF app → WiX MSI → CI → dogfood → replace legacy.

**Parity checklist (the Phase A contract):**
1. Search configured print servers for shared printers, per-server priority, optional
   server-choice prompt
2. Connect by share name (UNC) without admin rights where drivers permit
3. Local + network printer list with delete/change actions
4. Default printer: change in 2 clicks, shown prominently
5. Driver info (version, path) visible for support admins
6. Reinstall printer (remove printer + driver + driver package, re-add)
7. Reset printer to default settings
8. Clear stuck print-queue documents
9. Dependency-aware deletion (printers sharing a driver)
10. UAC: explicit elevation via separate helper processes
11. Optional spooler-service ACL change (non-admins can restart spooler)
12. Minimal mode (connect-only; optional user extension)
13. Customization: company logo, texts, limits
14. Tray app: printer list, change default, jump to defaults, delete/disconnect, optional
    default-printer monitoring
15. Profile editor: `.prpr` XML profiles (connect multiple printers, set default, delete),
    push via UNC, fetch/clone config between clients
16. Low-level force-delete (registry) + force-delete management
17. Silent install/uninstall (MSI switches)
18. German + en-US localization

**Auxiliary tools in Phase A scope (owner-confirmed 2026-12-18):**
- Port: `CLIHelper`, `OutlookHelper`, `DriverNotifications`, `BackupApp`, `BackupPrinter`
- Retarget as-is: `ManagerConsole`, `SettingsConsole`, `ManagerCoreConsole`
- Dropped: `MMCSnapIn1` (dead VS template code, not in the solution)
- Helper EXE names/paths/CLIs stay frozen (elevation + helpdesk-script contracts)

### Phase B — Migration tooling
Readiness scanner → report → opt-in remediation; pilot with friendly enterprises before wide release.

### Phase C — Cleanup (later, separate design)
Remove legacy WinForms solution, MetroFramework, InstallShield projects; documentation site; stable releases.

## 8. Risks and mitigations

| Risk | Mitigation |
|---|---|
| WMI/API behavior differences .NET FW 4.8 → .NET 10 | Port library-by-library; smoke-test on a print-server VM early; `System.Management` NuGet is the supported path |
| WPP remediation is destructive by nature | Opt-in only; restore point first; dry-run report before changes |
| Elevation helper contracts break during UI rewrite | Keep helper EXE CLIs stable; integration-test elevation flows early |
| Scope creep across 42 projects | Phase A parity list (§7) is the contract; consolidate opportunistically, not dogmatically |
| Single-maintainer bus factor | CI + tests + docs are the mitigation |

## 9. Left to the builder

- Exact project consolidation map (42 → target structure) and build order.
- WPF localization plumbing (how existing resx/xlf content is reused).
- Tray implementation choice details (`WPF-UI.Tray` vs Hardcodet).
- Test strategy depth: unit tests for pure logic (settings, profiles, priority resolution) are
  expected; integration tests on a print-server VM are optional.
- Packaging details: ReadyToRun vs single-file publish, self-contained size budget.
- WPF-UI version pinning and upgrade policy.

## 10. Owner answers (resolved 2026-12-18)

Questions raised by builder review; owner answers folded in.

1. **Which auxiliary tools are in Phase A scope?** → **Default accepted:** port CLI + Outlook
   + DriverNotifications + Backup; keep the consoles (trivial retargets); drop `MMCSnapIn1`
   (dead VS template code, not in the solution).
2. **MSI upgrade path:** → **No in-place upgrade needed.** Uninstall-then-install is the
   documented migration path. New UpgradeCode; no legacy state migration required.
3. **Minimum supported OS:** → **Windows 10+** (exact build floor to be confirmed against the
   .NET 10 support policy during Phase A setup).
4. **Code signing:** → **None.** The owner builds and publishes release artifacts locally.
5. **Phase B reach:** → **Workstation-local only.** Server-hosted connections may be reported,
   not remediated; server-side tooling is out of scope.
6. **Helper EXE external consumers:** → no objection raised; **default applied:** helper
   names/paths/CLIs treated as frozen contracts.
7. **Test/pilot infrastructure:** → the owner will provide/procure a Windows test box later;
   Phase A development proceeds with unit tests + local builds until it arrives.