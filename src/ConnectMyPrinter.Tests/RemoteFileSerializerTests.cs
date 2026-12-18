using System;
using System.IO;
using System.Xml;
using ConnectMyPrinterRemoteFileHandler;
using Xunit;

namespace ConnectMyPrinter.Tests;

/// <summary>
/// Task 6 (Review Focus #2): .prpr round-trip compatibility for the ported
/// RemoteFileHandler serializer. The legacy serializer is a plain XmlSerializer
/// over RemoteFileClass (ConnectMyPrinterRemoteFileHandler/RemoteFileSerializer.vb);
/// these tests pin the schema shape and value fidelity so a future refactor
/// cannot silently change the on-disk .prpr format.
/// Runs on the owner's Windows machine (test-gate ruling: the test project
/// references WinForms-bearing libs and cannot execute on Linux).
/// </summary>
public class RemoteFileSerializerTests
{
    private static RemoteFileClass BuildGraph()
    {
        var graph = new RemoteFileClass
        {
            CustomAppSettingsFile = @"C:\temp\custom-settings.prpr",
            Preactions =
            {
                new RemoteFileActions { Action = RemoteFileActionsEnums.ActionEnum.ShowMessage, CustomData = "Hallo Welt" },
                new RemoteFileActions { Action = RemoteFileActionsEnums.ActionEnum.WaitForMilliseconds, CustomData = "250", PrinterName = "HP-LaserJet", PrintServer = @"\\SRV01" },
            },
            DisconnectPrinters =
            {
                // Legacy asymmetry: the disconnect item's property is PrintServer...
                new RemoteFilePrinterDisconnectItem { PrinterName = "OldPrinter", PrintServer = @"\\SRV01" },
            },
            IntermediateActions =
            {
                new RemoteFileActions { Action = RemoteFileActionsEnums.ActionEnum.RestartSpooler },
            },
            ConnectPrinters =
            {
                // ...while the connect item's is Printserver (one lowercase 's'). Pinned as-is.
                new RemoteFilePrinterConnectItem { PrinterName = "NewPrinter", Printserver = @"\\SRV02", SetDefaultPrinter = true },
            },
            Postactions =
            {
                new RemoteFileActions { Action = RemoteFileActionsEnums.ActionEnum.DoNothing }, // explicit value -1
            },
        };
        return graph;
    }

    [Fact]
    public void RoundTrip_PreservesAllValues()
    {
        var original = BuildGraph();
        var serializer = new RemoteFileSerializer();
        string path = Path.Combine(Path.GetTempPath(), $"cmp-prpr-roundtrip-{Guid.NewGuid():N}.prpr");
        try
        {
            Assert.True(serializer.SaveRemoteFile(original, path));
            var loaded = serializer.LoadRemoteFile(path);

            Assert.Equal(original.CustomAppSettingsFile, loaded.CustomAppSettingsFile);

            Assert.Equal(2, loaded.Preactions.Count);
            Assert.Equal(RemoteFileActionsEnums.ActionEnum.ShowMessage, loaded.Preactions[0].Action);
            Assert.Equal("Hallo Welt", loaded.Preactions[0].CustomData);
            Assert.Equal(RemoteFileActionsEnums.ActionEnum.WaitForMilliseconds, loaded.Preactions[1].Action);
            Assert.Equal("250", loaded.Preactions[1].CustomData);
            Assert.Equal("HP-LaserJet", loaded.Preactions[1].PrinterName);
            Assert.Equal(@"\\SRV01", loaded.Preactions[1].PrintServer);

            Assert.Single(loaded.DisconnectPrinters);
            Assert.Equal("OldPrinter", loaded.DisconnectPrinters[0].PrinterName);
            Assert.Equal(@"\\SRV01", loaded.DisconnectPrinters[0].PrintServer);

            Assert.Single(loaded.IntermediateActions);
            Assert.Equal(RemoteFileActionsEnums.ActionEnum.RestartSpooler, loaded.IntermediateActions[0].Action);

            Assert.Single(loaded.ConnectPrinters);
            Assert.Equal("NewPrinter", loaded.ConnectPrinters[0].PrinterName);
            Assert.Equal(@"\\SRV02", loaded.ConnectPrinters[0].Printserver);
            Assert.True(loaded.ConnectPrinters[0].SetDefaultPrinter);

            Assert.Single(loaded.Postactions);
            Assert.Equal(RemoteFileActionsEnums.ActionEnum.DoNothing, loaded.Postactions[0].Action);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void SerializedXml_UsesLegacySchema()
    {
        // Pin the observable XML shape: root = type name; list members serialize as
        // <MemberName><ItemType>...</ItemType></MemberName>; enum values as names;
        // booleans as lowercase true/false. (XmlSerializer defaults — no
        // XmlRoot/XmlElement/XmlAttribute attributes exist in the legacy classes.)
        var serializer = new RemoteFileSerializer();
        string path = Path.Combine(Path.GetTempPath(), $"cmp-prpr-schema-{Guid.NewGuid():N}.prpr");
        try
        {
            Assert.True(serializer.SaveRemoteFile(BuildGraph(), path));
            var doc = new XmlDocument();
            doc.Load(path);
            XmlElement root = doc.DocumentElement!;

            Assert.Equal("RemoteFileClass", root.Name);
            foreach (string member in new[] { "CustomAppSettingsFile", "Preactions", "DisconnectPrinters", "IntermediateActions", "ConnectPrinters", "Postactions" })
            {
                Assert.NotNull(root.SelectSingleNode(member));
            }

            Assert.NotNull(root.SelectSingleNode("Preactions/RemoteFileActions"));
            Assert.NotNull(root.SelectSingleNode("DisconnectPrinters/RemoteFilePrinterDisconnectItem"));
            Assert.NotNull(root.SelectSingleNode("ConnectPrinters/RemoteFilePrinterConnectItem"));

            // Legacy property-name asymmetry (connect: Printserver, disconnect: PrintServer)
            Assert.NotNull(root.SelectSingleNode("ConnectPrinters/RemoteFilePrinterConnectItem/Printserver"));
            Assert.NotNull(root.SelectSingleNode("DisconnectPrinters/RemoteFilePrinterDisconnectItem/PrintServer"));

            // Enum serialized as its name; DoNothing (explicit -1) keeps the name form
            string actionText = root.SelectSingleNode("Preactions/RemoteFileActions/Action")!.InnerText;
            Assert.Equal("ShowMessage", actionText);
            string postactionText = root.SelectSingleNode("Postactions/RemoteFileActions/Action")!.InnerText;
            Assert.Equal("DoNothing", postactionText);

            // Boolean serialized lowercase
            string boolText = root.SelectSingleNode("ConnectPrinters/RemoteFilePrinterConnectItem/SetDefaultPrinter")!.InnerText;
            Assert.Equal("true", boolText);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void LoadRemoteFile_MissingFile_ReturnsEmptyInstance_LegacyCatchBehavior()
    {
        // Legacy behavior (RemoteFileSerializer.vb): any load failure is swallowed and
        // an empty RemoteFileClass is returned. Pinned so the port stays faithful.
        var serializer = new RemoteFileSerializer();
        var loaded = serializer.LoadRemoteFile(Path.Combine(Path.GetTempPath(), $"cmp-prpr-missing-{Guid.NewGuid():N}.prpr"));
        Assert.NotNull(loaded);
        Assert.Equal("", loaded.CustomAppSettingsFile);
        Assert.Empty(loaded.Preactions);
        Assert.Empty(loaded.ConnectPrinters);
    }
}