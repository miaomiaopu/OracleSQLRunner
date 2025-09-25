using OracleSQLRunner.exception;
using OracleSQLRunner.service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OracleSQLRunner.viewmodel
{
    public class ConnectionDialogViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _password;
        private string _dataSource;

        private OracleDbHelper? _dbHelper;

        private readonly Window _dialogWindow;
        private readonly MessageExceptionHandler _exceptionHandler;

        public RelayCommand ConnectCommand { get; }
        public RelayCommand RestoreCommand { get; }

        public ConnectionDialogViewModel(Window dialogWindow)
        {
            _dialogWindow = dialogWindow;
            _exceptionHandler = new MessageExceptionHandler();

            _username = string.Empty;
            _password = string.Empty;
            _dataSource = "host:ip/serverName";

            ConnectCommand = new RelayCommand(Connect);
            RestoreCommand = new RelayCommand(_ =>
            {
                UserName = string.Empty;
                Password = string.Empty;
                DataSource = "host:ip/serverName";
            });
        }
        public string UserName { get => _username; set { _username = value; OnPropertyChanged(nameof(UserName)); } }
        public string Password { get => _password; set { _password = value; OnPropertyChanged(nameof(Password)); } }
        public string DataSource { get => _dataSource; set { _dataSource = value; OnPropertyChanged(nameof(DataSource)); } }
        public string ConnectionString { get => $"Data Source={DataSource};User Id={UserName};Password={Password};"; }
        public string ConnectionInfo { get => $"{UserName}@{DataSource}"; }
        public string SqlplusConnectionString { get => $"{UserName}/{Password}@{DataSource}"; } 

        public OracleDbHelper? DbHelper { get => _dbHelper; }

        private async void Connect(object parameter)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(DataSource))
                {
                    throw new ArgumentException("用户名、密码和连接字符串不能为空。");
                }

                _dbHelper = new OracleDbHelper(ConnectionString, SqlplusConnectionString);
                await _dbHelper.OpenConnectAsync();
                MessageBox.Show("连接成功", $"成功连接{ConnectionInfo}", MessageBoxButton.OK, MessageBoxImage.Information);

                _dialogWindow.DialogResult = true;
                _dialogWindow.Close();
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "连接数据库出错", "U005");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
