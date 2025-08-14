using System.Windows.Input;
using KdbManager;

namespace KdbManager.Models
{
    public class QueryTab
    {
        /// <summary>
        /// 标签标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 查询文本
        /// </summary>
        public string QueryText { get; set; } = string.Empty;

        /// <summary>
        /// 查询结果
        /// </summary>
        public object? QueryResult { get; set; }

        /// <summary>
        /// 关闭标签命令
        /// </summary>
        public ICommand CloseCommand { get; set; } = new RelayCommand<QueryTab>(_ => { });
    }
}