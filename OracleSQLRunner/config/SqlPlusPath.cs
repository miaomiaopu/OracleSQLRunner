using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OracleSQLRunner.config
{
    public class SqlPlusPath(IOptionsMonitor<SqlPlusConfig> config)
    {
        private readonly IOptionsMonitor<SqlPlusConfig> _config = config;

        public string SqlPlusPathString => _config.CurrentValue.Path;
    }
}
