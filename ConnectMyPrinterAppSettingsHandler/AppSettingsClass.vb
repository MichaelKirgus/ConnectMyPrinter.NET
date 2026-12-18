'Copyright (C) 2016-2019 Michael Kirgus
'This program is free software; you can redistribute it and/or modify it under the terms of the GNU General Public License as published by the Free Software Foundation; either version 2 of the License, or (at your option) any later version.
'This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.
'You should have received a copy of the GNU General Public License along with this program; if not, see <https://www.gnu.org/licenses>.
Imports System.Windows.Forms
Imports ConnectMyPrinterDriverNotifications
Imports ConnectMyPrinterEnumerationLib

<Serializable> Public Class AppSettingsClass
    ''' <summary>
    ''' Enable writing logs in the application.
    ''' </summary>
    Property EnableLogging As Boolean = False
    ''' <summary>
    ''' The log file into which the application's log entries are written.
    ''' </summary>
    Property LogFile As String = "Log.txt"
    ''' <summary>
    ''' The window title of the main application.
    ''' </summary>
    Property WindowTitle As String = "ConnectMyPrinter.NET"
    ''' <summary>
    ''' Unterschrift unter dem Fenstertitel (optional).
    ''' </summary>
    Property UserInformation As String = "Bitte geben Sie einen Druckernamen ein."
    ''' <summary>
    ''' Additional information for the end user (optional).
    ''' </summary>
    Property AdditionalUserInformation As String = ""
    ''' <summary>
    ''' Additional information for the end user, which is shown in the lower area of the main window (optional).
    ''' </summary>
    Property AdditionalSupportBottomInformation As String = ""
    ''' <summary>
    ''' Additional information for the end user in the About window of the application (optional).
    ''' </summary>
    Property AdditionalAboutInformation As String = ""
    ''' <summary>
    ''' The file path to the custom logo (JPEG, PNG, GIF, BMP) (optional).
    ''' </summary>
    Property CompanyLogoImagePath As String = ""
    ''' <summary>
    ''' Ein Base64-Codierter String, welcher ein Bildstrom im Dateiformat (JPEG, PNG, GIF, BMP) darstellt. (optional).
    ''' </summary>
    Property CompanyLogoImageBase64 As String = ""
    ''' <summary>
    ''' The URL to be opened in the default browser when the custom logo is clicked (optional).
    ''' </summary>
    Property CompanyLogoImageClickURL As String = ""
    ''' <summary>
    ''' The design of the main window (and some dialog windows).
    ''' </summary>
    Property WindowStyle As MetroFramework.MetroColorStyle = MetroFramework.MetroColorStyle.Black
    ''' <summary>
    ''' The design of the input field for the printer search.
    ''' </summary>
    Property ComboxBoxStyle As MetroFramework.MetroColorStyle = MetroFramework.MetroColorStyle.Black
    ''' <summary>
    ''' The design of the TabControl (Local printers/Saved printers).
    ''' </summary>
    Property TabControlStyle As MetroFramework.MetroColorStyle = MetroFramework.MetroColorStyle.Black
    ''' <summary>
    ''' The design of the button for connecting the printer.
    ''' </summary>
    Property ButtonControlStyle As MetroFramework.MetroColorStyle = MetroFramework.MetroColorStyle.Black
    ''' <summary>
    ''' The design of the ProgressSpinner for showing loading processes.
    ''' </summary>
    Property SpinnerControlStyle As MetroFramework.MetroColorStyle = MetroFramework.MetroColorStyle.Black
    ''' <summary>
    ''' Behavior of how DPI adjustments should be handled in the application.
    ''' </summary>
    Property MainWindowAutoScaleMode As AutoScaleMode = AutoScaleMode.Font
    ''' <summary>
    ''' Path to a custom RTF file for additional information for the end user (optional).
    ''' </summary>
    Property AdditionalUserHelpInformationRTF As String = ""
    ''' <summary>
    ''' Defines whether the RTF file should be shown on a click on the user information.
    ''' </summary>
    Property ShowAdditionalUserHelpOnWindowMouseEnter As Boolean = False
    ''' <summary>
    ''' Defines whether the RTF file should be shown on a click on the TextBox for the printer search.
    ''' </summary>
    Property ShowAdditionalUserHelpOnTextFieldClick As Boolean = False
    ''' <summary>
    ''' Defines whether the input field for entering a printer name should be focused directly after the application starts.
    ''' </summary>
    Property FocusPrinternameFieldAtStart As Boolean = True
    ''' <summary>
    ''' Defines whether an end user is allowed to enter a printer name even while the search for printers on the print servers is running.
    ''' </summary>
    Property AllowUserToEnterPrinternameBeforeSearchFinished As Boolean = False
    ''' <summary>
    ''' Defines in which position the main window is shown directly after the start.
    ''' </summary>
    Property StartWindowPosition As AppWindowPosition = AppWindowPosition.CenterScreen
    ''' <summary>
    ''' Defines which height the window takes directly after the start.
    ''' </summary>
    Property StartWindowHeight As Integer = 620
    ''' <summary>
    ''' Defines whether the application is started only in minimal mode, i.e. only printers can be connected, but no printers can be deleted or the default settings changed.
    ''' </summary>
    Property StartInMinimalMode As Boolean = False
    ''' <summary>
    ''' Defines whether an end user can switch the application into normal mode, i.e. expand it, so that printer settings can also be changed.
    ''' </summary>
    Property AllowExpandMode As Boolean = True
    ''' <summary>
    ''' Defines whether the main window is always shown in the foreground.
    ''' </summary>
    Property ShowTopMost As Boolean = False
    ''' <summary>
    ''' Defines the available print servers on which printers should be searched for.
    ''' </summary>
    Property PrintServers As New List(Of PrintServerItem)
    ''' <summary>
    ''' Defines the maximum time span in which the application searches for printers on a print server. Specified in ms.
    ''' </summary>
    Property MaxPrinterCollectTime As Integer = 10000
    ''' <summary>
    ''' Defines whether the search for printers should be interrupted when a print server is not reachable.
    ''' </summary>
    Property CancelCollectionOnPrintServerNotAvailable As Boolean = False
    ''' <summary>
    ''' Defines whether additional information (description, location, status) is retrieved from the print server in addition to the printer's share name. This setting should be deactivated in larger environments.
    ''' </summary>
    Property CollectAdditionalInformation As Boolean = True
    ''' <summary>
    ''' Defines whether a user is asked for the desired print server when a printer is installed on multiple print servers.
    ''' </summary>
    Property AskUserIfMultipleResults As Boolean = True
    ''' <summary>
    ''' Defines whether a prompt should be shown before a printer is connected.
    ''' </summary>
    Property AskUserIfConnectPrinter As Boolean = True
    ''' <summary>
    ''' Defines whether a prompt should be shown before a printer is disconnected.
    ''' </summary>
    Property AskUserIfDisconnectPrinter As Boolean = True
    ''' <summary>
    ''' Defines whether a prompt should be shown before a printer is deleted from the saved printers.
    ''' </summary>
    Property AskUserIfRemovePrinterFromSavedPrinters As Boolean = True
    ''' <summary>
    ''' Defines whether the number of found printers is shown.
    ''' </summary>
    Property ShowPrinterCountAfterSearch As Boolean = True
    ''' <summary>
    ''' Defines whether it is possible to connect a printer that was not found.
    ''' </summary>
    Property AllowUserToConnectToNotCollectedPrinter As Boolean = False
    ''' <summary>
    ''' Defines whether it is possible to select a printer as the default printer before connecting it (CheckBox is shown).
    ''' </summary>
    Property AllowUserToSetPrinterToDefaultByConnecting As Boolean = True
    ''' <summary>
    ''' Defines whether the CheckBox for setting the default printer is enabled.
    ''' </summary>
    Property DefaultPrinterOptionActivated As Boolean = False
    ''' <summary>
    ''' Defines whether saving printers in the application is enabled.
    ''' </summary>
    Property UsePrinterSavingFeature As Boolean = True
    ''' <summary>
    ''' Defines under which file path the cache of the found printers is created. If no valid file name is given, the cache function is deactivated.
    ''' </summary>
    Property CacheFoundPrintersFilepath As String = "%TEMP%\PrinterCache.xml"
    ''' <summary>
    ''' Defines whether the cached printers are used first for the printer search before the search.
    ''' </summary>
    Property FirstLoadCachedPrinters As Boolean = False
    ''' <summary>
    ''' Defines a fixed string with which every printer designation begins.
    ''' </summary>
    Property FixedPrefix As String = ""
    ''' <summary>
    ''' Defines from how many characters onward results are suggested to the user.
    ''' </summary>
    Property AutoCompleteCount As Integer = 5
    ''' <summary>
    ''' Defines whether results are shown to the user from a number of n elements onward.
    ''' </summary>
    Property AutoCompleteCountEnable As Boolean = False
    ''' <summary>
    ''' Defines how many elements are shown to the user in the suggestions.
    ''' </summary>
    Property AutoCompleteMaxVisibleItems As Integer = 20
    ''' <summary>
    ''' Defines how large the memory for found printers is. If more printers were found, all printers above this number are ignored.
    ''' </summary>
    Property SearchCount As Integer = 5
    ''' <summary>
    ''' Defines whether case sensitivity should be considered when searching for a printer.
    ''' </summary>
    Property IgnoreUpperLowerCase As Boolean = True
    ''' <summary>
    ''' Defines whether the printer should be connected directly on a direct (single) match.
    ''' </summary>
    Property AutoConnectPrinterIfExactResult As Boolean = False
    ''' <summary>
    ''' If an already existing printer should be connected, it is reconnected (disconnected + connected).
    ''' </summary>
    Property DeletePrinterIfExists As Boolean = True
    ''' <summary>
    ''' The end user is able to open the application settings via the user interface.
    ''' </summary>
    Property AllowUserToChangeSettings As Boolean = True
    ''' <summary>
    ''' The end user is only able to open the application settings console if they have administrator privileges.
    ''' </summary>
    Property AllowUserToChangeSettingsOnlyWithElevatedRights As Boolean = False
    ''' <summary>
    ''' The application settings can be saved permanently.
    ''' </summary>
    Property AllowUserToSaveSettings As Boolean = True
    ''' <summary>
    ''' Defines whether administrator privileges are necessary for locally deleting printers.
    ''' </summary>
    Property LocalActionsNeedElevation As Boolean = True
    ''' <summary>
    ''' Defines whether administrator privileges are necessary for starting/stopping the print queue.
    ''' </summary>
    Property PrinterSpoolerRestartNeedElevation As Boolean = True
    ''' <summary>
    ''' Defines whether different user credentials should be used for administrative processes.
    ''' </summary>
    Property EnableElevationBypass As Boolean = False
    ''' <summary>
    ''' Defines the workgroup/domain to be used for logging on for the administrative process.
    ''' </summary>
    Property ElevationBypassDomain As String = "WORKGROUP"
    ''' <summary>
    ''' Defines the user name to be used for logging on for the administrative process.
    ''' </summary>
    Property ElevationBypassUsername As String = ""
    ''' <summary>
    ''' Defines the password to be used for logging on for the administrative process.
    ''' </summary>
    Property ElevationBypassPassword As String = ""
    ''' <summary>
    ''' Defines whether a driver should be deleted low-level in the registry and in the spooler directory in addition to deletion via the Windows APIs. This function is only meaningful if the user has administrator privileges.
    ''' </summary>
    Property DeletePrinterDriverLowLevel As Boolean = False
    ''' <summary>
    ''' Defines whether write permissions on the spool registry branch were set up by the installer. Thus the drivers can be deleted in the registry without administrator privileges.
    ''' </summary>
    Property LocalMachineRegistryPermission As Boolean = True
    ''' <summary>
    ''' Defines whether the driver's printer settings on the client should also be deleted when the printer is deleted.
    ''' </summary>
    Property DeleteLocalMachinePartOnUserPrinterDelete As Boolean = False
    ''' <summary>
    ''' Defines the PrinterAdminScripts path. On a German-language Windows version this is "C:\Windows\System32\Printing_Admin_Scripts\de-DE"
    ''' </summary>
    Property PrinterAdminPath As String = "C:\Windows\System32\Printing_Admin_Scripts\de-DE"
    ''' <summary>
    ''' Defines whether the driver package should also be deleted after the printer is removed.
    ''' </summary>
    Property CleanPrinterDriverPackagesAtPrinterRemove As Boolean = False
    ''' <summary>
    ''' Defines whether the driver package should also be deleted after the printer driver is removed.
    ''' </summary>
    Property CleanPrinterDriverPackagesAtPrinterDriverRemove As Boolean = True
    ''' <summary>
    ''' Defines whether the driver package should also be deleted after the printer is removed.
    ''' </summary>
    Property RestartPrintSpoolerAtPrinterRemove As Boolean = True
    ''' <summary>
    ''' Defines whether all unused driver packages should be deleted after the printer is removed.
    ''' </summary>
    Property CleanLostPrinterDriverItemsAtPrinterRemove As Boolean = True
    ''' <summary>
    ''' Defines whether all unused driver packages should be deleted after the printer driver is removed.
    ''' </summary>
    Property CleanLostPrinterDriverItemsAtPrinterDriverRemove As Boolean = True
    ''' <summary>
    ''' Defines whether the application for low-level removal can only be started with administrator privileges (mandatory).
    ''' </summary>
    Property ForceAdministratorRightsOnForceDelete As Boolean = False
    ''' <summary>
    ''' Defines in which XML file the saved printers are stored.
    ''' </summary>
    Property SavedPrintersProfileFile As String = ""
    ''' <summary>
    ''' Defines whether the main application shows local printers (or only connected network printers).
    ''' </summary>
    Property ShowLocalPrinters As Boolean = True
    ''' <summary>
    ''' Defines a string collection of printer names that are not shown in the main application.
    ''' </summary>
    Property HiddenPrinterList As List(Of String)
    ''' <summary>
    ''' Defines a check during the start of the main application to determine whether the user has the permission to control the print queue. If this is the case, no UAC prompt is shown anymore for starting/stopping the print queue.
    ''' </summary>
    Property CheckUserSpoolerPermissions As Boolean = False
    ''' <summary>
    ''' Defines whether the application continuously checks for new printers while running.
    ''' </summary>
    Property AlwaysCheckForNewPrinters As Boolean = True
    ''' <summary>
    ''' Defines the polling interval (ms) at which the application continuously checks for new printers while running.
    ''' </summary>
    Property AlwaysCheckForNewPrintersInterval As Integer = 2000
    ''' <summary>
    ''' Defines the action that is executed when a user double-clicks a printer entry in the main application.
    ''' </summary>
    Property DoubleClickActionOnPrinterItem As DoubleClickActionOnPrinterItemAction = DoubleClickActionOnPrinterItemAction.ShowPrinterDriverSettingsDialog
    ''' <summary>
    ''' Defines whether the button for restarting the print queue is shown in the control buttons of the main application.
    ''' </summary>
    Property ShowRestartPrinterQueueButton As Boolean = True
    ''' <summary>
    ''' Defines whether a user is allowed to delete a local printer.
    ''' </summary>
    Property AllowUserDeleteLocalPrinter As Boolean = True
    ''' <summary>
    ''' Defines whether the application for low-level removal can optionally also be started without administrator privileges.
    ''' </summary>
    Property AllowForceDeletePrinterStartWithoutAdminRights As Boolean = True
    ''' <summary>
    ''' Defines whether the application for low-level removal shows a warning message when started without administrator privileges.
    ''' </summary>
    Property ShowForceDeletePrinterNonAdminMessageAtStart As Boolean = True
    ''' <summary>
    ''' Defines whether the application for deleting all printers can also be started without administrator privileges.
    ''' </summary>
    Property AllowDeleteAllPrintersStartWithoutAdminRights As Boolean = True
    ''' <summary>
    ''' Defines whether the main application shows custom RTF files for certain driver names.
    ''' </summary>
    Property ShowDriverNotifications As Boolean = True
    ''' <summary>
    ''' Defines whether control buttons are shown in the main application that enable a printer search in a large list view.
    ''' </summary>
    Property ShowAdvancedPrinterListButton As Boolean = True
    ''' <summary>
    ''' Defines whether the main application shows an entry for starting the Windows printer management in the administrative context menu.
    ''' </summary>
    Property ShowPrintManagementCenterEntry As Boolean = True
    ''' <summary>
    ''' Defines whether the main application shows an entry for starting the low-level removal application in the administrative context menu.
    ''' </summary>
    Property ShowForceDeletePrinterEntry As Boolean = True
    ''' <summary>
    ''' Defines whether the main application shows an entry for the settings console in the administrative context menu.
    ''' </summary>
    Property ShowAppSettingsConsoleEntry As Boolean = True
    ''' <summary>
    ''' Defines whether the main application shows a loading circle for every operation.
    ''' </summary>
    Property ShowProgressCircleOnEvents As Boolean = True
    ''' <summary>
    ''' Defines whether the default printer should always be shown at the very top of the list.
    ''' </summary>
    Property ShowDefaultPrinterAlwaysOnTop As Boolean = True
    ''' <summary>
    ''' Defines all driver information for which a custom RTF file is shown. (After connecting a printer)
    ''' </summary>
    Property DriverNotifications As List(Of DriverNotifications)
    ''' <summary>
    ''' Defines whether an entry for exiting the tray application is shown in the context menu of the tray application.
    ''' </summary>
    Property ShowExitEntryInTrayApp As Boolean = True
    ''' <summary>
    ''' Defines whether an entry for starting the main application is shown in the context menu of the tray application.
    ''' </summary>
    Property ShowManagePrintersEntryInTrayApp As Boolean = True
    ''' <summary>
    ''' Defines whether the custom logo is shown in the upper area of the context menu of the tray application.
    ''' </summary>
    Property ShowCompanyLogoInTrayApp As Boolean = True
    ''' <summary>
    ''' Defines whether an entry for refreshing the printer listing is shown in the context menu of the tray application. This restarts the tray application.
    ''' </summary>
    Property ShowRefreshEntryInTrayApp As Boolean = True
    ''' <summary>
    ''' Defines whether the context menu of the tray application is shown in a classic design.
    ''' </summary>
    Property ShowClassicTrayMenuStyleInTrayApp As Boolean = False
    ''' <summary>
    ''' Defines whether a double-click on the tray icon should start the main application.
    ''' </summary>
    Property DoubleClickOnTrayIconStartsMainApp As Boolean = True
    ''' <summary>
    ''' Defines whether an entry for removing/disconnecting the printer should be shown in the context menu of the tray application. (For each printer in the submenu)
    ''' </summary>
    Property ShowDeletePrinterEntryInTrayApp As Boolean = True
    ''' <summary>
    ''' Defines whether an entry for changing the default printer settings should be shown in the context menu of the tray application. (For each printer in the submenu)
    ''' </summary>
    Property ShowChangeDefaultPrinterDriverSettingsEntryInTrayApp As Boolean = True
    ''' <summary>
    ''' Defines whether an entry for opening the device web page (analogous to the share name) in the default browser should be shown in the context menu of the tray application. (For each printer in the submenu)
    ''' </summary>
    Property ShowOpenPrinterWebsiteEntryInTrayApp As Boolean = False
    ''' <summary>
    ''' Defines whether an entry for restarting the print queue should be shown in the context menu of the tray application.
    ''' </summary>
    Property ShowRestartPrinterServiceEntryInTrayApp As Boolean = False
    ''' <summary>
    ''' Defines whether an entry for backing up the printer environment should be shown in the context menu of the tray application.
    ''' </summary>
    Property ShowBackupPrinterEnvironmentEntryInTrayApp As Boolean = False
    ''' <summary>
    ''' Defines whether the tray application should be started directly after the application installation.
    ''' </summary>
    Property ShowTrayAppAfterInstall As Boolean = True
    ''' <summary>
    ''' Defines whether the local printers should also be listed in the context menu of the tray application.
    ''' </summary>
    Property ShowLocalPrintersInTrayApp As Boolean = True
    ''' <summary>
    ''' Defines whether the tray application should be visible in the notification area of the taskbar. (Otherwise it is run hidden, only as a process)
    ''' </summary>
    Property ShowTrayAppIcon As Boolean = True
    ''' <summary>
    ''' Defines whether the tray application shows the current status of the default printer via an icon overlay in the tray.
    ''' </summary>
    Property ShowDefaultPrinterStateInTrayAppOverlay As Boolean = False
    ''' <summary>
    ''' Defines whether the tray application checks whether the Windows print spooler is started before showing the context menu. If not, a warning message is shown.
    ''' </summary>
    Property ShowWarningMessageIfPrintSpoolerIsNotRunningInTrayApp As Boolean = False
    ''' <summary>
    ''' Defines at which interval the tray application reads the status of the default printer and shows it via overlay in the tray icon (ms).
    ''' </summary>
    Property DefaultPrinterStateInTrayAppOverlayPollInterval As Integer = 10000
    ''' <summary>
    ''' Defines how long to wait until the status of the default printer is read for the first time after the tray application starts (ms).
    ''' </summary>
    Property DefaultPrinterStateInTrayAppOverlayPollDelay As Integer = 20000
    ''' <summary>
    ''' Defines how long to wait for a shell or API command.
    ''' </summary>
    Property MaxPrinterAPIShellTimout As Integer = 30000
    ''' <summary>
    ''' Defines whether the application should react to remote profile files.
    ''' </summary>
    Property UseTracePathFeature As Boolean = False
    ''' <summary>
    ''' Defines in which path the application should react to remote profile files.
    ''' </summary>
    Property ActionsTracePath As String = "%TEMP%\PrinterActions"
    ''' <summary>
    ''' Defines in which path the profile editor and the console application should generate remote profile files. The path must start with "\" since this path is appended directly after the hostname.
    ''' </summary>
    Property ActionsTraceAdminPath As String = "\c$\%TEMP%\PrinterActions"
    ''' <summary>
    ''' Defines whether the tray application should check for not-yet-executed remote profile files at start and execute them.
    ''' </summary>
    Property ProcessActionsOnTrayStart As Boolean = True
    ''' <summary>
    ''' Defines whether the tray application should save the printer environment at tray application start.
    ''' </summary>
    Property AutoBackupPrinterEnvironmentAtStartup As Boolean = False
    ''' <summary>
    ''' Defines whether the tray application should save the printer environment when the user logs off.
    ''' </summary>
    Property AutoBackupPrinterEnvironmentAtLogout As Boolean = False
    ''' <summary>
    ''' Defines whether the tray application should create the cache file for the offline functionality (e.g. via VPN).
    ''' </summary>
    Property AutoGeneratePrinterCacheIfServerIsReachable As Boolean = False
    ''' <summary>
    ''' Defines which hostname or IP the tray application pings to check whether the cache file should be updated. Only used when "AutoGeneratePrinterCacheIfServerIsReachable" is set. With an empty string the cache is updated in any case.
    ''' </summary>
    Property AutoGeneratePrinterCacheProbeServer As String = ""
    ''' <summary>
    ''' Defines the timeout for how long to wait for a server response for the background update. Only used when "AutoGeneratePrinterCacheIfServerIsReachable" is set.
    ''' </summary>
    Property AutoGeneratePrinterCacheProbeServerTimeout As Integer = 1000
    ''' <summary>
    ''' Defines how long to wait after the tray application starts until the ping check is performed and the cache is updated if necessary.
    ''' </summary>
    Property AutoGeneratePrinterCacheDelay As Integer = 60000
    ''' <summary>
    ''' Defines whether an additional custom menu entry that executes a custom shell command with user rights should be shown in the context menu of the tray application.
    ''' </summary>
    Property ShowAdditionalCustomMenuEntryInTrayApp As Boolean = False
    ''' <summary>
    ''' Defines the text or designation to be shown for the additional custom menu entry in the context menu.
    ''' </summary>
    Property AdditionalCustomMenuEntryText As String = ""
    ''' <summary>
    ''' Defines the icon/symbol to be shown for the additional custom menu entry in the context menu. As text, a Base64-encoded string is expected.
    ''' </summary>
    Property AdditionalCustomMenuEntryIconBase64 As String = ""
    ''' <summary>
    ''' Defines the command to be executed on a click for the additional custom menu entry in the context menu.
    ''' </summary>
    Property AdditionalCustomMenuEntryShellCommand As String = ""
    ''' <summary>
    ''' Defines whether the generic shell command should be used to execute the command (False) or whether an alternative start method is used (True).
    ''' </summary>
    Property AdditionalCustomMenuEntryUseAlternativeShellExecMode As Boolean = False
    ''' <summary>
    ''' Defines the path in which the tray application saves the printer environment.
    ''' </summary>
    Property AutoBackupPrinterEnvironmentPath As String = ""
    ''' <summary>
    ''' Defines the first part of the file name for the backup. The syntax here is FilenameStart_%Hostname%.prpr
    ''' </summary>
    Property AutoBackupPrinterEnvironmentFilenameBegin As String = ""
    ''' <summary>
    ''' Defines whether the local printers are ignored when removing the installed/connected printers.
    ''' </summary>
    Property IgnoreLocalPrintersAtRemoteFetching As Boolean = True
    ''' <summary>
    ''' Defines whether the local printers are ignored when backing up the installed/connected printers.
    ''' </summary>
    Property IgnoreLocalPrintersAtAutoBackup As Boolean = True
    ''' <summary>
    ''' Defines whether the local printers are ignored when reporting the installed/connected printers.
    ''' </summary>
    Property IgnoreLocalPrintersAtReporting As Boolean = True
    ''' <summary>
    ''' Defines whether reports about the connected printers on a central share are generated when the tray application starts.
    ''' </summary>
    Property UseReportingFeature As Boolean = False
    ''' <summary>
    ''' Defines in which path the reports about the connected printers on a central share are generated.
    ''' </summary>
    Property ReportingPath As String = ""
    ''' <summary>
    ''' Defines users who are exempted from the reports about the connected printers on a central share.
    ''' </summary>
    Property ReportingUserBlacklist As String = ""
    ''' <summary>
    ''' Defines whether it is possible to execute a custom shell command via a profile file.
    ''' </summary>
    Property AllowExecuteCustomCommandFromProfileFile As Boolean = True

    ''' <summary>
    ''' Defines the default action on a double-click on a printer entry in the main application.
    ''' </summary>
    Public Enum DoubleClickActionOnPrinterItemAction

        DoNothing = 0
        ShowPrinterQueueDialog = 1
        ShowPrinterPropertiesDialog = 2
        ShowPrinterDriverSettingsDialog = 3
        MakePrinterToDefaultPrinter = 4
    End Enum

    ''' <summary>
    ''' Defines the start position of the main window of the main application.
    ''' </summary>
    Public Enum AppWindowPosition As Integer
        CenterScreen = 0
        AtNotificationBar = 1
        AtStartMenu = 2
    End Enum
End Class
