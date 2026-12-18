using System;
using ConnectMyPrinterEnumerationLib;
using Xunit;

namespace ConnectMyPrinter.Tests;

/// <summary>
/// Task 3 Step 5: OS-guarded WMI smoke test. On Windows it calls a harmless,
/// read-only EnumerationLib WMI function (GetLocalPrinterDriversFromWMI) and
/// asserts it does not throw. On non-Windows it is a no-op (WMI is
/// Windows-only). Marked Integration so CI can filter it.
/// </summary>
public class WmiSmokeTests
{
    [Fact]
    [Trait("Category", "Integration")]
    public void GetLocalPrinterDriversFromWMI_DoesNotThrow_OnWindows()
    {
        if (!OperatingSystem.IsWindows())
        {
            return; // WMI is Windows-only; nothing to smoke-test here.
        }

        var result = new EnumeratePrinters().GetLocalPrinterDriversFromWMI(false);
        Assert.NotNull(result);
    }
}