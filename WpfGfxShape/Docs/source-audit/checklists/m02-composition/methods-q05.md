# M02-S2-Q05：裁剪栈原签名清单

[组复选框](checklist-001.md#q05) · [原队列 Q05](../../plans/m02-composition/queue-001.md#L16) · [物理清单 F008/F009](../../inventory/m02-composition/files-001.md#L20) · [执行规则](../rules.md) · [唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner：**M02 / C / Q05**。原文件前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。F008 `clipstack.cpp` 已读 1–130（EOF），F009 `clipstack.h` 已读 1–91（EOF）。revision/hash 未知，不绑定已发布二进制。展开阶段只登记；F008:M001–M005 与 F009:M001–M010 已全部静态审查。

## 原定义（15 个，15 静态 Reviewed，0 未审）

首次按各文件的物理定义顺序登记。签名勾选仅代表静态审查交付；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun。所有定义的本地预处理条件为 `default`（两文件无本地 `#if`、显式架构变体或生成方法宏；外部宏分支另列，不等于实际配置已证）。

### F008：5 个 `CBaseClipStack` 类外定义

<a id="f008-m001"></a>

- [x] **M02-F008-M001** `VOID CBaseClipStack::Clear()` — F008:24–28；配对声明 F009:23；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F008-M001.md)。
<a id="f008-m002"></a>

- [x] **M02-F008-M002** `HRESULT CBaseClipStack::Push(__in_ecount(1) const MilRectF &rcClip)` — F008:46–64；配对声明 F009:30–32；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F008-M002.md)。
<a id="f008-m003"></a>

- [x] **M02-F008-M003** `HRESULT CBaseClipStack::PushExact(__in_ecount(1) const MilRectF &rcClip)` — F008:77–83；配对声明 F009:33–35；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F008-M003.md)。
<a id="f008-m004"></a>

- [x] **M02-F008-M004** `VOID CBaseClipStack::Pop()` — F008:96–100；配对声明 F009:20；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F008-M004.md)。
<a id="f008-m005"></a>

- [x] **M02-F008-M005** `void CBaseClipStack::Top(__out_ecount(1) CMilRectF *prcClip)` — F008:112–125；配对声明 F009:36；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F008-M005.md)。

### F009：10 个类内定义（4 + 3 + 3）

<a id="f009-m001"></a>

- [x] **M02-F009-M001** `virtual CBaseClipStack::~CBaseClipStack()` — F009:18，显式类内虚析构；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M001.md)。
<a id="f009-m002"></a>

- [x] **M02-F009-M002** `BOOL CBaseClipStack::IsEmpty() const` — F009:24；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M002.md)。
<a id="f009-m003"></a>

- [x] **M02-F009-M003** `VOID CBaseClipStack::Optimize()` — F009:25；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M003.md)。
<a id="f009-m004"></a>

- [x] **M02-F009-M004** `UINT CBaseClipStack::GetSize()` — F009:27；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M004.md)。
<a id="f009-m005"></a>

- [x] **M02-F009-M005** `HRESULT CGenericClipStack::Push(__in_ecount(1) const MilRectF &rcClip)` — F009:46–51；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M005.md)。
<a id="f009-m006"></a>

- [x] **M02-F009-M006** `HRESULT CGenericClipStack::PushExact(__in_ecount(1) const MilRectF &rcClip)` — F009:53–58；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M006.md)。
<a id="f009-m007"></a>

- [x] **M02-F009-M007** `void CGenericClipStack::Top(__out_ecount(1) CMilRectF *prcClip)` — F009:60–63；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M007.md)。
<a id="f009-m008"></a>

- [x] **M02-F009-M008** `template <typename CoordSpace> HRESULT CClipStack<CoordSpace>::Push(__in_ecount(1) const CRectF<CoordSpace> &rcClip)` — F009:67–68,71–76；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M008.md)。
<a id="f009-m009"></a>

- [x] **M02-F009-M009** `template <typename CoordSpace> HRESULT CClipStack<CoordSpace>::PushExact(__in_ecount(1) const CRectF<CoordSpace> &rcClip)` — F009:67–68,78–83；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M009.md)。
<a id="f009-m010"></a>

- [x] **M02-F009-M010** `template <typename CoordSpace> void CClipStack<CoordSpace>::Top(__out_ecount(1) CRectF<CoordSpace> *prcClip)` — F009:67–68,85–88；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[独立审查报告](../../reviews/m02-composition/M02-F009-M010.md)。

F009 五条基类声明只反链 F008，不另计。两个派生类型各自有 3 个显式转发体，按定义单计，不与基类合并；继承来的成员、模板实例化、头的包含者、编译器隐式特殊成员不另编号。两文件无本地自由函数、显式构造/运算符、匿名体、宏生成定义或显式模板特化。`m_clipStack` 是成员声明，不是方法。

## 条件与支持账（已登记，未验收）

| 来源与读取位置 | 生产/消费、适用条件及待证 |
|---|---|
| F008:14；`precomp.hpp`:87；`uce.h`:61；`precomp.cpp`:6；`uce.vcxproj`:33–60,98 | [构建与 PCH 包含链支持短账](#build-include-support)已全文回读。项目文本列 F008，默认 `Use`，`precomp.cpp` 单项 `Create`，源链经 `precomp.hpp`、`uce.h` 到 F009；实际 Win32/x64 配置、PCH/预处理及 ABI 待证。外部支持文件不加入 Q05 分母。 |
| F009:15–39,43–64,67–89；`core/common/WatermarkStack.h`:15–113 | 外部 `CWatermarkStack` 由 F009:39 以 `CMilRectF, 8, 2, 8` 消费（最小容量、增长因子、修剪周期）；`WatermarkStack.h:111` 引其 `.inl`。基类 / 非坐标包装 / 坐标类型模板三层按物理定义计。成员析构与缓冲所有权已作 [F009:M001 窄批核读](../../reviews/m02-composition/M02-F009-M001.md)；[F009:M003](../../reviews/m02-composition/M02-F009-M003.md) 已核空栈修剪与分配失败保留旧缓冲的静态路径；[F008:M002](../../reviews/m02-composition/M02-F008-M002.md) 已核增长失败 HRESULT 在提交前返回；[成员、计量与堆静态补证](#member-meter-heap-support)已核直接堆包装及 `MtExtern`/`MtDefine` 文本配对；实际计量/堆绑定及寿命、目标诊断、故障触发及布局待证。 |
| F008:46–64,77–83,96–125；F009:30–36,71–88 | F008 用 `CMilRectF::Intersect` 及 `sc_rcInfinite`，模板包装消费 `CRectF<CoordSpace>`。[F008 原生矩形合同静态补证](#rectangle-contract-support)已核交集就地更新、空结果调用 `SetEmpty()` 并仍尝试入栈，以及空栈 `Top` 赋有限极值哨兵；实际目标边界、类型/ABI、失败与调用方状态恢复仍待证。 |
| `shared/inc/AvalonDebugP.h`:402–422,491–540,675–799；`shared/util/UtilLib/instrumentationapi.h`:178–211,242–243,304–313,434–441,507–515,707 | F008:99,123 的 [`Verify` 静态补证](#verify-diagnostic-support)已交付：分析假设、求值无断言、求值并在假值时转 `AssertW`（在 `FREASSERT` 的头内定义条件下）。F008:60,63,82 的 [HRESULT 宏静态补证](#hresult-macro-support)已交付：`THR` 单次求值，按直接条件直通或转跟踪；`IFC` 经 `THR` 赋值，仅失败检查后跳 `Cleanup`；`RRETURN` 检查后返回暂存值。Win32/x64 实际宏、配置诊断及副作用分别待证。均为外部宏消费，不生成 Q05 定义。 |

## C6 候选近邻与待证

仅转引[已登记 C6](../../plans/m02-composition/mapping.md#实际候选入口)：候选根 `WpfGfxShape/Code/WpfGfxShape/` 下的 `Core/GeneratedVisualRenderer.cs`、`Core/GeneratedDrawingInstructions.cs`、`Core/GeneratedRenderDataVisual3DResources.cs`。前两者为已登记绘制/指令入口，第三者为已登记 3D 路径近邻；F009:M001 已定位指令生成、调用局部托管状态栈与 3D 资源释放的边界，见[报告](../../reviews/m02-composition/M02-F009-M001.md)；F008:M001 仅定位到 `CaptureInstructions` 每次新建局部栈并从传入裁剪初始化，未证明与帧末显式清空及存储保留等价；帧结束/失败出口、后续调用初态及存储复用仍待逐路径对照，见 [Clear 报告](../../reviews/m02-composition/M02-F008-M001.md)。F009:M003 在 `CaptureInstructions` 局部状态栈路径未定位跨调用容量修剪及失败保留旧缓冲的对应边；[验收待证](../../reviews/m02-composition/M02-F009-M003.md)包括实际帧末/失败出口、状态所有者及跨帧复用。未建立逐方法绑定，没有新增 CandidateOnly，不判 Unmapped 或 NotImplemented。

查询合批仅定位 C6 的混合状态栈及独立 `currentClip`，不将取状态失败视为裁剪栈判空，也不将混合状态计数视为裁剪深度。见 [IsEmpty](../../reviews/m02-composition/M02-F009-M002.md) 与 [GetSize](../../reviews/m02-composition/M02-F009-M004.md)。

<a id="pending-evidence"></a>

- [ ] **支持最终处置（owner M02/C/Q05）**：[构建与 PCH 包含链静态补证](#build-include-support)已交付，不等于实际目标配置/PCH 已证。[F009 成员、计量与堆静态补证](#member-meter-heap-support)已交付，不等于实际计量/堆绑定、初始化/关闭、故障触发及双架构布局已证。[F008 原生矩形合同静态补证](#rectangle-contract-support)已交付，实际目标数值/断言行为仍待证。[F008 `Verify` 宏诊断静态补证](#verify-diagnostic-support)及 [F008 `THR` / `IFC` / `RRETURN` 静态补证](#hresult-macro-support)均已交付；Win32/x64 实际生效分支、诊断配置与行为、故障 HRESULT 和副作用分别待证，正式支持待证不关闭。影响：构建可达性、状态/存储寿命、裁剪边界及失败后栈一致性。
- [ ] **候选映射验收（同 owner）**：获逐批授权后从 C6 核状态拥有者和裁剪消费边，区分无显式栈与缺行为；R4 为风险，Q25 仅依赖锚点，不打开 Q25。没有已确认缺陷或缺实现，不建空 review 或问题单。
- [ ] **查询验收待证（同 owner）**：[IsEmpty](../../reviews/m02-composition/M02-F009-M002.md) 沿目标预计算核脏区/边界的候选裁剪所有者及空/非空分流；[GetSize](../../reviews/m02-composition/M02-F009-M004.md) 核原目标 `DBG` / `NEVER` 配置、候选帧级裁剪深度及诊断消费者。未绑定实际配置或 ABI。

- [ ] **交集入栈验收待证（同 owner）**：[Push](../../reviews/m02-composition/M02-F008-M002.md) 核 C6 继承与空交集的表示及消费、实际分配失败的传播与调用方状态；原目标配置与故障行为未验证。

- [ ] **原值入栈验收待证（同 owner）**：[PushExact 有限映射取证](../../reviews/m02-composition/M02-Q05-F008-push-exact-mapping.md)已交付：原生中间目标边不与旧栈顶相交；C6 普通矩形取交集，效果输入另以新表面边界初始化。限定范围内未绑定同职责原值提交；目标绑定、增长失败传播及调用方状态仍待证。

- [ ] **裁剪出栈验收待证（同 owner）**：[Pop](../../reviews/m02-composition/M02-F008-M004.md) 的原生空栈边界不下溢、无 HRESULT；C6 通用状态栈下溢返回 `UceMalformedPacketHResult`。须定位双方配对调用与裁剪消费边，核前一层恢复、最后一层退出、错误出口及目标断言配置。

- [ ] **四条入栈转发验收待证（同 owner）**：见[逐签名报告](#push-forwarders-next)。核真实目标的类型/ABI 与调用绑定、交集边界和精确入栈后的裁剪消费，以及增长失败后绘制/预计算调用方的状态和清理；C6 矩形/遮罩仅是近邻，未证通用原值提交或缓存局部无限裁剪映射。

- [ ] **取栈顶验收待证（同 owner）**：[Top](../../reviews/m02-composition/M02-F008-M005.md) 核原版读顶输出与 C6 的同职责消费边，无裁剪、继承、零面积与遮罩路径的表示和效果，以及实际目标 `Verify`、失败输出和 ABI。当前裁剪值不是原生空栈哨兵的已证映射。两条转发见 [F009:M007](#f009-m007) 与 [F009:M010](#f009-m010)；通用调用方、实际模板实例、坐标域及 C6 消费绑定仍待证。

## 有限批顺序（生命周期 → push/pop → 失败恢复）

<a id="lifecycle-next"></a>

已交付 [F009:M001 虚析构](#f009-m001)；实际堆寿命、ABI 与候选映射仍待证。

<a id="clear-next"></a>

已交付 [F008:M001 `VOID CBaseClipStack::Clear()`](#f008-m001)；已确认只将逻辑深度置零并保留原存储；候选帧末映射及复用等价性仍待证。

<a id="optimize-next"></a>

已交付 [F009:M003 `VOID CBaseClipStack::Optimize()`](#f009-m003)：空栈前提、成员修剪/重分配及失败边、必要 C6 对照。实际配置、堆/诊断与候选容量处置仍待证。

<a id="queries-next"></a>

已交付 [F009:M002 `BOOL CBaseClipStack::IsEmpty() const`](#f009-m002) 与 [F009:M004 `UINT CBaseClipStack::GetSize()`](#f009-m004) 查询合批：只审逻辑深度查询及必要 C6 对照，两个独立签名各有报告，验收仍待证。

<a id="push-next"></a>

已交付 [F008:M002 `HRESULT CBaseClipStack::Push(__in_ecount(1) const MilRectF &rcClip)`](#f008-m002)：空交集仍提交，增长失败 HRESULT 保留旧逻辑状态。C6 空值消费及实际失败传播仍待证，见[独立报告](../../reviews/m02-composition/M02-F008-M002.md)。

<a id="push-exact-next"></a>

已交付 [F008:M003 `HRESULT CBaseClipStack::PushExact(__in_ecount(1) const MilRectF &rcClip)`](#f008-m003)：直接提交原矩形值，显式增长失败不改变既有栈。C6 原值提交与实际失败传播仍待证，见[独立报告](../../reviews/m02-composition/M02-F008-M003.md)。

<a id="pop-next"></a>

已交付 [F008:M004 `VOID CBaseClipStack::Pop()`](#f008-m004)：非空仅移除一层；空栈不下溢，诊断取决于配置。C6 状态恢复近邻与错误出口待映射，见[独立报告](../../reviews/m02-composition/M02-F008-M004.md)。

<a id="push-forwarders-next"></a>

已交付四条 Push/PushExact 转发：[F009:M005](#f009-m005)、[F009:M006](#f009-m006)、[F009:M008](#f009-m008)、[F009:M009](#f009-m009)。通用接口同类型借用，模板接口绑定公开基类子对象且不变换坐标；各自直接返回基类 HRESULT。报告已全文回读，目标 ABI、失败传播及 C6 绑定仍待证。

<a id="top-next"></a>

已交付 [F008:M005 `void CBaseClipStack::Top(__out_ecount(1) CMilRectF *prcClip)` 独占](#f008-m005)：空栈写无限哨兵，非空委托读顶且不传播 HRESULT；实际配置、失败输出、ABI 和 C6 消费映射待证。本批不含 F009:M007/M010 或 Q25。

<a id="top-forwarders-next"></a>

已交付 [F009:M007 通用 `Top`](#f009-m007) 和 [F009:M010 坐标类型 `Top`](#f009-m010)：前者直接传递同类型输出指针，后者传递 `CMilRectF` 基类子对象指针，不转换坐标；两者均由基类向调用方输出写入空栈无限哨兵。两份报告均已全文回读，实际 ABI、失败输出及 C6 消费仍待证；未重开 F008 或 Q25。

<a id="group-evidence-reconciliation"></a>

[组级静态交付与待证文档对账](../../reviews/m02-composition/M02-Q05-static-evidence-reconciliation.md)已交付：15 个签名和 15 份独立报告一一对应，支持与映射待证不关闭；本批无新增定义或 Reviewed。唯一续接见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="build-include-support"></a>

[构建与 PCH 包含链静态补证](../../reviews/m02-composition/M02-Q05-build-include-support.md)已落盘并全文回读；Win32/x64 实际项目项、PCH、包含解析和预处理分别待证。不增定义或 Reviewed，不关闭支持或映射验收。下一任务只见[唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="member-meter-heap-support"></a>

[F009 成员、计量与堆静态补证](../../reviews/m02-composition/M02-Q05-F009-member-meter-heap-support.md)已落盘并全文回读；仅证容量、直接堆包装与条件计量配对。实际目标计量/堆绑定、初始化/关闭顺序、故障触发及双架构布局仍待证。唯一续接见[权威动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="rectangle-contract-support"></a>

[F008 原生矩形合同静态补证](../../reviews/m02-composition/M02-Q05-F008-rectangle-contract-support.md)已落盘并全文回读；仅核 `CMilRectF::Intersect` 与 `sc_rcInfinite` 直接声明/定义及 F008 消费。数值边界、目标配置及映射不因此验收；不新增定义或 Reviewed。续接只见[权威动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="verify-diagnostic-support"></a>

[F008 `Verify` 宏诊断静态补证](../../reviews/m02-composition/M02-Q05-F008-verify-diagnostic-support.md)已落盘并全文回读；仅核 F008:99,123 与直接分支。实际原生目标配置和诊断仍待证，不作为托管候选验收，不增定义或 Reviewed。续接只见[权威动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="hresult-macro-support"></a>

[F008 `THR` / `IFC` / `RRETURN` 静态补证](../../reviews/m02-composition/M02-Q05-F008-hresult-macro-support.md)已落盘并全文回读；仅核 F008:60,63,82 与直接分支。实际目标预处理、诊断及故障传播分别待证；不验收托管映射，不增定义或 Reviewed。续接只见[权威动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

Q05 正式组门、C 子域、M02、全局正式门未勾。M02 全量方法分母 Unknown / MethodInventoryIncomplete。四格 NotRun，Stage3GlobalLocked。
