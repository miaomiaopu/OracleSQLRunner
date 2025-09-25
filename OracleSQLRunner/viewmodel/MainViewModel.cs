using Microsoft.Win32;
using OracleSQLRunner.config;
using OracleSQLRunner.exception;
using OracleSQLRunner.service;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace OracleSQLRunner.viewmodel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly MessageExceptionHandler _exceptionHandler;
        private string _directoryPath;
        private int _fileCount;

        // 数据库信息
        private bool _isConnect;
        private int _execState;
        private int _runTime;
        private string _currentConnectionInfo;
        private string _currentConnectionString;
        private string _currentSqlplusConnectionString;

        private readonly FileFilter? _fileFilter;
        private readonly DbConnectionString? _dbConnectionString;
        private readonly SqlPlusPath? _sqlPlusPath;

        // 数据库连接
        private OracleDbHelper? _dbHelper;

        // 数据库选择ComboBox
        private ConnectionItem _selectConnectionItem;

        public bool CanUse => !IsConnect;

        public string ConnectButtonText => IsConnect ? "取消连接" : "登录连接";

        public ObservableCollection<ConnectionItem> ConnectionItems { get; }
        public ObservableCollection<FileListItem> FileListItems { get; }
        public RelayCommand BrowseDirectoryCommand { get; }
        public RelayCommand RefreshCommand { get; }
        public RelayCommand OpenFileCommand { get; }
        public RelayCommand ExecCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand CreateCommand { get; }
        public RelayCommand ConnectCommand { get; }

        public string DirectoryPath
        {
            get => _directoryPath; set
            {
                _directoryPath = value;
                OnPropertyChanged(nameof(DirectoryPath));
            }
        }
        // 获取文件数量
        public int FileCount
        {
            set
            {
                _fileCount = value;
                OnPropertyChanged(nameof(FileCount));
                OnPropertyChanged(nameof(RunnerInfo));
            }
        }

        public bool IsConnect
        {
            set
            {
                _isConnect = value;
                OnPropertyChanged(nameof(IsConnect));
                OnPropertyChanged(nameof(CanUse));
                OnPropertyChanged(nameof(ConnectButtonText));
                OnPropertyChanged(nameof(RunnerInfo));
            }
            get => _isConnect;
        }

        public int ExecState
        {
            set
            {
                _execState = value;
                OnPropertyChanged(nameof(ExecState));
                OnPropertyChanged(nameof(RunnerInfo));
            }
        }

        public int RunTime
        {
            set
            {
                _runTime = value;
                OnPropertyChanged(nameof(RunTime));
                OnPropertyChanged(nameof(RunTimeDisplay));
                OnPropertyChanged(nameof(RunnerInfo));
            }
        }
        public string CurrentConnectionInfo
        {
            set
            {
                _currentConnectionInfo = value;
                OnPropertyChanged(nameof(CurrentConnectionInfo));
                OnPropertyChanged(nameof(RunnerInfo));
            }
        }

        public string CurrentConnectionString
        {
            set
            {
                _currentConnectionString = value;
                OnPropertyChanged(nameof(CurrentConnectionString));
            }
        }

        public string CurrentSqlplusConnectionString
        {
            get => _currentSqlplusConnectionString; set
            {
                _currentSqlplusConnectionString = value;
                OnPropertyChanged(nameof(CurrentSqlplusConnectionString));
            }
        }

        public string RunTimeDisplay
        {
            get
            {
                if (_runTime <= 0)
                {
                    return string.Empty;
                }
                else
                {
                    // 转换时间显示
                    int ms = _runTime % 1000;
                    int sec = _runTime / 1000;
                    int min = sec / 60;
                    sec %= 60;
                    // 毫秒级
                    if (_runTime < 1000) return $"{_runTime}ms";
                    // 分钟级
                    if (min > 0) return $"{min}min {sec}s";
                    // 秒级
                    return $"{sec}s {ms}ms";
                }
            }
        }

        public string RunnerInfo
        {
            get
            {
                if (_fileCount == 0 && !IsConnect && _runTime == 0)
                {
                    return "用于连接Oracle数据库批量执行SQL文件";
                }
                string runnerInfo = "";
                if (_fileCount != 0)
                {
                    runnerInfo += $"文件总数{_fileCount}; ";
                }
                if (IsConnect)
                {
                    runnerInfo += $"已登录{_currentConnectionInfo}; ";
                }
                else
                {
                    runnerInfo += "未登录; ";
                }
                if (_execState == 1)
                {
                    runnerInfo += "执行中; ";
                }
                if (_execState == 2)
                {
                    runnerInfo += $"执行成功, 总耗时{RunTimeDisplay}; ";
                }
                if (_execState == 3)
                {
                    runnerInfo += "执行失败; ";
                }
                return runnerInfo;
            }
        }

        public ConnectionItem? SelectConnectionItem
        {
            get => _selectConnectionItem; set
            {
                if (value == null) return;
                _selectConnectionItem = value;
                CurrentConnectionInfo = _selectConnectionItem.Name;
                CurrentConnectionString = _selectConnectionItem.ConnectionString;
                OnPropertyChanged(nameof(SelectConnectionItem));
            }
        }

        // 带参数的构造函数（用于运行时依赖注入）
        public MainViewModel(FileFilter fileFilter, DbConnectionString dbConnectionString, SqlPlusPath sqlPlusPath) : this()
        {
            _fileFilter = fileFilter;
            _dbConnectionString = dbConnectionString;
            _sqlPlusPath = sqlPlusPath;
            ConnectionItems = _dbConnectionString.ConnectionItems;
        }

        // 绑定控件或者Command
        public MainViewModel()
        {
            _exceptionHandler = new MessageExceptionHandler();
            _directoryPath = string.Empty;
            _fileCount = 0;

            IsConnect = false;
            _execState = 0;
            _runTime = 0;
            _currentConnectionInfo = string.Empty;
            _currentConnectionString = string.Empty;
            _currentSqlplusConnectionString = string.Empty;

            ConnectionItems = [];
            _selectConnectionItem = new ConnectionItem();
            _dbHelper = new OracleDbHelper(_selectConnectionItem.ConnectionString, _selectConnectionItem.SqlplusConnectionString);

            FileListItems = [];
            BrowseDirectoryCommand = new RelayCommand(BrowseDirectory);
            RefreshCommand = new RelayCommand(Refresh);
            OpenFileCommand = new RelayCommand(OpenFile);
            ExecCommand = new RelayCommand(ExecFiles);
            CreateCommand = new RelayCommand(CreateConnection);
            DeleteCommand = new RelayCommand(DeleteConnection);
            ConnectCommand = new RelayCommand(Connect);
        }

        // 实现浏览文件
        private void BrowseDirectory(object parameter)
        {
            try
            {
                var dialog = new OpenFolderDialog();
                if (dialog.ShowDialog() == true)
                {
                    DirectoryPath = dialog.FolderName;
                }

            }
            catch (Exception ex) { _exceptionHandler.HandleException(ex, "选择目录出错", "U001"); }
        }

        // 加载文件
        private void Refresh(object parameter)
        {
            try
            {
                if (string.IsNullOrEmpty(DirectoryPath))
                {
                    throw new Exception("目录为空");
                }
                else if (!Directory.Exists(DirectoryPath))
                {
                    throw new Exception($"[{DirectoryPath}]目录不存在");
                }

                var files = GetAllFilesRecursively(DirectoryPath);
                FileListItems.Clear();

                int serial = 1;
                foreach (var file in files)
                {
                    FileListItems.Add(new FileListItem(serial++, file));
                }
                FileCount = serial - 1;
                ExecState = 0;
                RunTime = 0;
            }
            catch (Exception ex) { _exceptionHandler.HandleException(ex, "刷新文件出错", "U002"); }
        }

        // 双击文件行，使用默认文本编辑器打开文件
        private void OpenFile(object parameter)
        {
            if (parameter is not DataGridCellInfo cellInfo) return;

            // 仅双击"文件"列
            if (cellInfo.Column.Header.ToString() != "文件" || cellInfo.Item is not FileListItem item) return;
            try
            {
                Process.Start(new ProcessStartInfo(item.Path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "打开文件出错", "U003");
            }
        }

        private List<string> GetAllFilesRecursively(string directoryPath)
        {
            var allFiles = new List<string>();

            try
            {
                var files = Directory.EnumerateFiles(directoryPath, "*.*", SearchOption.AllDirectories).Where(_fileFilter!.Accept).ToList();
                allFiles.AddRange(files);
            }
            catch (UnauthorizedAccessException)
            {
                // 忽略没有权限的目录
            }
            catch (DirectoryNotFoundException)
            {
                // 忽略不存在的目录
            }

            return allFiles;
        }

        // 新建连接
        private void CreateConnection(object parameter)
        {
            try
            {
                var connectionDialog = new ConnectionDialog();

                if (connectionDialog.ShowDialog() == true)
                {
                    var connectionDialogViewModel = connectionDialog.ViewModel;
                    var newConnectionItem = new ConnectionItem(connectionDialogViewModel.ConnectionInfo, connectionDialogViewModel.ConnectionString, connectionDialogViewModel.SqlplusConnectionString);

                    if (connectionDialogViewModel.DbHelper != null)
                    {
                        _dbHelper = connectionDialogViewModel.DbHelper;
                    }
                    else
                    {
                        throw new Exception("数据库连接未正确创建");
                    }
                    _dbConnectionString!.AddConnection(newConnectionItem);
                    // 不存在则添加
                    if (!ConnectionItems.Any(item => item.Name == newConnectionItem.Name && item.ConnectionString == newConnectionItem.ConnectionString))
                        ConnectionItems.Add(newConnectionItem);
                    IsConnect = true;
                    SelectConnectionItem = newConnectionItem;
                    CurrentConnectionInfo = SelectConnectionItem.Name;
                    CurrentConnectionString = SelectConnectionItem.ConnectionString;
                    CurrentSqlplusConnectionString = SelectConnectionItem.SqlplusConnectionString;
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "连接数据库出错", "U005");
            }
        }

        // 删除连接
        private void DeleteConnection(object parameter)
        {
            try
            {
                if (SelectConnectionItem != null)
                {
                    ConnectionItems.Remove(SelectConnectionItem);
                    _dbConnectionString!.RemoveConnection(SelectConnectionItem);
                    SelectConnectionItem = new ConnectionItem();
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "删除连接出错", "U006");
            }
        }

        // 连接数据库
        private async void Connect(object parameter)
        {
            if (IsConnect)
            {
                // 取消连接
                try
                {
                    if (_dbHelper == null)
                        return;
                    _dbHelper.CloseConnect();
                    IsConnect = false;
                    _dbHelper = null;
                }
                catch (Exception ex)
                {
                    _exceptionHandler.HandleException(ex, "关闭连接出错", "U007");
                }
            }
            else
            {
                try
                {
                    if (SelectConnectionItem == null)
                    {
                        throw new Exception("请选择数据库连接");
                    }
                    if (_dbHelper == null || !_dbHelper.IsDatabseConnect)
                    {
                        _dbHelper = new OracleDbHelper(SelectConnectionItem.ConnectionString, SelectConnectionItem.SqlplusConnectionString);
                        await _dbHelper.OpenConnectAsync();
                        IsConnect = true;
                        CurrentConnectionInfo = SelectConnectionItem.Name;
                        CurrentConnectionString = SelectConnectionItem.ConnectionString;
                        CurrentSqlplusConnectionString = SelectConnectionItem.SqlplusConnectionString;
                    }
                }
                catch (Exception ex)
                {
                    _exceptionHandler.HandleException(ex, "连接数据库出错", "U005");
                }
            }
        }

        // 执行文件
        private async void ExecFiles(object parameter)
        {
            try
            {
                if (_dbHelper == null || !_dbHelper.IsDatabseConnect)
                {
                    throw new Exception("数据库连接未找到");
                }
                var selectedFileListItems = FileListItems.Where(item => item.IsSelected).ToList();

                if (selectedFileListItems.Count == 0)
                {
                    return; // 待执行文件数量为0, 不处理
                }

                if (_sqlPlusPath == null || string.IsNullOrEmpty(_sqlPlusPath.SqlPlusPathString) || !File.Exists(_sqlPlusPath.SqlPlusPathString))
                {
                    throw new Exception("sqlplus.exe路径未配置或错误");
                }    
                ExecState = 1;
                var lastExecTimestamp = DateTime.Now;
                var start = lastExecTimestamp;
                await File.AppendAllTextAsync("run.log", $"--- Executing {lastExecTimestamp} ---\n", Encoding.UTF8);
                await File.AppendAllTextAsync("err.log", $"--- Executing {lastExecTimestamp} ---\n", Encoding.UTF8);
                foreach (var item in FileListItems.Where(item => item.IsSelected))
                {
                    item.Status = "执行中";
                    await _dbHelper.ExecuteScriptFileBySqlPlus(item.Path, _sqlPlusPath.SqlPlusPathString);
                    // 处理耗时、状态
                    var end = DateTime.Now;
                    item.Time = (int)(end - lastExecTimestamp).TotalMilliseconds;
                    lastExecTimestamp = end;
                    item.Status = "成功";
                }
                RunTime = (int)(lastExecTimestamp - start).TotalMilliseconds;
                ExecState = 2;
                await File.AppendAllTextAsync("run.log", $"--- End {lastExecTimestamp} ---\n", Encoding.UTF8);
                await File.AppendAllTextAsync("err.log", $"--- End {lastExecTimestamp} ---\n", Encoding.UTF8);
            }
            catch (Exception ex)
            {
                ExecState = 3;
                _exceptionHandler.HandleException(ex, "执行文件出错", "U004");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
