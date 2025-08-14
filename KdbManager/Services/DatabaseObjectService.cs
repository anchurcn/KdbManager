using KdbSharp;
using KdbManager.Models;
using KdbManager.Services;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;

namespace KdbManager.Services
{
    public class DatabaseObjectService : IDatabaseObjectService
    {
        private readonly IConnectionService _connectionService;

        public DatabaseObjectService(IConnectionService connectionService)
        {
            _connectionService = connectionService;
        }

        public List<DatabaseObject> GetDatabaseObjects()
        {
            var result = new List<DatabaseObject>();

            try
            {
                if (!_connectionService.IsConnected)
                {
                    return result;
                }

                var connection = _connectionService as ConnectionService;
                if (connection == null)
                {
                    return result;
                }

                // 使用反射获取内部的QConnection对象
                var connectionField = typeof(ConnectionService).GetField("_connection", BindingFlags.NonPublic | BindingFlags.Instance);
                if (connectionField == null)
                {
                    return result;
                }

                var qConnection = connectionField.GetValue(connection) as QConnection;
                if (qConnection == null || !qConnection.IsOpen)
                {
                    return result;
                }

                // 查询所有表
                var tables = qConnection.Sync<object[]>(".Q.tables[]");
                if (tables != null)
                {
                    foreach (var table in tables)
                    {
                        result.Add(new DatabaseObject
                        {
                            Name = table.ToString() ?? "",
                            Type = DatabaseObjectType.Table,
                            Icon = "/Icons/table.png"
                        });
                    }
                }

                // 查询所有函数
                var functions = qConnection.Sync<object[]>(".Q.functions[]");
                if (functions != null)
                {
                    foreach (var function in functions)
                    {
                        result.Add(new DatabaseObject
                        {
                            Name = function.ToString() ?? "",
                            Type = DatabaseObjectType.Function,
                            Icon = "/Icons/function.png"
                        });
                    }
                }

                // 查询所有命名空间
                var namespaces = qConnection.Sync<object[]>(".Q.namespaces[]");
                if (namespaces != null)
                {
                    foreach (var ns in namespaces)
                    {
                        var nsName = ns.ToString() ?? "";
                        if (!string.IsNullOrEmpty(nsName) && nsName != ".q")
                        {
                            result.Add(new DatabaseObject
                            {
                                Name = nsName,
                                Type = DatabaseObjectType.Namespace,
                                Icon = "/Icons/namespace.png",
                                Children = GetNamespaceObjects(nsName)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"获取数据库对象失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return result;
        }

        public TableDetails GetTableDetails(string tableName)
        {
            var details = new TableDetails { Name = tableName };

            try
            {
                if (!_connectionService.IsConnected)
                {
                    return details;
                }

                var connection = _connectionService as ConnectionService;
                if (connection == null)
                {
                    return details;
                }

                // 使用反射获取内部的QConnection对象
                var connectionField = typeof(ConnectionService).GetField("_connection", BindingFlags.NonPublic | BindingFlags.Instance);
                if (connectionField == null)
                {
                    return details;
                }

                var qConnection = connectionField.GetValue(connection) as QConnection;
                if (qConnection == null || !qConnection.IsOpen)
                {
                    return details;
                }

                // 获取表结构
                var tableStruct = qConnection.Sync<object[]>("meta `$\"" + tableName + "\"");
                if (tableStruct != null && tableStruct.Length > 0)
                {
                    // 解析表结构信息
                    // 这里需要根据KdbSharp的实际返回格式进行调整
                    // 假设返回的是列名和类型的列表
                    details.Columns = new List<ColumnInfo>();
                    // 实际项目中需要完善这里的解析逻辑
                }

                // 获取表行数
                var rowCount = qConnection.Sync<long>("count `$\"" + tableName + "\"");
                details.RowCount = rowCount;

                // 获取前10行样本数据
                var sampleData = qConnection.Sync<object>("select[10] from `$\"" + tableName + "\"");
                details.SampleData = ConvertToDataTable(sampleData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"获取表详情失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return details;
        }

        public FunctionDetails GetFunctionDetails(string functionName)
        {
            var details = new FunctionDetails { Name = functionName };

            try
            {
                if (!_connectionService.IsConnected)
                {
                    return details;
                }

                var connection = _connectionService as ConnectionService;
                if (connection == null)
                {
                    return details;
                }

                // 使用反射获取内部的QConnection对象
                var connectionField = typeof(ConnectionService).GetField("_connection", BindingFlags.NonPublic | BindingFlags.Instance);
                if (connectionField == null)
                {
                    return details;
                }

                var qConnection = connectionField.GetValue(connection) as QConnection;
                if (qConnection == null || !qConnection.IsOpen)
                {
                    return details;
                }

                // 获取函数定义
                var functionDef = qConnection.Sync<string>(".Q.s `$\"" + functionName + "\"");
                details.Definition = functionDef;

                // 获取函数参数
                // 这里需要根据KdbSharp的实际API进行调整
                // 实际项目中需要完善这里的逻辑
            }
            catch (Exception ex)
            {
                MessageBox.Show($"获取函数详情失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return details;
        }

        public List<DatabaseObject> GetNamespaceObjects(string namespaceName)
        {
            var result = new List<DatabaseObject>();

            try
            {
                if (!_connectionService.IsConnected)
                {
                    return result;
                }

                var connection = _connectionService as ConnectionService;
                if (connection == null)
                {
                    return result;
                }

                // 使用反射获取内部的QConnection对象
                var connectionField = typeof(ConnectionService).GetField("_connection", BindingFlags.NonPublic | BindingFlags.Instance);
                if (connectionField == null)
                {
                    return result;
                }

                var qConnection = connectionField.GetValue(connection) as QConnection;
                if (qConnection == null || !qConnection.IsOpen)
                {
                    return result;
                }

                // 查询命名空间下的对象
                var nsObjects = qConnection.Sync<object[]>(namespaceName + ".keys[]");
                if (nsObjects != null)
                {
                    foreach (var obj in nsObjects)
                    {
                        var objName = obj.ToString() ?? "";
                        // 这里需要判断对象类型，实际项目中需要完善
                        result.Add(new DatabaseObject
                        {
                            Name = objName,
                            Type = DatabaseObjectType.Unknown,
                            Icon = "/Icons/unknown.png"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"获取命名空间对象失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return result;
        }

        private DataTable? ConvertToDataTable(object result)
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

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}