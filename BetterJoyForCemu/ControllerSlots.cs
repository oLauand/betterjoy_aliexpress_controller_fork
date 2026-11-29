using System.Collections.Generic;
using System.Linq;

namespace BetterJoyForCemu {
    /// <summary>
    /// Player slots (0-based PadId) for connected controllers. A controller keeps its slot across disconnects (remembered by
    /// its serial number, which is its Bluetooth MAC), so after a drop it comes back as the same player with the same lights.
    /// A remembered slot that another controller took meanwhile is not stolen: the returning controller gets the lowest free one.
    /// </summary>
    public class ControllerSlots {
        private readonly Dictionary<string, int> remembered = new Dictionary<string, int>();
        private readonly int count;
        private readonly object sync = new object();

        public ControllerSlots(int slotCount) { count = slotCount; }

        /// <param name="serial">the controller's serial number (MAC); USB controllers share "000000000001" and are not remembered</param>
        /// <param name="inUse">slots of the controllers connected right now</param>
        public int Assign(string serial, IEnumerable<int> inUse) {
            lock (sync) {
                var used = new HashSet<int>(inUse);
                bool rememberable = !string.IsNullOrEmpty(serial) && serial != "000000000001";
                if (rememberable && remembered.TryGetValue(serial, out int previous) && !used.Contains(previous)) {
                    return previous;
                }
                int slot = Enumerable.Range(0, count).Where(s => !used.Contains(s)).DefaultIfEmpty(count - 1).First();
                // A slot nobody remembers is preferred, so other paired controllers can get theirs back.
                int unclaimed = Enumerable.Range(0, count).Where(s => !used.Contains(s) && !remembered.ContainsValue(s)).DefaultIfEmpty(-1).First();
                if (unclaimed >= 0) slot = unclaimed;
                if (rememberable) {
                    foreach (var k in remembered.Where(kv => kv.Value == slot && kv.Key != serial).Select(kv => kv.Key).ToList()) remembered.Remove(k);
                    remembered[serial] = slot;
                }
                return slot;
            }
        }
    }
}
