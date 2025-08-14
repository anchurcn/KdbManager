using KdbManager.Models;
using KdbManager.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace KdbManager.ViewModels
{
    public class ConnectionDialogViewModel : INotifyPropertyChanged
    {
        private readonly IConnectionService _connectionService;

        private ConnectionConfig _connectionConfig = new();
        public ConnectionConfig ConnectionConfig
        {
            get => _connectionConfig;
            set
            {
                _connectionConfig = value;
                OnPropertyChanged(nameof(ConnectionConfig));
            }
        }

        private bool _isTestingConnection;
        public bool IsTestingConnection
        {
            get => _isTestingConnection;
            set
            {
                _isTestingConnection = value;
                OnPropertyChanged(nameof(IsTestingConnection));
            }
        }

        private string _testConnectionResult = string.Empty;
        public string TestConnectionResult
        {
            get => _testConnectionResult;
            set
            {
                _testConnectionResult = value;
                OnPropertyChanged(nameof(TestConnectionResult));
            }
        }

        private ObservableCollection<string> _connectionGroups = new();
        public ObservableCollection<string> ConnectionGroups
        {
            get => _connectionGroups;
            set
            {
                _connectionGroups = value;
                OnPropertyChanged(nameof(ConnectionGroups));
            }
        }

        private string? _selectedGroup;
        public string? SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                _selectedGroup = value;
                OnPropertyChanged(nameof(SelectedGroup));
            }
        }

        public RelayCommand TestConnectionCommand { get; }
        public RelayCommand SaveConnectionCommand { get; }

        public ConnectionDialogViewModel(IConnectionService connectionService)
        {
            _connectionService = connectionService;

            // 初始化命令
            TestConnectionCommand = new RelayCommand(TestConnectionAsync);
            SaveConnectionCommand = new RelayCommand(SaveConnection, CanSaveConnection);

            // 加载连接分组
            LoadConnectionGroups();

            // 订阅连接配置变化以更新保存按钮状态
            PropertyChanged += OnPropertyChanged;
        }

        private void LoadConnectionGroups()
        {
            var groups = _connectionService.GetConnectionGroups();
            ConnectionGroups.Clear();
            foreach (var group in groups)
            {
                ConnectionGroups.Add(group);
            }
        }

        private void TestConnectionAsync()
        {
            IsTestingConnection = true;
            TestConnectionResult = "正在测试连接...";

            try
            {
                // 使用当前配置测试连接
                var result = _connectionService.TestConnection(ConnectionConfig);

                if (result)
                {
                    TestConnectionResult = "连接测试成功!";
                    MessageBox.Show("连接测试成功!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    TestConnectionResult = "连接测试失败!";
                    MessageBox.Show("连接测试失败! 请检查您的连接配置。", "失败", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                TestConnectionResult = $"测试连接时发生错误: {ex.Message}";
                MessageBox.Show($"测试连接时发生错误: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsTestingConnection = false;
            }
        }

        private bool CanSaveConnection()
        {
            return !string.IsNullOrEmpty(ConnectionConfig.Name) &&
                   !string.IsNullOrEmpty(ConnectionConfig.Host) &&
                   ConnectionConfig.Port > 0;
        }

        private void SaveConnection()
        {
            try
            {
                // 设置连接分组
                if (!string.IsNullOrEmpty(SelectedGroup))
                {
                    ConnectionConfig.Group = SelectedGroup;
                }
                else
                {
                    ConnectionConfig.Group = "默认";
                }

                // 保存连接配置
                _connectionService.SaveConnection(ConnectionConfig);

                // 尝试连接
                if (_connectionService.Connect(ConnectionConfig))
                {
                    MessageBox.Show("连接已保存并成功连接!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    CloseAction?.Invoke(true);
                }
                else
                {
                    MessageBox.Show("连接已保存，但连接失败。请检查您的配置。", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    CloseAction?.Invoke(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存连接时发生错误: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public Action<bool>? CloseAction { get; set; }

        private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // 当连接配置变化时，更新保存按钮状态
            if (e.PropertyName == nameof(ConnectionConfig) ||
                e.PropertyName == nameof(ConnectionConfig.Name) ||
                e.PropertyName == nameof(ConnectionConfig.Host) ||
                e.PropertyName == nameof(ConnectionConfig.Port))
            {
                SaveConnectionCommand.RaiseCanExecuteChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}