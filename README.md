# SmoothBattery

[Français](README.fr.md) · [Download for Windows x64](https://github.com/Flyander/SmoothBattery/releases/latest/download/SmoothBattery.exe) · [Demo at 60 fps](https://github.com/Flyander/SmoothBattery/releases/download/v1.1.0/smoothbattery-en-60fps.mp4)

SmoothBattery puts the battery levels reported by [BatteryHub](https://github.com/krisgfx9/Wireless-Device-Battery-Monitor) in the [Smooth](https://github.com/fursonek/smooth) bar. Click any device icon to see all your devices and which ones are charging.

![A click opens the battery panel. The mouse turns green when charging starts.](media/smoothbattery-en.webp)

## Setup

You’ll need Windows 11 x64, Smooth with taskbar replacement enabled, and BatteryHub running. Check that your devices appear in BatteryHub first.

1. Save `SmoothBattery.exe` in a permanent folder and run it. The executable is unsigned.
2. In Smooth, open **Settings → Bar → Tray icons**.
3. Pin each device’s icon followed by its percentage. A headset and mouse take four slots.

Smooth remembers pins by executable name. When updating, quit the widget and replace the file without renaming it. To launch at sign-in, put a shortcut in `shell:startup`.

## Reading the bar

Hover over an icon for the device name and charge level. Purple identifies a headset and turquoise a mouse. Other devices use a battery symbol.

| Colour | Device state |
| --- | --- |
| Green | Charging |
| Red | 20% or less, unplugged |
| Grey | Asleep, disconnected or showing the last known reading |

Right-click any icon to change **Language** or quit. The default follows Windows, with English as the fallback. Device order follows BatteryHub.

## Missing icons?

Check the device in BatteryHub first. SmoothBattery reads its local `WirelessBattery\status.json` every three seconds. If the file disappears or goes 15 minutes without an update, the widget hides the icons.

If BatteryHub is up to date, check `%LOCALAPPDATA%\SmoothBattery\status.txt`. A count of `4/4` means all four icons were registered. Check the pins in Smooth if they’re still missing.

## Build

Run `build.cmd` from the repository root. It uses the .NET Framework compiler included with Windows 11. Tested with Smooth 0.6.0 and BatteryHub 1.1.5.

The demo uses sample readings and interface elements rendered by Smooth and SmoothBattery.
