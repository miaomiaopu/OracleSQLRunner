namespace OracleSQLRunner.config
{
    public class FilterConfig
    {
        public string Mode { get; set; } = "BlackList";
        public HashSet<string> WhiteList { get; set; } = [];
        public HashSet<string> BlackList { get; set; } = [];
    }

    public class DbConfig
    {
        public string DataSource { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string ToConnectionStriong => $"Data Source={DataSource};User Id={UserId};Password={Password};";
        public string ToConnectionInfo => $"{UserId}@{DataSource}";
        public string ToSqlplusConnectionStriong => $"{UserId}/{Password}@{DataSource}";
    }

    public class SqlPlusConfig
    {
        public string Path { get; set; } = string.Empty;
    }
}