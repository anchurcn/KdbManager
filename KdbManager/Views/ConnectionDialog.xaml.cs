using KdbManager.ViewModels;
using System.Windows;

namespace KdbManager.Views
{
    /// <summary>
    /// ConnectionDialog.xaml 的交互逻辑
    /// </summary>
    public partial class ConnectionDialog : Window
    {
        private readonly ConnectionDialogViewModel _viewModel;

        public ConnectionDialog()
        {
            InitializeComponent();

            // 创建视图模型
            _viewModel = new ConnectionDialogViewModel(App.ServiceProvider.GetRequiredService<IConnectionService>());
            _viewModel.CloseAction = CloseDialog;
            DataContext = _viewModel;
        }

        public ConnectionDialog(string connectionName)
        {
            InitializeComponent();

            // 创建视图模型
            _viewModel = new ConnectionDialogViewModel(App.ServiceProvider.GetRequiredService<IConnectionService>());
            _viewModel.CloseAction = CloseDialog;
            DataContext = _viewModel;

            // 加载指定名称的连接配置
            LoadConnectionConfig(connectionName);
        }

        private void LoadConnectionConfig(string connectionName)
        {
            var connections = _viewModel.ConnectionService.LoadConnections();
            var config = connections.FirstOrDefault(c => c.Name == connectionName);

            if (config != null)
            {
                _viewModel.ConnectionConfig = config;
                _viewModel.SelectedGroup = config.Group;
            }
        }

        private void CloseDialog(bool result)
        {
            DialogResult = result;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CloseDialog(false);
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                _viewModel.ConnectionConfig.Password = passwordBox.Password;
            }
        }
    }
}