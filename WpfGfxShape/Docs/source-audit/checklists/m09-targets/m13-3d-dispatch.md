# M09／M13 — `CMetaRenderTarget` 3D 开始与结束派发

<a id="m13-3d-dispatch-evidence"></a>

唯一串行、有限原生静态审查。[原组](checklist-001.md#m13-task) · [原队列](../../plans/m09-targets/queue-001.md#L31) · [物理键](../../inventory/m09-targets/files-001.md#L43-L44)。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；M13a=`core/meta/metart.cpp`，M13b=`core/meta/metart.h`。只计 a454、a536 两个定义，配对声明及支持边不计。[生命周期](m13-meta-target-lifetime.md#m13-lifetime-evidence)、[启用槽](m13-enabled-slots.md#m13-enabled-slots-evidence)、[层派发](m13-layer-dispatch.md#m13-layer-dispatch-evidence)只回链。相邻 `Clear` 的裁剪和有效内容边界更新不是此配对合同，不同包；3D 绘制和槽状态修改不纳入。

### 逐键静态证据

- [x] `M13a:454` `HRESULT CMetaRenderTarget::Begin3D(MilRectF const &, MilAntiAliasMode::Enum, bool, FLOAT)`（a453–523 ↔ b119–124）：无启用槽返回初始 `S_OK`，不建迭代器。命中后把借用的输入边界重解释为 `CMilRectF`，将局部指针槽交给迭代器；裁剪、矩阵、上下文、位图均为空。准备一次，按启用槽先设置目标、后以调整后的边界同步调用子目标，抗锯齿、Z 缓冲开关和 Z 值原样传入。`IFC` 遇准备、设置或子调用失败即停；仅在子开始返回非失败后记成功及最后索引。失败且至少一槽开始成功时，退出迭代器作用域后从首个启用索引至最后成功索引（含）正序重读 `fEnable`，仅对仍启用的槽尝试调用 `End3D`；失败槽和未到达槽不在该范围内，退场 HRESULT 不覆盖触发退场的 HRESULT。第一次开始即失败时不补调用 `End3D`；正常成功路径也不在此结束子目标。
- [x] `M13a:536` `HRESULT CMetaRenderTarget::End3D()`（a535–554 ↔ b126–127）：不构造迭代器，按升序调用当时启用的全部子目标；不查 `Begin3D` 成功列表，也不检查启用槽的目标是否为空。每个子调用均求值，后续调用不因先前失败而跳过；第一个失败 HRESULT 保留，只有非失败结果、空表或全禁用均保留初始 `S_OK`。该方法派发结束，不在聚合层直接执行合成。

### 支持边与候选范围（不另计方法）

- 定义无自身条件编译分体，均带诊断跟踪。[M12 迭代合同](m12-meta-iterator.md#m12-iterator-evidence)说明成功设置才发布 NoAddRef 目标；局部边界指针仅在迭代器存活期间消费。两定义不新增引用、不加锁、无槽快照；要求访问时启用目标有效，不能据此推出槽变更、重入或设备寿命保证，也不能把尝试退场写成事务回滚。`shared/util/UtilLib/instrumentationapi.h:73–79,694–707` 分别证实继续求值并保留首败、以及 `IFC` 赋值后失败跳转；`shared/inc/AvalonDebugP.h:770–796` 的 `IGNORE_HR` 在 DBG 下跟踪、否则直接求值丢弃，均不改本地 `hr`；不推断生效配置。
- 原接口 `include/wgx_render.h:281–289` 与 b119–127 配对；`core/meta/desktoprt.cpp:571–591` 在 Ready 断言后转发，`core/meta/metabitmaprt.cpp:438–454` 直接转发。这些是可见调用边，不是全调用者或跨配置证明。
- 在 `WpfGfxShape/Code` 搜索 `Begin3D`／`End3D` 调用形态，并核读 [C7／C0](../../plans/m09-targets/mapping.md#L11-L18) 的实际候选：`Abi/BitmapRenderTargetExports.cs:46–55,331–334` 与 `Abi/HardwareRenderTargetExports.cs:247–256,310–314` 的表槽 5／6 绑定同名 `Stdcall` 入口，二者入口均直接返回 `0x80004001`（常量见前者第 10 行、`Core/Direct3D9Factory.cs:20`）。这是所读表的静态差异，不证明这些表就是原聚合目标的生产替代。`Core/Direct3D9SurfaceRenderTarget.cs:4096–4192` 则有单目标 3D 状态：开始失败恢复边界，正常结束可复制到目标表面并在 `finally` 复位；没有这里的多槽前缀退场或结束首败归并。单目标实现不消除表槽差异，也不构成聚合映射。

<a id="m13-ne04"></a>

- [ ] **M13-NE04（owner=M09／M13）**：两键 `source=SourceLocated`、`review=Reviewed`（有限原生静态），`mapping=NeedsEvidence`、`finding=NeedsEvidence`。另获授权后沿 C7／C0 的生产工厂、接口选择及表槽消费者，核聚合 owner、槽稳定前提、有效配置和双架构 ABI；验收按空表／全禁用、首次开始失败、部分成功后失败且退场也失败，以及普通结束跨失败继续且返回首败分别取证。以上为待验合同，不据候选表或单目标状态断言整组缺实现、确认缺陷或执行通过。既有待证和正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
