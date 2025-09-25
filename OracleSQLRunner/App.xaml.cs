using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OracleSQLRunner.config;
using OracleSQLRunner.exception;
using OracleSQLRunner.viewmodel;
using System.IO;
using System.Text;
using System.Windows;

namespace OracleSQLRunner
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        private readonly MessageExceptionHandler _exceptionHandler = new();
        public IServiceProvider? ServiceProvider { get; private set; }
        public IConfiguration? Configuration { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Environment.SetEnvironmentVariable("NLS_LANG", "SIMPLIFIED CHINESE_CHINA.ZHS16GBK");
            base.OnStartup(e);

            // ---- 检查配置文件 ----
            var cfgFile = Path.Combine(Directory.GetCurrentDirectory(), "default.json");
            if (!File.Exists(cfgFile))
            {
                MessageBox.Show(
                    $"找不到配置文件：{cfgFile}\n\n请将 default.json 放到程序启动目录后再运行。",
                    "OracleSQLRunner - 文件缺失",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Environment.Exit(1);          // 温和退出
                return;
            }
            // ------------------

            // 构建配置
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("default.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();

            // 创建服务集合
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            // 创建服务提供程序
            ServiceProvider = serviceCollection.BuildServiceProvider();

            // 创建并显示主窗口
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.DataContext = ServiceProvider.GetRequiredService<MainViewModel>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // 注册配置
            try
            {
                if (Configuration is null)
                {
                    throw new Exception("未成功读取到配置");
                }

                services.Configure<FilterConfig>(Configuration.GetSection("Filter"));
                
                services.Configure<List<DbConfig>>(Configuration.GetSection("DbConfig"));

                services.Configure<SqlPlusConfig>(Configuration.GetSection("sqlplus"));
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "未读取到配置", "S001");
            }

            // 注册文件过滤器
            services.AddSingleton<FileFilter>();

            // 注册数据库配置
            services.AddSingleton<DbConnectionString>();

            // 注册SQLPlus路径服务
            services.AddSingleton<SqlPlusPath>();

            // 注册视图模型
            services.AddTransient<MainViewModel>();

            // 注册主窗口
            services.AddSingleton<MainWindow>();

            // 注册其他服务...
            // services.AddTransient<ISomeService, SomeService>();
        }

    }
}