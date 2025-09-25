using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OracleSQLRunner.service
{
    public interface IDatabaseConnection
    {
        public bool IsDatabseConnect { get; }

        public Task OpenConnectAsync();
    }
}
