# M02-S2-Q05：组级静态交付与待证文档对账

[物理清单 F008/F009](../../inventory/m02-composition/files-001.md#L20) · [原队列 Q05](../../plans/m02-composition/queue-001.md#L16) · [组复选框](../../checklists/m02-composition/checklist-001.md#q05) · [签名清单](../../checklists/m02-composition/methods-q05.md) · [待证门](../../checklists/m02-composition/methods-q05.md#pending-evidence) · [唯一动态索引](../m01-av/index.md#stage2-evidence-blocker)

**范围。** 唯一 owner：M02/C/Q05。只对账既有文档及其证据记录，不重审方法、不核读源码正文、不打开 Q25。inventory 的 `core/uce/clipstack.cpp`（F008）和 `core/uce/clipstack.h`（F009）与 queue、组框的唯一 `Q05/C/{F008,F009}` 相合，候选键 C6、风险 R4；Q25 仅是依赖锚点。revision/hash Unknown，不绑定已发布二进制。

## 15 个原定义与 15 份真实审查报告

逐条核对签名、物理定义位置、条件、报告回链及正文证据。15/15 个独立签名均已静态 Reviewed、0 未审；F008 为 5 个类外定义，F009 为 4 个基类类内定义（含显式虚析构）和两组各 3 个显式转发体。F009 五条配对声明只回连 F008；成员声明、外部提供者、包含者、隐式成员和模板实例不另计。本地条件均为 `default`，不等于外部宏或目标配置已证。各报告中的历史批次累计保留；物理清单两行旧累计同步至 5/5、10/10。

| 签名及定义行 | 已回读的独立报告与静态事实 |
| --- | --- |
| [F008:M001](../../checklists/m02-composition/methods-q05.md#f008-m001) 24–28 | [Clear](M02-F008-M001.md)：只清深度、保留存储；已定位 `EndFrame` 先清空后修剪。 |
| [F008:M002](../../checklists/m02-composition/methods-q05.md#f008-m002) 46–64 | [Push](M02-F008-M002.md)：空交集仍尝试提交；显式增长失败先于提交，保留旧栈。 |
| [F008:M003](../../checklists/m02-composition/methods-q05.md#f008-m003) 77–83 | [PushExact](M02-F008-M003.md)：不取交集，提交原矩形值；失败 HRESULT 向上传递。 |
| [F008:M004](../../checklists/m02-composition/methods-q05.md#f008-m004) 96–100 | [Pop](M02-F008-M004.md)：非空去一层，空栈不下溢；无 HRESULT，诊断条件另计。 |
| [F008:M005](../../checklists/m02-composition/methods-q05.md#f008-m005) 112–125 | [Top](M02-F008-M005.md)：空时写无限哨兵，非空委托读顶，不传播 HRESULT、不补写失败输出。 |
| [F009:M001](../../checklists/m02-composition/methods-q05.md#f009-m001) 18 | [虚析构](M02-F009-M001.md)：空体后仍析构按值成员，交进程堆包装释放缓冲，非逐元素析构。 |
| [F009:M002](../../checklists/m02-composition/methods-q05.md#f009-m002) 24 | [IsEmpty](M02-F009-M002.md)：按逻辑深度判空；原预计算脏区/边界有空与非空两条消费边。 |
| [F009:M003](../../checklists/m02-composition/methods-q05.md#f009-m003) 25 | [Optimize](M02-F009-M003.md)：空栈前提，按观测周期和阈值修剪；重分配失败保留旧缓冲。 |
| [F009:M004](../../checklists/m02-composition/methods-q05.md#f009-m004) 27 | [GetSize](M02-F009-M004.md)：返回逻辑深度；帧首捕获与帧末比较分别受 `DBG`、`NEVER` 约束。 |
| [F009:M005](../../checklists/m02-composition/methods-q05.md#f009-m005) 46–51 | [通用 Push](M02-F009-M005.md)：同类型借用、原样返回 HRESULT；原绘制调用失败跳过后续状态操作。 |
| [F009:M006](../../checklists/m02-composition/methods-q05.md#f009-m006) 53–58 | [通用 PushExact](M02-F009-M006.md)：同类型原值转发；可选状态入栈是调用方职责。 |
| [F009:M007](../../checklists/m02-composition/methods-q05.md#f009-m007) 60–63 | [通用 Top](M02-F009-M007.md)：同类型可写指针直传，基类写输出。 |
| [F009:M008](../../checklists/m02-composition/methods-q05.md#f009-m008) 67–68,71–76 | [坐标类型 Push](M02-F009-M008.md)：绑定基类子对象、不变换坐标；原 `PageInPixels` 预计算消费已定位。 |
| [F009:M009](../../checklists/m02-composition/methods-q05.md#f009-m009) 67–68,78–83 | [坐标类型 PushExact](M02-F009-M009.md)：缓存预计算传入无限矩形；失败返回不证明已回滚调用者前置状态。 |
| [F009:M010](../../checklists/m02-composition/methods-q05.md#f009-m010) 67–68,85–88 | [坐标类型 Top](M02-F009-M010.md)：写同一对象的 `CMilRectF` 基类子对象，不变换坐标，不证明 ABI。 |

## 支持与验收边界（均未正式处置）

| 支持项 | 已有静态证据 | 仍须取得的证据及影响 |
| --- | --- | --- |
| 构建、包含与 PCH | `uce.vcxproj:48–63` 的项目文本列入 F008；F008:14 → `precomp.hpp:87` → `uce.h:61` → F009。 | 目标配置、条件/导入、PCH 和实际预处理未绑定；影响构建可达性及选中的诊断/失败路径。 |
| 成员、计量与堆 | F009:39 按值使用 `CWatermarkStack<CMilRectF, 8, 2, 8>`，`WatermarkStack.h:111` 引其 `.inl`。逐签名报告已记录清空、修剪、增长失败与缓冲释放；`MtExtern` 只是外部计量入口。 | 实际计量/堆绑定及初始化关闭顺序、分配失败触发、外层恢复与两架构布局未证；影响存储寿命和失败后状态。 |
| 矩形、坐标域与 ABI | `MILRect.h` 交集/空值路径、`Rect.h` 与 `MILRect.h` 的公开继承链、无限哨兵及模板转发均有位置证据；源码类型和尺寸断言不证明目标布局。 | 实际模板实例/调用绑定、坐标域、无限/继承/零面积/遮罩的消费、目标指针偏移与失败输出仍待证；影响裁剪边界。 |
| 宏、诊断与 HRESULT | `AvalonDebugP.h` 和 `instrumentationapi.h` 支持账记录 `Verify`、`THR`、`IFC`、`RRETURN` 分支；`Optimize` 报告另列 `MIL_THR`。`ANALYSIS` 不按运行时 `Verify` 求值解释。 | 实际宏值、报断言/跟踪、异常或故障时的返回/输出和调用方清理未证；外部宏不生成 Q05 定义。 |
| C6 候选及失败恢复 | [C6](../../plans/m02-composition/mapping.md#实际候选入口) 锚定绘制、指令及 3D 近邻。已读报告区分局部混合栈与继承的 `currentClip`、矩形交集与遮罩、C6 通用 Pop 错误出口与原生 `void`，不以近邻代替逐签名映射。 | 核实际帧末/错误出口、状态所有者及跨帧复用，原预计算脏区/边界与帧深度诊断消费、已有裁剪下的原值提交、配对恢复和读顶输出；混合栈、`null`、零面积和遮罩均不能代替原无限哨兵。 |

支持最终处置、候选映射、查询、交集入栈、原值入栈、出栈、四条入栈转发、取顶及两条取顶转发，均继续通过[签名清单待证门](../../checklists/m02-composition/methods-q05.md#pending-evidence)追踪；owner 均为 M02/C/Q05。不宣布静态取证穷尽，不增问题单或 CandidateOnly，不判等价、Unmapped、Confirmed 或 NotImplemented。

**父状态及续接。** 本批只交付组级文档对账；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence` 保持；Q05 正式组门、C 子域、M02 及全局正式门仍未勾。M02 已展开 4/51 组（82 已登记定义、82 静态 Reviewed），47 组 PendingExpansion；全量方法分母 Unknown / MethodInventoryIncomplete。Q06 局部待证不作前置；后续[构建与 PCH 包含链静态补证](M02-Q05-build-include-support.md)已独立交付，实际双架构生效待证。续接以[唯一动态索引](../m01-av/index.md#stage2-evidence-blocker)为准。

x86 Managed / x64 Managed / x86 Native / x64 Native 四格 **NotRun**，**Stage3GlobalLocked**。未使用终端、脚本、再委派，未改源码、未构建、未运行测试、未处理 artifacts。
