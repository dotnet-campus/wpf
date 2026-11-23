# R03/B07 S002：DBG/WPP 与生成/配置待证项分类对账

仅核既有文档：[展开队列 S002](../../plans/m01-av/b07-expansion-queue.md#L26)、[头声明对账页](../../inventory/m01-av/b07-header-closure.md#L46)、[类型页](../../inventory/m01-av/types-b07.md#L14)、[009 库存](../../inventory/m01-av/methods-b07-009.md#L90)与[真实支持框](../../checklists/m01-av/methods-b07-009.md#L68)。F080 `wmpstateengine.cpp`、F081 `WmpStateEngine.h` 同属 B07；定位均转记文档，非本次源码核读。

| 文档锚点 | 有限分类与去重 | 待证边界 |
|---|---|---|
| F081 h:27–39；F080 M037 `Run` cpp:1278–1290，[004 库存](../../inventory/m01-av/methods-b07-004.md#L24) | `DBG_CODE` 本地重定义与方法体内使用；只作诊断/配置支持，M037 不拆键 | 宏实际展开、生效条件与诊断行为 Unknown |
| F080 cpp:1329–1331，[E005-01 短账](reconciliation-r03-b07-e005-01.md#L22) | `#if DBG` 在既有 M038 构造初始化列表内，不是第二定义 | Debug/Release 和 x86/x64 实际求值、构建链接及生效实例 Unknown |
| F081 h:811–813；F080 cpp:25，[类型页](../../inventory/m01-av/types-b07.md#L49) | `DBG_ANALYSIS` 条件字段；`SEEK_GRANULARITY` 常量，两者均非方法 | 条件字段的实际布局/ABI及常量的完整消费边界 Unknown |
| F080 cpp:22–23，[类型页](../../inventory/m01-av/types-b07.md#L18)；[F01 生成合同](M01-F01-support.md#L9)、[F03 配置合同](M01-F03-support.md#L5) | `precomp.hpp` 与 `WmpStateEngine.tmh` 为包含/生成支持；仅交叉引用既有 `ClCompile` → `TraceWpp` → `*.tmh` 文本合同，不登记生成体或复制支持 owner | 实际 producer/consumer、生成内容和数目、PCH、SDK、工具版本及各配置输出 Unknown，不写 0 |
| [009 库存](../../inventory/m01-av/methods-b07-009.md#L94)、[头声明对账页](../../inventory/m01-av/b07-header-closure.md#L49) | `TRACEF`/`IFC`/`RRETURN` 为跟踪或控制流支持入口，不是新增独立定义；配置/生成/实例条目单列 | 宏语义、实际展开与消费者、配置/架构/实例闭包 Unknown；尾段观察不证明全局自由函数、局部类型或闭包为零 |

反查：以上条目均落入队列、类型页或库存的 S002 支持类别；相邻分类未并入。009 的 S002 行同时提及复制/赋值与 WMPPlayState 重载，仍沿[既有声明分类](reconciliation-r03-b07-e006-e008-e012.md#L25)处置，不补定义、不重复计数。F081 的 15 个本地宏实例仍只由 [S001](reconciliation-r03-b07-s001.md) 计一次；F082 引用不归 B07。S002 没有新定义键、专属方法报告或方法 Reviewed 框需要同步；这不表示未枚举的生成实体、变体或实例为空。009 的 S002 支持验收框保持未勾。

原→候选：仅有[文件级入口](../../plans/m01-av/queue-b.md#L16)，诊断语义、条件布局和相应配置的逐项映射仍待证。候选→原：候选独有诊断、配置及适配的反向归属未证。两向均 Pending / NeedsEvidence，[I017](../../issues/m01-av/M01-AV-I017.md)不关闭。若另行授权补证，先关联 B07 的实际 WPP 输入/输出与消费者，以及各架构/配置求值、宏展开、SDK/PCH/ABI 与编译链接证据；本轮不取证、不验收。

仅 S002 有限文档分类子门：独立片 +1；组、覆盖键、known、Reviewed、Confirmed、NotImplemented 均 +0。16/51 组（255 键）另加 B07 十二片 113 键（F080 九片 98、S001 15、头声明配对片 0、S002 0），合计 368 键；余 35 组含 B07，85 物理文件尚未全核。B07 Reviewed113/known113、M01 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。E012/支持闭包验收、B07 整组、R03、M01 和全 13 模块阶段二父门均未勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked。未读改源码，未构建、测试或执行，未用终端或脚本、未再次委派、未处理 artifacts。

唯一下一候选：**R03/B08 F082 四个 inline 的既有文档定义对账**；仅待监督者单独分派，从 [B08 队列](../../plans/m01-av/queue-b.md#L17)与 [F082 定义库存](../../inventory/m01-av/methods-b08-001.md)领取；与 B07 头声明去重，不自动开启 B08，也不开放 E012/支持闭包验收或 Balance/Rate。
