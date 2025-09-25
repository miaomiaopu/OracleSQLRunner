using Oracle.ManagedDataAccess.Client;
using OracleSQLRunner.config;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OracleSQLRunner.service
{
    public class OracleDbHelper(string connectionString, string sqlplusConnectionString) : IDatabaseConnection
    {
        private string _connectionString = connectionString;

        private string _sqlplusConnectionString = sqlplusConnectionString;

        private OracleConnection? _connection;

        public string ConnectionString { get => _connectionString; set => _connectionString = value; }
        public string SqlplusConnectionString { get => _sqlplusConnectionString; set => _sqlplusConnectionString = value; }

        public async Task OpenConnectAsync()
        {
            // 连接数据库
            if (_connectionString == null || _connectionString == string.Empty)
            {
                throw new Exception("数据库连接串为空，请确认");
            }

            if (_connection == null || _connection.State != System.Data.ConnectionState.Open)
            {
                try
                {
                    _connection = new OracleConnection(_connectionString);
                    await _connection.OpenAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception("数据库连接失败" + ex.Message, ex);
                }
            }
        }

        public async Task<int> ExecuteScriptFileBySqlPlus(string filePath, string sqlplusPath)
        {
            // 构建命令行参数
            // -S 静默模式，@后跟脚本路径
            var args = $"-S \"{_sqlplusConnectionString}\" @\"{filePath}\"";

            // 启动进程
            var psi = new ProcessStartInfo
            {
                FileName = sqlplusPath,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };
            process.Start();
            process.StandardInput.Close(); // 关闭输入流，防止 sqlplus 等待输入

            // 读取输出
            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            process.WaitForExit();

            await File.AppendAllTextAsync("run.log", $"--- Executing {filePath} ---\n{output}\n--- End {filePath} ---\n", Encoding.UTF8);
            if (!string.IsNullOrEmpty(error))
                await File.AppendAllTextAsync("err.log", $"--- Executing {filePath} ---\n{error}\n--- End {filePath} ---\n", Encoding.UTF8);

            if (process.ExitCode != 0)
                throw new Exception($"sqlplus 执行失败");

            // 可根据输出内容进一步处理
            return process.ExitCode;
        }

        public void CloseConnect()
        {
            if (_connection != null && _connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }

        public bool IsDatabseConnect
        {
            get
            {
                if (_connection == null) return false;
                return _connection.State == System.Data.ConnectionState.Open;
            }
        }
    }
}
