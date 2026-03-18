using System.Net;
using System.Numerics;

namespace Viyal.HIS.MVC.Common
{
    public static class IPAddressUtils
    {
        public static byte[] ConvertIPToBytes(string ipAddress)
        {
            return IPAddress.Parse(ipAddress).GetAddressBytes();
        }

        public static bool IsIPInRange(byte[] ipAddress, byte[] startIP, byte[] endIP)
        {
            var address = new BigInteger(ipAddress);
            var start = new BigInteger(startIP);
            var end = new BigInteger(endIP);

            return address >= start && address <= end;
        }
    }
}
