# C14 / M13 清单覆盖双向核对

[总入口](index.md) · [模块](m13-support/index.md) · [queue](../plans/m13-support/queue-001.md) · [inventory](../inventory/m13-support/files-001.md)

实际分段全文读取两份checklist（97/93行）、模块index、queue及59行inventory页。逐个核45个稳定任务ID、G键、确切单文件集合、Q归属、物理路径与三个缩进未勾子门；再从inventory每行完整路径反查唯一任务，不以总数相同代替双向证明。

## 实际逐组结果

以下数字逐项代表 `M13-S2-Gnnn ↔ Gnnn ↔ {M13-Fnnn}`，每项仅一文件、owner=M13；不是头源合并组。

| checklist | Q | 已逐个核对的G/F数字 | 组/文件 |
|---|---|---|---:|
| [001](m13-support/checklist-001.md) | Q01 | 004 | 1/1 |
| 001 | Q02 | 001/002/003/005/006/007/008/009/010/011/012/013/014/015/016/017 | 16/16 |
| 001 | Q03 | 018/019/020/021/022/023 | 6/6 |
| [002](m13-support/checklist-002.md) | Q01 | 026/040/041/042/043/044/045 | 7/7 |
| 002 | Q03 | 024/025/027/028/029/030/031/032/033/034/035/036/037/038/039 | 15/15 |

正向页001为G001–G023共23，页002为G024–G045共22；反向queue Q01=8、Q02=16、Q03=21，两两互斥且并集45。inventory F001–F045逐行各有且仅有一个同号G/稳定任务，无孤立路径、重组、漏组、重复fileId或错误Q归属。

## 物理路径及边界

- F001–F017为DbgXHelper递归17；F018–F041为WpfGfx/exts递归24；F042–F044根直属3；F045 core直属1；common直属0，不造空任务。
- DbgXHelper与exts的debug/precomp等同名文件按完整路径区分；core/common/**（含其exts）归M11，不是WpfGfx/exts。F022物理dbgxmain.cxx与项目大小写别名不重计。
- Debug36+Build8+Generated1=45。G021生成cmdstruct保留合同；G013来源、G023/G030/G031/G039未列Compile适用性继续待证。不因分类/项目缺列自动豁免或置零。

## 结论及限制

45组/45物理文件全部有唯一清单任务，缺漏/重复均0；45父框及135子框全未勾PendingExpansion。这里只完成清单覆盖，不代表完整方法展开、支持处置、映射审查或模块验收完成。NeedsEvidence登记不等于补证。

方法Unknown / MethodInventoryIncomplete；方法审查累计3、本次新增0，不执行M01-B004。Stage3=GlobalLocked；x86/x64/托管NotRun。仅审计文档核读与写入，无子委派、终端、脚本、运行或源码读改。
