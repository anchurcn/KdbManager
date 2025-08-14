using KdbManager.Models;
using KdbManager.Services;
using KdbManager.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace KdbManager.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly IConnectionService _connectionService;
        private readonly IQueryExecutionService _queryExecutionService;
        private readonly IDatabaseObjectService _databaseObjectService;

        private string _connectionStatus = "未连接";
        public string ConnectionStatus
        {
            get => _connectionStatus;
            set
            {
                if (_connectionStatus != value)
                {
                    _connectionStatus = value;
                    OnPropertyChanged(nameof(ConnectionStatus));
                }
            }
        }

        private ObservableCollection<DatabaseObject> _databaseObjects = new();
        public ObservableCollection<DatabaseObject> DatabaseObjects
        {
            get => _databaseObjects;
            set
            {
                if (_databaseObjects != value)
                {
                    _databaseObjects = value;
                    OnPropertyChanged(nameof(DatabaseObjects));
                }
            }
        }

        private ObservableCollection<QueryTab> _queryTabs = new();
        public ObservableCollection<QueryTab> QueryTabs
        {
            get => _queryTabs;
            set
            {
                if (_queryTabs != value)
                {
                    _queryTabs = value;
                    OnPropertyChanged(nameof(QueryTabs));
                }
            }
        }

        private QueryTab? _selectedQueryTab;
        public QueryTab? SelectedQueryTab
        {
            get => _selectedQueryTab;
            set
            {
                if (_selectedQueryTab != value)
                {
                    _selectedQueryTab = value;
                    OnPropertyChanged(nameof(SelectedQueryTab));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ICommand NewQueryCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand NewConnectionCommand { get; }
        public ICommand ManageConnectionsCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand ConnectCommand { get; }
        public ICommand RefreshObjectsCommand { get; }
        public ICommand OptionsCommand { get; }
        public ICommand AboutCommand { get; }

        public MainWindowViewModel(
            IConnectionService connectionService,
            IQueryExecutionService queryExecutionService,
            IDatabaseObjectService databaseObjectService)
        {
            _connectionService = connectionService;
            _queryExecutionService = queryExecutionService;
            _databaseObjectService = databaseObjectService;

            // 初始化命令
            NewQueryCommand = new RelayCommand(CreateNewQueryTab);
            ExitCommand = new RelayCommand(ExitApplication);
            NewConnectionCommand = new RelayCommand(ShowNewConnectionDialog);
            ManageConnectionsCommand = new RelayCommand(ShowConnectionManager);
            DisconnectCommand = new RelayCommand(DisconnectFromDatabase);
            ConnectCommand = new RelayCommand(ShowConnectionDialog);
            RefreshObjectsCommand = new RelayCommand(RefreshDatabaseObjects);
            OptionsCommand = new RelayCommand(ShowOptionsDialog);
            AboutCommand = new RelayCommand(ShowAboutDialog);

            // 初始化一个查询标签
            CreateNewQueryTab();

            // 订阅连接状态变化
            _connectionService.ConnectionStatusChanged += OnConnectionStatusChanged;
        }

        private void OnConnectionStatusChanged(object? sender, ConnectionStatusChangedEventArgs e)
        {
            ConnectionStatus = e.IsConnected ? $"已连接到: {e.ConnectionName}" : "未连接";

            if (e.IsConnected)
            {
                RefreshDatabaseObjects();
            }
            else
            {
                DatabaseObjects.Clear();
            }
        }

        private void CreateNewQueryTab()
        {
            var newTab = new QueryTab
            {
                Title = "查询 " + (QueryTabs.Count + 1),
                CloseCommand = new RelayCommand<QueryTab>(CloseQueryTab)
            };

            QueryTabs.Add(newTab);
            SelectedQueryTab = newTab;
        }

        private void CloseQueryTab(QueryTab? tab)
        {
            if (tab != null && QueryTabs.Contains(tab))
            {
                QueryTabs.Remove(tab);

                if (QueryTabs.Count > 0)
                {
                    SelectedQueryTab = QueryTabs[0];
                }
                else
                {
                    CreateNewQueryTab();
                }
            }
        }

        private void ExitApplication()
        {
            // 在这里添加退出应用程序的逻辑
            System.Windows.Application.Current.Shutdown();
        }

        private void ShowNewConnectionDialog()
        {
            // 显示新建连接对话框
            var dialog = new ConnectionDialog();
            if (dialog.ShowDialog() == true)
            {
                // 连接成功后刷新数据库对象
                if (_connectionService.IsConnected)
                {
                    RefreshDatabaseObjects();
                }
            }
        }

        private void ShowConnectionManager()
        {
            // 在这里添加显示连接管理器的逻辑
        }

        private void DisconnectFromDatabase()
        {
            _connectionService.Disconnect();
        }

        private void ShowConnectionDialog()
        {
            // 显示连接对话框
            var connections = _connectionService.LoadConnections();
            if (connections.Count > 0)
            {
                // 如果有已保存的连接，可以在这里选择连接
                // 简化版：直接显示连接对话框
                ShowNewConnectionDialog();
            }
            else
            {
                ShowNewConnectionDialog();
            }
        }

        private void RefreshDatabaseObjects()
        {
            if (_connectionService.IsConnected)
            {
                var objects = _databaseObjectService.GetDatabaseObjects();
                DatabaseObjects.Clear();
                foreach (var obj in objects)
                {
                    DatabaseObjects.Add(obj);
                }
            }
        }

        private void ShowOptionsDialog()
        {
            // 在这里添加显示选项对话框的逻辑
        }

        private void ShowAboutDialog()
        {
            // 在这里添加显示关于对话框的逻辑
        }
    }
}