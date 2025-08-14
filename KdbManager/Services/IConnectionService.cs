using KdbManager.Models;
using System.ComponentModel;

namespace KdbManager.Services
{
    public interface IConnectionService
    {
        bool IsConnected { get; }
        ConnectionConfig? CurrentConnection { get; }

        event EventHandler<ConnectionStatusChangedEventArgs> ConnectionStatusChanged;

        bool Connect(ConnectionConfig config);
        bool Connect(string connectionString);
        void Disconnect();
        bool TestConnection(ConnectionConfig config);
        bool TestConnection(string connectionString);
        List<ConnectionConfig> LoadConnections();
        void SaveConnection(ConnectionConfig config);
        void DeleteConnection(string connectionName);
        List<string> GetConnectionGroups();
    }

    public class ConnectionStatusChangedEventArgs : EventArgs
    {
        public bool IsConnected { get; set; }
        public string? ConnectionName { get; set; }
    }
}