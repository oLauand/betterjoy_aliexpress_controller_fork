# BetterJoy Build Anleitung (mit Auto-Reconnect Feature)

## Änderungen

Dieses Fork fügt ein **Auto-Reconnect Feature** für Bluetooth Controller hinzu, das besonders nützlich für billige/fake Switch Controller ist, die manchmal die Verbindung verlieren.

### Was wurde geändert:

1. **Neue Datei**: `BetterJoyForCemu/BluetoothReconnect.cs` - Handhabt automatische Wiederverbindung
2. **Geändert**: `BetterJoyForCemu/Program.cs` - Integration des Auto-Reconnect Features
3. **Geändert**: `BetterJoyForCemu/App.config` - Neue Konfigurationsoption `AutoReconnect`
4. **Geändert**: `BetterJoyForCemu/BetterJoy.csproj` - BluetoothReconnect.cs hinzugefügt
5. **Upgrade**: .NET Framework 4.6.1 → 4.8

### Neue Konfiguration in App.config:

```xml
<!-- Automatically attempt to reconnect Bluetooth controllers when they disconnect -->
<!-- Useful for cheap/fake controllers that sometimes drop connection but remain paired -->
<!-- Default: true -->
<add key="AutoReconnect" value="true" />
```

## Build-Anleitung

### Option 1: Mit Visual Studio (Empfohlen)

1. Öffne `BetterJoy.sln` in Visual Studio 2022
2. Visual Studio wird automatisch die NuGet-Pakete wiederherstellen
3. Wähle die Build-Konfiguration: `Debug` oder `Release`
4. Wähle die Plattform: `x64` oder `x86`
5. Drücke F5 oder wähle "Build > Build Solution"

### Option 2: Mit MSBuild via Command Line

Öffne eine "Developer Command Prompt for VS 2022" und führe aus:

```powershell
cd "c:\Users\49152\Documents\betterjoy_fork\BetterJoy"

# NuGet Packages wiederherstellen (nur beim ersten Mal nötig)
msbuild BetterJoy.sln /t:Restore

# Project bauen
msbuild BetterJoy.sln /p:Configuration=Release /p:Platform=x64
```

### Option 3: NuGet Packages manuell installieren

Falls NuGet Restore nicht funktioniert:

```powershell
# Lade nuget.exe herunter
Invoke-WebRequest https://dist.nuget.org/win-x86-commandline/latest/nuget.exe -OutFile nuget.exe

# Restore Packages
.\nuget.exe restore BetterJoy.sln

# Bauen mit MSBuild
msbuild BetterJoy.sln /p:Configuration=Release /p:Platform=x64
```

## Nach dem Build

Die fertige EXE findest du in:
- Debug Build: `BetterJoyForCemu\bin\x64\Debug\BetterJoyForCemu.exe`
- Release Build: `BetterJoyForCemu\bin\x64\Release\BetterJoyForCemu.exe`

## Wie das Auto-Reconnect Feature funktioniert

1. Wenn ein Controller disconnected (Windows zeigt "gekoppelt" statt "verbunden"):
   - BetterJoy erkennt dies als `DROPPED` State
   - Die MAC-Adresse wird gespeichert

2. Auto-Reconnect versucht:
   - Bis zu 5 Mal, die Verbindung wiederherzustellen
   - Alle 3 Sekunden einen neuen Versuch
   - Nutzt Windows PowerShell und Bluetooth APIs

3. Methoden zur Wiederverbindung:
   - **PowerShell**: Deaktiviert und reaktiviert das Bluetooth-Gerät in Windows
   - **Windows Bluetooth API**: Fragt Gerätestatus ab, was Windows manchmal zum Reconnect bewegt

4. Automatische Erkennung:
   - Der normale Controller-Check-Timer (alle 2 Sekunden) findet den Controller wieder
   - Controller wird aus der Reconnect-Liste entfernt wenn erfolgreich

## Voraussetzungen

- Windows 10/11
- .NET Framework 4.8 Runtime (sollte vorinstalliert sein)
- Visual Studio 2022 (für Development)
- Bluetooth Adapter

## Troubleshooting

### "NuGet Packages fehlen"
→ Öffne die Solution in Visual Studio, es wird sie automatisch wiederherstellen

### "Assembly Reference fehlt"
→ Führe `msbuild /t:Restore` aus

### Controller verbindet sich nicht automatisch
→ Prüfe in der `App.config` dass `<add key="AutoReconnect" value="true" />` gesetzt ist

### Logs überprüfen
→ Die Konsole von BetterJoy zeigt Reconnect-Versuche:
```
Controller registered for auto-reconnect: 6e:3b:4b:52:01:2a
Attempting to reconnect controller 6e:3b:4b:52:01:2a (Attempt 1/5)...
Reconnection initiated for 6e:3b:4b:52:01:2a. Waiting for device...
```

## Credits

Original BetterJoy: https://github.com/Davidobot/BetterJoy
Auto-Reconnect Feature: Implementiert für AliExpress Fake Switch Controller
