using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace GameCore.Networking
{
    /// <summary>Explicit bind choices for direct Windows sessions. Never bind all interfaces.</summary>
    public static class HostAddresses
    {
        public static List<string> LocalOptions()
        {
            var addresses = new List<IPAddress>();
            try
            {
                foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (adapter.OperationalStatus != OperationalStatus.Up ||
                        adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (var address in adapter.GetIPProperties().UnicastAddresses)
                        addresses.Add(address.Address);
                }
            }
            catch (NetworkInformationException)
            {
                // Keep local hosting available if Windows cannot enumerate the adapters.
            }
            return OptionsFor(addresses);
        }

        public static List<string> OptionsFor(IEnumerable<IPAddress> addresses)
        {
            var options = new List<string> { IPAddress.Loopback.ToString() };
            foreach (var address in addresses)
            {
                if (address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address)) continue;
                var bytes = address.GetAddressBytes();
                if (bytes[0] == 0 || bytes[0] >= 224 || (bytes[0] == 169 && bytes[1] == 254)) continue;
                string ip = address.ToString();
                if (!options.Contains(ip)) options.Add(ip);
            }
            return options;
        }
    }
}
