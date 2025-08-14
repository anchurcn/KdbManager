using System.Collections.Generic;

namespace KdbManager.Models
{
    public class FunctionParameter
    {
        /// <summary>
        /// 参数名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 参数类型
        /// </summary>
        public string Type { get; set; } = string.Empty;
    }

    public class FunctionDetails
    {
        /// <summary>
        /// 函数名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 函数定义
        /// </summary>
        public string Definition { get; set; } = string.Empty;

        /// <summary>
        /// 参数列表
        /// </summary>
        public List<FunctionParameter>? Parameters { get; set; }

        /// <summary>
        /// 返回类型
        /// </summary>
        public string ReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 调用示例
        /// </summary>
        public string ExampleUsage { get; set; } = string.Empty;
    }
}