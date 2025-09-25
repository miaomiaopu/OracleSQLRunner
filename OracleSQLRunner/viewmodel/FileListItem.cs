using System.ComponentModel;

namespace OracleSQLRunner.viewmodel
{
    public class FileListItem(int serial, string path) : INotifyPropertyChanged
    {
        private bool _isSelected = true;
        private int _serial = serial;
        private string _path = path;
        private int _time = 0;
        private string _status = string.Empty;

        public bool IsSelected { get => _isSelected; set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); } }
        public int Serial { get => _serial; set { _serial = value; OnPropertyChanged(nameof(Serial)); } }
        public string Path { get => _path; set { _path = value; OnPropertyChanged(nameof(Path)); } }
        public int Time { get => _time; set { _time = value; OnPropertyChanged(nameof(Time)); OnPropertyChanged(nameof(TimeDisplay)); } }
        public string TimeDisplay
        {
            get
            {
                if (_time <= 0)
                {
                    return string.Empty;
                }
                else
                {
                    // 转换时间显示
                    int ms = _time % 1000;
                    int sec = _time / 1000;
                    int min = sec / 60;
                    sec %= 60;

                    // 毫秒级
                    if (_time < 1000) return $"{_time}ms";

                    // 分钟级
                    if (min > 0) return $"{min}min {sec}s";

                    // 秒级
                    return $"{sec}s {ms}ms";
                }
            }
        }
        public string Status { get => _status; set { _status = value; OnPropertyChanged(nameof(Status)); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
