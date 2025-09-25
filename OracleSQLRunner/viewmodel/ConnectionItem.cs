using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OracleSQLRunner.viewmodel
{
    public class ConnectionItem : INotifyPropertyChanged
    {
        private string _name;
        private string _connectionString;
        private string _sqlplusConnectionString;

        public ConnectionItem()
        {
            _name = string.Empty;
            _connectionString = string.Empty;
            _sqlplusConnectionString = string.Empty;
        }
        public ConnectionItem(string name, string connectionString, string sqlplusConnectionString)
        {
            _name = name;
            _connectionString = connectionString;
            _sqlplusConnectionString = sqlplusConnectionString;
        }

        public string Name { get => _name; set => _name = value; }
        public string ConnectionString { get => _connectionString; set => _connectionString = value; }
        public string SqlplusConnectionString { get => _sqlplusConnectionString; set => _sqlplusConnectionString = value; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
