# C14 Partial：M07 组/fileId 双向覆盖核对

[总索引](index.md) · [M06本轮记录](coverage-006-m06.md) · [规则](rules.md)

## 范围与读取证据

先实际写入并全文回读M06报告111行（1–48、49–97、98–111），再处理M07。唯一串行，无子委派、终端/脚本或运行，未读取或修改源码。实际完整读取[模块索引](m07-text/index.md)1–31行、[清单001](m07-text/checklist-001.md)1–39行、原[queue-001](../plans/m07-text/queue-001.md)1–28行及[inventory files-001](../inventory/m07-text/files-001.md)1–40行；总索引及rules已在M06前完整读取。不以总数相等代替真实组键及逐fileId反查。

## 逐组双向证据

原组键对应唯一稳定任务M07-S2-原组键，fileId为M07原局部F键。下表清单、queue、inventory均为001页；每行“相等/唯一”表示任务→queue子域与确切集合相等，且每个inventory ID→唯一原组→稳定任务反查成立。

| 原组/任务后缀 | 域 | 确切fileId集合 | inventory物理路径（相对core/glyph/） | 正向/反向 |
|---|---|---|---|---|
| A-build | A | F007 | glyph.vcxproj | 相等/唯一 |
| A-pch | A | F012,F013 | precomp.cpp / precomp.h | 相等/唯一 |
| A-export | A | F006 | glyph.h | 相等/唯一 |
| S-storage | S | F008,F009 | glyphruncore.cpp / GlyphRunCore.h | 相等/唯一 |
| S-base | S | F003 | baseglyphrun.h | 相等/唯一 |
| T-painter | T | F001,F002 | baseglyphpainter.cpp / baseglyphpainter.h | 相等/唯一 |
| D-bitmap | D | F004,F005 | BitmapDbgIO.cpp / BitmapDbgIO.h | 相等/唯一 |
| D-perf | D | F010,F011 | perf.cpp / perf.h | 相等/唯一 |

## 结果、差异与未展开边界

- 已核8组/13文件，5对+3单；A=3/4、S=2/3、T=1/2、D=2/4（组/文件）与索引、原queue及inventory逐行归属一致。重复任务/组0，遗漏/多余组0；重复/遗漏/多余fileId及错组均0。F001–F013各实际反查唯一，不靠总和判定覆盖。
- F003单头组S-base保留，不虚构.cpp或零方法；F008/F009的glyphruncore.cpp / GlyphRunCore.h大小写沿inventory。F004/F005保持BitmapDbgIO路径，不因项目历史小写记录另造物理文件；该大小写说明只沿用inventory证据，本轮未读项目源码。
- F006聚合头、F007构建、F012/F013 PCH均保留；跨模块include不转移owner，不重复被包含方法。D-bitmap的BITMAP_IO及D-perf的ENABLE_SIMPLE_PERF仅为原queue待核条件线索，不能当已证实现、无执行内容或调试排除证据。NE12/B1为既有分类，来源及支持处置未证。
- 全部8组/13文件仍未展开，8父框及24子框均未勾；PendingExpansion / NotReviewed、mapping=NeedsEvidence、finding=NoneRecorded（非无缺陷）。方法分母Unknown / MethodInventoryIncomplete，方法/支持→review/issues链未完成，无新方法页或review；新增方法审查0，不勾模块/子域/验收父门。
- 本轮只核文档集合，未重新枚举物理目录或核源码/零方法合同。inventory末尾“全仓分母Unknown、待M13”是历史规划边界；当前root既有创建累计976组/1356文件不因此回退，也不由本报告升级成全局双向核对完成。历史阶段一后继或整类批措辞不作为当前授权。

沿用M01–M05既有288组/511文件，加M06 86/136、M07 8/13，本轮94组/149文件，累计M01–M07已核382组/660文件。其余M08–M13六模块594组/696文件及root全局双向核对未执行；C14保持Partial且未勾。两模块94组/149文件仍未展开，未完成方法/支持审查或模块验收。方法审查累计3、本轮新增0；M01-B004仍待串行另派，未执行；I001 NeedsEvidence、Confirmed0保持。Stage3=GlobalLocked，x86/x64/托管NotRun。实际写入并全文回读本报告后同步总索引，再全文分段回读总索引；不改其他文档或审查勾选。
