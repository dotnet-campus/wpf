# M01 F05 globals 有限支持分类review

## 真实范围

由queue-f核定F05=M01-F029 globals.cpp、M01-F030 globals.h；原路径前缀src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/，物理owner均M01，不转移M11/M12。串行全文读取cpp1–30 EOF、h1–48 EOF；仅支持/配置/声明定义分类，不领取方法行为审查。[唯一支持库存](../../inventory/m01-av/support-f05.md)逐项记录五常量；本地显式函数/方法定义0、函数声明0，常量不是方法known。外部包含和完整配置生成实体仍Unknown，不将本地0推广到全组依赖。

## 支持合同与条件边界

cpp21包含precomp.hpp（F08 owner），22为#pragma hdrstop；24先包含globals.h，26定义DECLARE_GLOBALS，27再次包含globals.h。h21条件为defined(DECLARE_GLOBALS)或未定义_COMPOUND_GLOBALS_H_，h22实际定义_COMMON_GLOBALS_H_；两名字不同，按原文登记，不替换、不据静态局部判确认缺陷。是否由PCH/上游定义门宏、实际重复包含结果及配置消费者均待证；本轮不展开F08。

h24–34在DECLARE_GLOBALS已定义时令EXTERN为空、EQ(x)为“= x”；否则为extern和空EQ。h36–40五项分别为gc_ticksPerSecond=10000*1000、gc_dwordAllFlags=DWORD_MAX、gc_invalidTimerTime=MAXLONGLONG、gc_milcoreName[]=L"milcore.dll"、gc_defaultAvalonVolume=50。它们是数据定义/声明合同，没有初始化/关闭/卸载函数体，不把queue-f风险顺序当作实际方法。h42–43清理EXTERN/EQ；本文件未#undef DECLARE_GLOBALS。类型/极值宏、编译链接及包含环境未求值，不推最终符号可见性或链接成功。

五数据文本唯一归F030的h36–40；F029为定义模式包含/实例化翻译单元，不能将相同五项计两次。AvDll及其他消费者本轮未追踪；相关方法沿原owner引用，不新增或重排known。

## 有限候选粗入口

queue-f给出的SystemMediaModule.cs、IndependentMediaIdentity.cs仅为文件级候选入口，非逐项映射。本轮有限文本检索Core/Av的ticksPerSecond|milcore|Volume|Timer|10000000|50，再实际读取IndependentMediaIdentity.cs25–45，仅38行_targetVolume=0.5作为默认音量粗线索；百分比50与0.5的单位、转换及生效链未证明。其余搜索命中不当作已读取方法或审查报告，不继续候选调查。五常量、PCH/门宏/编译链接及所有消费者映射均CandidateOnly / NeedsEvidence，Confirmed0；不因未定位同名而推缺实现。

## 结论与门

有限支持分类已完成，真实[分类子框](../../checklists/m01-av/support-f05.md)与库存配套。新增定义known0/Reviewed0；M01保持Reviewed1026/known1026，F04保持2/2，完整分母Unknown / MethodInventoryIncomplete。数据库存不是可执行方法清单，也不是模块完整性证明。

- [ ] 实际PCH/宏/SDK/包含及编译链接配置闭包：Unknown。
- [ ] 五常量消费者、声明定义及候选双向映射验收：NeedsEvidence。
- [ ] F05/M01/全部13模块第二阶段父验收：Unknown。

原/候选revision/hash/dirty=Unknown；x86/x64/托管NotRun。Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复，不推等价、不等价或缺实现。无委派、终端脚本、运行、源码修改或artifacts整理。下一仅名F06 / M01-F033 internal.h，未领取其方法行为。
