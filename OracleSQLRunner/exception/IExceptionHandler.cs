namespace OracleSQLRunner.exception
{
    public interface IExceptionHandler
    {
        /// <summary>
        /// 处理异常
        /// U001-选择目录出错
        /// U002-刷新文件出错
        /// U003-打开文件出错
        /// U004-执行文件出错
        /// U005-连接数据库出错
        /// U006-删除连接出错
        /// U007-关闭连接出错
        /// 
        /// S001-未读取到配置
        /// </summary>
        /// <param name="ex">异常</param>
        /// <param name="message">异常信息</param>
        /// <param name="exCode">异常代码</param>
        void HandleException(Exception ex, string message, string exCode);
    }
}
