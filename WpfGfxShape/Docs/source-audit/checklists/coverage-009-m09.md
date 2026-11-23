# C14 Partial：M09 组/fileId 双向覆盖核对

[总索引](index.md) · [模块索引](m09-targets/index.md) · [规则](rules.md)

## 范围与证据

本次实际读取模块索引、[清单001](m09-targets/checklist-001.md)、[原queue001](../plans/m09-targets/queue-001.md)及[inventory001](../inventory/m09-targets/files-001.md)，逐组核稳定任务ID、域与确切fileId集合。仅核文档，不子委派，不使用终端/脚本或运行，不读取或修改源码，不新增方法审查。

下表各行稳定任务均为 `M09-S2-原组键`，对应清单001、queue001、inventory001。逐行核清单→queue组键/域→inventory文件集合相等；反向核inventory每个fileId只属于该组，并回连唯一稳定任务。不是只比较总数；所有21行均集合相等、反查唯一，无遗漏、重复或额外文件。

## 逐组双向核对

| 稳定任务ID | 域 | 确切fileId集合 |
|---|---|---|
| M09-S2-T01 | B | T01a,T01b |
| M09-S2-T02 | B | T02a,T02b |
| M09-S2-T03 | A | T03a,T03b |
| M09-S2-T04 | L | T04a,T04b |
| M09-S2-T05 | G | T05a,T05b |
| M09-S2-T06 | A | T06 |
| M09-S2-T07 | A | T07 |
| M09-S2-M01 | D | M01a,M01b |
| M09-S2-M02 | D | M02a,M02b |
| M09-S2-M03 | I | M03a,M03b |
| M09-S2-M04 | A | M04 |
| M09-S2-M05 | A | M05 |
| M09-S2-M06 | G | M06 |
| M09-S2-M07 | G | M07 |
| M09-S2-M08 | G | M08 |
| M09-S2-M09 | G | M09 |
| M09-S2-M10 | G | M10 |
| M09-S2-M11 | I | M11a,M11b |
| M09-S2-M12 | I | M12a,M12b |
| M09-S2-M13 | I | M13a,M13b |
| M09-S2-M14 | A | M14a,M14b |

## 反向唯一性与边界

inventory的targets为T01–T07，7组12文件；meta为M01–M14，14组21文件。12双文件组与9单文件组共21组33文件，33个fileId各回连上表一行、一个queue组和一个清单任务。T/M只是本模块局部键，owner均M09；M10组不属于M10模块。

域A=6组8文件、B=2/4、L=1/2、G=6/7、D=2/4、I=4/8，合计21/33，与模块索引和queue一致。两个目录的precomp.cpp/precomp.hpp按完整路径区分，T04b的RTLayer.inl与M06–M10五个metaadjust头均独立保留，不因同名或扩展名合并/排除。项目T07/M05保留物理分母，不据此推零方法。

## 状态与续接

M09文档组/fileId覆盖已核21组/33文件；沿用M01–M08已核508/857，累计M01–M09为529组/890文件。C14仍Partial；下一仅核M10，M11–M13及root全局双向核对未执行。

全部组PendingExpansion，模块/子域/验收父框不勾；方法Unknown / MethodInventoryIncomplete，mapping=NeedsEvidence，review=NotReviewed。方法审查累计3、本次新增0；I001 NeedsEvidence、Confirmed0；唯一审查续接仍M01-B004，未执行。x86/x64/托管NotRun，Stage3=GlobalLocked，全部模块阶段二达门后仍须第三阶段独立授权。本报告不代表方法/支持审查或模块验收完成。
