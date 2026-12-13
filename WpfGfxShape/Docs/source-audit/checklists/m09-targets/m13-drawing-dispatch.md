# M09／M13 — `CMetaRenderTarget` 清空与普通 2D 绘制派发

<a id="m13-drawing-evidence"></a>

唯一串行、有限原生静态审查。[原组](checklist-001.md#m13-task) · [原队列](../../plans/m09-targets/queue-001.md#L31) · [物理键](../../inventory/m09-targets/files-001.md#L43-L44)。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；a=`core/meta/metart.cpp`（M13a），b=`core/meta/metart.h`（M13b）。本节原批仅计以下六个定义；声明、支持边和既有十五键不重计。效果、视频和 3D 绘制的本地派发另见[本页续批](#m13-shared-context-dispatch-evidence)；槽状态修改不纳入。

### 共享派发合同

五个派发入口没有自身条件编译分体。无启用槽时不构造迭代器、不调用子目标，保留 `S_OK`（入口自身的诊断及退出清理仍可执行）。命中时准备一次，按索引升序遍历启用槽：先调整当前槽并取得 NoAddRef 借用，再同步调用子目标。准备、设置或子调用由 `IFC` 遇首个失败立即退场，后续槽不派发；前槽绘制不回滚。非失败状态不累计，每次 `IFC` 重写 `hr`。调用方须维持启用槽有效，本体不加锁、不取得子目标引用、不快照槽表，也不证明重入或设备寿命。退场先离开迭代器作用域，再执行方法特有清理。[首槽](m13-enabled-slots.md#m13-enabled-slots-evidence)、[迭代和恢复边界](m12-meta-iterator.md#m12-iterator-evidence)、[裁剪调整](m06-aliased-clip.md)仅回链；不是上下文所有字段均恢复的保证。

### 逐键静态证据

- [x] `M13a:156` `static void CMetaRenderTarget::UpdateValidContentBounds(MetaData &, CAliasedClip const &)`（a155–368 ↔ b105–108）：前后以断言要求有效区包含呈现区，非发布校验。null clip 直接以本槽渲染区替换有效区；否则将裁剪与现有效区作 aliased 整数交，未相交不写。相交区左／上小于渲染边或右／下大于渲染边时，仅把对应有效边收到渲染边；结果可为空，不维护复杂区域。`core/common/rtutils.cpp:55–114` 的交集支持处理越界及 NaN，并按栅格转换取边；本键无 HRESULT、不持有引用，也不提交呈现。
- [x] `M13a:382` `HRESULT CMetaRenderTarget::Clear(MilColorF const *, CAliasedClip const *)`（a381–442 ↔ b114–117）：共享槽序和首错。可空颜色原样传入；局部裁剪从输入复制，缺省为 null clip，向子目标总传局部地址；有偏移时裁剪调整依 M06 的原快照，不累加前槽偏移。仅在子调用非失败且 `m_fAccumulateValidBounds` 为真时，用当前槽索引与已调整裁剪更新有效区。失败槽不更新，已更新槽不回滚。`desktoprt.cpp:551–560` 的 Ready 断言后转发和 `metabitmaprt.cpp:420–427` 的直接转发仅为可见调用边。
- [x] `M13a:614` `HRESULT CMetaRenderTarget::DrawBitmap(CContextState *, IWGXBitmapSource *, IMILEffectList *)`（a613–662 ↔ b133–137）：共享槽序和首错；构造时给迭代器上下文与局部位图指针槽，按槽将调整后的上下文和位图传下，效果列表原样传递。无 alpha mask 是断言前提，不在本入口调整效果表内中间目标；退出不另做画刷恢复。
- [x] `M13a:763` `HRESULT CMetaRenderTarget::DrawPath(CContextState *, BrushContext *, IShapeData *, CPlainPen *, CBrushRealizer *, CBrushRealizer *)`（a762–824 ↔ b147–154）：共享槽序和首错；迭代器接上下文，画刷上下文、形状、笔、描边及填充画刷原样转发。无槽、成功或失败均经过 Cleanup，依次对非空描边、填充画刷调用 `RestoreMetaIntermediates`，不覆盖 `hr`。
- [x] `M13a:844` `HRESULT CMetaRenderTarget::DrawInfinitePath(CContextState *, BrushContext *, CBrushRealizer *)`（a844–895 ↔ b156–160）：共享槽序和首错；仅上下文交给迭代器调整，画刷上下文及填充画刷原样传入子目标，无形状或笔。Cleanup 在无槽或任何退出路径均对非空填充画刷恢复中间资源，不覆盖 `hr`。
- [x] `M13a:975` `HRESULT CMetaRenderTarget::DrawGlyphs(DrawGlyphsParameters &)`（a975–1022 ↔ b171–173）：共享槽序和首错；先复制页面像素边界，迭代器接局部边界指针槽及参数内上下文。每槽设置成功后才将调整后边界写为设备空间，再传同一参数引用给子目标。Cleanup 无条件恢复画刷中间资源并写回原页面边界（包括无槽或首败）；画刷有效是前提，不作空检查，不承诺恢复其他参数字段。

### 候选证据（不计方法）

- 在 `WpfGfxShape/Code` 限定检索了 `CMetaRenderTarget`、有效区字段／helper 和绘制入口；同名聚合目标及有效区 helper 未定位。实读 `Abi/BitmapRenderTargetExports.Internal.cs:40–57,100–118`，内部槽 4 走单一位图 owner，有层时先交裁剪；`Abi/BitmapRenderTargetExports.cs:245–278` 可见空颜色成功、格式分支和单面裁剪。`Abi/HardwareRenderTargetExports.cs:247–257,291–308` 的槽 4 拒绝非零裁剪指针，空颜色使用默认值，走单设备或一个软件目标；不能把这张表直接视为原聚合目标子槽或生产替代。两处都未证明有效区元数据更新。
- 同一内部表的槽 8／10／11 分别接 `InternalBitmap`／`InternalPath`／`InternalInfinitePath`（`Internal.cs:128–149`），后两者共走 `DrawInternalPath`，无限路径把形状、笔、描边置零。`BitmapRenderTargetExports.Drawing.cs:80–111,415–446` 显示目标和裁剪来自单一 `self->Owner` 的绘制路径，未证明多槽首败或原画刷恢复合同。槽 13 接 `InternalGlyphs`（`Internal.cs:152–153`），此表直接返回 `NotImplemented`；Core 有其他字形绘制命中，不据此推断生产绕过或缺失整组实现。

<a id="m13-ne05"></a>

- [ ] **M13-NE05（owner=M09／M13）**：六键 `source=SourceLocated`、`review=Reviewed`（有限原生静态）；`mapping=NeedsEvidence`、`finding=NeedsEvidence`。另获授权后由生产工厂和接口选择追至实际槽消费者，核聚合元数据 owner、设备及借用稳定性和双架构 ABI。验收需分别观察无启用槽、混合启用与偏移、准备／设置／子调用首败、成功槽边界保留、null／无交／越界裁剪、累积关、效果/画刷与字形边界的清理；候选表差异不直接计为聚合问题或验收通过。四格 `NotRun`，`Stage3=GlobalLocked`；正式门不动。

<a id="m13-shared-context-dispatch-evidence"></a>

## 续批：共享槽上下文的效果、网格与视频派发

从[唯一续接](../../reviews/m01-av/index.md#m09-m13-compose-effect-next)和[权威账](index.md#m13-local)回核两份物理文件（a1–1627、b1–298）。既有 **21 键**（a19、b2）只回链；本地显式定义差集为 **8 键**（a7、b1），不含声明、宏、数据字段或隐式成员。本批取三条共享 `CMetaIterator` 上下文的绘制入口及其共用诊断辅助定义，均在 M13a；其余四键为接口识别、类型借用与设备／缓存查询，只在动态索引登记，不审、不勾、不计。此物理差集不是正式方法分母。

三条入口均只把 `CContextState` 交给迭代器调整，独立裁剪、边界、矩阵和位图指针槽均为 `NULL`。依 [M12 既有证据](m12-meta-iterator.md#m12-iterator-evidence)，有偏移时按 2D／3D 状态选择变换并调整裁剪，逐槽设置显示状态；后者不由迭代器退出恢复。三者均按启用槽索引顺序同步派发，准备、设置或子调用首败即退出，借用子目标不 `AddRef`，已派发槽不回滚。无启用槽不派发；视频前置状态处理、网格清理仍可发生，不把此路径一概视为无操作。

- [x] `M13a:908` `HRESULT CMetaRenderTarget::ComposeEffect(CContextState *, CMILMatrix *, CMilEffectDuce *, UINT, UINT, IMILRenderTargetBitmap *)`（a907–956 ↔ b162–169）：无启用槽时保留 `S_OK`。缩放矩阵、效果对象、中间宽高和可空隐式输入均原样同步传入每个子目标；本层不解析或替换隐式输入、不改缩放矩阵、不增引用，也无额外 Cleanup 恢复。非空矩阵和效果为声明合同，本层未作运行时验证；子目标的效果实现不在本包。
- [x] `M13a:683` `HRESULT CMetaRenderTarget::DrawMesh3D(CContextState *, BrushContext *, CMILMesh3D *, CMILShader *, IMILEffectList *)`（a683–739 ↔ b139–145）：画刷上下文、网格、着色器和效果表原样透传。着色器虽在签名中标为可选，本聚合实现断言非空，且无槽、成功或失败均经 Cleanup 无条件恢复其元中间资源；这里不是可空合同。效果表只经过下列诊断，不作表内元目标调整；Cleanup 不重写 `hr`。[3D 开始／结束](m13-3d-dispatch.md#m13-3d-dispatch-evidence)为已审相邻职责，不重计。
- [x] `M13a:1457` `HRESULT CMetaRenderTarget::DrawVideo(CContextState *, IAVSurfaceRenderer *, IWGXBitmapSource *, IMILEffectList *)`（a1456–1550 ↔ b217–222）：断言渲染器、位图至少一个非空，诊断效果表；源矩形已有效则不重取。无有效矩形时优先用渲染器：调用 `GetContentRect` 前置 `SourceRectValid`，成功后才记 Cleanup 清位；位图分支先 `GetSize` 再写原点为零的宽高，不置该位。两条取值路径均在选槽前，可提前返回失败。关闭预滤波后原样透传渲染器、位图及效果表；预滤波写回在正常顺序路径（含无槽），派发阶段 `IFC` 跳转不经过该写回。Cleanup 仅在已记录渲染器取值成功时清 `SourceRectValid`，不回填矩形，不把这些状态写入视为完整恢复合同。仅核图形接口，不进入媒体生产或解码链。
- [x] `M13a:35` `void AssertEffectListHasNoAlphaMask(IMILEffectList const *)`（a35–54，文件内定义；无 b 配对声明）：`DBG` 下对非空效果表取总资源数，断言为零，并在 Cleanup 断言查询成功；非 `DBG` 只标记未使用参数。两种分支为一个物理键，无状态返回、无发布校验、无效果表写入。a626、a699、a1475 为位图、网格、视频调用边；已审位图不重计，`ComposeEffect` 不调用此辅助函数。

### 候选证据与待证（不计方法）

`WpfGfxShape/Code/WpfGfxShape/Abi/BitmapRenderTargetExports.Internal.cs:50–57,142–155`：候选单一位图内部表在槽 9、12、14 分别接 `InternalMesh`、`InternalEffect`、`InternalVideo`，这三处源码直接返回 `NotImplemented`；仅记录该表的行为，不将聚合键定为 `NotImplemented`。`Core/Direct3D9SurfaceRenderTarget.cs:2215–2283` 另有单设备效果合成：先检查设备目标与状态，再设 SourceOver，可解析并检查隐式输入后调用效果；它不证明聚合扇出或当前生产 ABI 走这条路。

<a id="m13-ne06"></a>

- [ ] **M13-NE06（owner=M09／M13）**：四键 `source=SourceLocated`、`review=Reviewed`（有限原生静态），`mapping=NeedsEvidence`、`finding=NeedsEvidence`。另获授权后核实际工厂与槽消费者、有效 `DBG`／`DBG_ANALYSIS` 配置与双架构 ABI；验收分开核空槽与多槽偏移、准备／逐槽首败、效果隐式输入透传、网格着色器恢复以及视频矩形和预滤波的各类退出合同。既有待证保持原归属；无新增 `Confirmed`／`NotImplemented`。四格 `NotRun`，`Stage3=GlobalLocked`；正式门不动。
