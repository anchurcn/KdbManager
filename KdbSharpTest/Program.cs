using System;
using KdbSharp;

namespace KdbSharpTest
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // 尝试使用QConnection类型
                Console.WriteLine("尝试创建QConnection对象...");
                // 注意：这里只是尝试创建对象，并不需要实际连接到服务器
                // 我们的目标是检查QConnection类型是否存在
                var connection = QConnection.Open("localhost:5000");
                Console.WriteLine("QConnection对象创建成功！");
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"错误: {ex.Message}");
                // 如果是连接错误，这可能意味着类型存在但无法连接到服务器
                // 如果是类型不存在错误，这将确认我们的问题
            }
        }
    }
}
