# Translation review — ConnectMyPrinter localization migration (Task 7)

**Owner instruction (2026-12-18):** _"move to English-neutral (also code comments), if an german system is detected, german should be used. If unsure with translation, let me check it."_

Every user-facing string needing an owner-confirmed English translation before the Population-B resx swap. Each proposal is **PROPOSED — UNCONFIRMED**. Reply `OK` to accept a row, or `FIX: <module>/<key> = <text>`. Nothing in Population B is swapped until this is resolved.

> **v2 (2026-12-18) — regenerated from the authoritative resx values.** The first draft clipped long German sources (which also produced a few inaccurate English proposals). This version shows the **full** German for every row and re-derives the English from it. Multi-line UI strings show their line breaks as `\n` so the table stays intact. No content outside these tables changed.

**Scope note:** the resx inventory found 395 'neutral-only' keys, but 356 are WinForms designer-serialization metadata (`>>Control.Name/Type/Parent/ZOrder`) and 23 are non-translatable (empty strings, `sc`/`sdset` commands, resource paths, type references) — resx infrastructure, not UI text. Separately, 1 of the 48 'German-in-English' hits was a designer `.Name` key (a control name containing an umlaut), not UI text. The real translation set is the **63 items** below (16 + 47).

---

## Section 1 — 16 German strings with NO English source (3 TranslatedStrings modules)

These modules have a German neutral resx but **no en/en-US file** — nothing to swap from; the English must be created. Keys overlap with DistributionLib (already swapped in Population A); see the consistency note below.

| # | Module | Key | German (source) | Proposed English |
|---|---|---|---|---|
| S1-01 | BackupApp | `ExportPrinterSettingsMessageStr` | Möchten Sie zusätzlich die Druckereinstellungen exportieren? | Do you also want to export the printer settings? |
| S1-02 | BackupApp | `NoPrinterToSaveFoundStr` | Es konnten keine Drucker gefunden werden, welche in einer Profildatei gespeichert werden könnten. Bitte beachten Sie, dass keine lokalen Drucker gesichert werden können. | No printers were found that could be saved to a profile file. Please note that local printers cannot be saved. |
| S1-03 | BackupApp | `PrinterSavingFailStr` | Die Drucker konnten nicht in eine Profildatei gesichert werden! | The printers could not be saved to a profile file! |
| S1-04 | BackupApp | `PrinterSavingFinishedStr` | Die Drucker werden mit einem Doppelklick auf die Profildatei automatisch verbunden. Anzahl der gespeicherten Drucker:  | The printers are connected automatically with a double-click on the profile file. Number of saved printers:  |
| S1-05 | BackupApp | `PrintingEnvSaveFinishedTextStr` | Die Druckerumgebung wurde gesichert. | The printer environment has been saved. |
| S1-06 | BackupApp | `PrintingEnvSaveTextStr` | Die Druckerumgebung wird gesichert, bitte warten... | The printer environment is being saved, please wait... |
| S1-07 | ForceDelete | `AllUsersListStr` | Alle Benutzer | All users |
| S1-08 | ForceDelete | `DriverPacketNotUsedStr` | [Treiberpaket] (Von keinem Drucker genutzt) | [Driver package] (Not used by any printer) |
| S1-09 | ForceDelete | `StartWithoutAdministrativeRightsStr` | Die Anwendung wird ohne Admin-Rechte ausgeführt. Drucker können nur für den aktuellen Benutzer gelöscht werden. Dies kann zu Problemen beim Löschen Treiberpaketen sowie Treibern führen. | The application is running without administrator rights. Printers can only be deleted for the current user. This can lead to problems when deleting driver packages and drivers. |
| S1-10 | ForceDelete | `UserWithoutAdministrativeRightsDenyStr` | Benutzer mit normalen Benutzerrechten dürfen diese Anwendung nicht starten. | Users with standard user rights are not allowed to start this application. |
| S1-11 | RemoteFileHelper | `PrinterAlreadyAddedStr` | Es ist bereits ein oder mehrere Drucker in der Konfiguration vorhanden. Drucker überschreiben? | One or more printers already exist in the configuration. Overwrite the printers? |
| S1-12 | RemoteFileHelper | `PrinterPushFeatureNotEnabledStr` | Diese Funktion ist in der Einstellungsdatei clientseitig nicht aktiviert. | This function is not enabled on the client side in the settings file. |
| S1-13 | RemoteFileHelper | `ProfilePublishedFailStr1` | Die Profildatei konnte nicht auf Client  | The profile file could not be published to client  |
| S1-14 | RemoteFileHelper | `ProfilePublishedFailStr2` |  geschrieben werden. Bitte Hostname überprüfen. | . Please check the hostname. |
| S1-15 | RemoteFileHelper | `ProfilePublishedSuccessStr1` | Profildatei erfolgreich auf Client  | Profile file successfully published to client  |
| S1-16 | RemoteFileHelper | `ProfilePublishedSuccessStr2` |  veröffentlicht. | . |

**Split-string note:** `ProfilePublishedFailStr1/2` and `ProfilePublishedSuccessStr1/2` are concatenated by the code as `Str1 + <hostname> + Str2`. The proposed English is written to read correctly when concatenated, e.g. `Str1 + "SRV01" + Str2` → *"The profile file could not be published to client SRV01. Please check the hostname."* — so `SuccessStr2` is just `"."`. If you prefer a different split, say so.

**Consistency note (RemoteFileHelper ↔ DistributionLib):** keys `PrinterPushFeatureNotEnabledStr`, `ProfilePublishedFailStr1/2`, `ProfilePublishedSuccessStr1/2` exist in both. DistributionLib's English (now the neutral base after the Population-A swap) carries legacy typos pinned by `LocaleBehaviorTests`: *"This function is currentyl disabled."* and *"Sucessfully applied profile on client "*. For RemoteFileHelper's new English, choose:
  - **(a) match DistributionLib exactly** (typos included) → cross-module consistency, typos persist; or
  - **(b) clean English** (proposals above) → correct grammar, diverges from DistributionLib.
  Proposals above use **(b)**. **Confirm (a) or (b).** If (a), I will also schedule fixing the DistributionLib typos + the pinned test fixtures in a follow-up.

---

## Section 2 — 47 German values inside the main app's "English" resx files

The main app (ConnectMyPrinter.NET) has en/en-US files, but these designer control-property strings were never translated — German leaked into the English files. After the swap these become the English-neutral base, so each needs correct English. (WinForms `.Text`/`.ToolTip` designer keys.)

| # | Module | Key | German (in en file) | Proposed English |
|---|---|---|---|---|
| S2-01 | AboutFrm | `MetroLabel3.Text` | Diese Software verwendet das MetroFramework von Jens Thiel. | This software uses MetroFramework by Jens Thiel. |
| S2-02 | AboutFrm | `MetroButton1.Text` | Schließen | Close |
| S2-03 | AboutFrm | `$this.Text` | Über | About |
| S2-04 | AppSettingsDlg | `MetroCheckBox5.Text` | Unbenutzte Treiberpakete bei dem Löschen eines Druckertreibers löschen | Delete unused driver packages when deleting a printer driver |
| S2-05 | AppSettingsDlg | `MetroCheckBox4.Text` | Unbenutzte Treiberpakete bei dem Entfernen eines Druckers löschen | Delete unused driver packages when removing a printer |
| S2-06 | AppSettingsDlg | `MetroCheckBox3.Text` | Abfrage, wenn ein Drucker auf mehreren Printservern vorhanden | Prompt when a printer exists on multiple print servers |
| S2-07 | AppSettingsDlg | `MetroCheckBox2.Text` | Sicherheitsabfrage vor dem Löschen eines Druckertreibers | Security prompt before deleting a printer driver |
| S2-08 | AppSettingsDlg | `MetroButton3.Text` | Löschen der Druckerwarteschlange erzwingen | Force deletion of the print queue |
| S2-09 | AppSettingsDlg | `MetroButton2.Text` | Unbenutzte Treiberpakete löschen | Delete unused driver packages |
| S2-10 | AppSettingsDlg | `MetroButton1.Text` | Alle Drucker + Treiber + Treiberpakete löschen | Delete all printers + drivers + driver packages |
| S2-11 | AppSettingsDlg | `MetroLabel1.Text` | Achtung: Diese Funktionen sollten nur von einem \nAdministrator ausgeführt werden. | Warning: these functions should only be run by an \nadministrator. |
| S2-12 | AppSettingsDlg | `$this.Text` | Einstellungen | Settings |
| S2-13 | ConnectPrinterDlg | `$this.Text` | Drucker verbinden? | Connect printer? |
| S2-14 | DeletePrinterDlg | `$this.Text` | Drucker entfernen? | Remove printer? |
| S2-15 | DeletePrinterDriverDlg | `MetroLabel1.Text` | Bitte wählen Sie, welche Aktionen ausgeführt werden sollen: | Please select which actions should be performed: |
| S2-16 | DeletePrinterDriverDlg | `MetroCheckBox1.Text` | Druckerwarteschlange mit Benutzerrechten löschen | Delete print queue with user rights |
| S2-17 | DeletePrinterDriverDlg | `MetroCheckBox2.Text` | Druckerwarteschlange mit erhöhten Benutzerrechten löschen | Delete print queue with elevated user rights |
| S2-18 | DeletePrinterDriverDlg | `MetroCheckBox3.Text` | Drucker zurücksetzen | Reset printer |
| S2-19 | DeletePrinterDriverDlg | `MetroCheckBox4.Text` | Druckereinstellungen löschen | Delete printer settings |
| S2-20 | DeletePrinterDriverDlg | `MetroCheckBox5.Text` | Drucker entfernen | Remove printer |
| S2-21 | DeletePrinterDriverDlg | `MetroCheckBox6.Text` | Druckertreiber mit erhöhten Benutzerrechten löschen | Delete printer driver with elevated user rights |
| S2-22 | DeletePrinterDriverDlg | `MetroCheckBox7.Text` | Treiber manuell mit erhöhten Benutzerrechten entfernen | Manually remove driver with elevated user rights |
| S2-23 | DeletePrinterDriverDlg | `MetroButton1.Text` | Druckertreiber löschen | Delete printer driver |
| S2-24 | DeletePrinterDriverDlg | `$this.Text` | Druckertreiber löschen | Delete printer driver |
| S2-25 | Form1 | `MetroLabel1.Text` | Bitte geben Sie einen Druckernamen ein. | Please enter a printer name. |
| S2-26 | Form1 | `MetroButton1.Text` | Drucker verbinden | Connect printer |
| S2-27 | Form1 | `MetroButton1.ToolTip` | Verbindet einen Drucker. | Connects a printer. |
| S2-28 | Form1 | `MetroTextBox1.ToolTip` | Geben Sie hier den Namen des Druckers an. Wenn genügend Zeichen eingegeben worden sind, dann werden Vorschläge angezeigt. | Enter the printer name here. Once enough characters have been entered, suggestions will be displayed. |
| S2-29 | Form1 | `MetroCheckBox1.ToolTip` | Aktivieren Sie diese Option, um den neuen Drucker auch als Standarddrucker festzulegen. | Enable this option to also set the new printer as the default printer. |
| S2-30 | Form1 | `MetroTabPage1.Text` | Vorhandene Drucker | Existing printers |
| S2-31 | Form1 | `MetroTabPage2.Text` | Gespeicherte Drucker | Saved printers |
| S2-32 | Form1 | `MetroLabel4.Text` | Sie haben keine Drucker gespeichert. | You have no saved printers. |
| S2-33 | Form1 | `Button5.ToolTip` | Alle gefundenen Drucker anzeigen | Show all found printers |
| S2-34 | PrinterCtl | `MetroLabel2Lbl.ToolTip` | Name des Printservers, auf welchem dem Drucker angelegt ist. | Name of the print server on which the printer is installed. |
| S2-35 | PrinterCtl | `MetroLabel5Lbl.Text` | Gerätestatus: | Device status: |
| S2-36 | PrinterCtl | `MetroButton2.Text` | Druckerwarteschlange öffnen | Open print queue |
| S2-37 | PrinterCtl | `MetroButton4.Text` | Drucker+ Treiber löschen | Delete printer + driver |
| S2-38 | PrinterCtl | `MetroButton5.Text` | Drucker neu installieren | Reinstall printer |
| S2-39 | PrinterCtl | `DruckerImProfilSpeichernToolStripMenuItem.Text` | Drucker im Profil speichern | Save printer in profile |
| S2-40 | PrinterCtl | `DruckerEntfernenToolStripMenuItem.Text` | Drucker entfernen | Remove printer |
| S2-41 | PrinterCtl | `DruckerNeuInstallierenToolStripMenuItem.Text` | Drucker neu installieren | Reinstall printer |
| S2-42 | PrinterCtl | `StandardeinstellungenLöschenToolStripMenuItem.Text` | Standardeinstellungen löschen | Delete default settings |
| S2-43 | PrinterCtl | `PictureBox2.ToolTip` | Erweitern/Minimieren des Elements. Blendet weitere Informationen und Aktionen ein, bzw. blendet diese aus. | Expand/minimize the element. Shows additional information and actions, or hides them. |
| S2-44 | PrinterCtl | `Button1.ToolTip` | Drucker entfernen | Remove printer |
| S2-45 | SelectFromMultipleServersDlg | `MetroButton1.Text` | Printserver auswählen | Select print server |
| S2-46 | SelectFromMultipleServersDlg | `MetroLabel1.Text` | Der von Ihnen gewählte Drucker ist auf \nmehreren Printservern angelegt.\nBitte wählen Sie den Printserver aus, über welchen Sie \nden Drucker verbinden möchten: | The printer you selected is installed on \nmultiple print servers.\nPlease select the print server through which you \nwould like to connect the printer: |
| S2-47 | SelectFromMultipleServersDlg | `$this.Text` | Bitte Printserver auswählen: | Please select print server: |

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
2. Answer the two decisions: **Section 1 consistency (a) or (b)**; **Section 3 keep-vs-fold the en-US satellites**.
3. Once confirmed, I apply corrections, perform the Population-B swap, and add `LocalizationFallbackTests` to finish Task 7. (The code-comment sweep — Step 6 — is already done and committed as `01cc2ee`.)
