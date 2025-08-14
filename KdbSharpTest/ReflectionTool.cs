using System;
using System.Reflection;
using System.IO;

namespace KdbSharpTest
{
    class ReflectionTool
    {
        static void Main(string[] args)
        {
            try
            {
                // 获取KdbSharp.dll的路径
                string nugetPackagePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".nuget\packages\kdbsharp\0.2.2\lib\net6.0\KdbSharp.dll");

                if (File.Exists(nugetPackagePath))
                {
                    Console.WriteLine($"加载程序集: {nugetPackagePath}");
                    Assembly assembly = Assembly.LoadFrom(nugetPackagePath);
                    Type[] types = assembly.GetTypes();
                    Console.WriteLine($"找到 {types.Length} 个类型: