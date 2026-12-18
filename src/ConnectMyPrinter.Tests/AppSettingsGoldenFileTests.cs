using System;
using System.IO;
using System.Xml.Serialization;
using ConnectMyPrinterAppSettingsHandler;
using Xunit;

namespace ConnectMyPrinter.Tests;

/// <summary>
/// Review Focus #1 golden-file compatibility test: the ported AppSettingsClass model
/// must consume the legacy 2021 AppSettings.xml fixture with identical semantics.
/// Mirrors the legacy load path (Form1.LoadSettings, ConnectMyPrinter.NET/Form1.vb:513):
/// XmlSerializer over a StreamReader. Expected values are hard-coded from the legacy
/// fixture and legacy model semantics — NOT from the ported code's output.
///
/// RUNS ON WINDOWS ONLY: AppSettingsClass has WinForms-typed properties
/// (System.Windows.Forms.AutoScaleMode), and the test project transitively requires
/// the WindowsDesktop runtime (Task 1 test-gate ruling). On the Linux dev box the
/// gate is the clean solution build; this test runs on the owner's Windows machine.
/// </summary>
public class AppSettingsGoldenFileTests
{
    private static string FindFixture()
    {
        // Walk up from the test assembly directory to the repo root, then into
        // ConnectMyPrinter.NET/. The fixture is the legacy file, kept read-only.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "ConnectMyPrinter.NET", "AppSettings.xml");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }
        throw new FileNotFoundException(
            "ConnectMyPrinter.NET/AppSettings.xml fixture not found walking up from " + AppContext.BaseDirectory);
    }

    private static AppSettingsClass Load()
    {
        using var reader = new StreamReader(FindFixture());
        return (AppSettingsClass)new XmlSerializer(typeof(AppSettingsClass)).Deserialize(reader)!;
    }

    [Fact]
    public void LoadsLegacySettingsFile()
    {
        var s = Load();

        // Text fields (legacy German UI strings — preserved verbatim).
        Assert.Equal("ConnectMyPrinter.NET (Ihr Text)", s.WindowTitle);
        Assert.Equal("Bitte geben Sie einen Druckernamen ein. (Ihr Text)", s.UserInformation);
        Assert.Equal("Noch mehr Text", s.AdditionalUserInformation);
        Assert.Equal("Log.txt", s.LogFile);
        Assert.False(s.EnableLogging);
        Assert.Equal("demo.png", s.CompanyLogoImagePath);

        // MetroFramework color styles (enum values serialized by name in the fixture).
        Assert.Equal(MetroFramework.MetroColorStyle.Green, s.WindowStyle);
        Assert.Equal(MetroFramework.MetroColorStyle.Green, s.ComboxBoxStyle);
        Assert.Equal(MetroFramework.MetroColorStyle.Green, s.TabControlStyle);
        Assert.Equal(MetroFramework.MetroColorStyle.Green, s.ButtonControlStyle);
        Assert.Equal(MetroFramework.MetroColorStyle.Default, s.SpinnerControlStyle);

        // WinForms interop enum.
        Assert.Equal(System.Windows.Forms.AutoScaleMode.Font, s.MainWindowAutoScaleMode);

        // Window behavior.
        Assert.Equal(650, s.StartWindowHeight);
        Assert.False(s.StartInMinimalMode);
        Assert.True(s.AllowExpandMode);
        Assert.False(s.ShowTopMost);

        // Print servers collection (PrintServerItem from EnumerationLib).
        Assert.Single(s.PrintServers);
        var ps = s.PrintServers[0];
        Assert.Equal("VMPRINT01", ps.PrintServerName);
        Assert.Equal(2, ps.Priority);
        Assert.True(ps.RequestPing);
        Assert.Equal(500, ps.PingTimeout);

        // Collection/scan behavior.
        Assert.Equal(10000, s.MaxPrinterCollectTime);
        Assert.True(s.CollectAdditionalInformation);
        Assert.False(s.CancelCollectionOnPrintServerNotAvailable);
        Assert.Equal("%TEMP%\\PrinterCache.xml", s.CacheFoundPrintersFilepath);
        Assert.Equal(5, s.AutoCompleteCount);
        Assert.False(s.AutoCompleteCountEnable);
        Assert.Equal(20, s.AutoCompleteMaxVisibleItems);
        Assert.Equal(5, s.SearchCount);
        Assert.True(s.IgnoreUpperLowerCase);

        // Elevation / paths.
        Assert.Equal("WORKGROUP", s.ElevationBypassDomain);
        Assert.Equal(@"C:\Windows\System32\Printing_Admin_Scripts\de-DE", s.PrinterAdminPath);
        Assert.Equal(@"O:\Printer.xml", s.SavedPrintersProfileFile);
        Assert.True(s.LocalMachineRegistryPermission);
        Assert.True(s.PrinterSpoolerRestartNeedElevation);

        // Driver notifications collection.
        Assert.True(s.ShowDriverNotifications);
        Assert.Single(s.DriverNotifications);
        Assert.Equal("Canon", s.DriverNotifications[0].ContainsStringInDriverName);
        Assert.Equal("Test1.rtf", s.DriverNotifications[0].RtfFile);

        // Tray / trace / reporting.
        Assert.Equal(30000, s.MaxPrinterAPIShellTimout);
        Assert.True(s.UseTracePathFeature);
        Assert.Equal(@"C:\PrinterActions", s.ActionsTracePath);
        Assert.Equal(@"\\c$\%TEMP%\PrinterActions", s.ActionsTraceAdminPath);
        Assert.True(s.UseReportingFeature);
        Assert.Equal(@"\\VMPRINT01\Reports", s.ReportingPath);
        Assert.True(s.AllowExecuteCustomCommandFromProfileFile);
    }

    [Fact]
    public void RoundTripIsStable()
    {
        // The save path (Form1.SaveSettings) serializes the same model; a
        // load -> save -> load cycle must preserve the asserted values.
        var s1 = Load();
        var ser = new XmlSerializer(typeof(AppSettingsClass));

        string xml;
        using (var sw = new StringWriter())
        {
            ser.Serialize(sw, s1);
            xml = sw.ToString();
        }

        AppSettingsClass s2;
        using (var sr = new StringReader(xml))
        {
            s2 = (AppSettingsClass)ser.Deserialize(sr)!;
        }

        Assert.Equal(s1.WindowTitle, s2.WindowTitle);
        Assert.Equal(s1.UserInformation, s2.UserInformation);
        Assert.Equal(s1.WindowStyle, s2.WindowStyle);
        Assert.Equal(s1.SpinnerControlStyle, s2.SpinnerControlStyle);
        Assert.Equal(s1.MainWindowAutoScaleMode, s2.MainWindowAutoScaleMode);
        Assert.Equal(s1.StartWindowHeight, s2.StartWindowHeight);
        Assert.Equal(s1.PrintServers.Count, s2.PrintServers.Count);
        Assert.Equal(s1.PrintServers[0].PrintServerName, s2.PrintServers[0].PrintServerName);
        Assert.Equal(s1.PrintServers[0].Priority, s2.PrintServers[0].Priority);
        Assert.Equal(s1.DriverNotifications.Count, s2.DriverNotifications.Count);
        Assert.Equal(s1.DriverNotifications[0].ContainsStringInDriverName, s2.DriverNotifications[0].ContainsStringInDriverName);
        Assert.Equal(s1.ReportingPath, s2.ReportingPath);
    }
}