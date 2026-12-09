# M08 H67 通用状态表的判重、读回与失效

<a id="h67-state-table-contract-review"></a>

[H67 组任务](checklist-003.md#h67-task) · [物理归属 H67a／H67b](../../inventory/m08-device/files-002.md#L58-L59) · [入包边界](h57-remainder-clusters.md#h67-state-table-contract-package) · [权威局部账](index.md#h67-state-table-contract-local) · [动态唯一入口](../../reviews/m01-av/index.md#m08-h67-state-table-contract-next)。只核普通设备本地缓存；不查询设备状态、不分析利用，也不展开设备调度或 COM 对象生命周期。

## 五个表入口：原定义与可观测合同

- [x] `bool CStateTable<StateType>::IsStateSet(DWORD, const StateType &) const` · [H67b 80–95](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L80-L95)。这是类内定义而非声明。条目先查已知位，为真才比较 `m_oValue ==` 请求值。未知即使残留相同值也是未命中；指针按地址比较，已知空指针可命中空请求。候选标量与深度槽有对应判重边，见 E1。
- [x] `HRESULT CStateTable<StateType>::GetState(DWORD, StateType *) const` · [声明 97–100](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L97-L100)／[H67b 304–333](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L304-L333)。未知经 `IFC(E_FAIL)` 走清理出口，不写输出；已知赋值并返回 `S_OK`。泛型条目只赋值；六个指针特化对非空结果额外 `AddRef` 一次，空值成功写空、不增引用。调用方接管新增引用；表本身不持有引用。候选标量 `out` 并不保留旧输出；指针增引用映射待证，见 E1。
- [x] `HRESULT CStateTable<StateType>::GetStateNoAddRef(DWORD, StateType *) const` · [声明 102–105](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L102-L105)／[H67b 346–375](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L346-L375)。未知同样 `E_FAIL` 且不写输出；已知直接赋值并返回 `S_OK`，不经增引用特化。指针结果是借用，不能据此延长对象寿命。候选只定位到深度槽的同用途判断，没有据此认定通用方法映射，见 E1。
- [x] `void CStateTable<StateType>::SetToUnknown(DWORD)` · [声明 107–109](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L107-L109)／[H67b 386–403](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L386-L403)。只清该槽已知位，不覆盖值、不改支持位、不调设备；重复失效结果相同，邻槽不变。候选裁剪失效并非直接清设备标量槽，见 E1。
- [x] `void CStateTable<StateType>::UpdateState(HRESULT, DWORD, const StateType &)` · [声明 117–121](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L117-L121)／[H67b 438–472](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L438-L472)。`SUCCEEDED`（含非零成功码）先标已知再赋请求值；失败仅清目标槽已知位、保留原存储，不回滚其他槽或设备。支持位不参与更新，注释说明默认强写也会到此。表入口返回 `void`，设备提交与失败 HRESULT 传播留给 H57；候选标量失败会同时清值，见 E1。

共同前置是已初始化表及有效槽号；两个读回还要求有效输出地址。四个判重／读回／显式失效入口有 `#if DBG` 的索引及支持位断言，`UpdateState` 只有索引断言；读回另有 `Assert(pStateValue)`。这些不是返回错误的发布态参数检查，也不证明设备支持、线程同步或引用存活。表体不获取锁。

## 直接支持与归属对账

- [H67b `CEntry` 143–207](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L143-L207)：`IsStateSet`、`IsEqual`、`IsKnown` 构成短路判重；`SetKnown`／`SetUnknown` 只变更标记；`SetValue`、泛型 `GetValue` 和 `GetValueNoAddRef` 只赋值。它们是嵌套类型的实际定义，不是外层入口的配对声明；在注册的五入口批中仅用作直接支持，不另勾或另派。
- `void CStateTable<T *>::CEntry::GetValue(T *&) const` 六个手写特化分别是 `IDirect3DBaseTexture9`（[488–500](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L488-L500)）、`IDirect3DVertexShader9`（[502–514](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L502-L514)）、`IDirect3DPixelShader9`（[516–528](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L516-L528)）、`IDirect3DIndexBuffer9`（[530–542](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L530-L542)）、`IDirect3DVertexBuffer9`（[544–556](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L544-L556)）、`IDirect3DSurface9`（[558–570](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L558-L570)）。六体均先写输出、非空才增引用；特化定义属于 H67b，随本片读回作为证据，不是六条额外的表入口，也不能与 H67a 实例化混记。
- [H67a 22–35](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.cpp#L22-L35) 为 PCH、计量定义、上述六种指针表的显式类实例化；没有另写本批方法体。[H57b 719–777](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L719-L777) 的标量、矩阵、向量及指针表成员是消费者，不按成员数、类型别名或目标展开倍增。四个头内配对声明只回挂各自定义，`#if DBG` 分支不另计，不造 methodId。[H02](checklist-001.md#h02-b12)／[H57 既有局部账](index.md#render-state-slot-cluster-local)的 H67 引用均是边证，不迁组、不重复结转。
- 只取必要生产直边：H57 的[标量写入](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L219-L245)命中才跳过，其余交[强写](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L579-L600)，共同出口更新并返回设备 HRESULT；[标量读回](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L546-L555)直接转表；[显式裁剪失效](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L942-L947)还另清矩形；[深度尺寸读端](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1058-L1085)区别未知（保守返回真）、已知空（假）和非空（比尺寸）。均只回链，不重审 H57。

<a id="h67-state-table-contract-pending"></a>

## 待证、差异影响与可判检查（未执行）

**E1 候选映射／差异（归属 H67；H57 只是消费边）。** 在 `WpfGfxShape/Code` 检索 `CStateTable`、`HwStateTable`、`GetStateNoAddRef`、`SetToUnknown` 未命中；再按行为定位并核读以下候选，属于局部映射线索，不是逐键等价或缺实现判定。

| 范围 | 静态差异或对应边 | 影响与待判条件 |
| --- | --- | --- |
| 标量读／写 | 候选 [Device 2626–2665](../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L2626-L2665)同样检查已知且同值，强写返回提交结果；但失败会把槽值置零，未知读回仍给 `out` 赋值，并返回 [`0x80004005`](../../../../Code/WpfGfxShape/Core/Direct3D9Factory.cs#L17)。原版保留槽内旧值且不写调用方输出。 | 只检查 HRESULT 的正常读端不能区分输出差异；若有失败后仍读 `out` 的消费者，值可不同。先核实际消费是否受成功守卫，再用非零旧值和预置输出对照失败后的 HRESULT、输出及下一次同值提交次数。 |
| 显式失效 | 候选 [Device 3707–3722](../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L3707-L3722)只转入 [`ScissorState.Invalidate`](../../../../Code/WpfGfxShape/Core/Direct3D9ScissorState.cs#L32-L36)，清私有标记／矩形，不直接清 Device 标量槽；候选 [开启提交](../../../../Code/WpfGfxShape/Core/Direct3D9ScissorState.cs#L59-L86)仍经标量判重。 | 若设备标量槽此前已知且同值，后续开启的标量提交有可能被跳过。先核生产路由和调用前置；比较失效前后该槽读回及同值重提计数，矩形提交与标量提交分开记录。 |
| 指针读回 | 候选 [Device 2460–2495](../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L2460-L2495)及[尺寸判断 2567–2577](../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L2567-L2577)对应深度槽的判重、更新和未知保守分支，未返回指针，不证明六个增引用读回有对应。 | 先定位真实读端和引用持有者；在有效对象存活期间区分已知空、已知非空、未知；对非空分别核 `GetState` 新增引用一次和 `GetStateNoAddRef` 不增引用，未知均不改输出。 |

**E2 配置／运行（归属 H67）。** [聚合头](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h#L17)与[源清单](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L117)仅证明源码接线；实际目标的 DBG/非 DBG、特化绑定、ABI、生产消费者及运行结果待证。绑定后应把成功（含非零成功码）、失败、显式失效三条路径隔离：成功后读回请求值，同值普通写不重提；失败或显式失效后读回 `E_FAIL`、输出保持、同值普通写重新提交，仅目标槽失效。诊断配置另核四条入口检查支持位、更新允许未标支持的默认强写；不把断言或局部缓存当设备观测。这里是静态差异及未来验收判据，不登记 `Confirmed` 或 `NotImplemented`，四格 `NotRun`。

<a id="h67-state-table-lifecycle-support-package"></a>

## 续包范围：H67 表槽存储生命周期与 DBG 支持位初始化／标记

**已交付。** [续包实证](methods-h67-state-table-lifecycle-support.md#h67-lifecycle-support-review)及[局部结转](index.md#h67-state-table-lifecycle-support-local)见各自记录。一包覆盖空表构造、分配并清标志、初始化失败与清理、最终释放，及 DBG 支持位从初始化到标记、被入口断言消费的整条合同。[H67b 构析／Init 218–292](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L218-L292)、[CEntry 数据／分配宏调用 143–207](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L143-L207)、[DBG SetSupported 405–425](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L405-L425)、[共享宏 229–235](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h#L229-L235)和 H67a 计量／实例化边合核；H57 已审初始化与默认状态只回链。此处保留原范围，不重复结转；DBG 薄入口和两个条目助手已随续包归簇，不单派。