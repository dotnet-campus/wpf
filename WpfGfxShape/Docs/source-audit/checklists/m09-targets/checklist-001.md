# M09 组页001

[模块索引](index.md) · [规则](../rules.md) · [原queue](../../plans/m09-targets/queue-001.md) · [物理路径](../../inventory/m09-targets/files-001.md)

21组/33文件；完整方法分母 `Unknown / MethodInventoryIncomplete`。下列局部证据以实际方法框为准；其余未审内容保持 `NotReviewed`。三个子门依规则包括完整签名/定义行/条件/原methodId及共享去重、逐签名有限审查和支持/映射处置、证据状态同步回读。零方法须证据，无法解析保持NeedsEvidence；Unmapped不跳审，不凭同名缺失判缺实现。不预造空review。

- [ ] <a id="t01-task"></a>M09-S2-T01 — T01a/T01b；[queue T01](../../plans/m09-targets/queue-001.md#L12)；`PendingExpansion`。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 全组方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - **上一有限批已交付：** [基础状态、创建与引用证据](t01-base-state-creation-reference.md) · [未闭环项](t01-base-state-creation-reference.md#t01-needs-evidence) · [权威账](index.md#t01-local)。以下各勾仅表示有限静态 `Reviewed`，定位键为物理 fileId＋定义起行，不另计头声明。
    - [x] `T01a:32` `STDMETHODIMP CBaseRenderTarget::HrFindInterface(REFIID riid, void **ppvObject)`
    - [x] `T01a:55` `CBaseRenderTarget::CBaseRenderTarget()`
    - [x] `T01a:76` `CBaseRenderTarget::~CBaseRenderTarget()`
    - [x] `T01a:107` `HRESULT CBaseRenderTarget::Init()`
    - [x] `T01a:188` `STDMETHODIMP_(VOID) CBaseRenderTarget::GetBounds(MilRectF * const pBounds)`
    - [x] `T01a:215` `const CMILMatrix * CBaseRenderTarget::GetDeviceTransform() const`
  - <a id="t01-region-clip-alpha"></a> **本批有限静态交付：失效累积、清空、导出、裁剪与两个 alpha 阈值。** `a`／`b` 为 [T01a／T01b](../../inventory/m09-targets/files-001.md#L14-L15)。按物理定义键去重；前四项的头声明不另计，后两项是头内定义。六项均不在 `#if DBG` 定义块内；方法里的断言不作为发布路径的输入校验或错误返回。
    - [x] `T01a:252` `HRESULT CBaseRenderTarget::InvalidateRect(__in_ecount(1) CMILSurfaceRect const *pRect)`（a251–288／b51–53）：空矩形仅置空失效标记并成功；非空先更新临时区域，再用 `RGN_OR` 合到累计区域，成功后按 `NULLREGION`／`COMPLEXREGION` 更新两标记。GDI 检查失败由共同出口返回，未显式回滚。
    - [x] `T01a:293` `HRESULT CBaseRenderTarget::ClearInvalidatedRects()`（a292–306／b55）：先清累计区域，再清临时区域；两次均成功才清三个标记。第二次失败时累计区域已清，标记仍保留原值。
    - [x] `T01a:311` `HRESULT CBaseRenderTarget::GetInvalidatedRegion(HRGN rgn, __deref_out RGNDATA **pRegion)`（a310–343／b126）：用成员累计区域查询大小，必要时扩容并更新容量；实际从入参 `rgn` 读出，仅断言返回大小相等。成功才把成员缓冲地址写给调用方，非所有权移交；读取失败不写出参，但先前成功的扩容不回滚。
    - [x] `T01a:230` `bool CBaseRenderTarget::UpdateCurrentClip(__in_ecount(1) const CAliasedClip &aliasedClip)`（a229–239／b75–77）：把入参和 `m_rcBounds` 交给相交辅助函数，传 `m_rcCurrentClip` 地址接收结果，并直接返回该函数的布尔值；不从此体推断辅助函数的空交或写出细节。
    - [x] `T01b:79` `bool CBaseRenderTarget::AlphaScalePreservesOpacity(FLOAT flAlphaScale) const`（b79–87）：断言输入在 `[0,1]`，返回 `1.0f - flAlphaScale < m_flAlphaMin`；计算出的差恰等阈值时为假。
    - [x] `T01b:89` `bool CBaseRenderTarget::AlphaScaleEliminatesRenderOutput(FLOAT flAlphaScale) const`（b89–97）：同样的范围断言，返回 `flAlphaScale < m_flAlphaMin`；等于阈值时为假。两式共用上一批 `Init` 设定的阈值，但不是互补判断。
    - [ ] 本批 `mapping=NeedsEvidence`：候选及实际生产绑定不重开。后续需分别对照空／非空／复杂失效、两次清空的部分失败、查询与导出句柄不同的尺寸及缓冲借用期、裁剪空交与输出、两种色域下阈值两侧及等号、双架构布局和错误合同。未判 `Equivalent`、`Confirmed` 或 `NotImplemented`；四格 `NotRun`，`Stage3=GlobalLocked`。
  - <a id="t01-present-tail"></a> **本批有限静态交付：呈现决策与类内尾项。** [证据与显式定义差集](t01-present-tail.md#t01-explicit-delta) · [权威账](index.md#t01-local)。旧十二键只回链。
    - [x] `T01a:363` `HRESULT CBaseRenderTarget::ShouldPresent(__in_ecount(1) RECT const *pInputRect, __out_ecount(1) CMILSurfaceRect *pResultRect, __inout_bcount((CDirtyRegion2::MaxDirtyRegionCount) * sizeof(RECT) + sizeof(RGNDATA)) RGNDATA **ppDirtyRegion, __out bool *fPresent)`（a362–449／b62–67）；[呈现分支与候选边](t01-present-tail.md#t01-present-decision)。
    - [x] `T01a:455` `void CBaseRenderTarget::DbgAssertNothingInvalid() const`（a453–460／b69–71，`#if DBG`）；[条件诊断](t01-present-tail.md#t01-debug-tail)。
    - [ ] [验收待证](t01-present-tail.md#t01-present-tail-needs-evidence)：实际配置、候选绑定、双架构区域及失败合同未闭环；组及父门保持未勾。
- [ ] <a id="t02-task"></a>M09-S2-T02 — T02a/T02b；[queue T02](../../plans/m09-targets/queue-001.md#L13) · [物理键](../../inventory/m09-targets/files-001.md#L16-L17)；PendingExpansion。
  - <a id="t02-surface-state"></a> **有限静态交付：** `CBaseSurfaceRenderTarget<TRenderTargetLayerData>` 的基础表面状态与生灭接缝；[权威账](index.md#t02-local)。签名均属该模板类。
    - [x] `T02b:72` `CBaseSurfaceRenderTarget(DisplayId associatedDisplay)`（b72–75）：初始化关联显示 ID，体内将 `m_forceClearType` 置为 `false`。
    - [x] `T02b:77` `virtual ~CBaseSurfaceRenderTarget()`（b77）：显式空体，不显式调用层丢弃；不将空体解释为跳过成员或基类析构。
    - [x] `T02b:81` `DisplayId GetDisplayId() const`（b81–84）：按值返回关联显示 ID，不写状态。
    - [x] `T02b:111` `STDMETHODIMP SetClearTypeHint(__in bool forceClearType)`（b111–117）：直接写 `m_forceClearType`，返回 `S_OK`，不在此体判定是否实际使用 ClearType。
    - [x] `T02a:317` `STDMETHODIMP ReadEnabledDisplays(__inout DynArray<bool> *pEnabledDisplays)`（a315–349 ↔ b105–107）：取得当前显示集；无关联 ID 时用 `UINT_MAX` 使各项为假，否则查索引，只将相应项置真。查索引失败在数组写入前转清理；尺寸一致性为断言，清理路径释放显示集并返回 `hr`。
    - [ ] `NeedsEvidence`：有效配置、SW/HW 生产绑定、显示集/数组合同及实际 ClearType 行为和双架构验收未闭环。声明与显式实例化不重计。后续仅从[唯一动态入口](../../reviews/m01-av/index.md#m09-t02-surface-state-next)接续。
  - <a id="t02-layer-state-package"></a> **有限静态交付：完整层状态包及同组局部捕获余项。** 下列签名均属 `CBaseSurfaceRenderTarget<TRenderTargetLayerData>`；a/b 见 [T02 物理键](../../inventory/m09-targets/files-001.md#L16-L17)。[共享寿命、候选与待证](#t02-layer-state-evidence) · [权威账](index.md#t02-local)。旧五键只[回链](#t02-surface-state)。
    - [x] `T02a:43` `STDMETHODIMP BeginLayer(__in_ecount(1) MilRectF const &rcLayerBoundsF, MilAntiAliasMode::Enum AntiAliasMode, __in_ecount_opt(1) IShapeData const *pGeometricMask, __in_ecount_opt(1) CMILMatrix const *pGeometricMaskToTarget, FLOAT flAlphaScale, __in_ecount_opt(1) CBrushRealizer *pAlphaMask)`（a41–197 ↔ b90–97，无定义条件）：先入栈并保存当前边界及 AA；与当前边界相交，因此嵌套受父层限制。空交或 alpha 消除输出时仍保留层，边界置空、alpha 置零，不捕获；非空保留 alpha 和画刷引用。无两类蒙版且 alpha 保持不透明时跳过后端；诊断开关 `AlphaEffectsDisabled` 只在此处令不透明判断为真，不改变前置的消除输出判断。需要后端时复制几何及填充模式（应用传入变换），有 alpha 的目标才保存并清除 ClearType 提示，然后调用 `BeginLayerInternal`；成功路径才写 `m_rcBounds`，此体不写 `m_rcCurrentClip`。`Push`、形状分配／复制或钩子失败返回 `hr`；若已取得层则先按保存标记和 `HasAlpha()` 恢复提示再 `Pop`。这不证明后端已撤销像素／设备侧作用。
    - [x] `T02a:212` `STDMETHODIMP EndLayer()`（a210–270 ↔ b99–100，无定义条件）：要求有配对层，直接借用 `Top()`，没有空栈返回分支；四边相等为断言。无备份时直接清理；有备份时令 `m_rcCurrentClip` 为层边界，再调用 `EndLayerInternal`。无备份、成功或钩子失败均恢复父边界，在 `HasAlpha()` 为真时读取层保存的提示（即使本次未保存，层初值为 `false`），再退一层；退栈后不再使用借用引用。本体不恢复旧 clip。`rtutils.h:69–77` 仅把 `WGXERR_NONINVERTIBLEMATRIX`／`WGXERR_BADNUMBER` 归为 `S_OK`，其它错误不被该辅助函数消隐。
    - [x] `T02a:285` `STDMETHODIMP_(void) EndAndIgnoreAllLayers()`（a283–303 ↔ b102–103，无定义条件）：按 LIFO 直接 `Pop` 到空，不调用正常收尾或合成钩子；无论原来是否空栈，都写全表面边界 `(0,0,width,height)`。不逐层恢复边界，不写 ClearType 或当前 clip，无 HRESULT；不保证复原先前的像素修改。
    - [x] `T02a:441` `void DbgAssertBoundsState()`（a429–461，`#if DBG`，b141 仅声明）：空栈断言边界等于全表面；有层断言边界有序且位于表面内。它不检查当前边界和栈顶四边相等（那是 `EndLayer` 自己的断言），不改状态、不返回错误。三条层入口均在其状态转换前后调用。
    - [x] `T02b:143` `void DbgAssertBoundsState()`（b140–144，`#else` 即非 DBG）：头内空体，不读栈、不验证边界、不改状态；与 a441 同签名、互斥的另一物理定义，不是 b141 的声明复计。
  - <a id="t02-partial-layer-capture"></a> **同组局部对账（不另排入口）**：
    - [x] `T02a:365` `__success(return) bool GetPartialLayerCaptureRects(__inout_ecount(1) CRenderTargetLayer *pNewLayer, __out_ecount_part(MAX_NUM_PARTIAL_LAYER_CAPTURE_RECTS, *pcCopyRects) CMILSurfaceRect *rgCopyRects, __deref_out_range(0,MAX_NUM_PARTIAL_LAYER_CAPTURE_RECTS) UINT *pcCopyRects)`（a362–427 ↔ b132–137，无定义条件）：须有几何蒙版、alpha 保持不透明且蒙版为轴对齐矩形；取首个矩形，左／上向上取整、右／下向下取整，与层边界相交。任一资格不符、内缩为空或无交时返回 `false`，不写输出；否则写出层边界减去交集的矩形及计数（最多 b29 定义的 4，可为 0）并返回 `true`，不分配或接管资源。SW `swsurfrt.cpp:1213–1239`、HW `hwsurfrt.cpp:2304–2339` 以 `false` 走整层捕获；`true` 且零矩形不进入该备份分支，HW 仅在无 alpha 时尝试局部捕获。
  - <a id="t02-layer-state-evidence"></a> **共享证据与验收待证（owner=M09／T02）**：
    - 寿命接缝：`RTLayer.inl:57–72,84–90,101–113` 只作接缝证据，`Pop` 先析构后减计数；`RTLayer.h:46–58` 给出提示默认值，以及删除几何副本、释放蒙版画刷的析构动作。`UtilMisc.h:68` 的 `SetInterface` 对非空画刷加引用；SW/HW 层数据分别见 `swsurfrt.h:19–36`／`hwsurfrt.h:23–46`，其析构释放备份引用。栈实现和剩余层析构留 T04，SW/HW 钩子内部不扩审；本体无显式加锁，后端访问域及设备寿命待证。
    - 候选只核 C0 的 `Core/Direct3D9SurfaceRenderTarget.cs:2466–2619,3044–3122,4398–4415` 与 `Code` 同名检索。该候选的开始分支用 `<=0`／`<1`，不同于原体所用的 alpha 阈值；正常结束显式拒绝空栈且无条件恢复保存提示，整栈丢弃在空栈直接返回、非空先恢复底层提示，均不照搬原体。局部捕获位置只定位到委托消费者；未定位独立的候选诊断体或矩形生产者绑定，不据此判缺实现。C3 与生产调用链未展开。
    - [ ] `mapping=NeedsEvidence`：后续对照两侧阈值、空层／嵌套层和早失败、无备份／钩子失败、空栈丢弃及非空丢弃后的边界和提示，再核 SW/HW 生效路由、clip 与像素／设备寿命、局部捕获委托及零矩形、DBG 宏与双架构 ABI。尚未证明候选路径实际可达或等价；保留原五键的待证，不升级 `Confirmed`／`NotImplemented`。
    - 按 a1–477／b1–166 回核本地显式定义差集，只增加上述物理键；不代替配置、宏展开和完整方法分母验收。
  - <a id="t02-support-next"></a> **条件支持边界（现有静态证据结转；生产绑定挂起）**：按既有 a1–477／b1–166 窗口登记一个支持包，覆盖 [T02a／T02b](../../inventory/m09-targets/files-001.md#L16-L17)。b119、126–130 是纯虚合同，不是实现；b33–58 `DBG_STEP_RENDERING` 接口和 b63 条件继承只说明源码中的条件可见性，不说明有效配置；既有 a441／b143 的互斥 `DBG` 均已按物理定义记账，不能与 `DBG_STEP_RENDERING` 混同。a23 仅登记 PCH 包含点；a466–472 仅登记 SW/HW 含头及模板显式实例化点，不据此推导生效包含者、生产路由或候选绑定。既有 11 键仅回链，不重审；定义、Reviewed、Confirmed、NotImplemented 均净增 0。
    - **恢复条件（唯一 owner=M09/T02，不作为当前续接）**：须有独立授权启动实际绑定，并具备同一源版本、目标和架构的可追溯有效宏及包含／项目输入（区分 `DBG` 与 `DBG_STEP_RENDERING`）、SW/HW 实例化到生产消费者／调用点的证据。届时只核有效分支、PCH/头的生产者与消费者及实例化生效路由；候选等价、行为和双架构 ABI 仍按[原待证](#t02-layer-state-evidence)分别验收。材料未齐继续 `NeedsEvidence`，不重开 11 键，不据此扩大到 T04 或 SW/HW 内部组。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="t03-task"></a>M09-S2-T03 — T03a/T03b；[queue T03](../../plans/m09-targets/queue-001.md#L14)；PendingExpansion。
  - [PCH 文本支持已回读](t03-pch-text-support.md#t03-pch-support)：1 包／2 原物理键，定义／Reviewed 净增 0；[实际合同待证](t03-pch-text-support.md#t03-ne01)。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="t04-task"></a>M09-S2-T04 — T04a/T04b；[queue T04](../../plans/m09-targets/queue-001.md#L15) · [物理键](../../inventory/m09-targets/files-001.md#L20-L21)；PendingExpansion。
  - **有限静态交付：** `CRenderTargetLayer<TBounds, TTargetSpecificData>` 整类；[证据已全文回读](t04-layer-lifetime.md#t04-layer-evidence) · [待证](t04-layer-lifetime.md#t04-ne01) · [权威账](index.md#t04-local)。
    - [x] Reviewed `T04a:46` `CRenderTargetLayer()`（a46–52）。
    - [x] Reviewed `T04a:54` `~CRenderTargetLayer()`（a54–58）。
  - <a id="t04-stack-reviewed"></a> **有限静态交付：** `CRenderTargetLayerStack<TBounds, TTargetSpecificData>` 整类；[证据已全文回读](t04-layer-stack-lifetime.md#t04-stack-evidence) · [待证](t04-layer-stack-lifetime.md#t04-ne02)。
    - [x] Reviewed `T04a:108` `UINT GetCount() const`。
    - [x] Reviewed `T04b:34` `~CRenderTargetLayerStack()`。
    - [x] Reviewed `T04b:59` `HRESULT Push(__deref_ecount(1) CRenderTargetLayer<TBounds, TTargetSpecificData> * &pRTLayer)`。
    - [x] Reviewed `T04b:86` `__outro_ecount(1) CRenderTargetLayer<TBounds, TTargetSpecificData> const &Top() const`。
    - [x] Reviewed `T04b:103` `void Pop()`。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="t05-task"></a>M09-S2-T05 — T05a/T05b；[queue T05](../../plans/m09-targets/queue-001.md#L16) · [物理键](../../inventory/m09-targets/files-001.md#L22-L23)；PendingExpansion。
  - <a id="t05-shape-clipper-reviewed"></a> **有限静态交付：** `CShapeClipperForFEB` 整类；[逐定义证据](t05-shape-clipper.md#t05-shape-clipper-evidence) · [待证](t05-shape-clipper.md#t05-ne01) · [权威账](index.md#t05-local)。
    - [x] Reviewed `T05a:24` `CShapeClipperForFEB(__in_ecount(1) const IShapeData *pShape, __in_ecount(1) const CRectF<CoordinateSpace::Shape> *prcGivenShapeBounds, __in_ecount_opt(1) const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *pmatShapeToDevice)`。
    - [x] Reviewed `T05a:64` `HRESULT ApplyBrush(__in_ecount_opt(1) const CMILBrush *pBrush, __in_ecount(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> &matWorldToDevice, __inout_ecount(1) CShape *pScratchShape)`。
    - [x] Reviewed `T05a:237` `HRESULT DoApplyGuidelines(__in_ecount(1) CSnappingFrame *pSnappingFrame, __inout_ecount(1) CShape *pScratchShape)`。
    - [x] Reviewed `T05b:71` `bool ShapeHasBeenCorrected() const`。
    - [x] Reviewed `T05b:73` `HRESULT GetBoundsInDeviceSpace(__out_ecount(1) CRectF<CoordinateSpace::Device> *prcBoundsDeviceSpace) const`。
    - [x] Reviewed `T05b:92` `const IShapeData* GetShape() const`。
    - [x] Reviewed `T05b:94` `const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *GetShapeToDeviceTransformOrNull() const`。
    - [x] Reviewed `T05b:96` `const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *GetShapeToDeviceTransform() const`。
    - [x] Reviewed `T05b:128` `MIL_FORCEINLINE HRESULT ApplyGuidelines(__in_ecount_opt(1) CSnappingFrame *pSnappingFrame, __inout_ecount(1) CShape *pScratchShape)`。
  - **同上下文余项（原 owner=M09/T05）：** [`CSnappingTask` 四键](t05-shape-clipper.md#t05-snapping-task-evidence)单列，不算入主类。
    - [x] Reviewed `T05a:161` `CSnappingTask(__in_ecount(1) CFigureData *pFigure, __in_ecount(1) const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *pmat, __in_ecount(1) CSnappingFrame *pSnappingFrame)`。
    - [x] Reviewed `T05a:172` `virtual HRESULT DoLine(const MilPoint2F &ptEnd)`。
    - [x] Reviewed `T05a:184` `virtual HRESULT DoBezier(__in_ecount(3) const MilPoint2F *pt)`。
    - [x] Reviewed `T05a:214` `void SnapPoint(__inout_ecount(1) MilPoint2F &point)`。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
<a id="t06-t07-text-support"></a>

- [ ] M09-S2-T06 — T06；[queue T06](../../plans/m09-targets/queue-001.md)；[聚合头证据](t06-t07-targets-text-support.md#t06-aggregation-evidence)；PendingExpansion。
  - 有限文本支持：6 条字面包含、10 处直接文本消费者；T06-NE01 留本组。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] M09-S2-T07 — T07；[queue T07](../../plans/m09-targets/queue-001.md)；[项目文本证据](t06-t07-targets-text-support.md#t07-project-evidence)；PendingExpansion。
  - 有限文本支持：配置枚举、导入、PCH、编译项及直接项目引用；T07-NE01 留本组。与 T06 共用一包，不另计。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] M09-S2-M01 — M01a/M01b；[queue M01](../../plans/m09-targets/queue-001.md)；[HWND 关联初态与创建接缝](#m01-hwnd-creation-static)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。

<a id="m01-hwnd-creation-static"></a>

**M01 有限原生静态证据：HWND 关联初态与创建接缝。** 路径基准 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/`，M01a=`desktophwndrt.cpp`、M01b=`desktophwndrt.h`。按文件键与签名记录五个定义；头中的配套声明不重计。

| 已静态审查的定义键 | 最小复核位置 | 可核结论 |
|---|---|---|
| M01a · `CDesktopHWNDRenderTarget::EditMetaData()` | cpp:145–148；h:53 | 创建前的派生元数据扩展点直接返回 `S_OK`，不修改条目。 |
| M01a · `CDesktopHWNDRenderTarget::operator new(size_t, size_t)` | cpp:163–190；h:63 | 按目标数计算对象尾部的 MetaData 与无效矩形存储；源码按两道条件才从 `ProcessHeap` 分配，否则返回空指针；不据此认证所有输入的算术安全性。 |
| M01b · `CDesktopHWNDRenderTarget::operator delete(void*)` | h:64 | 普通释放调用 `WPFFree(ProcessHeap, pv)`。 |
| M01b · `CDesktopHWNDRenderTarget::operator delete(void*, size_t)` | h:65 | 与额外 `size_t` 分配形参对应的释放重载，同样释放原地址，不使用第二实参。 |
| M01a · `CDesktopHWNDRenderTarget::CDesktopHWNDRenderTarget(UINT, CDisplaySet const*, MilWindowLayerType::Enum)` | cpp:202–226；h:67–71 | 基类接收紧随对象的 MetaData；无效区缓冲紧随 MetaData。构造设置 `NeedSetPosition`、空表面边界与默认呈现属性，但不接收或写入 HWND。 |

创建接缝只作归属回链：M02a `desktoprt.cpp:118–133` 构造 M01 派生对象后将 HWND 传入 `Init`，随后查询接口并释放临时引用；`:201–206` 才写入 `m_hwnd`。这两处不计入 M01 的五个定义，也不作 M02 方法审查。生产绑定、映射及正式分母仍待证；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m01-position-size-next"></a>

**已交付：M09／M01 HWND 位置／尺寸变更职责。** [逐键证据](m01-hwnd-position-size.md#m01-position-size-evidence) · [M01-NE01](m01-hwnd-position-size.md#m01-position-size-ne01) · [权威账](index.md#m01-local)。仅以下完整定义计数：

- [x] `M01a:442` `STDMETHODIMP CDesktopHWNDRenderTarget::SetPosition(__in_ecount(1) MilRectF const *prc)` · cpp:442–755；h:75–77。
- [x] `M01a:242` `HRESULT CDesktopHWNDRenderTarget::ResizeSubRT(__in_range(<=, (this->m_cRT)) UINT i, __in_range(>=, 1) UINT uWidthNew, __in_range(>=, 1) UINT uHeightNew)` · cpp:241–431；h:55–59。
- [x] `M01a:56` `void CDesktopHWNDRenderTarget::ComputeRenderAndAdjustPresentBounds(__inout_ecount(1) MetaData &oDevData, __in_range(0,INT_MAX) UINT uMaxRight, __in_range(0,INT_MAX) UINT uMaxBottom) const` · cpp:56–130；h:47–51。
- [x] `M01a:1002` `STDMETHODIMP_(VOID) CDesktopHWNDRenderTarget::GetIntersectionWithDisplay(UINT iDisplay, __out_ecount(1) MilRectL &rcIntersection)` · cpp:1002–1019；h:85–88。

<a id="m01-invalid-regions-reviewed"></a>

**已交付：M09／M01 HWND 失效区导出。** [逐键证据](m01-hwnd-position-size.md#m01-invalid-regions-evidence) · [M01-NE02](m01-hwnd-position-size.md#m01-ne02) · [权威账](index.md#m01-local)。

- [x] `M01a:769` `STDMETHODIMP CDesktopHWNDRenderTarget::GetInvalidRegions(__deref_outro_ecount(*pNumRegions) MilRectF const ** const prgRegions, __out_ecount(1) UINT *pNumRegions, __out bool *fWholeTargetInvalid)` · cpp:769–990；h:79–83。

<a id="m01-hwnd-present-reviewed"></a>

**已交付：M09／M01 HWND 呈现入口及同次显示状态收尾。** [逐键证据](m01-hwnd-position-size.md#m01-hwnd-present-evidence) · [M01-NE03](m01-hwnd-position-size.md#m01-ne03) · [权威账](index.md#m01-local)。

- [x] `M01a:1110` `STDMETHODIMP CDesktopHWNDRenderTarget::Present()` · cpp:1110–1151；h:96–97。声明、已审定位及同次调用／收尾边不重计。

<a id="m01-hwnd-present-properties-reviewed"></a>

**M01／窗口呈现属性及 DBG 判定。** [逐键证据](m01-hwnd-position-size.md#hwnd-present-properties-evidence) · [权威账](index.md#m01-local)。

- [x] `M01a:1030` `STDMETHODIMP CDesktopHWNDRenderTarget::UpdatePresentProperties(MilTransparency::Flags transparencyFlags, FLOAT constantAlpha, __in_ecount(1) MilColorF const &colorKey)` · cpp:1030–1094；h:90–94。
- [x] `M01a:1163` `bool CDesktopHWNDRenderTarget::DbgIsValidTransition(enum State eNewState)` · cpp:1163–1212（仅 DBG）；h:99–103。

- [ ] M09-S2-M02 — M02a/M02b；[queue M02](../../plans/m09-targets/queue-001.md)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。

<a id="m02-hwnd-present-properties-reviewed"></a>

**M02／状态写入、显示变化查询及边界输出。** [逐键证据](m01-hwnd-position-size.md#hwnd-present-properties-evidence) · [权威账](index.md#m02-local)。

- [x] `M02a:1189` `MIL_FORCEINLINE void CDesktopRenderTarget::TransitionToState(enum State eNewState /* DBG: , const char *pszMethod */)` · cpp:1189–1227；h:82–87。
- [x] `M02b:92` `bool CDesktopRenderTarget::DangerousHasDisplayChanged() const` · h:92–95，头内定义。
- [x] `M02a:1238` `STDMETHODIMP_(VOID) CDesktopRenderTarget::GetBounds(__out_ecount(1) MilRectF * const pBounds)` · cpp:1238–1247；h:145–147。

<a id="m02-frame-pacing-reviewed"></a>

**M02／呈现节奏普通职责。** [逐键证据](m02-frame-pacing.md#m02-frame-pacing-evidence) · [待证](m02-frame-pacing.md#m02-frame-pacing-ne) · [权威账](index.md#m02-local)。

- [x] `M02a:1259` `STDMETHODIMP CDesktopRenderTarget::WaitForVBlank()` · cpp:1258–1281；h:150–151。
- [x] `M02a:1293` `STDMETHODIMP_(VOID) CDesktopRenderTarget::AdvanceFrame(UINT uFrameNumber)` · cpp:1292–1301；h:153–155。
- [x] `M02a:1313` `HRESULT CDesktopRenderTarget::GetNumQueuedPresents(__out_ecount(1) UINT *puNumQueuedPresents)` · cpp:1312–1320；h:157–159。

<a id="m02-scroll-reviewed"></a>

**M02／滚动判断、派发与相邻失效入口。** [逐键证据](m02-scroll-dispatch.md#m02-scroll-evidence) · [待证](m02-scroll-dispatch.md#m02-scroll-ne) · [权威账](index.md#m02-local)。

- [x] `M02a:1341` `STDMETHODIMP CDesktopRenderTarget::CanAccelerateScroll(__out_ecount(1) bool *pfCanAccelerateScroll)` · cpp:1340–1391；h:161–163。
- [x] `M02a:793` `STDMETHODIMP CDesktopRenderTarget::ScrollBlt(__in_ecount(1) const RECT *prcSource, __in_ecount(1) const RECT *prcDest)` · cpp:793–879；h:136–139。
- [x] `M02a:890` `STDMETHODIMP CDesktopRenderTarget::Invalidate(__in_ecount_opt(1) MilRectF const *prc)` · cpp:890–968；h:141–143。

<a id="m02-bitmap-ownership-reviewed"></a>

**M02／中间位图目标、对象接口与所有权。** [逐键证据](m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-evidence) · [待证](m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-ne) · [权威账](index.md#m02-local)。

- [x] `M02a:1125` `STDMETHODIMP CDesktopRenderTarget::CreateRenderTargetBitmap(UINT width, UINT height, IntermediateRTUsage usageInfo, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap, __in_opt DynArray<bool> const *pActiveDisplays)` · cpp:1124–1178；h:167–174。
- [x] `M02a:58` `HRESULT CDesktopRenderTarget::Create(__in_opt HWND hwnd, __in_ecount(1) CDisplaySet const *pDisplaySet, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetHWND **ppIRT)` · cpp:58–138；h:102–108。
- [x] `M02a:151` `void CDesktopRenderTarget::SetSingleSubRT()` · cpp:151–173；h:73。
- [x] `M02a:193` `HRESULT CDesktopRenderTarget::Init(__in HWND hwnd, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags dwFlags)` · cpp:193–456；h:75–79。
- [x] `M02a:466` `CDesktopRenderTarget::CDesktopRenderTarget(__out_ecount(cMaxRTs) MetaData *pMetaData, UINT cMaxRTs, __inout_ecount(1) CDisplaySet const *pDisplaySet)` · cpp:466–478；h:57–61。
- [x] `M02a:487` `CDesktopRenderTarget::~CDesktopRenderTarget()` · cpp:487–504；h:65。
- [x] `M02a:517` `STDMETHODIMP CDesktopRenderTarget::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · cpp:517–539；h:68。

<a id="m02-render-present-reviewed"></a>

**M02／普通渲染与呈现派发。** [逐键证据](m02-render-present.md#m02-render-present-evidence) · [待证](m02-render-present.md#m02-render-present-ne) · [权威账](index.md#m02-local)。

- [x] `M02a:552` `STDMETHODIMP CDesktopRenderTarget::Clear(__in_ecount_opt(1) const MilColorF *pColor, __in_ecount_opt(1) const CAliasedClip *pAliasedClip)` · cpp:551–560；h:116–119。
- [x] `M02a:572` `STDMETHODIMP CDesktopRenderTarget::Begin3D(__in_ecount(1) MilRectF const &rcBounds, MilAntiAliasMode::Enum AntiAliasMode, bool fUseZBuffer, FLOAT rZ)` · cpp:571–582；h:121–126。
- [x] `M02a:585` `STDMETHODIMP CDesktopRenderTarget::End3D()` · cpp:584–591；h:128–129。
- [x] `M02a:605` `STDMETHODIMP CDesktopRenderTarget::Present()` · cpp:605–785；h:133–134；定义内 DBG 支持不另计。

<a id="m02-dbg-drawing-reviewed"></a>

**M02／五个 DBG 绘制转发。** [逐键证据](m02-dbg-drawing.md#m02-dbg-drawing-evidence) · [待证](m02-dbg-drawing.md#m02-dbg-drawing-ne) · [权威账](index.md#m02-local)。五键均为 `#if DBG` 的 `SourceLocated`／有限静态 `Reviewed`；头声明不重计。

- [x] `M02a:982` `STDMETHODIMP CDesktopRenderTarget::DrawBitmap(__inout_ecount(1) CContextState *pContextState, __inout_ecount(1) IWGXBitmapSource *pIBitmap, __inout_ecount_opt(1) IMILEffectList *pIEffect)` · cpp:981–995；h:185–189。
- [x] `M02a:1009` `STDMETHODIMP CDesktopRenderTarget::DrawMesh3D(__inout_ecount(1) CContextState *pContextState, __inout_ecount_opt(1) BrushContext *pBrushContext, __inout_ecount(1) CMILMesh3D *pMesh3D, __inout_ecount_opt(1) CMILShader *pShader, __inout_ecount_opt(1) IMILEffectList *pIEffect)` · cpp:1008–1026；h:191–197。
- [x] `M02a:1040` `STDMETHODIMP CDesktopRenderTarget::DrawPath(__inout_ecount(1) CContextState *pContextState, __inout_ecount_opt(1) BrushContext *pBrushContext, __inout_ecount(1) IShapeData *pShape, __inout_ecount_opt(1) CPlainPen *pPen, __inout_ecount_opt(1) CBrushRealizer *pStrokeBrush, __inout_ecount_opt(1) CBrushRealizer *pFillBrush)` · cpp:1039–1059；h:199–206。
- [x] `M02a:1074` `STDMETHODIMP CDesktopRenderTarget::DrawGlyphs(__inout_ecount(1) DrawGlyphsParameters &pars)` · cpp:1073–1081；h:208–210。
- [x] `M02a:1095` `STDMETHODIMP CDesktopRenderTarget::DrawVideo(__inout_ecount(1) CContextState *pContextState, __inout_ecount(1) IAVSurfaceRenderer *pSurfaceRenderer, __inout_ecount(1) IWGXBitmapSource *pBitmapSource, __inout_ecount_opt(1) IMILEffectList *pIEffect)` · cpp:1094–1110；h:212–217。

- [ ] <a id="m03-task"></a>M09-S2-M03 — M03a/M03b；[queue M03](../../plans/m09-targets/queue-001.md#L21)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="m03-dummy-identity-reviewed"></a> **身份与寿命有限静态交付：** [四键证据](m03-dummy.md#m03-dummy-identity-evidence) · [权威账](index.md#m03-local)。
    - [x] `M03a:41` `CDummyRenderTarget::CDummyRenderTarget()`
    - [x] `M03a:58` `ULONG CDummyRenderTarget::AddRef()`
    - [x] `M03a:71` `ULONG CDummyRenderTarget::Release()`
    - [x] `M03a:87` `HRESULT CDummyRenderTarget::QueryInterface(REFIID riid, void **ppvObject)`
  - <a id="m03-dummy-contract-reviewed"></a> **普通 dummy 合同有限静态交付：** [逐定义与声明](m03-dummy.md#m03-dummy-contract-evidence) · [权威账](index.md#m03-local)。以下入口均属 `CDummyRenderTarget`，以原键和证据表的定义／声明行配对。
    - [x] `M03a:152` `GetBounds`
    - [x] `M03a:165` `Clear`
    - [x] `M03a:180` `Begin3D`
    - [x] `M03a:196` `End3D`
    - [x] `M03a:210` `GetDeviceTransform`
    - [x] `M03a:218` `DrawBitmap`
    - [x] `M03a:230` `DrawMesh3D`
    - [x] `M03a:244` `DrawPath`
    - [x] `M03a:259` `DrawInfinitePath`
    - [x] `M03a:271` `ComposeEffect`
    - [x] `M03a:286` `DrawGlyphs`
    - [x] `M03a:294` `DrawVideo`
    - [x] `M03a:307` `CreateRenderTargetBitmap`
    - [x] `M03a:328` `BeginLayer`
    - [x] `M03a:350` `EndLayer`
    - [x] `M03a:358` `EndAndIgnoreAllLayers`
    - [x] `M03a:375` `ReadEnabledDisplays`
    - [x] `M03b:156` `GetType`
    - [x] `M03b:164` `SetClearTypeHint`
    - [x] `M03a:401` `GetBitmapSource`
    - [x] `M03a:417` `GetCacheableBitmapSource`
    - [x] `M03a:427` `GetBitmap`
    - [x] `M03a:442` `GetSize`
    - [x] `M03a:458` `GetPixelFormat`
    - [x] `M03a:468` `GetResolution`
    - [x] `M03a:479` `CopyPalette`
    - [x] `M03a:489` `CopyPixels`
    - [x] `M03a:502` `Present`
    - [x] `M03a:511` `ScrollBlt`
    - [x] `M03a:522` `Invalidate`
    - [x] `M03a:532` `SetPosition`
    - [x] `M03a:542` `GetInvalidRegions`
    - [x] `M03a:557` `UpdatePresentProperties`
    - [x] `M03a:569` `GetIntersectionWithDisplay`
    - [x] `M03a:581` `WaitForVBlank`
    - [x] `M03a:590` `AdvanceFrame`
    - [x] `M03a:597` `GetNumQueuedPresents`
    - [x] `M03a:609` `CanReuseForThisFrame`
    - [x] `M03a:626` `CanAccelerateScroll`
    - [ ] `M03a:387` `UINT CDummyRenderTarget::GetRealizationCacheIndex()`：仅已定位，[M03-NE02](m03-dummy.md#m03-dummy-remainder) 待证，不单派。
- [ ] <a id="m04-task"></a>M09-S2-M04 — M04；[queue M04](../../plans/m09-targets/queue-001.md)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - **有限静态支持已结转：** [聚合、可见性及直接消费者证据](m04-meta-aggregation.md#m04-meta-aggregation-evidence) · [权威账](index.md#m04-local) · [M04-NE01](m04-meta-aggregation.md#m04-ne01)。本地无独立方法定义，不建方法框；候选入口及生产可见性仍 `NeedsEvidence`。
- [ ] <a id="m05-task"></a>M09-S2-M05 — M05；[queue M05](../../plans/m09-targets/queue-001.md#L23)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - **有限静态支持已结转：** [配置、导入／宏、项目项与架构条件简表](m05-meta-project.md#m05-meta-project-evidence) · [权威账](index.md#m05-local) · [M05-NE01](m05-meta-project.md#m05-ne01)。项目文本不计方法，有效配置、生产绑定与验收仍 `NeedsEvidence`。
- [ ] <a id="m06-task"></a>M09-S2-M06 — M06；[queue M06](../../plans/m09-targets/queue-001.md#L24) · [物理键](../../inventory/m09-targets/files-001.md#L34)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名按整类或紧凑职责片只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="m06-aliased-clip-reviewed"></a> **整类有限静态交付：** [逐定义证据](m06-aliased-clip.md#m06-aliased-clip-evidence) · [权威账](index.md#m06-local)。声明及直接支持边不重计。
    - [x] `M06:77` `CAdjustAliasedClip::CAdjustAliasedClip(__inout_ecount_opt(1) CAliasedClip *pAliasedClip)`（构造始终定义，另有 `DBG` 初始化项）
    - [x] `M06:96` `CAdjustAliasedClip::~CAdjustAliasedClip()`
    - [x] `M06:110` `HRESULT CAdjustAliasedClip::BeginPrimitiveAdjustInternal(__out_ecount(1) bool *pfRequiresAdjustment)`
    - [x] `M06:143` `HRESULT CAdjustAliasedClip::BeginDeviceAdjustInternal(__in_ecount(idx+1) MetaData *prgMetaData, UINT idx)`
    - [x] `M06:171` `void CAdjustAliasedClip::EndPrimitiveAdjustInternal()`
    - [x] `M06:186` `void CAdjustAliasedClip::DbgSaveState()`（`#if DBG`）
    - [x] `M06:201` `void CAdjustAliasedClip::DbgCheckState() const`（`#if DBG`）
    - [ ] [M06-NE01](m06-aliased-clip.md#m06-ne01)：生产映射、有效配置及兼容验收待证，组及三个子门保持未勾。
- [ ] <a id="m07-task"></a>M09-S2-M07 — M07；[queue M07](../../plans/m09-targets/queue-001.md#L25) · [物理键](../../inventory/m09-targets/files-001.md#L35)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名按整类或紧凑职责片只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="m07-bitmap-source-reviewed"></a> **整类有限静态交付：** [逐定义证据](m07-bitmap-source.md#m07-bitmap-source-evidence) · [权威账](index.md#m07-local)。声明及直接支持边不重计。
    - [x] `M07:76` `CAdjustBitmapSource::CAdjustBitmapSource(__in_ecount_opt(1) IWGXBitmapSource **ppIBitmapSource)`（构造始终定义，另有 `DBG` 初始化项）
    - [x] `M07:97` `CAdjustBitmapSource::~CAdjustBitmapSource()`
    - [x] `M07:113` `HRESULT CAdjustBitmapSource::BeginPrimitiveAdjustInternal(__out_ecount(1) bool *pfRequiresAdjustment)`
    - [x] `M07:161` `HRESULT CAdjustBitmapSource::BeginDeviceAdjustInternal(__in_ecount(idx+1) MetaData *prgMetaData, UINT idx)`
    - [x] `M07:199` `void CAdjustBitmapSource::EndPrimitiveAdjustInternal()`
    - [x] `M07:219` `void CAdjustBitmapSource::DbgSaveState()`（`#if DBG`）
    - [x] `M07:233` `void CAdjustBitmapSource::DbgCheckState() const`（`#if DBG`）
    - [ ] [M07-NE01](m07-bitmap-source.md#m07-ne01)：生产映射、有效配置和兼容验收待证，组及三个子门保持未勾。
- [ ] <a id="m08-task"></a>M09-S2-M08 — M08；[queue M08](../../plans/m09-targets/queue-001.md#L26) · [物理键](../../inventory/m09-targets/files-001.md#L36)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="m08-bounds-reviewed"></a> **整类有限静态交付：** [逐定义证据](m08-bounds.md#m08-bounds-evidence) · [权威账](index.md#m08-local)。声明及直接支持边不重计。
    - [x] `M08:73` `CAdjustBounds::CAdjustBounds(__deref_opt_inout_ecount(1) CMilRectF const **ppBoundsToAdjust)`
    - [x] `M08:107` `CAdjustBounds::~CAdjustBounds()`
    - [x] `M08:120` `bool CAdjustBounds::BeginPrimitiveAdjust() const`
    - [x] `M08:135` `void CAdjustBounds::BeginDeviceAdjust(__in_ecount(idx+1) MetaData const *prgMetaData, UINT idx)`
    - [ ] [M08-NE01](m08-bounds.md#m08-ne01)：生产映射、有效配置和兼容验收待证，组及三个子门保持未勾。
- [ ] <a id="m09-task"></a>M09-S2-M09 — M09；[queue M09](../../plans/m09-targets/queue-001.md#L27) · [物理键](../../inventory/m09-targets/files-001.md#L37)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="m09-adjust-object-reviewed"></a> **整类有限静态交付：** [逐定义证据](m09-adjust-object.md#m09-adjust-object-evidence) · [权威账](index.md#m09-local)。声明、实例化使用及直接支持边不重计。
    - [x] `M09:56` `bool CAdjustObject<TAdjustor>::GetEndPrimitiveNeeded() const`（类内定义）
    - [x] `M09:76` `CAdjustObject<TAdjustor>::CAdjustObject()`
    - [x] `M09:91` `CAdjustObject<TAdjustor>::~CAdjustObject()`
    - [x] `M09:107` `HRESULT CAdjustObject<TAdjustor>::BeginPrimitiveAdjust(__out_ecount(1) bool *pfRequiresAdjustment)`
    - [x] `M09:141` `HRESULT CAdjustObject<TAdjustor>::BeginDeviceAdjust(__in_ecount(idx+1) MetaData *prgMetaData, UINT idx)`
    - [x] `M09:172` `void CAdjustObject<TAdjustor>::EndPrimitiveAdjust()`
    - [x] `M09:196` `void CAdjustObject<TAdjustor>::DbgSaveState()`（定义始终存在，仅函数体内调用受 `#if DBG` 控制）
    - [x] `M09:215` `void CAdjustObject<TAdjustor>::DbgCheckState()`（定义始终存在，仅函数体内调用受 `#if DBG` 控制）
    - [ ] [M09-NE01](m09-adjust-object.md#m09-ne01)：生产映射、有效配置和兼容验收待证，组及三个子门保持未勾。
- [ ] <a id="m10-task"></a>M09-S2-M10 — M10；[queue M10](../../plans/m09-targets/queue-001.md#L28) · [物理键](../../inventory/m09-targets/files-001.md#L38)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="m10-adjust-transforms-reviewed"></a> **整类有限静态交付：** [逐定义证据](m10-adjust-transforms.md#m10-adjust-transforms-evidence) · [权威账](index.md#m10-local)。声明及直接支持边不重计。
    - [x] `M10:115` `CAdjustTransform::CAdjustTransform(__in_ecount_opt(1) PVariantInMultiOutSpaceMatrix pTransform)`
    - [x] `M10:131` `CAdjustTransform::~CAdjustTransform()`
    - [x] `M10:145` `HRESULT CAdjustTransform::BeginPrimitiveAdjustInternal(__out_ecount(1) bool * const pfRequiresAdjustment)`
    - [x] `M10:176` `HRESULT CAdjustTransform::BeginDeviceAdjustInternal(__in_ecount(idx+1) MetaData const *prgMetaData, UINT idx)`
    - [x] `M10:196` `void CAdjustTransform::EndPrimitiveAdjustInternal()`
    - [x] `M10:213` `void CAdjustTransform::DbgSaveState()`（仅 `#if DBG`）
    - [x] `M10:228` `void CAdjustTransform::DbgCheckState()`（仅 `#if DBG`）
    - [x] `M10:41` `template<typename AnyCoordSpace> PVariantInMultiOutSpaceMatrix::PVariantInMultiOutSpaceMatrix(CMultiOutSpaceMatrix<AnyCoordSpace> *pGenericMultiOutSpaceMatrix)`（[同批轻量适配](m10-adjust-transforms.md#m10-matrix-pointer-adapter-evidence)，类内定义）
    - [x] `M10:50` `PVariantInMultiOutSpaceMatrix::operator CMultiOutSpaceMatrix<CoordinateSpace::Variant> * () const`（类内定义）
    - [ ] [M10-NE01](m10-adjust-transforms.md#m10-ne01)：生产映射、有效配置和兼容验收待证，组及三个子门保持未勾。
- [ ] <a id="m11-task"></a>M09-S2-M11 — M11a/M11b；[queue M11](../../plans/m09-targets/queue-001.md#L29) · [物理键](../../inventory/m09-targets/files-001.md#L39-L40)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="m11-creation-reviewed"></a> **创建、构造及释放（有限静态）**：原 owner M09／M11；路径 `core/meta/metabitmaprt.cpp`（M11a）及 `core/meta/metabitmaprt.h`（M11b）。仅以下七个定义；声明不重计。
    - [x] `M11a:40` `void * __cdecl CMetaBitmapRenderTarget::operator new(size_t cb, size_t cRTs)`（40–61；M11b:53）：先检查 `cRTs * sizeof(MetaData)` 再检查加上对象字节数；用 `WPFAlloc` 从 `ProcessHeap` 分配，检查失败沿清理路径返回空指针。
    - [x] `M11b:55` `void __cdecl CMetaBitmapRenderTarget::operator delete(void * pv)`：类内定义，通过 `WPFFree(ProcessHeap, pv)` 释放。
    - [x] `M11b:57` `void __cdecl CMetaBitmapRenderTarget::operator delete(void * pv, size_t)`：类内对应分配重载的释放入口，同样归还 `ProcessHeap`，不使用第二参数。
    - [x] `M11a:73` `CMetaBitmapRenderTarget::Create(UINT uWidth, UINT uHeight, UINT cRTs, MetaData *pMetaData, CDisplaySet const *pDisplaySet, IntermediateRTUsage usageInfo, MilRTInitialization::Flags dwFlags, CMetaBitmapRenderTarget **ppMetaRT)`（72–115；M11b:81–90；返回 `STDMETHODIMP`）：先清输出；按槽数分配、判空、加引用后调用 `Init`；失败用 `ReleaseInterface` 清理输出，成功交付已持引用对象。
    - [x] `M11a:131` `CMetaBitmapRenderTarget::CMetaBitmapRenderTarget(UINT cMaxRTs, CDisplaySet const *pDisplaySet)`（131–141；M11b:48–51）：将对象尾部地址、槽数和显示集合传入基类；本地构造体为空。
    - [x] `M11a:154` `CMetaBitmapRenderTarget::~CMetaBitmapRenderTarget()`（154–160；M11b:61）：遍历 `m_cRT` 个槽，仅在此析构体中释放各槽 `pIRTBitmap`；不据此核销基类及 `pInternalRT` 释放链。
    - [x] `M11a:218` `HRESULT CMetaBitmapRenderTarget::Init(UINT uWidth, UINT uHeight, IntermediateRTUsage usageInfo, MilRTInitialization::Flags dwFlags, MetaData const *pMetaData)`（签名至 224、体 225–371；M11b:65–71）：记录尺寸并拒绝超 `SURFACE_RECT_MAX`；启用槽按缓存索引复用先前同索引或软件槽，否则创建子位图目标并查询 `IRenderTargetInternal`。仅成功后启用新槽、从实际子目标取缓存索引并设本地边界；首个失败停止迭代并返回，回收由创建失败路径处理；`DBG` 检查不另计定义。
  - <a id="m11-remaining-reviewed"></a> **位图接口、目标转发与借用查询（有限静态，16 个互异定义）**：原 owner M09／M11；`a` = `core/meta/metabitmaprt.cpp`，`b` = `core/meta/metabitmaprt.h`。下表签名均属 `CMetaBitmapRenderTarget`，按方法名所在行作物理键；`b` 列仅为配对声明。原[创建、构造及释放七键](#m11-creation-reviewed)不重计。

    | 独立签名框与键 | 定义范围／配对声明 | 静态合同与边界 |
    |---|---|---|
    | [x] `M11a:172` `STDMETHODIMP HrFindInterface(REFIID, void **)` | a:171–206／b:63 | 空输出地址返回 `E_INVALIDARG`；本地识别三种 IID 并返回对应 `this` 接口、不增引用；其他 IID 交给基类，保留其返回值。 |
    | [x] `M11a:471` `STDMETHODIMP GetBitmapSource(IWGXBitmapSource ** const)` | a:470–481／b:119–121 | 断言元数据存在；写入自身、`AddRef`，返回 `S_OK`，不是借用输出。 |
    | [x] `M11a:494` `STDMETHODIMP GetCacheableBitmapSource(IWGXBitmapSource ** const)` | a:493–506／b:123–125 | 清空输出、调用 `RIP`，源码返回 `E_NOTIMPL`；不推定诊断宏有效行为或候选缺实现。 |
    | [x] `M11a:518` `STDMETHODIMP GetBitmap(IWGXBitmap ** const)` | a:517–523／b:127–129 | 源码返回 `WGXERR_NOTIMPLEMENTED`，不写输出、不交付引用。 |
    | [x] `M11a:387` `STDMETHODIMP_(VOID) GetBounds(MilRectF * const)` | a:387–409／b:98–100 | 从空矩形开始，对所有非空 `pInternalRT` 的结果取并集，不按 `fEnable` 过滤；没有子目标则输出空矩形。 |
    | [x] `M11a:421` `STDMETHODIMP Clear(const MilColorF *, const CAliasedClip *)` | a:420–427／b:102–105 | 两个可空参数原样交基类，原样返回结果；本地无附加检查。 |
    | [x] `M11a:439` `STDMETHODIMP Begin3D(MilRectF const &, MilAntiAliasMode::Enum, bool, FLOAT)` | a:438–447／b:107–112 | 边界、抗锯齿、Z 缓冲开关和 Z 值原样交基类，直接返回其状态。 |
    | [x] `M11a:450` `STDMETHODIMP End3D()` | a:449–454／b:114–115 | 直接转发并返回基类状态；本地无附加收尾。 |
    | [x] `M11a:535` `HRESULT GetNumQueuedPresents(UINT *)` | a:534–540／b:131–133 | 输出地址交基类，返回边经 `RRETURN`，本地不计算或写队列数。 |
    | [x] `M11a:556` `STDMETHODIMP GetSize(UINT *, UINT *)` | a:555–565／b:137–140 | 分别写入已存宽、高，返回 `S_OK`；本地无空指针分支。 |
    | [x] `M11a:577` `STDMETHODIMP GetPixelFormat(MilPixelFormat::Enum *)` | a:576–582／b:142–144 | 返回 `E_ACCESSDENIED`，不写像素格式。 |
    | [x] `M11a:594` `STDMETHODIMP GetResolution(double *, double *)` | a:593–600／b:146–149 | 返回 `E_ACCESSDENIED`，不写两个 DPI 输出。 |
    | [x] `M11a:612` `STDMETHODIMP CopyPalette(IWICPalette *)` | a:611–617／b:151–153 | 返回 `E_ACCESSDENIED`，不读取或修改调色板。 |
    | [x] `M11a:629` `STDMETHODIMP CopyPixels(const MILRect *, UINT, UINT, BYTE *)` | a:628–637／b:155–160 | 返回 `E_ACCESSDENIED`；不检查矩形、步幅或容量，不写缓冲。 |
    | [x] `M11a:655` `HRESULT GetCompatibleSubRenderTargetNoRef(IMILResourceCache::ValidIndex, DisplayId, IMILRenderTargetBitmap **)` | a:654–677／b:165–169 | 调内部查找，命中写借用指针且不 `AddRef`；空结果沿 `RIPW`／`MIL_THR(WGXERR_INTERNALERROR)` 路径，源码随后赋空输出并 `RRETURN(hr)`；不推定宏在有效配置中的行为。 |
    | [x] `M11a:694` `IMILRenderTargetBitmap *GetCompatibleSubRenderTargetNoRefInternal(IMILResourceCache::ValidIndex, DisplayId)` | a:693–758／b:173–176 | 无显示 ID 时只扫启用槽，同索引末个命中覆盖前项；未命中且尚非软件索引时重扫软件索引。指定显示 ID 时用显示索引转取实际位图槽，不走缓存回退；映射与槽有效性依赖 `Verify`／断言。返回槽指针或空，不增引用。 |

    基类调用、宏和配对声明仅作支持边；不将源码返回的拒绝或未实现状态记为候选 `NotImplemented`，不补造原 methodId。

  - [ ] <a id="m11-ne01"></a> **M11-NE01**：仍待证。原 owner M09／M11；待核基类及调用方完整引用/释放链（含 `NoRef` 借用期间的持有者）、显示槽映射前提与诊断／错误宏的有效配置、生产映射及兼容验收。后续须另行授权，先定点对照直接调用边和有效配置；本批不关闭正式门。
- [ ] <a id="m12-task"></a>M09-S2-M12 — M12a/M12b；[queue M12](../../plans/m09-targets/queue-001.md#L30)；PendingExpansion。
  - [七条签名及逐键证据](m12-meta-iterator.md#m12-iterator-evidence)已全文回读，见[权威账](index.md#m12-local)；[M12-NE01](m12-meta-iterator.md#m12-ne01)和正式子门仍开放。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="m13-task"></a>M09-S2-M13 — M13a/M13b；[queue M13](../../plans/m09-targets/queue-001.md#L31)；PendingExpansion。
  - [生命周期四条签名](m13-meta-target-lifetime.md#m13-lifetime-evidence)仅回链；[启用槽查询与普通派发六条独立签名](m13-enabled-slots.md#m13-enabled-slots-evidence)已全文回读，见[权威账](index.md#m13-local)。[M13-NE01](m13-meta-target-lifetime.md#m13-ne01) 与 [M13-NE02](m13-enabled-slots.md#m13-ne02) 均待证，三个正式子门仍未勾。
  - [层派发三条已勾签名（M13a:1116、1241、1272）](m13-layer-dispatch.md#m13-layer-dispatch-evidence)已全文回读；按[权威账](index.md#m13-local)结转一次，[M13-NE03](m13-layer-dispatch.md#m13-ne03) 待证。
  - [3D 开始／结束两条已勾签名（M13a:454、536）](m13-3d-dispatch.md#m13-3d-dispatch-evidence)已全文回读；按[权威账](index.md#m13-local)一次结转，[M13-NE04](m13-3d-dispatch.md#m13-ne04) 待证。
  - [清空、有效边界与普通 2D 绘制六条已勾签名](m13-drawing-dispatch.md#m13-drawing-evidence)已全文回读，见[权威账](index.md#m13-local)；[M13-NE05](m13-drawing-dispatch.md#m13-ne05) 待证。
  - [共享槽上下文续批四条已勾签名](m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)已全文回读（M13a:35、683、908、1457），按[权威账](index.md#m13-local)一次结转；[M13-NE06](m13-drawing-dispatch.md#m13-ne06) 待证。
  - [接口识别与设备查询尾包四条已勾签名](m13-interface-device-tail.md#m13-interface-device-tail-evidence)及[差集核对](m13-interface-device-tail.md#本地显式定义双向核对)已回读（M13a:72、568、1437；M13b:226），按[权威账](index.md#m13-local)结转一次。显式差集归零仅限两物理文件；[M13-NE07](m13-interface-device-tail.md#m13-ne07) 待证，正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 按有限职责批逐签名只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="m14-task"></a>M09-S2-M14 — M14a/M14b；[queue M14](../../plans/m09-targets/queue-001.md#L32)；PendingExpansion。
  - [PCH 入口与聚合头](m14-meta-pch.md#m14-meta-pch-evidence)已结转一个支持包；[项目声明与六个直接消费者配置接缝](m14-meta-pch.md#m14-pch-config-evidence)补记同一包，按[权威账](index.md#m14-local)不重计；[M14-NE01](m14-meta-pch.md#m14-ne01) 仍待证，三个正式子门未勾。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
