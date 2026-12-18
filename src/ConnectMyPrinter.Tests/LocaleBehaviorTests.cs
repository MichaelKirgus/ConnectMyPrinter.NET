using System.Globalization;
using ConnectMyPrinterDistributionLib;
using ConnectMyPrinterLanguageHelper;
using Xunit;

namespace ConnectMyPrinter.Tests;

/// <summary>
/// Task 6 (Review Focus #4): locale-lookup behavior on the CURRENT (pre-migration)
/// resource layout — DistributionLib's TranslatedStrings set is neutral=German with
/// an en-US satellite (the only legacy set with a culture satellite; verified by
/// census). Task 7 will swap neutral to English-neutral and add de satellites;
/// LocalizationFallbackTests (Task 7) will then prove de-DE -> German / en-US ->
/// English on the migrated layout.
/// Fixture values are read verbatim from the legacy resx files — including the
/// legacy typos ("currentyl", "Sucessfully"), pinned as-is.
/// Runs on the owner's Windows machine (test-gate ruling).
/// </summary>
public class LocaleBehaviorTests
{
    // ResourceManager base name baked into TranslatedStrings.Designer.vb
    private const string BaseName = "ConnectMyPrinterDistributionLib.TranslatedStrings";

    // Assembly context for the ResourceManager (the designer uses GetType(TranslatedStrings).Assembly;
    // TranslatedStrings is Friend, so the test borrows the public DistributionHelper type from the
    // same assembly — the base name is what matters, not the type).
    private static readonly System.Type AssemblyContext = typeof(DistributionHelper);

    [Fact]
    public void GetCultureString_GermanCulture_ReturnsGermanFromNeutralResources()
    {
        // de-DE has no satellite -> falls back to the neutral (German) resx embedded in the main assembly.
        var helper = new LanguageApplyHelper();
        string value = helper.GetCultureString(
            BaseName, AssemblyContext, new CultureInfo("de-DE"),
            "PrinterPushFeatureNotEnabledStr");
        Assert.Equal("Diese Funktion ist in der Einstellungsdatei clientseitig nicht aktiviert.", value);
    }

    [Fact]
    public void GetCultureString_EnglishCulture_ReturnsEnglishFromSatellite()
    {
        var helper = new LanguageApplyHelper();
        string value = helper.GetCultureString(
            BaseName, AssemblyContext, new CultureInfo("en-US"),
            "SendPrinterProfileNameStr");
        Assert.Equal("Printer profile", value);
    }

    [Fact]
    public void GetCultureString_EnglishCulture_PreservesLegacyTypos()
    {
        // Fidelity pin: the legacy en-US satellite contains "currentyl" and "Sucessfully".
        // Task 7 may fix typos only via the owner-reviewed translation-review.md mechanism.
        var helper = new LanguageApplyHelper();
        string typo1 = helper.GetCultureString(
            BaseName, AssemblyContext, new CultureInfo("en-US"),
            "PrinterPushFeatureNotEnabledStr");
        Assert.Equal("This function is currentyl disabled.", typo1);

        string typo2 = helper.GetCultureString(
            BaseName, AssemblyContext, new CultureInfo("en-US"),
            "ProfilePublishedSuccessStr1");
        Assert.Equal("Sucessfully applied profile on client ", typo2);
    }
}