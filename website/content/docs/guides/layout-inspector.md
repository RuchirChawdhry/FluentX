---
title: Layout inspector
description: Use the gallery’s live diagnostic overlay to understand bounds, centers, gaps, insets and WinUI input regions.
---

The gallery includes a diagnostic overlay for the title-bar geometry. It is compiled into the samples, not into the NuGet packages.

## Launch the inspector

Build the affected gallery once, then launch the already-built app with the inspector flag:

~~~powershell
task build CONFIG=Debug
task gallery:wpf:inspect CONFIG=Debug
# or
task gallery:winui:inspect CONFIG=Debug
~~~

Inside the gallery, enable **Layout inspector**. The overlay ignores pointer input and redraws while the selected layers or window geometry changes.

## What each layer means

| Layer | What it answers |
| --- | --- |
| Bounds | Which rectangles were actually rendered, with width and height in DIPs |
| Centers | Where the title-bar and command group axes are |
| Gaps | Whether adjacent controls have intended spacing or overlap |
| Insets | Which margins and template padding contribute to the visible geometry |
| Input regions | Which WinUI caption and passthrough rectangles the platform reports |
| Grid | Whether the layout aligns to a 4 or 8 DIP reference grid |

The overlay reports DIPs. The screen ruler reports physical pixels, so multiply by the display scale before comparing the two.

## A practical debugging loop

1. Turn on **Bounds** and **Centers**. If the command field is not centered, inspect the host control widths before changing margins.
2. Turn on **Gaps**. A negative value means overlap; a large positive value usually means a native template inset is already present.
3. Turn on **Insets**. This separates your margin from padding supplied by a WPF UI or WinUI template.
4. On WinUI, turn on **Input regions**. It exposes the caption and passthrough rectangles used by the native title bar.
5. Test at the target DPI and resize the window until the command field becomes compact.
6. Change one input at a time, then verify the same state in both galleries.

The inspector is especially useful for catching the difference between a visual center and an input-safe center. WinUI reserves native drag space near the trailing action and caption controls; the green and blue rectangles are evidence for that reservation, not a guarantee that every pixel is clickable.

## Keep diagnostics out of production

The inspector belongs to the gallery and test projects. Do not copy its canvas into a consuming application unless you deliberately want a design tool. For application-level diagnostics, use the exposed native controls and measure your own layout around them.
