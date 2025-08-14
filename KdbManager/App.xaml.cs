using KdbManager.Services;
using KdbManager.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace KdbManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        /// <summary>
        /// 应用程序服务提供器
        /// </summary>
        public static ServiceProvider? ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 配置依赖注入
            var services = new ServiceCollection();
            ConfigureServices(services);

            _serviceProvider = services.BuildServiceProvider();
            ServiceProvider = _serviceProvider;

            // 设置主窗口的DataContext
            var mainWindow = new Views.MainWindow();
            mainWindow.DataContext = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            mainWindow.Show();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // 注册服务
            services.AddSingleton<IConnectionService, ConnectionService>();
            services.AddSingleton<IQueryExecutionService, QueryExecutionService>();
            services.AddSingleton<IDatabaseObjectService, DatabaseObjectService>();

            // 注册ViewModel
            services.AddSingleton<MainWindowViewModel>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            _serviceProvider?.Dispose();
        }
    }
}