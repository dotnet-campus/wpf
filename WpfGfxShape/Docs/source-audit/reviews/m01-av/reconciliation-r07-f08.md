# R07/F08 有限既有文档对账：F048–F049 precomp

[队列](../../plans/m01-av/queue-f.md#L16)、[物理库存 F048–F049](../../inventory/m01-av/files-002.md#L12-L13)、[支持库存](../../inventory/m01-av/support-f08.md)、[独立报告](M01-F08-support.md)、[真实分类框](../../checklists/m01-av/support-f08.md)、[组父框](../../checklists/m01-av/checklist-003.md#L34)。唯一物理 owner 分别为 M01-F048 `precomp.cpp`（既有全文 1–6）和 M01-F049 `precomp.hpp`（既有全文 1–114）。F049 物理行与队列的“宏/声明待账”早于现有支持库存，记差异，不改原页或正式状态。

| 分类键 | 库存行范围与报告、真实 [x] 框对应 |
|---|---|
| F08-S01 | F048:1–6；第 6 行唯一 include，无本地体；纳入两文件实读及包含分类框，不以 cpp 的 0 推 hpp 为 0 |
| F08-S02、S04、S09 | F049:18 `INITGUID`、47 `EC_COMPLETE`、104 `OAFALSE`；对象宏，归宏分类框，实际影响待证 |
| F08-S03、S05、S07、S08 | F049:20–45、49–63、66–70、72–100/102，分别 12、15、5、30 条直接包含；纳入同一包含/宏分类框。S05 的 `.c` 包含保留内容、来源与生成实体 Unknown；其他组/模块只转引 owner |
| F08-S06 | F049:65 `NOTIMPL_METHOD` 是含 RIP/RRETURN 执行语句的宏模板，不是独立具名函数；同归宏分类框，并有独立执行文本/实例去重框 |
| F08-D01 | F049:106–112 `void WINAPI DeleteMediaType(AM_MEDIA_TYPE *pmt);`，仅声明，有独立真实框；既有有限证据仅见 WmpClientSite.cpp 355/363 两调用，不判缺实现 |

反查六个真实 [x]：两文档证据范围、S01–S09 分类、D01 声明、S06 去重、零独立体、候选处置/回读均有对应库存和报告。hpp 的 62 个直接包含（16 尖括号＋46 引号）不含 cpp 的单独入口；hpp 有四个对象宏、一个无体声明，独立具名体/显式 inline 或模板函数定义/类型及数据定义/条件分支皆 0，无本地 guard 或 `#pragma once`。模板物理归 F049；A07/F075、A08/F073、C06/F024、E01/F014 的实例归各使用文件/签名/条件原键，不重新核 E01 数量，也不将实例计入 F08。定义库存、专属方法报告、Reviewed 框差集为空限本地键与上述分类；不把隐式、外部或生成实体填 0。组 +1、物理 fileId +2、既有定义键 +0，known/Reviewed/Confirmed/NotImplemented 不变。

原→候选只有 Core/Av 目录粗入口（CandidateOnly / NeedsEvidence），候选→原未反查。下一最小正式证据为一组实际 PCH 创建/复用及包含解析记录，明确 `INITGUID`、`.c` 来源/实体、宏与 SDK/ABI/架构配置，再追 D01 的链接定义 owner/消费者与候选双向对应；当前均 Unknown / Pending / NeedsEvidence。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一仅 R07 汇总。
