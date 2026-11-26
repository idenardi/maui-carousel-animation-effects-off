# CarouselView Position binding issue (Windows)

This repository contains a minimal .NET MAUI sample app that reproduces an issue with `CarouselView.Position` binding on Windows.

## Summary

On Windows, when:

- `CarouselView.IsScrollAnimated` is set to `True`, and
- Windows **Animation effects** are disabled: `Settings > Accessibility > Visual effects > Animation effects`

`CarouselView.Position` does not behave correctly with MVVM/two-way binding.

Observed behavior:

- The view model property (e.g. `ItemPosition`) is updated to the new position.
- Immediately after, the binding updates back to the **previous** value (the view model receives the old value again).

In practice, it looks like `Position` is set successfully, but then the binding source is reverted.

## Environment

- .NET: .NET 11
- UI framework: .NET MAUI
- Platform: Windows
- Minimum supported versions: Android 7.0 (API 24), iOS 15.0, Mac Catalyst 17.0 (macOS 14), Windows 10 version 1809

## Repro steps

1. On Windows, disable animation effects:
   - `Windows Settings > Accessibility > Visual effects > Animation effects` → **Off**
2. Build and run the app on Windows.
3. Ensure `IsScrollAnimated` is **on** (toggle switch).
4. Click **Next Carousel Item**.
5. Observe `CarouselView.Position` / `ItemPosition`.

### Expected

- The `CarouselView` advances to the next item.
- The bound view model property remains updated to the new value.

### Actual

- The `CarouselView` advances (position changes visually).
- The bound property gets updated, but then reverts to the previous value.

## Notes

- The sample binds:
  - `CarouselView.Position` ↔ `ItemPosition`
  - `CarouselView.IsScrollAnimated` ↔ `IsScrollAnimatedEnabled`
- A button updates `ItemPosition` to move the carousel.

## Project layout

- `CarouselViewSampleApp/MainPage.xaml`
- `CarouselViewSampleApp/MainPage.xaml.cs`

## Screenshot / logs

![Repro (Visual Effects: Animation effects OFF)](docs/carousel_visualEffects_off.gif)

