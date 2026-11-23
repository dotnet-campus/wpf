# M01 F02 / F005 av.vcxproj 支持合同静态记录

完整读取 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/av.vcxproj` 1–65、66–92（EOF）；唯一scope owner=M01-F005。全文为MSBuild项目项、属性和Import，没有函数体或内联任务定义，本地函数定义0仅限该文件；导入及编译输入的定义不归此重复计数。不是构建验收，无方法行为Reviewed。

| 支持项 | 完整文本分类与引用 | 待证边界 |
|---|---|---|
| F02-S01 配置 | 2行DefaultTargets=Build、ToolsVersion=15.0；3–28行Debug/Release分别列arm64、Win32、x64六组合 | 列出组合不证明均可构建；实际条件/默认配置Unknown |
| F02-S02 属性/SDK | 29–41行StaticLibrary、CLRSupport=false、VCProjectVersion15.0、TargetName av；33–35行导入VCTargetsPath下Cpp.Default.props、WpfCppProps、Cpp.props | 工具链、SDK版本、外部宏与属性最终取值Unknown；本文件无TFM/C#版本，不添加设置 |
| F02-S03 PCH/包含 | 42–54行默认Use precomp.hpp，include继承加本目录、WpfSharedDir/internal/multimedia/inc、IntermediateOutputPath；precomp.cpp单项Create | F08为PCH物理owner；共享头/SDK按其owner引用；实际include顺序和宏展开未验 |
| F02-S04 编译项 | 50–88行34个ClCompile（含precomp.cpp）；55–88依次milav、avtrace、mediabuffer、dxvamanagerwrapper、WmpClientSite、Wmp11ClientSite、WmpPlayer、WmpStateEngine、EvrPresenter、WmpEventHandler、StateThread、fakepp、avloader、globals、util、MediaEventProxy、EvrFilterWrapper、SampleQueue、PlayerState、DummyPlayer、WmpStateEngineProxy、hwmediabuffer、swmediabuffer、activate、eventproxy、SampleScheduler、MediaInstance、CompositionNotifier、ClockWrapper、PresenterWrapper、UniqueList、SharedState、UpdateState（均.cpp） | 已与files-001及既有85文件inventory/queue归属原则对照；项目Include不是完整物理文件清单，大小写保持项目原文，不重分owner或新造定义 |
| F02-S05 生成/消费者 | 90行Import av.targets、91行Cpp.targets；F01已全文记录ClCompile→tmh、RUN_WPP及ProgramDatabase | 本项目直接消费F01并提供编译输入；IntermediateOutputPath列include为生成头提供搜索位置，但实际生成和全部消费者未验；只记录不执行 |
| F02-S06 candidate | queue-f仅Core/Av目录级入口 | 未读取候选；对应构建配置/SDK/宏替代NeedsEvidence，不推缺实现 |

[独立框](../../checklists/m01-av/support-f02.md)。文本分类与有限支持合同完成；导入来源版本、配置求值、架构/SDK实测及候选双向映射Unknown / NeedsEvidence，父验收未勾。原/候选revision/hash/dirty=Unknown；Confirmed新增0。M01 Reviewed1024/known1024不变，完整分母Unknown / MethodInventoryIncomplete；不推等价、不等价或缺实现。

下一F03 / F028 frewpp.ini，只读配置。x86/x64/托管NotRun，无委派、终端脚本、target执行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权前不修复。
