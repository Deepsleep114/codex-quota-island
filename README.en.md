# Codex Quota Island

[简体中文](README.md) · **English**　|　[Source ZIP](https://github.com/Deepsleep114/codex-quota-island/archive/refs/heads/main.zip) · [Build and test](CONTRIBUTING.md) · [Report an issue](https://github.com/Deepsleep114/codex-quota-island/issues/new/choose)

Check **how much Codex quota you have left and when it resets**. Open the glass panel to switch between two profiles, inspect daily token usage or compare eight weeks at a time.

![The quota panel with two reset windows on the left and the eight-week usage chart on the right](docs/images/overview.png)

*Two views of the same panel, shown with sample data. The current Windows interface is in Simplified Chinese.*

## Get started

You need Windows 11 x64, [Node.js 22 or later](https://nodejs.org/) and the Microsoft Store version of Codex. Sign in with a ChatGPT account. Keep Node.js installed after building.

1. [Download the source ZIP](https://github.com/Deepsleep114/codex-quota-island/archive/refs/heads/main.zip), extract it and double-click **`Build.cmd`**. No npm packages are required.
2. Open **`dist\quota\启动额度岛.exe`**. If you move the launcher, keep the entire folder together, including `app`.
3. Choose a mode below and click **启动额度岛** (Start). The first reading may take about a minute.

<table>
<tr><th width="50%">Standalone desktop window</th><th width="50%">WCE title bar</th></tr>
<tr>
<td><img src="docs/images/floating.png" alt="A draggable capsule with two example profiles"></td>
<td><img src="docs/images/titlebar.png" alt="The Tokens button immediately left of the WCE triangle"></td>
</tr>
<tr>
<td valign="top"><strong>Start here if you don't use WCE.</strong> Check <strong>改用独立桌面悬浮窗</strong>. Drag to move the capsule, hover to preview, or click to pin the panel.</td>
<td valign="top">With <a href="https://github.com/Deepsleep114/prism-glow">Wallpaper Codex Engine</a> installed, open <strong>Codex (Prism)</strong> first and leave the default mode selected. Click <strong>Tokens</strong> beside the triangle to open the panel.</td>
</tr>
</table>

Use `Alt + Shift + Q` to toggle the title-bar panel. Press `Esc` to collapse either view. To quit, right-click the system tray icon and choose **停止并退出** (Stop and exit). Codex stays open.

## Read the charts

- **剩余额度 · Remaining quota** shows the windows reported by Codex. Inspect the last 3 hours, 24 hours or 7 days of local observations. The line breaks after a reset, disconnection or long sampling gap.
- **Token 使用量 · Token usage** shows Monday through Sunday. Use the arrows to change weeks or select **周趋势** for an eight-week comparison. A label of `4/7` means four days contributed to that week's total. Missing days stay blank.
- **主号 / 副号 · Profiles** switch the view without changing your login. The title bar always shows the primary profile's most recent reported day. Hover for the date, source and exact count.

**Token counts do not predict your remaining percentage.** Switching the token source leaves the official limits and reset times unchanged.

## Data and privacy

By default, the companion uses the bundled Codex CLI to query the primary account. It sends no model tasks and cannot purchase credits or spend a reset. The following options start off.

| Option | What it does |
| --- | --- |
| Second profile | Under your Windows user folder, the primary login lives in `.codex`. A second login uses `CodexProfiles\B\home`. |
| Local usage | Parses usage records in session and archive logs, deduplicates responses and totals input and output by local date. A reused profile folder can include activity from previous accounts. |
| Quota history | Keeps up to seven days of numeric observations in an unencrypted local file. Disabling the option leaves existing history in place. Use the tray menu to clear it. |
| Chromatic refraction | Samples the pixels beneath the visible panel in local memory. The images are never saved or uploaded. The panel may disappear from screen recordings. Right-click it to disable sampling. |

<details>
<summary><b>Troubleshooting</b></summary>

**Only a weekly quota?**

The panel only shows the periods Codex provides. A new chart starts with one point and fills in over time.

**The title bar says `— Tokens`**

Initialization may still be running, or the service may have no current daily reading. Open **Token 使用量** and choose **本机** (Local). Official and local reporting dates can differ. The two sources are never added together.

**Can't find the window?**

Double-click the tray icon for status. Title-bar mode needs Codex (Prism). Without WCE, quit the companion and select the standalone option when you reopen it. The tray menu can also return a floating window to the upper right of your screen.

**Rebuilding?**

`Build.cmd` picks the next available folder, such as `quota-1` or `quota-2`. Check its output for the new path.

</details>

## Development and credits

[Contributing](CONTRIBUTING.md) · [Issues](https://github.com/Deepsleep114/codex-quota-island/issues/new/choose) · [GPL-3.0-only](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md)

Built from [Wallpaper Codex Engine](https://github.com/Deepsleep114/prism-glow) with Windows backdrop components from [Token Monitor](https://github.com/Javis603/token-monitor) and Web components from [Qyin Liquid Glass](https://github.com/Qyin24/qyin-liquid-glass). This is an independent project unaffiliated with OpenAI.
