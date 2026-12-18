'Copyright (C) 2016-2019 Michael Kirgus
'This program is free software; you can redistribute it and/or modify it under the terms of the GNU General Public License as published by the Free Software Foundation; either version 2 of the License, or (at your option) any later version.
'This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.
'You should have received a copy of the GNU General Public License along with this program; if not, see <https://www.gnu.org/licenses>.

Imports System.Printing
Imports ConnectMyPrinterEnumerationLib
Imports ConnectMyPrinterPrinterManageLib
Imports ConnectMyPrinterRemoteFileHandler

Public Class MigrationHelper
    Public PrinterEnumerationService As New EnumeratePrinters

    Public Function GetAllPrintersFromPrintserver(ByVal Printserver As String) As List(Of PrinterQueueInfo)
        Try
            'Retrieve all printers from the print server

            'Initialisierung des PrintServer-Objekts
            Dim myPrintServer As New PrintServer("\\" & Printserver, PrintSystemDesiredAccess.EnumerateServer)

            Dim result As New List(Of PrinterQueueInfo)

            'Druckerwarteschlangen auflisten
            Dim myPrintQueues As PrintQueueCollection = myPrintServer.GetPrintQueues()

            For Each pq As PrintQueue In myPrintQueues
                If Not pq.ShareName = "" Then
                    Dim hh As New PrinterQueueInfo
                    hh.Server = pq.HostingPrintServer.Name
                    hh.ShareName = pq.ShareName
                    result.Add(hh)
                End If
            Next pq

            Return result
        Catch ex As Exception
            Return New List(Of PrinterQueueInfo)
        End Try
    End Function

    Public Function LoadLocalPrintersLite(Optional ByVal GetLocalPrinters As Boolean = False) As List(Of PrinterQueueInfo)
        'This function loads all printers present on the computer (or in the current user profile).

        Try
            Dim hh As List(Of PrintQueueCollection)

            If GetLocalPrinters = False Then
                hh = PrinterEnumerationService.InternalLocalPrinterCollector(False)
            Else
                hh = PrinterEnumerationService.InternalLocalPrinterCollector(True)
            End If

            Dim result As New List(Of PrinterQueueInfo)
            Dim DefaultPrinter As String = ""
            Dim printdoc As New System.Drawing.Printing.PrintDocument
            DefaultPrinter = printdoc.PrinterSettings.PrinterName
            If DefaultPrinter.StartsWith("\\") Then
                Try
                    DefaultPrinter = DefaultPrinter.Split("\")(3)
                Catch ex As Exception
                End Try
            End If

            Dim duplicatefinder As New List(Of PrinterQueueInfo)

            'List print queues and mark the default printer
            For Each item As PrintQueueCollection In hh
                For Each pq As PrintQueue In item
                    Dim zz As New PrinterQueueInfo
                    Dim IsLocal As Boolean = False
                    zz.Server = pq.HostingPrintServer.Name
                    zz.Name = pq.Name
                    If pq.ShareName = "" Then
                        zz.ShareName = pq.Name
                        IsLocal = True
                    Else
                        zz.ShareName = pq.ShareName
                    End If
                    If (pq.ShareName = DefaultPrinter) Or (pq.Name = DefaultPrinter) Then
                        zz.DefaultPrinter = True
                    End If
                    If IsLocal Then
                        zz.Server = "Local"
                    End If
                    zz.State = String.Join(",", pq.QueueStatus)
                    zz.DriverName = pq.QueueDriver.Name

                    zz.Description = pq.Comment
                    zz.Location = pq.Location

                    Dim isdup As Boolean = False
                    For index = 0 To duplicatefinder.Count - 1
                        If zz.Name = duplicatefinder(index).Name Then
                            isdup = True
                        End If
                    Next

                    If isdup = True Then
                        'The printer already exists and was determined by a different enumeration.
                    Else
                        duplicatefinder.Add(zz)
                        result.Add(zz)
                    End If
                Next pq
            Next

            Return result
        Catch ex As Exception
            Return New List(Of PrinterQueueInfo)
        End Try
    End Function

    Public Function ComparePrinters(ByVal PrintersOnNewPrintserver As List(Of PrinterQueueInfo), ByVal LocalPrinters As List(Of PrinterQueueInfo)) As List(Of PrinterQueueInfo)
        'This function compares the shares of the new print queues to find identical share names and returns printers that correspond to the currently local ones on the new print server (new printers)

        Try
            Dim result As New List(Of PrinterQueueInfo)

            For index = 0 To PrintersOnNewPrintserver.Count - 1
                For index1 = 0 To LocalPrinters.Count - 1
                    If PrintersOnNewPrintserver(index).ShareName.ToLower = LocalPrinters(index1).ShareName.ToLower Then
                        result.Add(PrintersOnNewPrintserver(index))
                    End If
                Next
            Next

            Return result
        Catch ex As Exception
            Return New List(Of PrinterQueueInfo)
        End Try
    End Function

    Public Function GetOldPrinters(ByVal PrintersOnNewPrintserver As List(Of PrinterQueueInfo), ByVal LocalPrinters As List(Of PrinterQueueInfo)) As List(Of PrinterQueueInfo)
        'This function compares the shares of the new print queues to find identical share names and returns printers that correspond to the currently local ones on the new print server (currently connected printers)

        Try
            Dim result As New List(Of PrinterQueueInfo)

            For index = 0 To PrintersOnNewPrintserver.Count - 1
                For index1 = 0 To LocalPrinters.Count - 1
                    If PrintersOnNewPrintserver(index).ShareName.ToLower = LocalPrinters(index1).ShareName.ToLower Then
                        result.Add(LocalPrinters(index1))
                    End If
                Next
            Next

            Return result
        Catch ex As Exception
            Return New List(Of PrinterQueueInfo)
        End Try
    End Function

    Public Function ConnectPrinterCollectionFunc(ByVal ConnectPrinterCollectionObj As List(Of PrinterQueueInfo), Optional ByVal ProcessTimeout As Integer = 60000, Optional ByVal ConnectLambda As Integer = 0) As Boolean
        Try
            For Each item As PrinterQueueInfo In ConnectPrinterCollectionObj
                Threading.Thread.Sleep(ConnectLambda)
                Try
                    Dim uu As New ConnectMyPrinterPrinterManageLib.ManagePrinter

                    'Connect printer
                    Shell("rundll32 printui.dll PrintUIEntry /in /n " & item.Server & "\" & item.ShareName, AppWinStyle.Hide, True, ProcessTimeout)
                Catch ex As Exception
                    Return False
                End Try
            Next

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function MigratePrinters(ByVal NewPrintserver As String, ByVal MigrateSettings As Boolean, ByVal DisconnectOldPrinter As Boolean, PurgeOldPrinter As Boolean, ByVal RestartSpooler As Boolean,
                                    ByVal DeleteTempFolder As Boolean, ByVal TempPath As String, ByVal Simulate As Boolean,
                                    Optional ByVal ShellTimeout As Integer = 60000, Optional ByVal ConnectLambda As Integer = 500,
                                    Optional ByVal DisconnectLambda As Integer = 100, Optional ByVal SetDefaultPrinterLambda As Integer = 500, Optional ByVal ExportPrinterSettingsLambda As Integer = 100,
                                    Optional ByVal ImportPrinterSettingsLambda As Integer = 100, Optional ByVal RestartSpoolerLambda As Integer = 2000, Optional ByVal BackupPrinterEnv As Boolean = False,
                                    Optional ByVal BackupPrinterEnvProfileFilepath As String = "", Optional ByVal DeleteBackupPrinterEnvProfileAfterSuccess As Boolean = False) As Boolean
        Try
            'Retrieve printers from the new print server
            Console.WriteLine("Get printers from server " & NewPrintserver & " ...")
            Dim newprinters As List(Of PrinterQueueInfo)
            newprinters = GetAllPrintersFromPrintserver(NewPrintserver)

            'Are printers available on the server?
            If Not newprinters.Count = 0 Then
                Console.WriteLine("Found " & newprinters.Count & " remote printers.")
                'Retrieve the printers of the local client

                Dim connectedprinters As List(Of PrinterQueueInfo)
                Console.WriteLine("Get printers from client...")
                connectedprinters = LoadLocalPrintersLite(False)

                'Are printers available on the client?

                If Not connectedprinters.Count = 0 Then
                    Console.WriteLine("Found " & connectedprinters.Count & " local printers.")
                    'Which printer is the default printer?
                    Console.WriteLine("Get current default printer...")
                    Dim olddefprinter As PrinterQueueInfo = Nothing
                    For index = 0 To connectedprinters.Count - 1
                        If connectedprinters(index).DefaultPrinter Then
                            olddefprinter = connectedprinters(index)
                        End If
                    Next
                    Console.WriteLine("Current default printer: " & olddefprinter.ShareName & " on " & olddefprinter.Server)

                    'Now check by the share name whether printers with the same share name exist on the new print server...
                    Dim newmatchedprinters As New List(Of PrinterQueueInfo)
                    Dim oldprinters As New List(Of PrinterQueueInfo)
                    Console.WriteLine("Get matching list (step 1)...")
                    newmatchedprinters = ComparePrinters(newprinters, connectedprinters)
                    Console.WriteLine("Get matching list (step 2)...")
                    oldprinters = GetOldPrinters(newprinters, connectedprinters)
                    Console.WriteLine("Matching list contains " & newmatchedprinters.Count & " results.")

                    'Were matching printers found on the new print server?
                    If Not newmatchedprinters.Count = 0 Then
                        'Must the entire printer environment be saved to a profile file?
                        If BackupPrinterEnv Then
                            Console.WriteLine("Backup printer environment...")
                            Dim RemoteFileService As New RemoteFileCreator
                            If Not Simulate Then
                                If RemoteFileService.CreateMultiplePrinterRemoteFile(BackupPrinterEnvProfileFilepath, LoadLocalPrintersLite(False)) Then
                                    Console.WriteLine("Success: Backup local connected printers")
                                Else
                                    Console.WriteLine("Failed: Backup local connected printers")
                                    Return False
                                End If
                            End If
                        Else
                            Console.WriteLine("Skipping backup printer environment...")
                        End If

                        'Must the settings of the old printers be saved?
                        If MigrateSettings Then
                            Console.WriteLine("Create folder " & TempPath & " ...")
                            IO.Directory.CreateDirectory(TempPath)

                            Dim SHelper As New ExportImportPrinterSettings

                            For index = 0 To oldprinters.Count - 1
                                Console.WriteLine("Saving printer settings for " & oldprinters(index).ShareName & " to " & TempPath & "\" & oldprinters(index).ShareName & ".dat")
                                Threading.Thread.Sleep(ExportPrinterSettingsLambda)
                                If Not Simulate Then
                                    SHelper.ExportPrinterSettings(oldprinters(index), TempPath & "\" & oldprinters(index).ShareName.ToUpper & ".dat", ShellTimeout, True)
                                End If
                            Next
                        End If

                        Dim ManagePrinterHelper As New ManagePrinter

                        'Removing the old printers from the client
                        If DisconnectOldPrinter Then
                            Console.WriteLine("Disconnect old printers...")
                            For index = 0 To oldprinters.Count - 1
                                Console.WriteLine("Disconnect printer " & oldprinters(index).ShareName & " ...")
                                If Not Simulate Then
                                    Threading.Thread.Sleep(DisconnectLambda)
                                    ManagePrinterHelper.DeletePrinter(oldprinters(index))
                                    If PurgeOldPrinter Then
                                        'Here the settings, driver, and port are deleted
                                        Console.WriteLine("Purge printer " & oldprinters(index).ShareName & " ...")
                                        ManagePrinterHelper.DeletePrinterDriver(oldprinters(index).DriverName)
                                        ManagePrinterHelper.DeletePrinterPort(oldprinters(index))
                                        Dim gg As New ConnectMyPrinterDriverPackagesLib.ManageDriverPackages
                                        Dim dummydrv As New ConnectMyPrinterDriverPackagesLib.DriverPackageItem
                                        dummydrv.DriverName = oldprinters(index).DriverName
                                        gg.DeleteDriver(dummydrv)
                                    End If
                                Else
                                    Threading.Thread.Sleep(DisconnectLambda)
                                    If PurgeOldPrinter Then
                                        Console.WriteLine("Purge printer " & oldprinters(index).ShareName & " ...")
                                    End If
                                End If
                            Next
                        End If

                        If RestartSpooler Then
                            'Restart of the print spooler...
                            Console.WriteLine("Restart spooler...")
                            If Not Simulate Then
                                ManagePrinterHelper.RestartPrinterService()
                            End If

                            'Benutzerdefinierte Zeit warten (Standard 2 Sekunden)
                            Threading.Thread.Sleep(RestartSpoolerLambda)
                        End If

                        'Connecting the new printers
                        Console.WriteLine("Connect new printers...")
                        If Not Simulate Then
                            ConnectPrinterCollectionFunc(newmatchedprinters, ShellTimeout, ConnectLambda)
                        Else
                            For index = 0 To newmatchedprinters.Count - 1
                                Threading.Thread.Sleep(ConnectLambda)
                                Console.WriteLine("Connect printer " & newmatchedprinters(index).ShareName)
                            Next
                        End If

                        'Setzen des Standarddruckers
                        Console.WriteLine("Set default printer...")

                        'Check whether a default printer was set at all
                        If olddefprinter IsNot Nothing Then
                            Console.WriteLine("Default printer was set to " & olddefprinter.Name & " ...")
                            Dim dummyitm As New PrinterQueueInfo
                            dummyitm.Name = olddefprinter.Name
                            dummyitm.ShareName = olddefprinter.ShareName
                            dummyitm.Server = NewPrintserver
                            Threading.Thread.Sleep(SetDefaultPrinterLambda)
                            Console.WriteLine("Set printer " & dummyitm.ShareName & " as new default printer...")
                            If Not Simulate Then
                                ManagePrinterHelper.SetDefaultPrinter(dummyitm)
                            End If
                        Else
                            Console.WriteLine("Default printer was not set at the system, skipping setting default printer...")
                        End If

                        'Must settings be restored?
                        If MigrateSettings Then
                            Dim SHelper As New ExportImportPrinterSettings

                            For index = 0 To newmatchedprinters.Count - 1
                                Console.WriteLine("Apply printer settings for " & newmatchedprinters(index).ShareName & " to " & TempPath & "\" & newmatchedprinters(index).ShareName & ".dat")
                                Threading.Thread.Sleep(ImportPrinterSettingsLambda)
                                If Not Simulate Then
                                    SHelper.ImportPrinterSettings(newmatchedprinters(index), TempPath & "\" & newmatchedprinters(index).ShareName.ToUpper & ".dat", ShellTimeout, True)
                                End If
                            Next
                        End If

                        If RestartSpooler Then
                            'Restart of the print spooler...
                            Console.WriteLine("Restart spooler...")
                            If Not Simulate Then
                                ManagePrinterHelper.RestartPrinterService()
                            End If

                            'Benutzerdefinierte Zeit warten (Standard 2 Sekunden)
                            Threading.Thread.Sleep(RestartSpoolerLambda)
                        End If

                        'Delete temp directory
                        If DeleteTempFolder Then
                            Console.WriteLine("Delete folder " & TempPath & " ...")
                            If Not Simulate Then
                                Try
                                    My.Computer.FileSystem.DeleteDirectory(TempPath, FileIO.DeleteDirectoryOption.DeleteAllContents, FileIO.RecycleOption.DeletePermanently)
                                Catch ex As Exception
                                    Console.WriteLine("Warning: Unable to delete temp folder " & TempPath & " !")
                                End Try
                            End If
                        End If

                        'Must the backup printer profile be deleted?
                        If DeleteBackupPrinterEnvProfileAfterSuccess Then
                            Console.WriteLine("Delete backup profile file " & BackupPrinterEnvProfileFilepath & " ...")
                            If Not Simulate Then
                                Try
                                    My.Computer.FileSystem.DeleteFile(TempPath, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently)
                                Catch ex As Exception
                                    Console.WriteLine("Warning: Unable to delete backup profile file " & BackupPrinterEnvProfileFilepath & " !")
                                End Try
                            End If
                        End If

                        Console.WriteLine("Migration successful.")

                        Return True
                    Else
                        Console.WriteLine("No printers to migrate found, exiting.")
                        Return True
                    End If
                Else
                    Console.WriteLine("No printers in local spool environment found, exiting.")
                    Return True
                End If
            Else
                Console.WriteLine("No printers hosted at printserver, exiting.")
                Return False
            End If

            Return False
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class
