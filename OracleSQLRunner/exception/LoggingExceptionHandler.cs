namespace OracleSQLRunner.exception
{
    public class LoggingExceptionHandler : IExceptionHandler
    {
        public void HandleException(Exception ex, string message, string exCode)
        {
            // 记录日志到 run.log
            System.Diagnostics.Debug.WriteLine($"[{exCode}] {message}:{ex.Message}");
            System.Windows.MessageBox.Show($"[{exCode}] {message}:{ex.Message}", "ERROR", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }
}
