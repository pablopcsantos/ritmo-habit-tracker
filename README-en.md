# Ritmo_

*Other languages: [Português](README.md) · [Español](README-es.md)*

---

Habit tracker for Windows x64 in Portuguese, English and Spanish. The dashboard and widget share the same local history. Weeks start on Monday and dates follow the computer clock.

![Weekly dashboard with sample data](docs/painel.png)

## Getting started

1. Run **Ritmo.exe** from the folder where you intend to keep it.
2. Pick a suggestion or select **New habit** (Ctrl+N). Choose days, an icon and a color. Enter an earlier start date to record past days.
3. After creating your first habit, review **Start with Windows** and **Create shortcut**. In the portable version, **Finish** creates the selected shortcuts for your account. Update them in **Settings** if you move the executable.
4. Close the window to see the desktop widget. Click a box to mark or undo a check-in. Dashes mark unscheduled days. Future dates are locked.
5. Drag the header to move the widget. Use the arrow, shortcut or tray icon to reopen the dashboard. In **Widget**, adjust size, theme and date display.
6. To exit completely, right-click the tray icon and choose **Quit Ritmo_**. Disable automatic startup before removing the portable executable.

![Widget with sample data](docs/widget.png)

The widget is a separate, borderless window that stays behind other programs even when you check a box. If hidden at sign-in, Ritmo_ starts in the tray only.

## Alarms

When adding or editing a habit, select **Off** (default), **Once** or **Repeat**. Use local 24-hour time. For example, every 90 minutes from 08:00 to 12:00 gives alarms at 08:00, 09:30 and 11:00. The interval must fit within the same day's time range. Reminders run on selected days even after you check in.

Keep the computer awake and Ritmo_ open or in the tray. Alarms work with the widget hidden. A window appears over other programs and the sound repeats until you click **Stop alarm**. This dismisses only the current reminder and leaves the check-in unchanged. Simultaneous alerts appear in sequence. Archiving pauses alarms. To cancel future reminders, select **Off** and save.

## Language and appearance

Under **Settings**, select Português (Brasil), English or Español. The app uses the Windows language if supported and English otherwise. Habit names stay as entered.

**Widget titles** and **Widget header** offer five text sizes and a choice between weekdays and dates. The widget adapts its column width to the letters and displays names up to 55 characters on at most two lines. Older, longer names are preserved.

## Habits and data

- The chart shows completion percentages for the last seven days. The best streak counts scheduled days only and keeps yesterday's streak while today's goal is pending.
- Use the pencil to edit or archive. Schedule changes apply from today. **History** lets you review and correct monthly records. **Settings** lets you restore archived habits or delete them after confirmation.
- The app runs offline without login, telemetry or external sync. The portable app saves to `%LOCALAPPDATA%\Ritmo\ritmo.json`, keeping the previous version in `ritmo.json.bak`. Windows may redirect MSIX storage.
- Use **Settings → Export** before switching computers, migrating to MSIX or uninstalling. Plain-text JSON includes alarms, history and widget appearance. Import replaces data after confirmation. Windows shortcuts are excluded.

## Building and testing

The project uses C#, WPF and .NET Framework 4.8. It targets Windows 10 version 1903 or later and Windows 11, x64. Run in PowerShell from the repository root.

```powershell
.\build.ps1 -Test
.\bin\Tests.exe --smoke
.\bin\Ritmo.exe
```

The script uses the .NET Framework compiler included with Windows. Icons are in `assets`. To recreate them, run `assets\Generate.ps1` in STA PowerShell. Tests render sample screenshots in `bin`. The optional `--smoke` test briefly shows windows, checks the tray and audible alarm and creates test shortcuts only in `bin`.

The [privacy policy](PRIVACY.md) is available in all three languages.

## Distribution

The [publishing guide](docs/Loja.md) covers MSIX packaging, product identity and checks before Microsoft Store submission. Version 1.2 uses the reserved name **Ritmo_**. The executable remains `Ritmo.exe` to preserve portable shortcuts.

## 👤 Authorship and development

Ritmo_ is a desktop application independently developed by Pablo Phillipe Cândido dos Santos to organize personal habits on Windows. Users can track their week in the dashboard or widget and schedule alarms for individual habits.

Generative AI tools assisted development. The author is responsible for the design, implementation, integration and verification of the project.

Lattes CV: [http://lattes.cnpq.br/9500873674712528](http://lattes.cnpq.br/9500873674712528)
