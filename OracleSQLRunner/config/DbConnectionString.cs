using Microsoft.Extensions.Options;
using OracleSQLRunner.viewmodel;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace OracleSQLRunner.config
{
    public class DbConnectionString(IOptionsMonitor<List<DbConfig>> config)
    {
        private readonly IOptionsMonitor<List<DbConfig>> _config = config;

        // 缓存 JsonSerializerOptions 实例，避免 CA1869
        private static readonly JsonSerializerOptions CachedJsonSerializerOptions = new() { WriteIndented = true };

        public DbConfig this[int index] => _config.CurrentValue[index];
        public ObservableCollection<ConnectionItem> ConnectionItems
        {
            get
            {
                var list = new ObservableCollection<ConnectionItem>();
                for (int i = 0; i < _config.CurrentValue.Count; i++)
                {
                    var c = _config.CurrentValue[i];
                    list.Add(new ConnectionItem(c.ToConnectionInfo, c.ToConnectionStriong, c.ToSqlplusConnectionStriong));
                }
                return list;
            }
        }

        public bool RemoveConnection(ConnectionItem item)
        {
            // 1. 找到对应的 DbConfig
            var configs = _config.CurrentValue;
            var toRemove = configs.FirstOrDefault(c =>
                c.ToConnectionInfo == item.Name &&
                c.ToConnectionStriong == item.ConnectionString);

            if (toRemove == null)
                return false;

            configs.Remove(toRemove);

            // 2. 更新 default.json
            var configPath = Path.Combine(Directory.GetCurrentDirectory(), "default.json");
            if (!File.Exists(configPath))
                return false;

            // 读取整个json
            var json = File.ReadAllText(configPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // 构造新的 DbConfig 列表
            var newDbConfigList = configs.Select(c => new
            {
                c.DataSource,
                c.UserId,
                c.Password
            }).ToList();

            // 构造新json对象
            var dict = new Dictionary<string, object>();
            foreach (var prop in root.EnumerateObject())
            {

                if (prop.Name == "DbConfig")
                    dict["DbConfig"] = newDbConfigList;
                else
                {
                    var v = prop.Value.Deserialize<object>();
                    if (v == null) continue;
                    dict[prop.Name] = v;
                }

            }

            // 使用缓存的 JsonSerializerOptions 实例
            var newJson = JsonSerializer.Serialize(dict, CachedJsonSerializerOptions);
            File.WriteAllText(configPath, newJson);

            return true;
        }

        public bool AddConnection(ConnectionItem item)
        {
            // 1. 构造 DbConfig
            // ConnectionString 格式为 "Data Source={DataSource};User Id={UserName};Password={Password};"
            var connDict = item.ConnectionString.Split(';')
                .Select(s => s.Split('='))
                .Where(arr => arr.Length == 2)
                .ToDictionary(arr => arr[0].Trim(), arr => arr[1].Trim());

            if (!connDict.TryGetValue("User Id", out var userId) ||
                !connDict.TryGetValue("Password", out var password) ||
                !connDict.TryGetValue("Data Source", out var dataSource))
                return false;

            var newConfig = new DbConfig
            {
                UserId = userId,
                Password = password,
                DataSource = dataSource
            };

            // 2. 添加到内存
            var configs = _config.CurrentValue;
            // 避免重复
            if (configs.Any(c => c.UserId == userId && c.DataSource == dataSource))
                return false;

            configs.Add(newConfig);

            // 3. 更新 default.json
            var configPath = Path.Combine(Directory.GetCurrentDirectory(), "default.json");
            if (!File.Exists(configPath))
                return false;

            var json = File.ReadAllText(configPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // 构造新的 DbConfig 列表
            var newDbConfigList = configs.Select(c => new
            {
                c.DataSource,
                c.UserId,
                c.Password
            }).ToList();

            // 构造新json对象
            var dict = new Dictionary<string, object>();
            foreach (var prop in root.EnumerateObject())
            {
                if (prop.Name == "DbConfig")
                    dict["DbConfig"] = newDbConfigList;
                else
                {
                    var v = prop.Value.Deserialize<object>();
                    if (v == null) continue;
                    dict[prop.Name] = v;
                }
            }

            var newJson = JsonSerializer.Serialize(dict, CachedJsonSerializerOptions);
            File.WriteAllText(configPath, newJson);

            return true;
        }
    }
}
