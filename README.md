# Kdb Manager

Kdb Manager 是一个基于 WPF 和 .NET 9.0 的 KDB+/Q 数据库管理工具，采用 MVVM 模式设计，提供连接管理、数据库对象浏览、Q 语言查询与执行等功能。

## 技术栈
- WPF
- .NET 9.0
- KdbSharp
- MVVM Toolkit
- Newtonsoft.Json
- Microsoft.Extensions.DependencyInjection

## 项目结构
```
KdbManager/
├── KdbManager.sln                   # 解决方案文件
├── KdbManager/                      # 主项目
│   ├── KdbManager.csproj            # 项目文件
│   ├── App.xaml                     # 应用程序入口
│   ├── App.xaml.cs                  # 应用程序代码
│   ├── Views/                       # 视图层
│   │   ├── MainWindow.xaml          # 主窗口
│   │   └── MainWindow.xaml.cs       # 主窗口代码
│   ├── ViewModels/                  # 视图模型层
│   │   └── MainWindowViewModel.cs   # 主窗口视图模型
│   ├── Models/                      # 模型层
│   │   ├── ConnectionConfig.cs      # 连接配置
│   │   ├── DatabaseObject.cs        # 数据库对象
│   │   ├── FunctionDetails.cs       # 函数详情
│   │   ├── QueryTab.cs              # 查询标签
│   │   └── TableDetails.cs          # 表详情
│   ├── Services/                    # 服务层
│   │   ├── IConnectionService.cs    # 连接服务接口
│   │   ├── ConnectionService.cs     # 连接服务实现
│   │   ├── IDatabaseObjectService.cs# 数据库对象服务接口
│   │   ├── DatabaseObjectService.cs # 数据库对象服务实现
│   │   ├── IQueryExecutionService.cs# 查询执行服务接口
│   │   └── QueryExecutionService.cs # 查询执行服务实现
│   └── Themes/                      # 主题样式
│       └── Styles.xaml              # 全局样式
└── README.md                        # 项目说明
```

## 功能特点
1. **连接管理**：配置、测试、保存和管理KDB+/Q连接
2. **数据库对象浏览**：以树状结构查看KDB+/Q中的表、函数、命名空间等对象
3. **Q语言查询**：提供语法高亮的查询编辑器，支持多标签编辑和代码片段管理
4. **结果展示**：以表格形式展示查询结果，支持不同类型数据的可视化

## 使用说明
1. 运行应用程序
2. 在连接面板中配置KDB+/Q服务器连接
3. 连接成功后，浏览数据库对象
4. 在查询编辑器中编写和执行Q语言查询
5. 查看查询结果

## 下一步工作
1. 完善连接对话框和连接管理功能
2. 实现查询编辑器的语法高亮和智能提示
3. 增强数据库对象浏览器的功能
4. 实现代码片段管理功能
5. 优化用户界面和用户体验