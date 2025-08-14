using KdbSharp;
using KdbManager.Services;
using System.Data;
using System.Linq;
using System.Windows;

namespace KdbManager.Services
{
    public class QueryExecutionService : IQueryExecutionService
    {
        private readonly IConnectionService _connectionService;

        public QueryExecutionService(IConnectionService connectionService)
        {
            _connectionService = connectionService;
        }

        public object ExecuteQuery(string query)
        {
            try
            {
                if (!_connectionService.IsConnected || _connectionService.CurrentConnection == null)
                {
                    throw new InvalidOperationException("未连接到数据库");
                }

                var connection = _connectionService as ConnectionService;
                if (connection == null)
                {
                    throw new InvalidOperationException("无效的连接服务");
                }

                // 使用反射获取内部的QConnection对象
                var connectionField = typeof(ConnectionService).GetField("_connection", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (connectionField == null)
                {
                    throw new InvalidOperationException("无法访问连接对象");
                }

                var qConnection = connectionField.GetValue(connection) as QConnection;
                if (qConnection == null || !qConnection.IsOpen)
                {
                    throw new InvalidOperationException("连接未打开");
                }

                // 执行查询
                var result = qConnection.Sync(query);
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询执行失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        public object ExecuteSelectedLine(string query, int lineNumber)
        {
            try
            {
                // 分割查询文本为行
                var lines = query.Split('\n');
                if (lineNumber < 0 || lineNumber >= lines.Length)
                {
                    throw new ArgumentOutOfRangeException(nameof(lineNumber), "行号超出范围");
                }

                // 获取选中行的文本
                var selectedLine = lines[lineNumber].Trim();
                if (string.IsNullOrEmpty(selectedLine))
                {
                    throw new ArgumentException("选中行为空");
                }

                // 执行选中行
                return ExecuteQuery(selectedLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"执行选中行失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        public DataTable? ConvertToDataTable(object result)
        {
            try
            {
                if (result == null)
                {
                    return null;
                }

                // 处理KTable类型
                if (result is KTable kTable)
                {
                    return kTable.ToDataTable();
                }

                // 处理KKeyedTable类型
                if (result is KKeyedTable kKeyedTable)
                {
                    return kKeyedTable.ToDataTable();
                }

                // 对于其他类型，我们可以创建一个简单的表来显示结果
                var dataTable = new DataTable("查询结果");
                dataTable.Columns.Add("结果");
                var row = dataTable.NewRow();
                row[0] = result.ToString();
                dataTable.Rows.Add(row);

                return dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"转换结果为DataTable失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }
    }
}