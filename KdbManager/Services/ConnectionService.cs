using KdbManager.Models;
using KdbSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace KdbManager.Services
{
    public class ConnectionService : IConnectionService
    {
        private QConnection? _connection;
        private const string ConnectionsFilePath = "connections.json";

        public event EventHandler<ConnectionStatusChangedEventArgs>? ConnectionStatusChanged;

        public bool IsConnected => _connection?.IsOpen ?? false;

        public ConnectionConfig? CurrentConnection { get; private set; }

        public bool Connect(ConnectionConfig config)
        {
            try
            {
                // 创建连接字符串
                string connectionString = BuildConnectionString(config);

                // 创建连接
                _connection = QConnection.Open(connectionString);

                if (_connection.IsOpen)
                {
                    CurrentConnection = config;
                    OnConnectionStatusChanged(true, config.Name);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public bool Connect(string connectionString)
        {
            try
            {
                // 创建连接
                _connection = QConnection.Open(connectionString);

                if (_connection.IsOpen)
                {
                    // 从连接字符串解析配置
                    CurrentConnection = ParseConnectionString(connectionString);
                    OnConnectionStatusChanged(true, CurrentConnection?.Name ?? "未命名连接");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public void Disconnect()
        {
            if (_connection != null && _connection.IsOpen)
            {
                _connection.Close();
                OnConnectionStatusChanged(false, CurrentConnection?.Name ?? string.Empty);
                CurrentConnection = null;
            }
        }

        public bool TestConnection(ConnectionConfig config)
        {
            try
            {
                string connectionString = BuildConnectionString(config);
                using (var tempConnection = QConnection.Open(connectionString))
                {
                    return tempConnection.IsOpen;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool TestConnection(string connectionString)
        {
            try
            {
                using (var tempConnection = QConnection.Open(connectionString))
                {
                    return tempConnection.IsOpen;
                }
            }
            catch
            {
                return false;
            }
        }

        public List<ConnectionConfig> LoadConnections()
        {
            if (!File.Exists(ConnectionsFilePath))
                return new List<ConnectionConfig>();

            try
            {
                string json = File.ReadAllText(ConnectionsFilePath);
                return JsonSerializer.Deserialize<List<ConnectionConfig>>(json) ?? new List<ConnectionConfig>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载连接配置失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return new List<ConnectionConfig>();
            }
        }

        public void SaveConnection(ConnectionConfig config)
        {
            try
            {
                var connections = LoadConnections();
                var existingConfig = connections.FirstOrDefault(c => c.Name == config.Name);

                if (existingConfig != null)
                {
                    // 更新现有配置
                    connections.Remove(existingConfig);
                }

                connections.Add(config);
                string json = JsonSerializer.Serialize(connections, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConnectionsFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存连接配置失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void DeleteConnection(string connectionName)
        {
            try
            {
                var connections = LoadConnections();
                var configToDelete = connections.FirstOrDefault(c => c.Name == connectionName);

                if (configToDelete != null)
                {
                    connections.Remove(configToDelete);
                    string json = JsonSerializer.Serialize(connections, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(ConnectionsFilePath, json);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除连接配置失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public List<string> GetConnectionGroups()
        {
            try
            {
                var connections = LoadConnections();
                // 获取所有不同的分组名称，并添加一个默认分组
                var groups = connections.Select(c => c.Group).Distinct().ToList();
                if (!groups.Contains("默认"))
                {
                    groups.Add("默认");
                }
                return groups;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"获取连接分组失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return new List<string> { "默认" };
            }
        }

        private string BuildConnectionString(ConnectionConfig config)
        {
            // 根据配置构建连接字符串
            if (!string.IsNullOrEmpty(config.ConnectionString))
            {
                return config.ConnectionString;
            }
            else
            {
                // 构建标准连接字符串格式
                string connectionString = $"{config.Host}:{config.Port}";
                
                if (!string.IsNullOrEmpty(config.Username))
                {
                    connectionString += $":{config.Username}";
                    
                    if (!string.IsNullOrEmpty(config.Password))
                    {
                        connectionString += $":{config.Password}";
                    }
                }
                
                return connectionString;
            }
        }

        private ConnectionConfig ParseConnectionString(string connectionString)
        {
            // 解析连接字符串
            var parts = connectionString.Split(':');
            var config = new ConnectionConfig
            {
                Name = "未命名连接",
                Host = parts.Length > 0 ? parts[0] : "",
                Port = parts.Length > 1 ? int.TryParse(parts[1], out int port) ? port : 5000 : 5000,
                Username = parts.Length > 2 ? parts[2] : "",
                Password = parts.Length > 3 ? parts[3] : "",
                ConnectionString = connectionString
            };
            return config;
        }

        private void OnConnectionStatusChanged(bool isConnected, string connectionName)
        {
            ConnectionStatusChanged?.Invoke(this, new ConnectionStatusChangedEventArgs
            {
                IsConnected = isConnected,
                ConnectionName = connectionName
            });
        }
    }
}