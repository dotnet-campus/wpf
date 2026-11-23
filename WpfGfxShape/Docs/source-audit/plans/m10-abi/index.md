# M10 ABI 第一阶段文件级计划

R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；owner=M10。
范围core/api、core/dll、core/control、include，排除include/Generated与include/processed（M12）。
FileInventoryComplete：70物理文件、51唯一逻辑组、四个互斥物理域。
M10Ready / Stage1PlanReady；类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete。
全部NeedsEvidence / NotReviewed / GateClosed；finding=NoneRecorded不是无缺陷。
x86/x64=NotRun；ARM64范围NA非Passed；无方法语义审查或修复。

| 文档 | 文件/组或作用 |
|---|---|
| [清单001](../../inventory/m10-abi/files-001.md) | api 28/16、dll 8/7 |
| [清单002](../../inventory/m10-abi/files-002.md) | control 13/11、include直属21/17；另登记M12排除16文件 |
| [候选入口](mapping.md) | K0–K9实际入口与未知对应 |
| [风险依赖](dependencies.md) | P/O/L/R/X/C/G前置、跨owner合同 |
| [有限队列](queue-001.md) | A01–A16、D01–D07、C01–C11、I01–I17各一行 |

## 对账与限制

28+8+13+21=70；16+7+11+17=51；19双文件组+32单文件组=70。
NE56/B7/D2/E2/T1/S2；E来源仍NeedsEvidence，D2+S2为四份资源/schema。
四根86物理文件=70 M10+16 M12；目录4（control2/include2）。
Generated11、processed5仅边界登记，不计M10组或重复物理分母。
include/gencode.pl和两份.w按物理路径仍属M10；M12仅引用生成合同，不执行生成器。
配对不是方法去重；正式小批先补完整签名、定义、条件、调用者、宏/模板/内联及架构证据。
之后一类或1–5方法，复杂方法单独、大类续拆；全部阶段一与M13根对账前不开第二阶段。

## 承接回读记录

M11承接前全文回读已有两页清单、mapping、dependencies、queue-001，核对70文件/51组。
M09五份文档再次全文回读并补写收尾记录；总入口同步本索引和承接状态。
本索引补建后实际全文回读；不以未回读作为正常交付状态。
只使用文档/目录/文本取证，无子委派、终端、脚本、构建、测试、发布、运行、源码修改或artifacts整理。
revision/hash、候选dirty、官方二进制对应与运行身份Unknown，不能继承历史绿。

唯一后继为M11 foundation阶段一；本模块不启动第二阶段。
