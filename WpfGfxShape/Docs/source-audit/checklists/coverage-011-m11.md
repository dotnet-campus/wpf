# C14 Partial：M11 组/fileId 双向覆盖核对

[总索引](index.md) · [模块索引](m11-foundation/index.md) · [规则](rules.md)

## 实读范围与核法

本次仅核M11文档：模块index 57行、plans/index 44行、queue-001 30行、inventory files-001/002/003共121/82/78行，以及全部十份checklist正文。未子委派，未使用终端/脚本或运行，未读取或修改源码，未开展方法审查。

逐个读取229个父任务及其三个缩进子门，核每个稳定ID `M11-S2-Gnnn` → 原组 `M11-Gnnn` → 正文实际fileId集合 `{M11-Fnnn}` → queue真实分区 → inventory确切路径；再从三页inventory每一实际fileId/路径反查唯一原组、稳定任务及页。同号关系来自inventory逐行归组规则和checklist实际配对，不以范围或总数相同代替证据。下表是逐项核后的压缩记录，数字均为原组后三位；每个数字对应的实际fileId单独核过，不合并h/cpp伴随文件。

证据入口：[queue](../plans/m11-foundation/queue-001.md)、[inventory001](../inventory/m11-foundation/files-001.md)、[002](../inventory/m11-foundation/files-002.md)、[003](../inventory/m11-foundation/files-003.md)。I表示inventory页号；区间仅压缩已核成员，不是推定覆盖。

## 按实际页的短证据表

| 实际组页 / 行数 | 已核组/fileId配对 | 实际queue分区成员（各成员均单文件） | I / 反查结果 |
|---|---|---|---|
| [001](m11-foundation/checklist-001.md) / 99 | G001–023各自配F001–023；23/23 | A1：008,011,012,013,014；A2：004,005,015,016,019,020；A3：001,002,003,006,007；A4：017,018,021,022；A5：009,010,023 | 001；23个fileId各回本页唯一任务 |
| [002](m11-foundation/checklist-002.md) / 98 | G024–046各自配F024–046；23/23 | A2：025,026,027,028,029,030,033；A4：031,032,034,035,036,037,038,039,040,041,042；A5：024,043,044,045,046 | 001；23个fileId各回本页唯一任务 |
| [003](m11-foundation/checklist-003.md) / 98 | G047–069各自配F047–069；23/23 | A1：047；A2：065,066；A5：048–064,067,068,069 | 001；23个fileId各回本页唯一任务 |
| [004](m11-foundation/checklist-004.md) / 98 | G070–092各自配F070–092；23/23 | A1：075,076,077,085；A2：073,074；A5：070,071,072,078,079,080,081,082,083,084,086,087,088,089,090,091,092 | 001；23个fileId各回本页唯一任务 |
| [005](m11-foundation/checklist-005.md) / 98 | G093–115各自配F093–115；23/23 | A1：095；A2：096,097；A5：093,094,098,099,100,101,102,103；B：104–112；C：113,114,115 | 001的11项+002的12项；跨页链接齐全，无重复 |
| [006](m11-foundation/checklist-006.md) / 98 | G116–138各自配F116–138；23/23 | C：116；D：117–138 | 002；23个fileId各回本页唯一任务 |
| [007](m11-foundation/checklist-007.md) / 98 | G139–161各自配F139–161；23/23 | D：139–161 | 002；23个fileId各回本页唯一任务 |
| [008](m11-foundation/checklist-008.md) / 98 | G162–184各自配F162–184；23/23 | D：162–169；E：170–184 | 002的8项+003的15项；跨页链接齐全，无重复 |
| [009](m11-foundation/checklist-009.md) / 98 | G185–207各自配F185–207；23/23 | E：185–207 | 003；23个fileId各回本页唯一任务 |
| [010](m11-foundation/checklist-010.md) / 94 | G208–229各自配F208–229；22/22 | E：208–229 | 003；22个fileId各回本页唯一任务 |

所有十页均小于约150行，九页23组、末页22组；229个独立父框、687个三个缩进子框均未勾。正文稳定ID、fileId、queue链接与分区逐项一致，无漏转、错配、额外项或重复任务。

## 分区、路径边界与反向唯一性

| queue分区 / 物理域 | 从实际页成员重算的组/文件 | inventory反向回连 |
|---|---|---|
| A1 core/common | 001页5+003页1+004页4+005页1=11/11 | 001；G014仅A1，不重复入A3/A5 |
| A2 core/common | 001页6+002页7+003页2+004页2+005页2=19/19 | 001；与A1/A3/A4/A5互斥 |
| A3 core/common | 001页5=5/5 | 001；001,002,003,006,007 |
| A4 core/common | 001页4+002页11=15/15 | 001；017,018,021,022,031,032,034–042 |
| A5 core/common | 001页3+002页5+003页20+004页17+005页8=53/53 | 001；逐行剩余成员核对，不以补集计数代替核读 |
| B core/regkeys | 005页9=9/9 | 002；F104–111为8份reg，F112为cmd，仅登记不执行 |
| C common/DynamicCall | 005页3+006页1=4/4 | 002；F113 DelayCall.cpp、114 DelayCall.h、115 DynamicCall.vcxproj、116 ModuleHandle.h |
| D common/shared | 006页22+007页23+008页8=53/53 | 002；F117 Arithmetic.h至169 Xmm.h；162 shared.vcxproj保留构建合同 |
| E shared | 008页15+009页23+010页22=60/60 | 003；F170 shared/inc/Always.h至229 shared/inc/W4Warn.h；Debug/Util不排除 |

A1–A5共103/103，对应inventory001全部103条实际路径；inventory002的B9+C4+D53共66条回连005/006/007/008；inventory003的60条回连008/009/010。逐文件反查共229个不同fileId，各一次、唯一owner M11、唯一单文件组、唯一稳定任务；遗漏0、重复0、额外0、排除0。五物理域103+9+4+53+60=229，九调度分区不是九个组。

F047=`core/common/exts/makefile`、F077=`core/common/exts/precomp.hpp`均留M11/A1，不与M13的根exts混淆。F075=`core/common/precomp.cpp`、F076=`core/common/precomp.hpp`与F147/F148的`common/shared/precomp.*`按完整路径区分。E域F181/182/183分别为ConUtil/DllUtil/ExeUtil的Data.cxx，F203/204分别为inc/UtilLib的Invariant.h，F216–221的三套precomp也逐路径保留，不因同名合并。构建9、数据8、工具1、NE211均纳入；分类不是方法或来源已证结论。

候选转录亦未升级：001页G015/016=C2、G021/022=C3；003页G055–062=C1；005页G096/097=C4，共14组NeedsEvidence样本，其余215组NE0，无已确认候选入口。本次不补搜候选、不推NotImplemented、不新增方法分母。

## 累计、锁与续接

本次M11新增覆盖核对229组/229文件；沿用M01–M10既有580组/960文件，累计 **M01–M11已核809组/1189文件**。C14仍Partial；剩余M12 122/122、M13 45/45，共167组/167文件及root全局双向核对未执行，不能提前勾C14。976组/1356文件仅为清单创建累计。

全部M11组PendingExpansion / NotReviewed，方法Unknown / MethodInventoryIncomplete；子域/模块/验收父框均不勾。本次方法审查新增0、累计3；I001 NeedsEvidence、Confirmed0。唯一另派审查续接仍M01-B004 / M01-F012-M004 RegisterResource，未执行。x86/x64/托管NotRun；**Stage3=GlobalLocked**，全部模块阶段二达门后仍须第三阶段独立授权。本报告不等于方法/支持审查或模块验收完成。
