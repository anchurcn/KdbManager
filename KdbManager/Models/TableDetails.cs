using System.Collections.Generic;
using System.Data;

namespace KdbManager.Models
{
    public class ColumnInfo
    {
        /// <summary>
        /// 列名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 数据类型
        /// </summary>
        public string Type { get; set; } = string.Empty;
    }

    public class TableDetails
    {
        /// <summary>
        /// 表名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 列信息
        /// </summary>
        public List<ColumnInfo>? Columns { get; set; }

        /// <summary>
        /// 行数
        /// </summary>
        public long RowCount { get; set; } = 0;

        /// <summary>
        /// 样本数据
        /// </summary>
        public DataTable? SampleData { get; set; }
    }
}