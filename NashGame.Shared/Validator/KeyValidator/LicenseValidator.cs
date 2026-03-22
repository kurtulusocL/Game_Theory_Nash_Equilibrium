using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace NashGame.Shared.Validator.KeyValidator
{
    public static class LicenseValidator
    {
        private static readonly byte[] _secretKey = new byte[]
        {
            0x4E, 0x61, 0x73, 0x68, 0x47, 0x61, 0x6D, 0x65,
            0x53, 0x65, 0x63, 0x72, 0x65, 0x74, 0x4B, 0x65,
            0x79, 0x32, 0x30, 0x32, 0x36, 0x58, 0x59, 0x5A,
            0x21, 0x40, 0x23, 0x24, 0x25, 0x5E, 0x26, 0x2A
        };

        public static string GetMachineId()
        {
            try
            {
                string cpu = GetWmiValue("SELECT ProcessorId FROM Win32_Processor", "ProcessorId");
                string board = GetWmiValue("SELECT SerialNumber FROM Win32_BaseBoard", "SerialNumber");
                string raw = $"{cpu}-{board}";
                using var sha = SHA256.Create();
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                string hex = BitConverter.ToString(hash).Replace("-", "").Substring(0, 16).ToUpper();
                return $"{hex[..4]}-{hex[4..8]}-{hex[8..12]}-{hex[12..16]}";
            }
            catch
            {
                return "UNKNOWN-ID";
            }
        }

        public static bool ValidateLicense(string machineId, string licenseKey)
        {
            try
            {
                string expected = GenerateKey(machineId);
                return string.Equals(expected.Trim(), licenseKey.Trim(),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static string GenerateKey(string machineId)
        {
            using var hmac = new HMACSHA256(_secretKey);
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(machineId.ToUpper()));
            string hex = BitConverter.ToString(hash).Replace("-", "").Substring(0, 20).ToUpper();
            return $"{hex[..4]}-{hex[4..8]}-{hex[8..12]}-{hex[12..16]}-{hex[16..20]}";
        }

        private static string GetWmiValue(string query, string property)
        {
            using var searcher = new ManagementObjectSearcher(query);
            foreach (ManagementObject obj in searcher.Get())
                return obj[property]?.ToString()?.Trim() ?? "UNKNOWN";
            return "UNKNOWN";
        }
    }
}
