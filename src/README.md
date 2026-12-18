# src/ — ConnectMyPrinter .NET 10 port (Phase A)

SDK-style projects porting the legacy .NET Framework 4.8 libraries. The legacy
solution at the repository root stays untouched until Phase C.

## Layout

- `ConnectMyPrinter.slnx` — solution containing all ported projects.
- `Directory.Build.props` — shared settings: `net10.0-windows`, VB compiler
  options matching the legacy projects (Explicit On / Strict Off / Compare
  Binary / Infer On), `EnableWindowsTargeting=true`, `NoWarn BC40000`.
- `ConnectMyPrinter.Tests/` — xUnit test project. The only dotted project name;
  every ported project mirrors its legacy name exactly (owner contract).
- `MetroFramework/` — enum-only compat project: the vendored MIT
  `MetroColorStyle` enum, compiled under the frozen `MetroFramework` assembly
  identity so `AppSettings.xml` enum serialization keeps working. The legacy
  MetroFramework WinForms UI is NOT ported (the Phase A UI is WPF/WPF-UI).
- Each `ConnectMyPrinter<Lib>/` project **links** the legacy `.vb` sources
  (link-don't-copy). `MyShim.vb` files are additive `Friend`-only shims for
  `My.*` members — they add no public API surface (verified by frozen-API
  checks after every task).
- Two projects compile from **src-side copies** instead of linking (minimal
  divergences, documented inline + in the plan):
  - `ConnectMyPrinterDistributionLib/DistributionHelper.vb` — one-line
    `Dim spliarr As Array` → `String()` fix (Roslyn rejects the legacy
    `List(Of String).AddRange(Array)` narrowing, BC30519, with no compat
    switch; runtime behavior identical).
  - `ConnectMyPrinterReportingLib/ReportingLib.vb` — the `ILocalPrinterSource`
    seam replaces the legacy `ConnectMyPrinter.NET.Form1` parameter (the
    WinForms main app is not ported in Phase A).

## Building

Requires the .NET 10 SDK. On the development container the SDK lives at
`/opt/data/home/.dotnet`; activate it with:

    . /opt/data/home/.dotnet/env.sh
    dotnet build src/ConnectMyPrinter.slnx

The solution builds on Linux via cross-targeting (`EnableWindowsTargeting`).
Expected state: 0 errors; warnings are all faithful legacy artifacts
(BC42016/BC42017 late-binding class) kept visible as a review signal.

## Testing

- **Linux — build gate only.** The test project references libraries that pull
  in the WindowsDesktop framework reference transitively (un-strippable), so
  `dotnet test` cannot execute on Linux. Linux-side behavioral verification of
  serialization and locale lookup is done with standalone harnesses that
  reference the built DLLs directly (lazy assembly resolution keeps the
  WindowsDesktop runtime off the hot path), e.g. the `.prpr` round-trip +
  schema + locale harness used during Task 6.
- **Windows (owner's test box) — full suite:**

      dotnet test src/ConnectMyPrinter.Tests

  This runs the golden-file `AppSettings.xml` compatibility test, the `.prpr`
  round-trip + schema tests, the locale behavior tests, and the OS-guarded
  integration tests.

## OS-guard convention

Integration tests that need a real Windows environment (spooler, registry,
WMI) are guarded with `OperatingSystem.IsWindows()` and tagged
`[Trait("Category", "Integration")]`; they no-op on other platforms (see
`WmiSmokeTests.cs`). Per spec §10.7, integration tests run on the owner's
Windows machine.