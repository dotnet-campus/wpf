# M12 generation 第一阶段计划索引

状态：M12Ready / Stage1PlanReady（文件规划）；MethodInventoryIncomplete，类型/方法分母Unknown；NeedsEvidence / NotReviewed / GateClosed；x86/x64=NotRun。未完成语义审查。

## 范围与精确文件分母

原始根`src/Microsoft.DotNet.Wpf/src/WpfGfx`，仅递归codegen/**、tools/**、include/Generated/**、include/processed/**，按实际大小写；revision/hash Unknown。四次递归目录枚举上限500/500/200/200均未截断；codegen90、tools16、Generated11、processed5，共122物理文件、122唯一单文件组，16个内部子目录（11+5+0+0）。八个逻辑队列子域。

| 清单 | fileId/组 | 文件数 | Generated | Tool（含Generator） | Build | Data | NeedsEvidence |
|---|---|---:|---:|---:|---:|---:|---:|
| [001](../../inventory/m12-generation/files-001.md) | F001–F040 / G001–G040 | 40 | 0 | 31 | 0 | 0 | 9 |
| [002](../../inventory/m12-generation/files-002.md) | F041–F090 / G041–G090 | 50 | 1 | 9 | 4 | 10 | 26 |
| [003](../../inventory/m12-generation/files-003.md) | F091–F122 / G091–G122 | 32 | 15 | 9 | 3 | 2 | 3 |
| 合计 | 每文件唯一owner=M12/唯一G | 122 | 16 | 49 | 7 | 12 | 38 |

Tool49细分Generator31、CSP显式源6、脚本12；不是tools目录16的同义词，也不是可执行方法数。Generated16=模型输出1+include/Generated11+processed输出4。Data12含processed说明1；M10排除11+5=16完整接入F107–F122，不误报16个生成输出。NeedsEvidence38含已知辅助/模型/入口源35、测试源2及asmmeta1；未知文件的生成/第三方/手写身份未确认，已知角色数为下限。Handwritten/ThirdParty确认数均0，不声称不存在。

## 有限交付与顺序

- [文件子域队列](queue-001.md)：Q01–Q08覆盖G001–G122恰好一次；先配置/输入，再CSP/入口、模型/运行库、生成器，最后协议输出及跨owner消费者。大生成/数据按子域区间排程，不机械作实现方法。
- [候选入口](mapping.md)：实际GeneratedProtocol与资源协议结构/消费者文本位置；生成器/CSP对等工具、processed精确producer与版本链仍NeedsEvidence，不判NotImplemented。
- [依赖与风险](dependencies.md)：schema→generator→source/generated→consumer边界、版本、布局/错误/所有权、路径/输出寿命、跨M01/M02/M03/M08/M10/M11/M13。
- 正式第二阶段每批先完整方法清单，再一类或1–5方法，复杂方法单独、大类续拆；全部模块阶段一及M13全根对账前GateClosed。生成标记不等于零方法或合同可忽略。

## 证据与未完成项

已读工作流/ownership/模板、总README及module-index、M10 dependencies；源码必要片段：codegen/readme、extras/readme、mcg README及mcg.proj全文，三rsp全文，Generated/Elements.cs:1–22，csp README/csproj全文，processed README全文；Generated11生成标记文本命中。入口/Go/输出定位及候选结构仅限mapping所列命中；候选GeneratedProtocol.cs:1–30已读，其余未深读全部实现。说明中的输出列表不能替代实际物理枚举，根外输出不加分母。

未建立类型/方法全集、方法已审分子、全根总数、可复现性或语义等价；所有未知见mapping/dependencies的下一取证动作。本轮不执行生成器/工具，不改生产/测试源码，不运行构建/测试/发布，不整理artifacts，无子委派/终端/脚本执行。

交付验证：逐一回读本模块三页清单、queue、mapping、dependencies、index及总README/module-index，核数字、唯一组区间与链接；仅文档核对，不是语义审查。

下一唯一串行阶段一：M13 m13-support，枚举DbgXHelper/**、exts/**、原根/core/common直属文件与未归属隔离项并做全根去重对账。common直属仅WpfGfx/common；core/common/**含其exts属M11。对账未完成前全源物理总分母仍Unknown，不把前12模块和当全根总数。
