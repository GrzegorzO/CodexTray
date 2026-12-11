# Changelog

All notable changes are documented here. This project follows
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Fixed

- Pause agent animation immediately when either allowance is confirmed
  exhausted, before the token-limit cue, while retaining actual task counts.
  Missing windows, read errors, and monitor/display changes preserve the pause;
  confirmed capacity resumes animation according to the saved preference.
- Play portrait robot frames forward and backward at the ends, removing the
  abrupt last-to-first jump. Sixteen source frames now form a 4.5-second cycle
  at 150 ms per step without repeated endpoints. Draw folders and other project
  badges behind running and finished agents so they do not cover the face.
- Refresh quota every 10 seconds when the five-hour allowance has 5% or less
  remaining, including 0%, so the batteries track rapid exhaustion more closely.
  Successful readings above 5% (or without a five-hour window) restore the normal
  two-minute interval; read failures retain the previous cadence. Low weekly
  quota alone does not change the interval.
- Before a qualifying main-task completion cue, check fresh quota when either
  allowance last showed 5% remaining or less. Confirmed exhaustion suppresses
  completion and uses the independent limit alert, without replaying it on the
  next periodic refresh. The check runs without pausing activity polling;
  overlapping stops share it, and newer questions or limit alerts cancel the
  pending completion. Failed reads retain normal completion unless exhaustion
  was already known. A still-lagging quota response cannot confirm exhaustion.

### Changed

- Saved Bubble selections from earlier local portrait previews fall back to
  Robot head; that style and its artwork are excluded from the bundled choices.
  Other style selections retain their identities.
- Agent icons are 10% larger and about two pixels lower at 100% display scaling;
  gaps between adjacent slots are 13.5 logical units. Counts and badge positions
  are retained. Rename the style picker to
  **Agent icon style** and its animation switch to **Animate agent icon**.
- One icon per task now keeps finished main-task shortcuts static at 40%
  opacity, including project badges, with a Finished tooltip and frozen runtime.
  Clicking opens and dismisses them across monitors; observed local unread-to-read
  transitions also dismiss them. New turns replace the old shortcut at the outer
  edge. Shortcuts last until CodexTray exits; historical stops are excluded.
  Icon and number continues to count only running tasks. Manual-open dismissal
  depends on compatible Codex unread metadata and can miss transitions between polls.
- Fresh configurations now use the current personal preset: Neon batteries,
  countdown labels, and custom placement 8 pixels from the taskbar's left edge.
  Existing saved preferences continue to override these defaults. Working-agent
  defaults use animated Robot heads, one per task, staggered timing, and
  project colors and badges enabled.

### Added

- Five animated robot portrait styles: Astra, Mimo, Forge, Reaper (chrome
  endoskeleton), and Kite. Embedded transparent artwork plays sixteen
  source frames forward/backward over 4.5 seconds with existing animation, synchronization, placement,
  project badges, and finished shortcuts. Portraits retain their artwork colors;
  project badges carry project colors. The loading-style picker now has larger
  image thumbnails and a separate checkmark column for all sixteen choices.
  The existing Robot head default and saved selections are preserved; the
  display-mode menu now correctly marks One icon per task as the default.
- Separate **Display → Token limit sound** for a 5-hour or weekly allowance
  reaching 0% remaining, with nine bundled choices, previews, an independent
  custom PCM WAV, and a silent default. Alerts follow quota refreshes, coalesce
  simultaneous limits, and stay silent for startup exhaustion and repeated polls.
- **Show usage report** on both right-click menus: a native, dynamically rebuilt
  per-project token report with custom dates and current/previous 5-hour or weekly
  reset windows. Vertical bars use project colors, icons, and names; clicking a
  bar shows exact recorded input, cached input, cache writes, output, and reasoning
  counts. The dashboard follows Windows light/dark mode, with summary cards,
  Segoe UI typography, a selected-project donut chart and percentages, automatic
  initial selection, and immediate selection feedback during refreshes. Donut
  slices partition input/output without counting cached or reasoning tokens twice.
  A visible loading panel shows the current stage, history-file progress and
  elapsed time, with Cancel; quota discovery also runs off the UI thread.
  Early reset observations can shorten previous windows; approximate or missing
  boundaries and incomplete local history are disclosed under **About this data**.
- Per-task hover tooltips with the project name and live elapsed turn time:
  seconds below one minute, minutes and seconds through five minutes, and whole
  minutes above five minutes, independently of colors, badges, and animation.
- Separate question sounds for new structured Codex prompts, with six Hmm/Huh
  voice clips, previews, a separately saved custom WAV, and a silent default.
  Removed bundled selections fall back to None; existing custom WAV files and
  selections are preserved.
  Alerts play once per request, skip existing history and hidden helpers, and
  take priority over completion sounds detected in the same poll.
- Custom completion sounds via a PCM WAV file picker, with validation, previews,
  and a saved local copy that continues working after moving the original file
- Optional completion sounds for main tasks, with nine bundled choices, immediate
  previews, and saved minimum-runtime choices of 0, 10, 30, or 60 seconds or
  5 minutes. Defaults are no sound and a 30-second minimum.
- Click a working-agent icon in One icon per task mode to open its session in
  Codex Desktop, while preserving drag placement and battery double-click details
- Independently switchable project icon badges at the upper-right of repeated
  loading icons, always using their project color
- Optional project colors in One icon per task mode, with saved preferences,
  stable task/color ordering, automatic recoloring, and normal-blue fallback
- Purple battery color for the final 5% of remaining usage
- Working local-agent counter with eleven loading styles: rotating arc, orbiting
  dots, pulsing dot, animated bars, spinning spokes, bouncing dots, ripple rings,
  rotating diamond, radar sweep, hourglass, and an animated robot head; hidden
  without spacing when there are no running or retained finished icons
- Saved counter visibility, animation, and far-left/far-right placement settings
  with right-side placement by default
- Local activity diagnostics via `--print-activity` and a loading-style gallery
- Fixed working-agent layout with counts at 130% of the original size, icons
  at 143%, wider slot spacing, the size submenu removed, and earlier
  Small/Normal preferences ignored
- One-icon-per-task mode with spaced icons growing outward on either side
- Saved synchronization toggle for repeated icons, with staggered timing retained
  by default

### Fixed

- Smooth taskbar battery percentages with supersampled Segoe UI Semibold text
  and a softer shadow, including percentages placed beside the bars. Preserve
  proportional sizing on high-DPI surfaces and transparent taskbar blending.
- Use per-pixel alpha for the taskbar widget so finished icons and badges fade
  uniformly into the actual taskbar at 40% opacity, preserving their original
  colors instead of blending toward a black transparency key. Static previews
  use the same alpha surface, including dark/light background comparisons.
- Keep custom report dates ordered when either endpoint crosses the other, and
  preserve the custom range while visiting quota presets. The custom summary
  shows the same inclusive days as the date controls rather than the following
  midnight used internally for filtering.
- Keep small reset-time corrections in the same usage window instead of creating
  false early resets that could empty or truncate the current weekly report.
  Real larger early resets still shorten windows. Initialize native theming after
  WinForms configuration, and safely handle repeated report disposal.
- Hide factory-dispatched workers while a main controller in the same factory
  project is active; show workers when running alone, including hidden sessions.
  Hidden worker completions do not produce extra completion sounds.
- Paint the complete widget immediately when working-agent icons appear or
  disappear, preventing a brief dark background in the resized area
- Prevent copied parent-session metadata in subagent logs from producing
  duplicate main-task icons with the same project color
- Keep labels, percentages, and agent counts proportional to the batteries on
  high-DPI displays instead of enlarging and clipping the text
- Check project-badge transparency independently of font-specific glyph corners
  so the self-test also works on Windows Server CI runners
- New working-task icons append at the outer edge instead of reshuffling
  existing tasks by ID

- Project badges now use the installed Codex Desktop vector shapes, with a
  larger visible symbol and transparent background for clearer rendering

- Count running main tasks only, excluding subagents and background guardian
  sessions while preserving separate user-created main-chat forks
- Repaint animation as a complete buffered frame and keep visibility polling
  passive to avoid flickering when video is fullscreen on another monitor
- Detect fullscreen coverage per monitor without hit-testing the widget's own
  animated transparent surface; ignore minimized and cloaked windows
- Keep the tray icon available when no startup task exists and the COM binder
  reports the missing task as a FileNotFoundException
- Replace one-shot Startup-folder registration with a per-user logon task and
  startup supervisor that retries failures, runs on battery power, and has no
  execution time limit; a normal Exit stops both processes
- Log launch attempts before the single-instance check and settings reads, log
  successful tray initialization, and return failure for unhandled UI errors
- Persist display styles by stable names while continuing to load legacy numeric
  settings, preventing styles such as Neon from reopening as Carbon
- Tie each widget's visibility to its taskbar, including auto-hide and taskbars
  covered by browser, game, or other fullscreen windows
- Keep the widget visible while Start, Search, and other taskbar shell flyouts are open

## [0.1.0] - 2026-09-06

### Added

- Two-battery taskbar and notification-area usage display
- Eleven visual styles, including a color-independent Pencil-sketch meter
- Remaining-percent colors and proportional fill
- Static and reset-countdown labels with left/right placement
- Left, centered, or right percentage placement with independent label spacing
- Left, right, and per-monitor custom widget placement
- Multi-monitor support and display-change handling
- Two-minute refresh interval with change-aware, double-buffered rendering
- Persistent settings and optional startup through a standard per-user shortcut
- Codex app-server rate-limit integration and built-in self-test
