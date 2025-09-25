namespace OracleSQLRunner.exception
{
    public class MessageExceptionHandler : IExceptionHandler
    {
        public void HandleException(Exception ex, string message, string exCode)
        {
            System.Windows.MessageBox.Show($"[{exCode}] {message}:{ex.Message}", "ERROR", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }
}
