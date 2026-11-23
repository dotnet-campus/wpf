# M01 F08 独立短支持review

## 实读与有限事实

唯一串行实际全文读取src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/precomp.cpp1–6 EOF（F048）、precomp.hpp1–114 EOF（F049），不是借用cpp0推整组0。[唯一支持库存](../../inventory/m01-av/support-f08.md)逐项保留包含、四宏、声明及行范围，写后立即分两段全文回读。

cpp仅许可注释/空行及6行`#include <precomp.hpp>`，本地定义0有全文证据。hpp直接包含62条（16尖括号+46引号）；INITGUID、EC_COMPLETE、NOTIMPL_METHOD、OAFALSE四对象宏；唯一声明`void WINAPI DeleteMediaType(AM_MEDIA_TYPE *pmt);`，无体；本地类型/数据定义、独立具名体、显式inline/模板函数定义、条件分支均0，无guard/#pragma once。此为本地文本分类，不推外部实体/依赖0，不拟修复。

65行NOTIMPL_METHOD替换文本为`{ RIP("METHOD NOT IMPLEMENTED"); RRETURN(E_NOTIMPL); }`，确有可执行模板文本，不能笼统称hpp“无执行体”。宏模板物理定义归F049；限定core/av检索定位A07/F075、A08/F073、C06/F024、E01/F014使用，沿现有精确方法owner引用，不把既有宏实例重新计入F08。实际回读A07/A08 types、C06 methods-c06-007；E01仅检索既有库存定位且源搜索命中行截断，不宣称本轮验证全部实例总数/状态。新本地具名body0，没有可新增NotReviewed methodId；后续若发现遗漏/配置新实例，先精确NotReviewed再另领1–5方法有限批。

## 未决及下一证据

- [ ] INITGUID对包含实体/链接的影响、`crescent\wmpdll_i.c`实际内容/来源/生成与可执行性：Unknown / NeedsEvidence；下一取实际解析路径及对应owner证据，不把.c按后缀填0。
- [ ] SDK/搜索路径/宏重定义、RIP/RRETURN/DBG、ABI/架构、PCH创建/复用及实际编译链接配置：Unknown；下一限定配置证据，不扩所有include行为。
- [ ] DeleteMediaType定义/链接owner及消费者闭包：NeedsEvidence；限定WpfGfx检索仅见本声明及WmpClientSite.cpp355/363调用，不据此判缺实现，注释不是Streams.h定义证明。
- [ ] 候选逐项双向映射：NeedsEvidence；queue-f仅Core/Av目录粗入口，未读候选正文，CandidateOnly，Confirmed0。
- [ ] F08/M01/全部13模块第二阶段父验收：Unknown。

[真实支持分类框](../../checklists/m01-av/support-f08.md)仅记录有限分类，不是方法Reviewed或支持验收。不新增known/定义Reviewed；动态累计仅见[唯一review index](index.md)，完整分母Unknown / MethodInventoryIncomplete。F01–F08已有限分类，不代表M01完成或问题验收关闭；下一仅[覆盖对账R01：A01–A05五组](../../plans/m01-av/stage2-reconciliation.md)，本次未执行。全51组/85文件按4–8组小任务交付短账，声明支持、宏/生成/实际配置、候选双向缺口及F13 Opaque分别保留Pending，不自动重审方法或勾父门。

revision/hash/dirty Unknown；x86/x64/托管NotRun。无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价、不等价或缺实现。
