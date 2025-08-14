using System.Data;

namespace KdbManager.Services
{
    public interface IQueryExecutionService
    {
        /// <summary>
        /// 执行Q语言查询
        /// </summary>
        /// <param name="query">Q语言查询语句</param>
        /// <returns>查询结果，可以是DataTable或其他类型</returns>
        object ExecuteQuery(string query);

        /// <summary>
        /// 执行选中的Q语言查询行
        /// </summary>
        /// <param name="query">完整的Q语言查询文本</param>
        /// <param name="lineNumber">选中的行号</param>
        /// <returns>查询结果</returns>
        object ExecuteSelectedLine(string query, int lineNumber);

        /// <summary>
        /// 将KDB+/Q结果转换为DataTable
        /// </summary>
        /// <param name="result">KDB+/Q查询结果</param>
        /// <returns>转换后的DataTable</returns>
        DataTable? ConvertToDataTable(object result);
    }
}