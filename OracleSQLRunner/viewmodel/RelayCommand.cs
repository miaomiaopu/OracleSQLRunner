using System.Windows.Input;

namespace OracleSQLRunner.viewmodel
{
    public class RelayCommand(Action<object> execute, Func<object, bool>? canExecute = null) : ICommand
    {
        private readonly Action<object> _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        private readonly Func<object, bool>? _canExecute = canExecute;

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter)
        {
            // 如果调用者不允许 null，就抛异常；允许 null 就跳过检查
            if (_execute.Method.GetParameters()[0].ParameterType.IsValueType)
                throw new InvalidOperationException("Delegate expects non-nullable value type.");
            return _canExecute == null || _canExecute(parameter!);
        }

        public void Execute(object? parameter)
        {
            // 如果调用者不允许 null，就抛异常；允许 null 就跳过检查
            if (_execute.Method.GetParameters()[0].ParameterType.IsValueType)
                throw new InvalidOperationException("Delegate expects non-nullable value type.");
            _execute(parameter!);
        }
    }
}
