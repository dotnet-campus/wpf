# M01 文件级队列 F：辅助/构建/边界

[总队列与统一前置门](queue.md)。13组、18文件；F01→F13；候选路径相对WpfGfxShape/Code/WpfGfxShape/。
全部Stage2Queued / GateClosed；非方法文件也保留唯一组，不造零方法或空review页。

| 组 | 唯一fileId及core/av/相对路径 | 文件级候选入口/映射状态 | 第二阶段拆分顺序/风险前置 |
|---|---|---|---|
| F01 | F004 av.targets | Core/Av目录；生成配置对应NeedsEvidence | 生成输入→tmh输出合同；关联M11/M12，不运行生成 |
| F02 | F005 av.vcxproj | Core/Av目录；项目配置对应NeedsEvidence | Include/架构/SDK→条件编译台账，不以项目项代物理清单 |
| F03 | F028 frewpp.ini | Core/Av目录；WPP候选对应NeedsEvidence | 配置→宏生成边界；生成实体数Unknown |
| F04 | F008 avtrace.cpp；F009 avtrace.h | Core/Av目录，独立trace候选未定位：NeedsEvidence | 声明/宏→定义→配置分支；关联F01/F03及外部宏owner |
| F05 | F029 globals.cpp；F030 globals.h | Core/Av/SystemMediaModule.cs、IndependentMediaIdentity.cs；NeedsEvidence | 全局初值→初始化→关闭/卸载；与AvDll声明去重 |
| F06 | F033 internal.h | Core/Av/VideoComposition.cs、IndependentMediaIdentity.cs；NeedsEvidence | 接口/自由函数声明分类→追定义owner；ABI及跨M10引用 |
| F07 | F003 av.h | Core/Av目录；聚合依赖对应NeedsEvidence | 已证本地定义0，复核包含归属；不复制外部定义 |
| F08 | F048 precomp.cpp；F049 precomp.hpp | Core/Av目录；预编译头配置对应NeedsEvidence | cpp本地定义0；hpp宏/声明仍待账，查外部定义及配置 |
| F09 | F064 UniqueList.cpp；F065 UniqueList.h | Core/Av/StateThread.cs、CompositionNotifier.cs；NeedsEvidence | 模板/容器边界→增删/遍历→释放；每类1–5方法，复杂单独 |
| F10 | F066 UniqueList.inl | 同F09；NeedsEvidence | inline/模板定义→F09去重；实例/条件分支证据 |
| F11 | F069 util.cpp；F070 util.h | Core/Av/SystemMediaModule.cs、SystemMediaSource.cs；NeedsEvidence | 自由函数/帮助类清单→逐类或1–5函数拆；错误/资源合同 |
| F12 | F071 util.inl | 同F11；NeedsEvidence | inline→F11去重；模板/条件分支待证 |
| F13 | F052 refdiagram.vsd | 无候选实现定位：NeedsEvidence | 引用图元数据分类；嵌入内容Unknown，不解析二进制冒充方法审查 |

数据子项单独保留，不将未解析内容推为可执行0。
原Build3/Data1已分类但不抹去合同；Generated/ThirdParty尚无已证排除。
未展开方法全部待第二阶段；宏定义owner与调用点实例按既有键规则去重；x86/x64=NotRun。
