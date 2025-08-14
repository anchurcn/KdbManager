using KdbManager.Models;
using System.Collections.Generic;

namespace KdbManager.Services
{
    public interface IDatabaseObjectService
    {
        /// <summary>
        /// 获取数据库对象列表
        /// </summary>
        /// <returns>数据库对象列表</returns>
        List<DatabaseObject> GetDatabaseObjects();

        /// <summary>
        /// 获取表对象的详细信息
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <returns>表对象详细信息</returns>
        TableDetails GetTableDetails(string tableName);

        /// <summary>
        /// 获取函数对象的详细信息
        /// </summary>
        /// <param name="functionName">函数名</param>
        /// <returns>函数对象详细信息</returns>
        FunctionDetails GetFunctionDetails(string functionName);

        /// <summary>
        /// 获取命名空间下的对象
        /// </summary>
        /// <param name="namespaceName">命名空间名</param>
        /// <returns>命名空间下的对象列表</returns>
        List<DatabaseObject> GetNamespaceObjects(string namespaceName);
    }
}