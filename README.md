# Codex Usage Taskbar Widget (CodexTray)

Glanceable Codex usage batteries for the Windows taskbar.

CodexTray shows the remaining capacity of your 5-hour and weekly Codex usage
windows without opening Codex. It is a small native WinForms application: no
browser, no Electron runtime, no telemetry, and no model request on refresh.

This README describes the current `main` branch. Features listed under
[Unreleased](CHANGELOG.md#unreleased), including working-agent indicators, are
documented here before a versioned release is published. Build from source to
use unreleased features; check the changelog when using a release archive.

![All eleven CodexTray visual styles](docs/images/styles-gallery.png)

![All eleven CodexTray visual styles with time-left labels](docs/images/time-left-gallery.png)

## Highlights

- Two filled battery gauges: 5-hour on top, weekly on the bottom
- Interactive local token reports by project, with custom dates and current or
  previous 5-hour/weekly windows, project colors and icons, and token breakdowns
  with donut charts in Windows light or dark mode
- Blue at 90% or above, green above 50%, orange above 25%, red above 5%,
  and purple for the last 5%
- Eleven battery styles: Classic, Futuristic, Fluent, Minimal, High contrast, Neon,
  Glass, Pixel, Carbon, Dots, and a color-independent Pencil-sketch meter
- Static `5h` / `7d` labels or live time-to-reset labels
- Optional percentages and left- or right-side labels
- Percentages centered in, or placed to the left or right of, the batteries
- Left, right, or per-monitor custom taskbar placement
- Live main-task activity with sixteen loading-icon styles, including five
  animated robot portraits with image thumbnails in the style menu and an
  animated robot head; finished per-task icons remain faded until acknowledged
- Optional sounds when main tasks stop, with nine bundled choices and a minimum runtime
- Separate question alerts with six Hmm/Huh voice clips, previews, and custom WAV support
- Counter at the far left or right (default), centered vertically, with optional
  animation and synchronization
- Working-agent icons use a fixed, large size for readability
- Icon and number, or spaced per-task icons with finished shortcuts, expanding outward
- Click a repeated task icon to bring Codex Desktop forward to that session
- Finished task icons stay static and faded; clicking, reading the session in
  Codex, or starting another turn clears the old icon
- Hover a task icon to see its project name and elapsed turn time
- Optional project colors for repeated task icons, matching Codex Desktop's palette
- Switchable project icon badges at the upper-right of repeated loading icons
- One widget on every connected display
- Settings and per-monitor positions remembered in the current user profile
- Optional start with Windows
- Usage refreshes every two minutes, or every 10 seconds at ≤5% five-hour
  allowance remaining; agent activity is checked every second
- Transparent taskbar surface with event-driven z-order recovery after overlays
- Uses the existing local Codex sign-in; it never reads or stores credentials

The second gallery shows the live time-to-reset label mode: the top and bottom
labels show the remaining time in the current 5-hour and weekly windows.

## Install

### From a release

1. Download `CodexTray-win-x64.zip` from the repository's
   [Releases](https://github.com/GrzegorzO/CodexTray/releases) page.
2. Extract it to a permanent folder.
3. Run `CodexTray.exe`.
4. Right-click the tray icon and enable **Start with Windows** if desired.

The release build is self-contained, so a separate .NET installation is not
required. Windows may show a SmartScreen warning for unsigned community builds.
Review the source and release workflow before choosing **Run anyway**.

### Build from source

Requirements: Windows 10 or 11, the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0),
and Codex Desktop or Codex CLI signed in locally.

```powershell
git clone https://github.com/GrzegorzO/CodexTray.git
cd CodexTray
dotnet restore
dotnet build --configuration Release
dotnet run --configuration Release
```

Create a single-file, self-contained executable:

```powershell
dotnet publish --configuration Release --runtime win-x64 `
  --self-contained true -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true --output .\publish
```

## Use

The top battery is the 5-hour window; the bottom battery is the weekly window.
Battery width and color both represent the percentage remaining.
Percentages use smooth Segoe UI Semibold text with a subtle contrast shadow,
whether centered in the battery or placed beside it.

![Static synthetic percentage previews at 1×, 1.25×, 1.5×, and 2× render scales, not manual desktop verification](docs/images/bar-text-preview.png)

Right-click either the taskbar widget or notification-area icon:

| Menu | Options |
| --- | --- |
| **Show details** | Show percentages, reset times, and the running main-task count |
| **Show usage report** | Open a dynamic per-project token chart with date/window selection and clickable token details |
| **Refresh** | Request a usage update immediately |
| **Show this widget in taskbar** | Show or hide widgets on every monitor |
| **Display → Style** | Eleven classic, modern, accessible, and decorative styles |
| **Display → Position** | Left side, Right side, or Custom by dragging |
| **Display → Show labels** | Show or hide the label beside each battery |
| **Display → Label content** | Static window names or time remaining |
| **Display → Label position** | Labels on the left or right |
| **Display → Show percentages** | Show or hide percentage values |
| **Display → Percentage position** | Left, centered, or right with collision-free label spacing |
| **Display → Token limit sound** | None (default), nine bundled sounds, or a separate custom PCM WAV; alert once when either allowance reaches 0% remaining |
| **Display → Working agents → Show counter when working** | Enable or disable the activity indicator (enabled by default) |
| **Display → Working agents → Agent icon style** | Sixteen activity-icon styles with image thumbnails; Robot head by default |
| **Display → Working agents → Counter position** | Right of all controls (default) or left of all controls |
| **Display → Working agents → Display mode** | One icon per task (default), retaining faded finished icons, or icon and running-task number |
| **Display → Working agents → Animate agent icon** | Enabled by default; turn off for a static icon |
| **Display → Working agents → Synchronize icon animations** | Off by default (staggered timing); enable to animate repeated icons together |
| **Display → Working agents → Use project colors** | On by default; available in One icon per task mode to color native icons by project; robot portraits retain their artwork colors |
| **Display → Working agents → Show project icon** | On by default; add a small project-colored badge at the upper-right of each task icon, independently of loading-icon coloring |
| **Display → Working agents → Completion sound** | None (default), nine bundled sounds, or your own PCM WAV via **Choose custom WAV file...**; selecting a sound previews it |
| **Display → Working agents → Question sound** | None (default), six Hmm/Huh voice clips, or a separate custom WAV; alert once for a new structured question prompt |
| **Display → Working agents → Minimum runtime for completion sound** | 0, 10, 30 (default), or 60 seconds, or 5 minutes |
| **Start with Windows** | Toggle per-user automatic startup |

Dragging a widget horizontally switches that display to custom placement.
Display and placement settings are stored under `HKCU\Software\CodexTray`.
All display settings and per-monitor offsets are read again when the app starts.

Fresh configurations default to Neon batteries, countdown labels on the left,
centered percentages, and custom placement 8 pixels from the taskbar's left
edge. Working agents use animated Robot heads, one per task, with staggered
timing and project colors and badges enabled. Saved preferences take precedence.

The battery styles use familiar visual conventions: **Fluent** follows
[Windows' 4-pixel rounded bar geometry](https://learn.microsoft.com/en-us/windows/apps/design/signature-experiences/geometry),
**Minimal** uses a quiet determinate progress track, and **High contrast** combines
a strong outline with hatching so fill state is not communicated by color alone,
in line with [WCAG non-text contrast guidance](https://www.w3.org/WAI/WCAG21/Understanding/non-text-contrast.html).

### Token usage reports

Right-click the widget or tray icon and choose **Show usage report**. Select
custom dates, the current or previous **5h window**, or the current or previous
**7d window**. Custom end dates include the whole selected local day. The chart
shows a vertical bar for each project that has recorded usage, using its Codex
color, icon, and name. Click a bar or label to regenerate the report and inspect
input, cached input, cache writes, output, and reasoning token counts. Arrow keys
also select projects. **Refresh report** and reopening the menu item regenerate
the report as well.

The report follows Windows app light/dark mode, including changes while open,
and uses a card layout with clear totals and Segoe UI typography. The largest
project is selected automatically. Its donut chart shows **Other input**,
**Cached input**, **Other output**, and **Reasoning**, with exact counts and
percentages. Cache writes remain separately labelled as an input subset.
Selecting a project updates the view immediately while fresh data is read;
the last completed view stays visible during refresh. **About this data** keeps
coverage, reset-boundary details, and project identities available without
crowding the dashboard. Calendar controls appear when **Custom dates** is chosen.
Custom dates stay ordered: editing an endpoint past the other moves the other
endpoint to the chosen day. The summary shows the same inclusive calendar dates.
Switching to quota presets and back preserves your custom range while the report
window stays open.

A loading panel shows the current step and elapsed time, with **Cancel**.
After history discovery, it shows checked-file counts and reading progress;
quota lookup, discovery, and calculation use an animated indicator while their
total is unknown. Reading large individual files contributes byte progress.
Quota discovery and history reading run in the background so the window can
paint and respond immediately.

Window presets use recorded reset history and a fresh quota read. Early resets
can shorten a previous weekly window to, for example, two days. A reset change
is only observed when a record is available, so early boundaries are labelled
approximate; normal starts are inferred from reset time and nominal duration.
Reset estimate changes within two minutes are treated as corrections to the
same window, preserving its start rather than falsely beginning a new window.
Unknown previous windows are unavailable rather than invented. Counts cover
local recorded usage, including subagents, and are not quota percentages or a
complete account-wide billing report. See the [report guide](docs/usage-reports.md)
for attribution and history limitations.

![Static synthetic token report preview, not manual desktop verification](docs/images/usage-report.png)

![Static synthetic token report in dark mode, not manual desktop verification](docs/images/usage-report-dark.png)

![Static synthetic loading state, not manual desktop verification](docs/images/usage-report-loading-dark.png)

### Working-agent indicators

The indicator is enabled by default and appears when a compatible local Codex
session has an in-progress turn. In **One icon per task** mode, finished icons
remain static at 40% opacity, including their project badges. Every color keeps
its original hue and blends into the taskbar behind it using per-pixel transparency.
Click one to open its session and dismiss it across all monitors. Opening the chat
in Codex also clears it when CodexTray observes its local unread flag clear. A new turn in the
same session replaces the old icon with a normal active icon at the outer edge.
The tooltip says **Finished** and freezes the completed turn's runtime.
Finished icons include observed completion, interruption, and writer-lock release;
they are kept only until CodexTray exits, and historical completions are not added
at startup. If unread metadata is unavailable or a read transition happens
between polls, click the icon to dismiss it. No Codex read state is modified.
With no running tasks or retained icons, the indicator releases all its space.
Open **Display → Working agents** to change its appearance.

![Static synthetic previews of normal and transparent finished robots on dark and light backgrounds](docs/images/finished-robots-preview.png)

In **One icon per task** mode, hover an icon or its project badge to see the
project name and current turn runtime: `42s` below one minute, `2m 15s` through
five minutes, and whole minutes such as `6m` above five minutes. The tooltip
updates while hovering even with animation disabled. Runtime includes tool and
input waits and resets for each new turn. Worktrees use the assigned project
name; CLI workspaces fall back to the folder name and projectless tasks show
**No project**.

![Working-agent loading icon choices](docs/images/working-agents-gallery.png)

**Agent icon style** includes five animated portraits: **Astra**, **Mimo**,
**Forge**, **Reaper** (chrome endoskeleton), and **Kite**. The picker
shows a static image beside every name, with a separate selection checkmark.
The portraits play their sixteen frames forward and backward over 4.5 seconds,
reversing at the ends instead of jumping from the last frame to the first. They
follow the animation and synchronization switches, and fade to a static frame when
finished. All artwork is embedded and works offline; no image-generation service
is contacted by the app. The existing **Robot head** remains the default.

![Static synthetic portrait previews on dark and light taskbars](docs/images/robot-portraits-gallery.png)

![Static image preview of the loading-icon style menu](docs/images/loading-icon-menu.png)

The activity indicator shows an icon and the number of in-progress main Codex
tasks. Subagents and background helpers are excluded, so one main task with
several workers still shows `1`. Factory-dispatched workers share an active
controller's icon within the same factory project; workers running
without an active matching controller remain visible, including hidden sessions.
A main turn waiting on a tool, approval, or user input still counts until
completion or interruption. The indicator is vertically
centered beside the full battery, label, and percentage group. In **Icon and number**
mode, both the icon and count disappear at zero. Turning off animation
keeps the selected icon static.
Confirmed exhaustion of either token allowance also pauses agent animation
immediately, before the limit sound plays. Icons and counts still follow actual
task lifecycle events, which may arrive later. Missing quota windows and read
errors preserve the pause; fresh readings confirming the exhausted allowances
have capacity resume animation if it is enabled in your preferences.
Agent icons are 10% larger than the former Large icons and sit about two pixels
lower, leaving more room above for project badges. Repeated agents use wider
spacing than the original layout; count text retains the former Large scale
(130% of the original). This fixed layout also applies to existing installations;
earlier size preferences are ignored and there is no size submenu. The usage batteries keep
their existing size. In **One icon per task** mode, two main tasks show two icons
with no number. Additional icons extend rightward on the right side and leftward
on the left side. The battery group stays anchored while space is available;
at a taskbar boundary the widget moves enough to fit.
Enable **Synchronize icon animations** to keep all repeated icons in the same
animation frame, including robot blinks and movement. Turn it off for staggered
timing. The preference is saved and takes effect immediately.

In **One icon per task** mode, enable **Use project colors** to use each main
task's Codex project color. Tasks in the same project share a color. Colors stay
with their task when icons expand on either side and refresh after a project is
recolored. Native icons without a resolvable custom project color keep the usual
blue. The five portrait styles preserve their original materials and eye colors;
enable **Show project icon** to see project colors in their badges.
Icon-and-number mode keeps the selected style's usual colors.

Enable **Show project icon** to place the project's selected marker behind the
upper-right of each repeated agent icon. The agent covers overlapping parts of
the marker, including folders, so its face stays visible. This separate switch
works with **Use project colors** on or off: the badge always uses the project color (usual blue when no
custom color is available). Badges stay still while the loading icons animate.
Named badges use the installed Codex Desktop app's vector shapes with transparent
backgrounds; built-in drawings cover unavailable or unsupported desktop assets.

Choose **Completion sound** to hear when a main task completes, is interrupted,
or exits after running for at least **Minimum runtime for completion sound**. Runtime means
the current turn, including tool and approval waits. Sound defaults to **None**,
and the minimum runtime defaults to **30 seconds**. Sounds work with the counter
or widget hidden. Stops detected in the same activity poll share one cue, and
historical completions are silent when CodexTray starts. Both preferences are saved.
If either allowance last showed 5% remaining or less, an eligible completion cue
waits for a fresh quota check; confirmed exhaustion uses the limit alert instead.

Use **Completion sound → Choose custom WAV file...** to select your own
uncompressed PCM WAV. CodexTray validates and copies it into
`%LOCALAPPDATA%\CodexTray\sounds\custom-completion.wav`, selects it, and plays a
preview. The copy and selection survive restarts even if you move or delete the
original file. Switch back to it with **Custom WAV file**, or choose another file
to replace it. Canceling or selecting invalid audio keeps the previous selection.

![Agent indicator display modes and positions](docs/images/agent-layout-gallery.png)

Choose **Question sound** for an alert when Codex opens a structured question
prompt. It has six Hmm/Huh voice clips, immediate previews, a separately saved
custom WAV, and a silent default. Each new request alerts once; startup history,
duplicates, subagents, and hidden factory workers stay silent. A worker running
alone can alert. Question sounds work with the widget hidden, have no minimum
runtime, and take priority over a completion detected in the same poll.
Ordinary questions in chat text and approval requests are not detected.

![Example project colors with repeated task icons](docs/images/project-colors-gallery.png)

![Project badges with blue and project-colored loading icons](docs/images/project-icons-gallery.png)

These galleries are static previews. See the [working-agent guide](docs/working-agents.md)
for every default, all sixteen icon styles, compatibility details, and troubleshooting.
Fullscreen video hides the widget only on the monitor whose taskbar is covered;
widgets on other visible taskbars should remain steady.

## Token limit sound

On the current main branch, choose **Display → Token limit sound** for a sound
when the 5-hour or weekly allowance reaches **0% remaining**. It has its own
saved selection: **None** by default, nine bundled sounds (the completion-sound
catalog), or **Choose custom WAV file...**. Selecting a sound previews it.
The custom copy is saved separately to
`%LOCALAPPDATA%\CodexTray\sounds\custom-token-limit.wav`; invalid files or canceling
preserve the previous choice. Completion and question selections remain independent.

Detection follows the quota refresh or **Refresh**. Quota normally refreshes every
two minutes, accelerating to every **10 seconds** when the last successful
five-hour reading has **5% remaining or less**, including 0%. A reading above 5%
or without a five-hour window restores the two-minute interval; errors keep the
previous interval. Low weekly quota alone does not accelerate it. Reads never
overlap, and Codex can still report usage with a delay.

![Refresh interval menu row, static synthetic preview](docs/images/refresh-interval.png)

Reproduce this cropped menu preview with
`dotnet run --configuration Release --no-build -- --export-refresh-preview docs/images/refresh-interval.png`.

Before an eligible completion cue, a main-task stop also triggers a fresh check
if either allowance last showed **5% remaining or less**, including 0%. This check waits for any
ongoing refresh to finish, then reads quota again and updates the bars. Activity
polling continues, and stops during the check share its sound decision.
Confirmed exhaustion suppresses the completion sound even when the limit sound
is None; a newly reached limit uses the selected limit sound. A question or limit
alert during the wait discards the pending completion. Failed reads fall back to
normal completion unless the last reading was already exhausted. An available or
still-lagging response also keeps normal completion; a check cannot establish
the reason a task stopped if quota still reports spare allowance.

Each allowance must first be observed below 100% used; an
already exhausted allowance on startup or first discovery stays silent.
Repeated exhausted readings, missing windows, and refresh errors do not repeat
or re-arm an alert. Observing usage below 100% re-arms that allowance for the
next limit. If both reach the limit in one refresh, they share one cue across
all monitors. The sound works with the widget hidden and has no minimum runtime.
Audio shares the existing playback channel; a later sound or preview can replace
one already playing. This detects account allowances, not a chat's context size.
See [Unreleased](CHANGELOG.md#unreleased) for availability in builds.

![Token limit sound menu, static synthetic preview](docs/images/token-limit-sound.png)

Reproduce this cropped static example without reading account/session data or
changing preferences:

```powershell
dotnet run --configuration Release --no-build -- --export-token-limit-preview .\docs\images\token-limit-sound.png
```

This is a synthetic menu render, not manual desktop or multi-monitor verification.

## How it works

On each quota refresh (normally every two minutes, or every ten seconds at ≤5%
five-hour allowance remaining), CodexTray starts the locally installed Codex app
server, performs its initialization handshake, and requests `account/rateLimits/read`.
This reads account quota state; it does not send a model prompt or consume Codex
tokens. The process is closed immediately after the response.

Agent activity is read separately from local Codex session lifecycle events and
thread writer locks under `CODEX_HOME` (or `%USERPROFILE%\.codex`). Session metadata
excludes subagent sources and parent-linked workers. An in-progress main turn
counts once; completion, interruption, or a released writer lock removes it from
the running count. Repeated-icon mode retains a faded finished shortcut. Loaded idle
threads do not count. This requires Codex's local writer-lock/session format;
remote/cloud-only tasks and sessions without those files are not included.
The local file format is a Codex implementation detail and can change between
versions; no minimum compatible Codex version has been established. If the files
are missing or incompatible, an absent indicator does not prove all agents are idle.
The monitor reads locally on a background thread and sends no model requests.
Animation runs only while a visible widget has a nonzero count and no allowance
is known to be exhausted.
Project names, coloring, badges, and factory-controller matching additionally
read Codex Desktop's local `.codex-global-state.json`. Finished-icon dismissal
also observes its versioned local unread-thread flags. It uses task-project
assignments, workspace hints, and project roots. Project names are resolved even
with colors and badges off. This desktop state format can change too;
unavailable mappings use workspace folder names and default native-icon/badge
colors, retain portrait artwork, and keep standalone factory workers visible.

CodexTray checks `CODEXTRAY_CODEX_PATH`, then `PATH`, then the Codex Desktop
installation below `%LOCALAPPDATA%\OpenAI\Codex\bin`.

Windows 11 does not provide a supported extension slot for an arbitrary custom
taskbar control. CodexTray therefore uses a compact, non-activating, topmost
window positioned over the selected taskbar area. Right-side placement detects
the primary notification-area boundary when Windows exposes it; custom dragging
is available when another taskbar layout needs adjustment.

When **Start with Windows** is enabled, a per-user Task Scheduler logon task
launches a small supervisor in your desktop session after a short delay. The
supervisor starts the widget and retries failed runs up to three times, one
minute apart. Choosing **Exit** ends both processes. The task runs on battery power and has no
runtime limit. It uses your normal Windows permissions and stores no password.
The task is named `CodexTray-<your Windows user SID>`.

Older Startup-folder shortcuts remain supported. To replace one with the new
task, turn **Start with Windows** off and on, or run the installed executable
with `--enable-startup`. The old shortcut is removed only after registration
succeeds. A task disabled in Task Scheduler appears unchecked in the app.

Startup diagnostics, including duplicate-instance exits and UI initialization,
are written to `%LOCALAPPDATA%\CodexTray\startup.log`. Task Scheduler also shows
the last run time and result, including failures before .NET reaches the app's
log. See [startup troubleshooting](docs/startup-troubleshooting.md).

## Privacy and security

- No analytics, telemetry, advertisements, or update service
- No direct reading of `auth.json`, API keys, passwords, or browser data
- Agent activity and token reports read local Codex session logs, which can contain
  conversation content, to inspect metadata, lifecycle events, token counts, and
  reset observations. Reports also scan archived sessions. CodexTray does
  not upload, save, or log that content, and does not change session-file contents.
- Project names, coloring, badges, and factory-controller matching read local desktop
  project metadata. It does not modify Codex's state or project settings.
- Project badges read named vector shapes from the installed desktop app's local
  archive without executing its JavaScript. Those assets are not bundled here.
- No model prompts or generation requests
- Network/authentication behavior is delegated to the installed Codex app server
- Display preferences remain in the current user's Windows registry hive
- The report reads the Windows app color preference and honors high contrast;
  it does not change Windows appearance settings

See [SECURITY.md](SECURITY.md) for vulnerability reporting and supported builds.

## Development

```powershell
dotnet format --verify-no-changes --no-restore
dotnet build --configuration Release --no-restore
dotnet run --configuration Release --no-build -- --self-test
dotnet run --configuration Release --no-build -- --print

dotnet run --configuration Release --no-build -- --print-report-windows
dotnet run --configuration Release --no-build -- --print-activity
dotnet run --configuration Release --no-build -- --print-activity --project-colors
dotnet run --configuration Release --no-build -- --print-project-icons
dotnet run --configuration Release --no-build -- --export-screenshots .\docs\images

dotnet run --configuration Release --no-build -- --export-report-preview .\docs\images\usage-report.png
```

The project has no third-party runtime packages. CI builds and runs the self-test
on Windows for every push and pull request. Tags matching `v*` produce a
self-contained `win-x64` release archive.

See [CONTRIBUTING.md](CONTRIBUTING.md), [CHANGELOG.md](CHANGELOG.md), and the
[architecture notes](docs/architecture.md) for more detail.

## License

MIT. See [LICENSE](LICENSE).

Bundled completion sounds have separate CC BY 3.0, CC0, and MIT terms. See
[audio attribution](assets/sounds/ATTRIBUTION.txt) and the notices in
[assets/sounds/licenses](assets/sounds/licenses), also included in published builds.

CodexTray is an independent community project and is not affiliated with or
endorsed by OpenAI or Microsoft. Codex is a trademark of OpenAI.
