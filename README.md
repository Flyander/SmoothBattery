# SmoothBattery

**English** · [Français](README.fr.md) · [Download](https://github.com/Flyander/SmoothBattery/releases/latest) · [Watch MP4](https://github.com/Flyander/SmoothBattery/releases/download/v1.1.0/smoothbattery-en.mp4)

![Clicking the mouse icon in Smooth reveals the battery levels for both the mouse and headset.](media/smoothbattery-en.webp)

*Animated demonstration using sample data and UI elements rendered by [Smooth](https://github.com/fursonek/smooth) and SmoothBattery.*

See your wireless headset and mouse battery levels in the [Smooth](https://github.com/fursonek/smooth) bar on Windows 11 x64. [BatteryHub](https://github.com/krisgfx9/Wireless-Device-Battery-Monitor) reads your devices in the background. Both apps can be updated independently.

## Installation

1. Start BatteryHub and check that your devices appear in its dashboard. Start Smooth with taskbar replacement enabled.
2. Download [SmoothBattery.exe](https://github.com/Flyander/SmoothBattery/releases/latest/download/SmoothBattery.exe) to a permanent folder. Keep the filename so your pins continue to work. The executable is built locally and unsigned.
3. Launch it and open **Settings → Bar → Tray icons** in Smooth. Pin the symbol and level for each device in that order. A headset and mouse use four pins.
4. To run at sign-in, place a shortcut to the executable in the Windows `shell:startup` folder.

## Language

SmoothBattery defaults to French on French-language Windows systems and English elsewhere. Right-click a widget icon and choose **Language → English**, **Français** or **Windows language**. The choice is saved in `%LOCALAPPDATA%\SmoothBattery\language.txt`.

## Using the widget

Purple identifies the headset and turquoise identifies the mouse. Red indicates 20% or less, green means charging and grey marks an old reading or unavailable device. Other device types use a battery symbol. Hover to identify a device, click to see all readings or right-click to exit.

Slots follow the order in BatteryHub. Each additional device may require two more pins. Smooth may group icons when space is limited.

## Troubleshooting

Every three seconds the widget checks `WirelessBattery\status.json` in your local app data or the BatteryHub Microsoft Store package cache. It makes no network requests. Icons disappear if the file is missing or more than 15 minutes old. Keep BatteryHub running.

The widget registers its icons again when Smooth or Explorer restarts. Check `%LOCALAPPDATA%\SmoothBattery\status.txt` for the tray host process ID and icon count. If icons are registered but missing, check your pins in Smooth.

## Build and removal

Run `build.cmd` on Windows 11 x64 with the Windows .NET Framework 4.x compiler. SmoothBattery uses Windows Forms and the Windows notification area APIs. Tested with Smooth 0.6.0 and BatteryHub 1.1.5.

To remove the widget, exit from the right-click menu, unpin the icons, then delete the executable and any startup shortcut. You may also remove the diagnostic and language files.
