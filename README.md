# BetterJoy - AliExpress Controller Fork 🎮

<p align="center">
  <img src="title.png">
</p>

## ⚡ **Optimized for Cheap Bluetooth Controllers**

This fork specifically improves connection stability for **AliExpress fake Switch controllers** and other cheap Bluetooth controllers that frequently disconnect.

### 🚀 **Key Improvements**

#### **1. Automatic Reconnection** 🔄
- **Auto-reconnect** when controllers drop to "paired" status
- Aggressive Bluetooth service restart to force reconnection
- Up to 10 reconnection attempts with 2-second intervals
- User prompt to press any button on the controller

#### **2. Connection Stability** 💪
- **100ms read timeout** (increased from 5ms) - Bluetooth-friendly
- **200ms subcommand timeout** (increased from 100ms)
- **Retry logic with exponential backoff** for all HID operations
- **Write error detection** with automatic retry (up to 3 attempts)
- **Failure tolerance**: Allows 50 consecutive read failures before dropping
- **20 subcommand retries** (increased from 10)

#### **3. Keep-Alive Mechanism** 💓
- Automatic keep-alive packets every ~1.5 seconds during idle
- Prevents controllers from entering power-saving sleep mode
- Minimal rumble data (no vibration)

#### **4. USB Initialization** 🔌
- **200ms timeouts** for all USB handshakes (increased from 100ms)
- More reliable initial connection

### ⚙️ Configuration

Auto-reconnect is **enabled by default**. To disable it:
1. Open `BetterJoyForCemu.exe.config`
2. Change `<add key="AutoReconnect" value="true" />` to `false`

---

## 📥 Downloads

**Get the latest optimized version here:**
- [Releases](https://github.com/oLauand/betterjoy_aliexpress_controller_fork/releases/)

**Original BetterJoy:**
- [Original Repository](https://github.com/Davidobot/BetterJoy)

---

# BetterJoy v7.0

Allows the Nintendo Switch Pro Controller, Joycons, and Switch SNES controller to be used with [Cemu](http://cemu.info/) using [Cemuhook](https://sshnuke.net/cemuhook/), [Citra](https://citra-emu.org/), [Dolphin](https://dolphin-emu.org/), [Yuzu](https://yuzu-emu.org/), and system-wide with generic XInput support.

It also allows using the gyro to control your mouse and remap the special buttons (SL, SR, Capture) to key bindings of your choice.

### Why This Fork?

If you have **cheap AliExpress/fake controllers** that:
- ❌ Frequently disconnect
- ❌ Drop from "Connected" to "Paired" 
- ❌ Require manual re-pairing
- ❌ Time out during gameplay

**This fork might help!** The improvements above make BetterJoy much more tolerant of unstable Bluetooth connections.

### Screenshot
![Example](https://user-images.githubusercontent.com/16619943/67919451-bf8e5680-fb76-11e9-995e-7193b87548e1.png)

# How to use
1. Install drivers
    1. Read the READMEs (they're there for a reason!)
    1. Run *Drivers/ViGEmBus_Setup_1.16.116.exe*
    1. Restart your computer
2. Run *BetterJoyForCemu.exe* 
    1. Run as Administrator if your keyboard/mouse button mappings don't work
3. Connect your controllers.
4. Start Cemu and ensure CemuHook has the controller selected.
    1. If using Joycons, CemuHook will detect two controllers - each will give all buttons, but choosing one over the other just chooses preference for which hand to use for gyro controls.
5. Go into *Input Settings*, choose XInput as a source and assign buttons normally.
    1. If you don't want to do this for some reason, just have one input profile set up with *Wii U Gamepad* as the controller and enable "Also use for buttons/axes" under *GamePad motion source*. **This is no longer required as of version 3**
    2. Turn rumble up to 70-80% if you want rumble.

* As of version 3, you can use the pro controller and Joycons as normal xbox controllers on your PC - try it with Steam!

## 🔧 Troubleshooting Auto-Reconnect

If your controller disconnects:
1. **Wait for the prompt**: "WICHTIG: Drücke eine beliebige Taste am Controller!"
2. **Press any button** on the disconnected controller (A, B, Home, Sync)
3. BetterJoy will automatically restart the Bluetooth service
4. Wait ~10 seconds for reconnection

If reconnection fails after 10 attempts:
- Press and hold the **SYNC button** for 3 seconds
- Manually reconnect via Windows Bluetooth settings

# More Info
Check out the [original wiki](https://github.com/Davidobot/BetterJoy/wiki)! There, you'll find all sorts of goodness such as the changelog, description of app settings, the FAQ and Problems page, and info on how to make BetterJoy work with Steam *better*.

# Connecting and Disconnecting the Controller
## Bluetooth Mode
 * Hold down the small button (sync) on the top of the controller for 5 seconds - this puts the controller into broadcasting mode.
 * Search for it in your bluetooth settings and pair normally.
 * To disconnect the controller - hold the home button (or capture button) down for 2 seconds (or press the sync button). To reconnect - press any button on your controller.

## USB Mode
 * Plug the controller into your computer.
 
## Disconnecting \[Windows 10]
1. Go into "Bluetooth and other devices settings"
1. Under the first category "Mouse, keyboard, & pen", there should be the pro controller.
1. Click on it and a "Remove" button will be revealed.
1. Press the "Remove" button

# Building

## Visual Studio (IDE)

1. If you didn't already, install **Visual Studio Community 2022** via
   [the official guide](https://docs.microsoft.com/en-us/visualstudio/install/install-visual-studio).
   When asked about the workloads, select **.NET Desktop Development**.
2. Get the code project via Git or by using the *Download ZIP* button.
3. Open Visual Studio Community and open the solution file (*BetterJoy.sln*).
4. Open the NuGet manager via *Tools > NuGet Package Manager > Package Manager Settings*.
5. You should have a warning mentioning *restoring your packages*. Click on the **Restore** button.
6. You can now run and build BetterJoy.

## Visual Studio Build Tools (CLI)
1. Download **Visual Studio Build Tools** via
   [the official link](https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022).
2. Install **NuGet** by following
   [the official guide](https://docs.microsoft.com/en-us/nuget/install-nuget-client-tools#nugetexe-cli).
   You should follow the section for ***nuget.exe***.
   Verify that you can run `nuget` from your favourite terminal.
3. Get the code project via Git or by using the *Download ZIP* button.
4. Open a terminal (*cmd*, *PowerShell*, ...) and enter the folder with the source code.
5. Restore the NuGet dependencies by running: `nuget restore`
6. Now build the app with MSBuild:
   ```
   msbuild BetterJoy.sln /p:Configuration=Release /p:Platform=x64
   ```
7. The executable will be in `BetterJoyForCemu\bin\x64\Release\BetterJoyForCemu.exe`

# Technical Details

## Changes Made in This Fork

### BluetoothReconnect.cs (NEW)
- Automatic reconnection system
- Bluetooth service restart via PowerShell
- Adapter toggling for complete reset
- Queue management for dropped controllers

### Joycon.cs
- `ReceiveRaw()`: Timeout 5ms → 100ms
- `Subcommand()`: Timeout 100ms → 200ms, retries 10 → 20
- `SendRumble()`: Added write error detection and retry
- `Poll()`: Added keep-alive mechanism (every 100 iterations)
- Consecutive failure counter (max 50 before drop)
- Exponential backoff for write operations

### Program.cs
- Integration with BluetoothReconnect
- Controller registration on drop
- Automatic removal from queue on reconnect

### App.config
- New `AutoReconnect` setting (default: true)

## Requirements
- .NET Framework 4.8
- Windows 10/11
- ViGEmBus Driver 1.16.116+

# Credits

**Original BetterJoy:**
- Created by [Davidobot](https://github.com/Davidobot)
- [Original Repository](https://github.com/Davidobot/BetterJoy)

**This Fork:**
- Optimizations for cheap Bluetooth controllers
- Auto-reconnect feature
- Connection stability improvements

## License

This project maintains the original BetterJoy license. See LICENSE file for details.

---

**If this fork helped you, consider starring the repository! ⭐**
