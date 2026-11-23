# M02-S2-Q06：支持与待证文档对账

[物理清单 F010/F011](../../inventory/m02-composition/files-001.md#L22) · [原队列 Q06](../../plans/m02-composition/queue-001.md#L17) · [组门](../../checklists/m02-composition/checklist-001.md#q06) · [方法及待证](../../checklists/m02-composition/methods-q06.md#pending-evidence) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)

**范围。** 唯一 owner 为 M02/A/Q06。仅对账上述文档和下列四份既有报告；本轮不读源码、不重审方法、不扩组。revision/hash 仍 Unknown，不绑定二进制。

**覆盖与去重。** inventory 的 `cmdbatch.cpp`（F010）与 `cmdbatch.h`（F011）对应队列唯一 `Q06/A/{F010,F011}` 和同键组门。F010:M001–M005 共 5 个；F011:M001–M011 共 11 个（6 宏实例运算符 + 5 类内定义）。配对声明只回连 F010；纯虚声明和外部覆写不入本组分母；共享模板、包含者、计量注册初始化均不重计。16 个签名框均为既有静态 Reviewed、0 未审，无新增或重复定义键。C2/C3 及 CandidateOnly 条目仅作定位，不证明逐方法映射；Q03/Q42 为依赖，不扩审。

## 四项证据与取证入口（均未正式处置）

| 支持报告 | 已证的静态范围 | 可另派的静态取证 | 仍须目标配置、ABI 或行为证据 |
| --- | --- | --- | --- |
| [`SubmitBatch` 声明](M02-Q06-SubmitBatch-support.md) | F011:110–114 为纯虚声明；`serverchannel.cpp:102` 转发。已登记覆写中，连接把失败后的清理责任交给上下文；跨线程拒收仍可返回 `S_OK` 并删批，通知原因另传。 | 从报告的三条覆写交接边查静态消费/清理者和通知消费者；仅在有边界的 C2/C3 链中核候选责任，不把 `S_OK` 当作已排队或已执行。 | 两架构实际 ABI/虚表及覆写绑定；实际失败和接受分支的最终回收、通知可见性及候选行为。 |
| [构建与包含](M02-Q06-build-include-support.md) | F010:24 → `precomp.hpp:87` → `uce.h:30` → F011；`uce.vcxproj:61` 文本列入 F010，F011 不按包含次数重计。 | 以 `uce.vcxproj:61` 为入口核条件、导入和 PCH 设置来源；只记源文本能证明的范围。 | x86/x64 配置求值后的编译项、包含路径/PCH、实际预处理和宏值；布局见下项。 |
| [计量与堆](M02-Q06-meter-heap-support.md) | F010:26/F011:12 同 tag；`AvalonDebugP.h:192,214–218,229–235` 记录有宏时符号与注册、无宏时无符号且 `Mt` 为零；F011:41 消费计量与堆。 | 从 `MemUtils.h:240–244` 的 `g_pProcessHeap` 外部声明追定义、初始化与静态所有权；从计量分支追宏设置来源。 | 实际 `PERFMETER` 状态、堆指针绑定/初始化、计量与分配释放行为及候选绑定。 |
| [常量、类型与布局](M02-Q06-constants-types-layout-support.md) | F011:14 的 `0x1000` 是两处空批指针路径上的 `Create` 容量实参，不是对象大小；继承、枚举值、字段声明与组内访问有静态账。 | 以 F011:77–79,101–107 的字段、报告中的两处调用为起点，核外部写入、消费及候选数据流。 | 两架构基类/字段偏移、大小、对齐、填充、枚举宽度、句柄表示与候选 ABI；声明次序不能替代布局证据。 |

**结论。** 静态取证未宣告穷尽；正式支持处置和逐方法候选绑定维持 NeedsEvidence。定义、Reviewed、Confirmed、NotImplemented 净增均为 0。Q06 及 A、M02、全局正式门不勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。缺口仅约束各自验收，不是其他独立静态批的前置。本报告交付时仅准备 Q05/F008–F009 原定义展开；该展开现已[交付](../../checklists/m02-composition/methods-q05.md)，本报告不调度，见[唯一动态索引](../m01-av/index.md#stage2-evidence-blocker)。

x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。未使用终端、脚本或委派，未改源码、未构建或运行测试、未处理 artifacts。
