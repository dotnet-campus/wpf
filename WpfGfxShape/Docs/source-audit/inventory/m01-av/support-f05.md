# M01 F05 唯一支持库存

来源全文：src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/globals.cpp1–30 EOF（M01-F029）、globals.h1–48 EOF（M01-F030）；两物理owner均M01。下列数据文本归F030，F029 cpp24/26–27的双包含和DECLARE_GLOBALS定义模式只引用，不重复造数据或方法ID。

| 支持ID | 原始完整数据声明合同 | 原位置 | 数据文本owner / 模式 |
|---|---|---|---|
| M01-F030-S001 | `EXTERN const ULONG gc_ticksPerSecond EQ(10000 * 1000);` | h36 | F030；extern声明或定义初始化 |
| M01-F030-S002 | `EXTERN const DWORD gc_dwordAllFlags EQ(DWORD_MAX);` | h37 | F030；同上，宏值待配置证据 |
| M01-F030-S003 | `EXTERN const LONGLONG gc_invalidTimerTime EQ(MAXLONGLONG);` | h38 | F030；同上，宏值待配置证据 |
| M01-F030-S004 | `EXTERN const WCHAR gc_milcoreName[] EQ(L"milcore.dll");` | h39 | F030；同上，数组声明/初始化 |
| M01-F030-S005 | `EXTERN const long gc_defaultAvalonVolume EQ(50);` | h40 | F030；同上 |

条件h21–34：DECLARE_GLOBALS已定义时EXTERN空、EQ(x)为= x；否则extern/空EQ。h21测试_COMPOUND_GLOBALS_H_，h22定义_COMMON_GLOBALS_H_，拼写差异原样留证，实际包含结果Unknown；h42–43#undef EXTERN/EQ。cpp21–22的precomp.hpp/#pragma hdrstop属F08支持引用，不复制包含文件定义。

本地显式函数/方法定义0、函数声明0；五常量不计可执行known，不造空方法review或NotReviewed方法。外部包含、配置及生成实体数Unknown；完整分母Unknown / MethodInventoryIncomplete。新增known0/Reviewed0，唯一动态累计见[review index](../../reviews/m01-av/index.md)。

[独立支持review](../../reviews/m01-av/M01-F05-support.md) · [真实分类子框](../../checklists/m01-av/support-f05.md)。分类完成不等于配置/消费者/候选验收，候选CandidateOnly / NeedsEvidence，Confirmed0；父验收Unknown未勾。NotRun；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价或不等价。
