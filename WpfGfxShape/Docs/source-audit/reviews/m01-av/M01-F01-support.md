# M01 F01 / F004 av.targets 支持合同静态记录

## 范围与分类

完整读取 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/av.targets` 1–29（EOF）。物理scope owner=M01-F004；真实队列F01。文本为MSBuild Project/PropertyGroup/ItemDefinitionGroup/Target及任务调用，没有UsingTask/内联Code或C++/C#函数体。本地函数定义0仅限这29行，经全文分类确认；TraceWpp目标可启动外部程序，不是“没有可执行内容”。生成文件、工具及导入闭包的定义数Unknown，不增加known或定义Reviewed。

## 构建/生成/配置合同

| 项 | 已读文本证据 | 分类与未证边界 |
|---|---|---|
| F01-S01 入口 | 1行ToolsVersion=14.0、InitialTargets=TraceWpp、DefaultTargets=Build；18行BeforeTargets=Build | 注册构建任务而非方法；实际调度/导入顺序未执行，NeedsEvidence |
| F01-S02 输入与条件 | 4–6行输出目录=IntermediateOutputPath，扫描avtrace.h，Release才赋frewpp.ini；18行Inputs=@(ClCompile) | 输入项目项由消费者提供；配置文件/工具/扫描头未列入该Inputs文本，实际增量行为未验证，不判缺陷 |
| F01-S03 编译支持 | 9–16行对ClCompile继承并追加RUN_WPP，DebugInformationFormat=ProgramDatabase | 条件生效范围、实际编译参数/SDK及所有导入覆盖Unknown |
| F01-S04 producer/output | 18行Outputs变换至IntermediateOutputPath下%(FileName).tmh；19–27行MakeDir/Error/属性/Exec，TraceWpp接收ClCompile、scan、可选ini、WppConfigDir下rev1及odir | 仅记录生成命令合同，未执行；TraceWpp/WppConfigDir来源、版本和生成实体Unknown。19行条件原文IntermeidateOutputPath与Directories使用IntermediateOutputPath拼写不同，仅列待证，不修复/不确认缺陷 |
| F01-S05 consumer/owner | 限定src/Microsoft.DotNet.Wpf文本检索av.targets/TraceWpp/WppConfigDir命中本文件及av.vcxproj90导入 | F02为直接消费者待展开；avtrace.h归F04、frewpp.ini归F03；工具/SDK及跨M11/M12公共支持只引用其owner，不复制定义，不据有限搜索断言全局无其他消费者 |
| F01-S06 candidate | queue-f仅给Core/Av目录，生成配置对应NeedsEvidence | 未读候选，候选构建替代/宏语义对应Unknown，不能由托管实现缺同名文件推缺实现 |

## 处置

[独立支持框](../../checklists/m01-av/support-f01.md)。分类及有限文本合同记录完成；实际配置、生成内容、来源版本与producer-consumer闭包未验收。finding=NeedsEvidence，Confirmed新增0；无方法行为审查，不推等价、不等价或缺实现。原/候选revision/hash/dirty=Unknown。M01 Reviewed1024/known1024不变，完整分母Unknown / MethodInventoryIncomplete。

后继F02 / F005 av.vcxproj，串行只读项目合同。x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不修复；F01及所有父验收未勾。
