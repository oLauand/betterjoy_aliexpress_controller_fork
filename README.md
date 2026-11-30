# BetterJoy - AliExpress Controller Fork 🎮

<p align="center">
  <img src="title.png">
</p>

## ⚡ **Optimized for Cheap Bluetooth Controllers and up to 8 Players**

This fork improves connection stability for **AliExpress fake Switch controllers** and other cheap Bluetooth controllers, and makes
local multiplayer with **up to 8 controllers** (Pro Controllers, single Joy-Cons, clones) work, including **gyro for every player**.

### 🆕 **v2: 8-player update** (November 2026)

#### **Stable connections** 💪
- **No more Bluetooth service restarts.** The old auto-reconnect restarted the Bluetooth service and toggled the adapter whenever one
  controller dropped, which disconnected *all* other controllers. A dropped controller now simply rejoins (checked every second).
- **One reader/writer per controller at a time**: the poll thread and subcommands no longer steal each other's reports.
- **No double scans**: a slow connect can no longer start a second scan that opens the same controller twice.
- **Subcommand replies are matched** to the command that was sent (more reliable connect and calibration).
- **Keep-alive** once a second when nothing else was sent, so cheap controllers do not fall asleep.
- **Home long-press no longer powers off** a controller (easy to hit by accident with many players).

#### **Up to 8 controllers** 🎮
- **Fixed player slots 1-8**: every controller keeps its player number (and LEDs) after a drop; no duplicate player numbers.
- **Player LEDs 5-8** use the Switch's 8-player patterns.
- **8 controller icons** in the window (second row for players 5-8); each controller gets the icon of its player number.
- **Joy-Cons are single controllers by default** (each its own player, held sideways). Click a Joy-Con's icon to join/split a pair,
  or set `AutoJoinJoycons` to `true`.
- **Xbox 360 for players 1-4, DualShock 4 beyond**: Windows' XInput only sees 4 Xbox controllers *in total*, so a 5th Xbox pad would be
  invisible. Change the split with `XboxPlayers` (use `3` if you also plug in a real Xbox-mode controller).

#### **Gyro for everyone** 🌀
- **Second motion server**: the DSU/cemuhook protocol has only 4 slots per server, so players 1-4 use `127.0.0.1:26760` and
  players 5-8 use `127.0.0.1:26761`. Add both servers in your emulator (Eden/yuzu: motion settings, CemuhookUDP).
- **Clones without valid calibration** get the values of a genuine controller (before: dead or jumping gyro, stuck sticks).
- **Clones that never answer flash reads connect in seconds** (before: up to a minute).

#### **Other**
- **ViGEmBus installs itself**: if the driver is missing, BetterJoy offers to install the bundled installer (one Windows admin prompt).
  The driver is required for games to see your controllers. Clicked *No* by mistake? Just restart BetterJoy - it asks again on
  every start until the driver is installed. (Without it, controllers still connect and gyro works, but they don't appear as Xbox/DS4 pads.)
- **Capture button no longer sends PrintScreen** (it opened Windows' screenshot tool). Set it under *Remap* if you want it back.
- **`build/build-linux.sh`** builds the exe without Visual Studio (Mono or the .NET SDK's compiler).

### ⚙️ Configuration (`BetterJoyForCemu.exe.config`)

| Setting | Default | Meaning |
|---|---|---|
| `XboxPlayers` | `4` | first N players are Xbox 360, the rest DualShock 4 |
| `AutoJoinJoycons` | `false` | join left + right Joy-Con automatically |
| `HomeLongPowerOff` | `false` | holding Home 2 s powers the controller off |
| `Port` | `26760` | motion server for players 1-4; `Port + 1` serves players 5-8 |

### 📡 Tips for many Bluetooth controllers
- Most PC Bluetooth adapters handle about **7 controllers** at most, cheap ones fewer. If it still drops with many players,
  connect some controllers by **USB cable**.
- Controllers that present themselves as **Xbox 360** (some AliExpress pads have an Xbox mode) bypass BetterJoy and have **no gyro**.
  Many can be switched to *Switch mode* with a button combo at power-on (see the controller's manual).

### ⚠️ Status
Tested with unit tests (player slots, LEDs) only. Not yet tested on Windows with physical controllers - please report issues
with the text from the BetterJoy window.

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

## 🔧 If a controller disconnects
1. Press any button on it: it rejoins as the **same player** within about a second.
2. If it does not come back, press and hold its **SYNC** button for 3 seconds, or reconnect it in the Windows Bluetooth settings.
3. Still dropping? Copy the text from the BetterJoy window into an issue.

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

### v2 (8-player update)
- `ControllerSlots.cs` (new): stable, unique player slots per controller serial (MAC); replaces `BluetoothReconnect.cs` (removed).
- `Joycon.cs`: per-device I/O lock (poll vs. subcommands), subcommand reply matching (0.6 s budget), time-based keep-alive,
  bounded flash reads with calibration fallback (`SanitizeCalibration`), LEDs for players 5-8, Xbox/DS4 split by `XboxPlayers`.
- `Program.cs`: non-reentrant controller scan (1 s), slot assignment, optional Joy-Con auto-join, second motion server.
- `UpdServer.cs`: serves 4 slots from a first player id; port list answers the requested slot.
- `Config.cs`: Capture button unmapped by default.
- `App.config`: `XboxPlayers`, `AutoJoinJoycons`; `HomeLongPowerOff` off; `AutoReconnect` removed.

### v1
- Longer read/subcommand timeouts, write retries, failure tolerance, keep-alive, USB init timeouts, Bluetooth auto-reconnect
  (removed in v2, see above).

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
