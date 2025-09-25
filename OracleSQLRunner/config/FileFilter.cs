using Microsoft.Extensions.Options;
using System.IO;

namespace OracleSQLRunner.config
{
    public class FileFilter(IOptionsMonitor<FilterConfig> config)
    {
        private readonly IOptionsMonitor<FilterConfig> _config = config;

        public bool Accept(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();

            if (ext.Length == 0) return true;

            var c = _config.CurrentValue;

            return c.Mode.Equals("WhiteList", StringComparison.OrdinalIgnoreCase) ? c.WhiteList.Contains(ext) : !c.BlackList.Contains(ext);
        }
    }
}
