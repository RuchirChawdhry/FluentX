# 0004 · Provide a semantic status bar and activity surface

Status: Accepted

## Decision

FluentX will provide a standalone status-bar component for Windows 11 applications.

The status bar is a persistent, low-noise surface for:

- application state;
- document and selection context;
- workspace state;
- diagnostics;
- background activity;
- compact view information; and
- temporary completion messages.

It is not a second toolbar, title-bar feature, output panel, notification center, or generic command surface.

The component will use one semantic status model with two Windows-specific renderers:

- WPF renderer
- WinUI 3 renderer

## Purpose and boundaries

The status bar should make important state visible without interrupting the user's work.

Persistent state includes:

- Saved, modified, or read-only document state.
- Active project, workspace, environment, or branch.
- Selection count, word count, or selected-object dimensions.
- Error, warning, and diagnostic counts.
- Offline, connected, syncing, or update state.
- Encoding, line/column, zoom, and active editor mode.

Temporary messages include:

- Saved.
- Copied items.
- Export completed.
- Import completed.
- Connection restored.
- Background task completed.

Temporary messages may replace the leading status text for a bounded lifetime and then return to the previous persistent state.

Larger messages that require acknowledgement or an action should use an expanded notification surface such as WinUI 3 InfoBar rather than permanently occupying the status bar.

## Layout

The initial layout uses three semantic zones:

| Zone | Purpose | Examples |
|---|---|---|
| Leading | Flexible context and temporary messages | Ready, Modified, Offline, 3 items selected |
| Center | Background activity summary | Indexing 42%, Importing documents |
| Trailing | Compact readouts and state indicators | Errors 2, Ln 18 Col 4, UTF-8, 100% |

The component must support:

- flexible leading content;
- an optional center activity region;
- compact trailing items;
- item priorities;
- width-aware hiding or overflow;
- explicit visibility;
- custom content slots; and
- a status bar that can be disabled when an application does not need it.

The status bar must remain compact and visually subordinate to the main content. It should use restrained borders, muted foreground colors, and accent colors only for active, selected, warning, error, or progress states.

## Semantic scopes

Every status item should declare a scope:

- Application
- Workspace
- Document
- Selection
- Operation
- View

Scopes allow independent features to publish status without competing over layout positions.

A document editor may publish document state and cursor position. An indexer may publish operation progress. A workspace service may publish connection state. The status bar resolves these entries into the configured zones.

## Status item model

The public model should use stable semantic IDs rather than framework-specific controls.

A status item may contain:

- stable ID;
- scope;
- zone;
- priority;
- icon;
- text;
- tooltip;
- severity;
- visibility;
- lifetime;
- interactivity;
- command or flyout;
- accessibility name;
- source and last-update metadata.

Initial item types:

- Text status
- Icon and text status
- Success, warning, or error status
- Counter
- Progress item
- Selection summary
- Document position
- Zoom control
- Separator
- Custom content
- Activity summary

Interactive items must remain small and contextual:

- Error count opens diagnostics.
- Document position opens Go to Line.
- Encoding opens encoding choices.
- Offline state opens connection details.
- Activity summary opens the activity flyout.
- Zoom opens a compact zoom menu or slider.

The status bar must not become a general-purpose action strip.

## Background activity

Background work is a first-class status-bar concern.

A determinate operation may appear as:

    Importing documents… 62%

An indeterminate operation may appear as:

    Indexing documents…

When multiple operations are active, the status bar may collapse them into:

    3 activities

Selecting the activity summary opens an activity flyout containing:

- active operations;
- progress;
- elapsed time;
- cancellation where supported;
- retry actions where supported;
- completed operations; and
- failures.

The permanent status bar remains compact. The flyout provides detail and task management.

Progress controls must preserve the distinction between determinate and indeterminate work. Progress is read-only in the status bar; actions such as cancel and retry belong in the activity flyout.

## WPF renderer

The WPF implementation will use the native WPF StatusBar and StatusBarItem controls as its foundation, with FluentX providing:

- Fluent styling;
- semantic zones;
- item templates;
- priority and overflow behavior;
- temporary message handling;
- activity flyout integration;
- theme resources;
- DPI and high-contrast behavior; and
- accessibility metadata.

Native WPF status-bar behavior should be preserved where practical. Interactive status entries must contain actual focusable controls and expose accessible names.

Reference: [WPF StatusBar](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/statusbar) and [StatusBarItem](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.primitives.statusbaritem?view=windowsdesktop-11.0).

## WinUI 3 renderer

WinUI 3 does not provide a direct WPF-style StatusBar equivalent. The WinUI 3 implementation will therefore be a dedicated footer composition built from native primitives, including:

- Grid;
- ItemsRepeater or an equivalent items layout;
- TextBlock;
- ProgressBar;
- native buttons and flyouts; and
- InfoBar where a larger app-wide status message is appropriate.

The WinUI 3 renderer must not imitate the WPF control template. The semantic model should match, while the internal layout and platform controls remain native to WinUI 3.

Reference: [Migrate WPF app patterns to WinUI 3](https://learn.microsoft.com/en-gb/windows/apps/windows-app-sdk/migrate-to-windows-app-sdk/wpf-patterns-winui3).

## Declarative definitions

The static status layout may use the same YAML build-time source-generation approach established for menus.

Example:

    statusbar:
      leading:
        - id: document.state
          source: document.state
          priority: 100

      center:
        - id: activity.summary
          source: operations.summary
          priority: 90

      trailing:
        - id: diagnostics
          source: diagnostics.count
          priority: 80

        - id: editor.position
          source: editor.position
          priority: 60

        - id: editor.zoom
          source: editor.zoom
          priority: 40

YAML defines placement, presentation, priority, and source bindings. Runtime code publishes values and state. YAML must not contain executable code or framework-specific control instances.

The source generator should validate:

- duplicate item IDs;
- zone names;
- item types;
- source bindings;
- priority values;
- command or flyout references; and
- accessibility metadata where required.

## Initial API direction

The future API may expose a root control and a status publisher:

    FluentStatusBar
    StatusItem
    StatusHub
    StatusEntry
    ActivityEntry

The publisher should allow features to add, update, and remove entries by stable ID:

    statusHub.Set("document.state", modifiedState);
    statusHub.Set("diagnostics", warningCount);
    statusHub.Set("activity.indexing", indexingProgress);
    statusHub.Remove("activity.indexing");

The exact API is implementation work. The semantic distinction between published state, transient messages, and activities is part of this decision.

## v1 scope

The first implementation should include:

1. Three semantic zones: leading, center, and trailing.
2. Text, icon-text, state, counter, progress, separator, and custom-content items.
3. Priority-based hiding or overflow.
4. Temporary status messages.
5. Activity summary and activity flyout.
6. Clickable status items with commands or flyouts.
7. WPF native StatusBar renderer.
8. WinUI 3 dedicated footer renderer.
9. Light, dark, high-contrast, and DPI-aware resources.
10. Accessibility names and UI Automation semantics.

## Non-goals

- Title-bar or caption-button behavior.
- Toolbar or menu actions as the primary purpose.
- Global search or command-center behavior.
- Log or output-panel functionality.
- A replacement for InfoBar, toast, or notification systems.
- Arbitrary system telemetry by default.
- Scanning or managing background tasks without an explicit publisher.
- A permanently visible progress dashboard.
- Supporting non-Windows platforms.

## Consequences

- Applications gain a consistent bottom-of-window state surface.
- Features can publish status without owning layout or coupling themselves to a specific renderer.
- WPF can reuse its native StatusBar foundation.
- WinUI 3 receives a first-class FluentX footer instead of an artificial WPF compatibility layer.
- Background operations become discoverable without forcing a large activity panel into the main layout.
- The status model can later be consumed by menus, command center results, diagnostics surfaces, or accessibility tooling.
- The component requires careful priority, lifetime, and conflict-resolution rules as more publishers are added.

## References

- [WPF StatusBar](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/statusbar)
- [WPF StatusBarItem](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.primitives.statusbaritem?view=windowsdesktop-11.0)
- [Migrate WPF app patterns to WinUI 3](https://learn.microsoft.com/en-gb/windows/apps/windows-app-sdk/migrate-to-windows-app-sdk/wpf-patterns-winui3)
- [WinUI 3 InfoBar](https://learn.microsoft.com/en-us/windows/apps/develop/ui/controls/infobar)
- [WinUI progress controls](https://learn.microsoft.com/en-us/windows/apps/develop/ui/controls/progress-controls)
