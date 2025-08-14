using System.Collections.ObjectModel;

namespace KdbManager.Models
{
    public enum DatabaseObjectType
    {
        Table,
        Function,
        Namespace,
        Dictionary,
        Unknown
    }

    public class DatabaseObject
    {
        /// <summary>
        /// 对象名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 对象类型
        /// </summary>
        public DatabaseObjectType Type { get; set; } = DatabaseObjectType.Unknown;

        /// <summary>
        /// 图标路径
        /// </summary>
        public string Icon { get; set; } = string.Empty;

        /// <summary>
        /// 子对象
        /// </summary>
        public ObservableCollection<DatabaseObject> Children { get; set; } = new();
    }
}