using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace BetterJoyForCemu {
    /// <summary>
    /// Handles automatic Bluetooth reconnection for dropped controllers.
    /// Uses aggressive methods to force Windows to reconnect Bluetooth devices.
    /// </summary>
    public class BluetoothReconnect {
        private ConcurrentDictionary<string, DroppedControllerInfo> droppedControllers = 
            new ConcurrentDictionary<string, DroppedControllerInfo>();
        
        private const int MaxReconnectAttempts = 10;
        private const int ReconnectDelayMs = 2000;
        
        private JoyconManager joyconManager;
        private bool isRunning = false;
        private CancellationTokenSource cts;
        
        public class DroppedControllerInfo {
            public string MacAddress { get; set; }
            public string SerialNumber { get; set; }
            public DateTime DroppedTime { get; set; }
            public int ReconnectAttempts { get; set; }
        }
        
        public BluetoothReconnect(JoyconManager manager) {
            joyconManager = manager;
            cts = new CancellationTokenSource();
        }
        
        public void RegisterController(Joycon joycon) {
            if (joycon == null || string.IsNullOrEmpty(joycon.PadMacAddress?.ToString()))
                return;
                
            string mac = joycon.PadMacAddress.ToString();
            var info = new DroppedControllerInfo {
                MacAddress = mac,
                SerialNumber = joycon.serial_number,
                DroppedTime = DateTime.Now,
                ReconnectAttempts = 0
            };
            
            droppedControllers[mac] = info;
            Console.WriteLine($"[AutoReconnect] Controller {mac} registered for reconnection");
            
            if (!isRunning) {
                isRunning = true;
                Task.Run(() => ReconnectionLoop());
            }
        }
        
        public void RemoveController(string mac) {
            if (droppedControllers.TryRemove(mac, out _)) {
                Console.WriteLine($"[AutoReconnect] Controller {mac} successfully reconnected!");
            }
        }
        
        public void Shutdown() {
            cts?.Cancel();
            droppedControllers.Clear();
        }
        
        private async Task ReconnectionLoop() {
            bool shownPrompt = false;
            
            while (!cts.Token.IsCancellationRequested) {
                try {
                    if (droppedControllers.IsEmpty) {
                        await Task.Delay(1000, cts.Token);
                        continue;
                    }
                    
                    // Show user prompt once
                    if (!shownPrompt) {
                        Console.WriteLine("\r\n" + new string('=', 70));
                        Console.WriteLine("  WICHTIG: Drücke eine beliebige Taste am Controller!");
                        Console.WriteLine("  (z.B. A, B, Home oder Sync-Taste kurz drücken)");
                        Console.WriteLine(new string('=', 70) + "\r\n");
                        shownPrompt = true;
                    }
                    
                    foreach (var kvp in droppedControllers.ToArray()) {
                        var info = kvp.Value;
                        
                        if (info.ReconnectAttempts >= MaxReconnectAttempts) {
                            Console.WriteLine($"[AutoReconnect] ❌ Max attempts reached for {info.MacAddress}");
                            Console.WriteLine($"[AutoReconnect] 💡 Halte die SYNC-Taste 3 Sekunden für manuelles Pairing");
                            droppedControllers.TryRemove(info.MacAddress, out _);
                            shownPrompt = false;
                            continue;
                        }
                        
                        info.ReconnectAttempts++;
                        Console.WriteLine($"[AutoReconnect] 🔄 Versuch {info.ReconnectAttempts}/{MaxReconnectAttempts} für {info.MacAddress}");
                        
                        // Aggressive reconnect method
                        bool success = await TryAggressiveReconnect(info.MacAddress);
                        
                        if (success) {
                            Console.WriteLine($"[AutoReconnect] ✓ Reconnect-Signal gesendet, warte auf Controller...");
                        }
                        
                        await Task.Delay(ReconnectDelayMs, cts.Token);
                    }
                    
                    if (droppedControllers.IsEmpty) {
                        shownPrompt = false;
                    }
                }
                catch (OperationCanceledException) {
                    break;
                }
                catch (Exception ex) {
                    Console.WriteLine($"[AutoReconnect] Error: {ex.Message}");
                    await Task.Delay(5000, cts.Token);
                }
            }
            
            isRunning = false;
        }
        
        private async Task<bool> TryAggressiveReconnect(string macAddress) {
            try {
                // Method 1: Restart Bluetooth service completely
                string script = @"
try {
    Write-Host 'Restarting Bluetooth service...'
    Restart-Service bthserv -Force -ErrorAction Stop
    Start-Sleep -Seconds 3
    
    # Force adapter toggle
    $adapter = Get-PnpDevice | Where-Object { $_.Class -eq 'Bluetooth' -and $_.Status -eq 'OK' } | Select-Object -First 1
    if ($adapter) {
        Write-Host ""Toggling adapter: $($adapter.Name)""
        Disable-PnpDevice -InstanceId $adapter.InstanceId -Confirm:$false
        Start-Sleep -Seconds 2
        Enable-PnpDevice -InstanceId $adapter.InstanceId -Confirm:$false
        Start-Sleep -Seconds 3
    }
    
    Write-Output 'SUCCESS'
} catch {
    Write-Host ""Error: $_""
    Write-Output 'FAILED'
}
";
                
                var psi = new ProcessStartInfo {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    Verb = "runas" // Run as admin
                };
                
                using (var proc = Process.Start(psi)) {
                    string output = await proc.StandardOutput.ReadToEndAsync();
                    await Task.Run(() => proc.WaitForExit(30000));
                    
                    return output.Contains("SUCCESS");
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"[AutoReconnect] Reconnect failed: {ex.Message}");
                
                // Fallback: Try without admin
                try {
                    Process.Start(new ProcessStartInfo {
                        FileName = "powershell.exe",
                        Arguments = "-Command \"Restart-Service bthserv\"",
                        UseShellExecute = true,
                        CreateNoWindow = true
                    });
                    return true;
                }
                catch {
                    return false;
                }
            }
        }
    }
}
