# Translation review — ConnectMyPrinter localization migration (Task 7)

**Owner instruction (2026-12-18):** _"move to English-neutral (also code comments), if an german system is detected, german should be used. If unsure with translation, let me check it."_

Every user-facing string needing an owner-confirmed English translation before the Population-B resx swap. Each proposal is **PROPOSED — UNCONFIRMED**. Reply `OK` to accept a row, or `FIX: <module>/<key> = <text>`. Nothing in Population B is swapped until this is resolved.

**Scope note:** the resx inventory found 395 'neutral-only' keys, but 356 are WinForms designer-serialization metadata (`>>Control.Name/Type/Parent/ZOrder`) and 23 are non-translatable (empty strings, `sc`/`sdset` commands, resource paths, type references) — resx infrastructure, not UI text. Separately, 1 of the 48 'German-in-English' hits was a designer `.Name` key (a control name containing an umlaut), not UI text. The real translation set is the **63 items** below (16 + 47).


---

## Section 1 — 16 German strings with NO English source (3 TranslatedStrings modules)

These modules have a German neutral resx but **no en/en-US file** — nothing to swap from; the English must be created. Keys overlap with DistributionLib (already swapped in Population A); see the consistency note below.


| Module | Key | German (source) | Proposed English |
|---|---|---|---|
| BackupApp | `ExportPrinterSettingsMessageStr` | Möchten Sie zusätzlich die Druckereinstellungen exportieren? | Do you also want to export the printer settings? |
| BackupApp | `NoPrinterToSaveFoundStr` | Es konnten keine Drucker gefunden werden, welche in einer Profildatei gespeichert werden könnte | No printers were found that could be saved to a profile file. Please connect a printer first. |
| BackupApp | `PrinterSavingFailStr` | Die Drucker konnten nicht in eine Profildatei gesichert werden! | The printers could not be saved to a profile file! |
| BackupApp | `PrinterSavingFinishedStr` | Die Drucker werden mit einem Doppelklick auf die Profildatei automatisch verbunden. Anzahl der  | The printers are connected automatically with a double-click on the profile file. Number of saved printers: {0} |
| BackupApp | `PrintingEnvSaveFinishedTextStr` | Die Druckerumgebung wurde gesichert. | The printer environment has been saved. |
| BackupApp | `PrintingEnvSaveTextStr` | Die Druckerumgebung wird gesichert, bitte warten... | The printer environment is being saved, please wait... |
| ForceDelete | `AllUsersListStr` | Alle Benutzer | All users |
| ForceDelete | `DriverPacketNotUsedStr` | [Treiberpaket] (Von keinem Drucker genutzt) | [Driver package] (Not used by any printer) |
| ForceDelete | `StartWithoutAdministrativeRightsStr` | Die Anwendung wird ohne Admin-Rechte ausgeführt. Drucker können nur für den aktuellen Benutzer  | The application is running without administrator rights. Printers can only be deleted for the current user. |
| ForceDelete | `UserWithoutAdministrativeRightsDenyStr` | Benutzer mit normalen Benutzerrechten dürfen diese Anwendung nicht starten. | Users with standard user rights are not allowed to start this application. |
| RemoteFileHelper | `PrinterAlreadyAddedStr` | Es ist bereits ein oder mehrere Drucker in der Konfiguration vorhanden. Drucker überschreiben? | One or more printers already exist in the configuration. Overwrite the printers? |
| RemoteFileHelper | `PrinterPushFeatureNotEnabledStr` | Diese Funktion ist in der Einstellungsdatei clientseitig nicht aktiviert. | This function is not enabled on the client side in the settings file. |
| RemoteFileHelper | `ProfilePublishedFailStr1` | Die Profildatei konnte nicht auf Client | The profile file could not be written to client  |
| RemoteFileHelper | `ProfilePublishedFailStr2` | geschrieben werden. Bitte Hostname überprüfen. | . Please check the hostname. |
| RemoteFileHelper | `ProfilePublishedSuccessStr1` | Profildatei erfolgreich auf Client | Profile file successfully published to client  |
| RemoteFileHelper | `ProfilePublishedSuccessStr2` | veröffentlicht. |  published. |

**Consistency note (RemoteFileHelper ↔ DistributionLib):** keys `PrinterPushFeatureNotEnabledStr`, `ProfilePublishedFailStr1/2`, `ProfilePublishedSuccessStr1/2` exist in both. DistributionLib's English (now the neutral base after the Population-A swap) carries legacy typos pinned by `LocaleBehaviorTests`: *"This function is currentyl disabled."* and *"Sucessfully applied profile on client "*. For RemoteFileHelper's new English, choose:
  - **(a) match DistributionLib exactly** (typos included) → cross-module consistency, typos persist; or
  - **(b) clean English** (proposals above) → correct grammar, diverges from DistributionLib.
  Proposals above use **(b)**. **Confirm (a) or (b).** If (a), I will also schedule fixing the DistributionLib typos + the pinned test fixtures in a follow-up.


---

## Section 2 — 47 German values inside the main app's "English" resx files

The main app (ConnectMyPrinter.NET) has en/en-US files, but these designer control-property strings were never translated — German leaked into the English files. After the swap these become the English-neutral base, so each needs correct English. (WinForms `.Text`/`.ToolTip` designer keys.)


| Module | Key | German (in en file) | Proposed English |
|---|---|---|---|
| AboutFrm | `MetroLabel3.Text` | Diese Software verwendet das MetroFramework von Jens Thiel. | This software uses MetroFramework by Jens Thiel. |
| AboutFrm | `MetroButton1.Text` | Schließen | Close |
| AboutFrm | `$this.Text` | Über | About |
| AppSettingsDlg | `MetroCheckBox5.Text` | Unbenutzte Treiberpakete bei dem Löschen eines Druckertreibers löschen | Delete unused driver packages when deleting a printer driver |
| AppSettingsDlg | `MetroCheckBox4.Text` | Unbenutzte Treiberpakete bei dem Entfernen eines Druckers löschen | Delete unused driver packages when removing a printer |
| AppSettingsDlg | `MetroCheckBox3.Text` | Abfrage, wenn ein Drucker auf mehreren Printservern vorhanden | Prompt when a printer exists on multiple print servers |
| AppSettingsDlg | `MetroCheckBox2.Text` | Sicherheitsabfrage vor dem Löschen eines Druckertreibers | Security prompt before deleting a printer driver |
| AppSettingsDlg | `MetroButton3.Text` | Löschen der Druckerwarteschlange erzwingen | Force deletion of the print queue |
| AppSettingsDlg | `MetroButton2.Text` | Unbenutzte Treiberpakete löschen | Delete unused driver packages |
| AppSettingsDlg | `MetroButton1.Text` | Alle Drucker + Treiber + Treiberpakete löschen | Delete all printers + drivers + driver packages |
| AppSettingsDlg | `MetroLabel1.Text` | Achtung: Diese Funktionen sollten nur von einem 
Administrator ausgeführt werden. | Warning: these functions should only be run by an administrator. |
| AppSettingsDlg | `$this.Text` | Einstellungen | Settings |
| ConnectPrinterDlg | `$this.Text` | Drucker verbinden? | Connect printer? |
| DeletePrinterDlg | `$this.Text` | Drucker entfernen? | Remove printer? |
| DeletePrinterDriverDlg | `MetroLabel1.Text` | Bitte wählen Sie, welche Aktionen ausgeführt werden sollen: | Please select which actions should be performed: |
| DeletePrinterDriverDlg | `MetroCheckBox1.Text` | Druckerwarteschlange mit Benutzerrechten löschen | Delete print queue with user rights |
| DeletePrinterDriverDlg | `MetroCheckBox2.Text` | Druckerwarteschlange mit erhöhten Benutzerrechten löschen | Delete print queue with elevated user rights |
| DeletePrinterDriverDlg | `MetroCheckBox3.Text` | Drucker zurücksetzen | Reset printer |
| DeletePrinterDriverDlg | `MetroCheckBox4.Text` | Druckereinstellungen löschen | Delete printer settings |
| DeletePrinterDriverDlg | `MetroCheckBox5.Text` | Drucker entfernen | Remove printer |
| DeletePrinterDriverDlg | `MetroCheckBox6.Text` | Druckertreiber mit erhöhten Benutzerrechten löschen | Delete printer driver with elevated user rights |
| DeletePrinterDriverDlg | `MetroCheckBox7.Text` | Treiber manuell mit erhöhten Benutzerrechten entfernen | Manually remove driver with elevated user rights |
| DeletePrinterDriverDlg | `MetroButton1.Text` | Druckertreiber löschen | Delete printer driver |
| DeletePrinterDriverDlg | `$this.Text` | Druckertreiber löschen | Delete printer driver |
| Form1 | `MetroLabel1.Text` | Bitte geben Sie einen Druckernamen ein. | Please enter a printer name. |
| Form1 | `MetroButton1.Text` | Drucker verbinden | Connect printer |
| Form1 | `MetroButton1.ToolTip` | Verbindet einen Drucker. | Connects a printer. |
| Form1 | `MetroTextBox1.ToolTip` | Geben Sie hier den Namen des Druckers an. Wenn genügend Zeichen eingegeben worden sind, dann we | Enter the printer name here. Once enough characters have been entered, suggestions will appear. |
| Form1 | `MetroCheckBox1.ToolTip` | Aktivieren Sie diese Option, um den neuen Drucker auch als Standarddrucker festzulegen. | Enable this option to also set the new printer as the default printer. |
| Form1 | `MetroTabPage1.Text` | Vorhandene Drucker | Existing printers |
| Form1 | `MetroTabPage2.Text` | Gespeicherte Drucker | Saved printers |
| Form1 | `MetroLabel4.Text` | Sie haben keine Drucker gespeichert. | You have no saved printers. |
| Form1 | `Button5.ToolTip` | Alle gefundenen Drucker anzeigen | Show all found printers |
| PrinterCtl | `MetroLabel2Lbl.ToolTip` | Name des Printservers, auf welchem dem Drucker angelegt ist. | Name of the print server on which the printer is installed. |
| PrinterCtl | `MetroLabel5Lbl.Text` | Gerätestatus: | Device status: |
| PrinterCtl | `MetroButton2.Text` | Druckerwarteschlange öffnen | Open print queue |
| PrinterCtl | `MetroButton4.Text` | Drucker+ Treiber löschen | Delete printer + driver |
| PrinterCtl | `MetroButton5.Text` | Drucker neu installieren | Reinstall printer |
| PrinterCtl | `DruckerImProfilSpeichernToolStripMenuItem.Text` | Drucker im Profil speichern | Save printer in profile |
| PrinterCtl | `DruckerEntfernenToolStripMenuItem.Text` | Drucker entfernen | Remove printer |
| PrinterCtl | `DruckerNeuInstallierenToolStripMenuItem.Text` | Drucker neu installieren | Reinstall printer |
| PrinterCtl | `StandardeinstellungenLöschenToolStripMenuItem.Text` | Standardeinstellungen löschen | Delete default settings |
| PrinterCtl | `PictureBox2.ToolTip` | Erweitern/Minimieren des Elements. Blendet weitere Informationen und Aktionen ein, bzw. blendet | Expand/minimize the element. Shows additional information and actions, or hides them. |
| PrinterCtl | `Button1.ToolTip` | Drucker entfernen | Remove printer |
| SelectFromMultipleServersDlg | `MetroButton1.Text` | Printserver auswählen | Select print server |
| SelectFromMultipleServersDlg | `MetroLabel1.Text` | Der von Ihnen gewählte Drucker ist auf 
mehreren Printservern angelegt.
Bitte wählen Sie den Pr | The printer you selected is installed on multiple print servers.
Please select the print server, |
| SelectFromMultipleServersDlg | `$this.Text` | Bitte Printserver auswählen: | Please select print server: |

---

## Section 3 — en-US satellites that are proper subsets of neutral (16 modules)

These en-US files hold only a subset of the neutral keys (e.g. Form1 en-US=170 of neutral=314). After the swap the neutral base carries the full English set, so the en-US satellites become redundant. **Proposed: keep them** (harmless — they resolve identically to neutral); deletion is a cosmetic follow-up. **Confirm, or ask me to fold+delete them now.**


| Module | neutral keys | en-US keys |
|---|---|---|
| AboutFrm (.NET) | 139 | 75 |
| AppSettingsDlg (.NET) | 156 | 82 |
| ConnectPrinterDlg (.NET) | 30 | 16 |
| DeletePrinterDlg (.NET) | 30 | 16 |
| DeletePrinterDriverDlg (.NET) | 107 | 57 |
| Form1 (.NET) | 314 | 170 |
| PrinterCtl (.NET) | 340 | 180 |
| SavedPrinterCtl (.NET) | 88 | 46 |
| SelectFromMultipleServersDlg (.NET) | 42 | 24 |
| BackupFrm (BackupApp) | 34 | 16 |
| Form1 (ForceDelete) | 146 | 73 |
| Form1 (RemoteFileHelper) | 370 | 197 |
| ProcessDlg (RemoteFileHelper) | 24 | 12 |
| Form1 (RestartSpooler) | 27 | 12 |
| Form1 (SettingsConsole) | 42 | 19 |
| Resources (TrayApp) | 20 | 19 |

---

## How to respond

1. Review the **Proposed English** columns. Reply `OK`, or list `FIX: <module>/<key> = <text>`.
2. Answer the two decisions (Section 1 consistency a/b; Section 3 keep-vs-fold en-US).
3. Once confirmed, I apply corrections, perform the Population-B swap, add `LocalizationFallbackTests`, then proceed to the comment sweep (Step 6) + hardcoded-string extraction (Step 5).
