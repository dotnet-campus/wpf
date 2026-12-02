# M05 Q08：渲染参数 → 管线执行 → 完成／失败

[组门](checklist-001.md#L42) · [类进度](class-progress.md)。F015=`core/sw/swlib/scanpipelinerender.cpp`，F016=`core/sw/scanpipelinerender.h`。仅正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q08-state"></a>
## B01 · `CScanPipelineRendering` 状态寿命与填充器绑定

- [x] `CScanPipelineRendering::CScanPipelineRendering()` · F015:31–34 ↔ F016:56 · [B01](#q08-state)：将 AA 绑定槽置为 -1，不代表管线已经构建。
- [x] `CScanPipelineRendering::~CScanPipelineRendering()` · F015:36–43 ↔ F016:57 · [B01](#q08-state)：逐项删除本类拥有的 OSD 并重置列表，基类析构另归属。
- [x] `VOID CScanPipelineRendering::ReleaseExpensiveResources()` · F015:584–594 ↔ F016:88–90 · [B01](#q08-state)：先释放本类 OSD，再调基类清理；两次 Initialize 之间必须调用，不将构建状态重置视为拥有资源释放。
- [x] `virtual VOID CScanPipelineRendering::AssertNoExpensiveResources()` · F015:562–567 ↔ F016:94–98 · [B01](#q08-state)：DBG 确认拥有列表为空并调基类检查；非 DBG 为头内空体。条件互斥，作为一个签名、两个文本体记账。
- [x] `virtual VOID CScanPipelineRendering::ResetPipeline()` · F016:100–104 · [B01](#q08-state)：先重置基类管线，再清 AA 槽索引，不遍历拥有列表。
- [x] `void CScanPipelineRendering::SetAntialiasedFiller(__in_ecount(1) CAntialiasedFiller *pFiller)` · F015:606–615 ↔ F016:84–86 · [B01](#q08-state)：仅已有 PPAA 槽时以 Q02 的 DowncastFiller 存借用指针，不加入拥有列表；无槽不写，不证明下游不会跨调用保留指针。

无独立设备、锁或错误码。**Q08-NE01（owner M05/Q08）**：`Direct3D9SoftwareScanPipeline.cs:35–85` 可见有效代次/已绑定操作和可选 filler 槽；候选以委托调用，不证明原 OSD 布局、状态移交和借用有效期。验收对照正常初始化→使用→清理→再初始化的状态隔离、有无 AA 槽及绘制结果。嵌套 Builder2 目前只记录 F016:112 前置；不重计其他物理组的定义。

<a id="q08-render"></a>
## B02 · 普通渲染构建

- [x] `HRESULT CScanPipelineRendering::InitializeForRendering(__inout_ecount(1) CSPIntermediateBuffers &oIntermediateBuffers, MilPixelFormat::Enum fmtDest, __in_ecount(1) CColorSource *pColorSource, BOOL fPPAA, bool fComplementAlpha, MilCompositingMode::Enum eCompositingMode, UINT uClipBoundsWidth, __in_ecount_opt(1) IMILEffectList *pIEffectList, __in_ecount_opt(1) const CMatrix<CoordinateSpace::Effect,CoordinateSpace::Device> *pmatEffectToDevice, __in_ecount_opt(1) const CContextState *pContextState)` · F015:56–326 ↔ F016:62–73 · [B02](#q08-render)。借用源与中间缓冲；重置后启用 16 位转换抖动，按色源→可选效果→可选 PPAA 构建，随步骤更新混合格式。SourceCopy 走目的格式转换；SourceOver 优先特化操作，否则把目标转为混合格式、混合并转回，结合末项判断 WriteRMW 约束。无后置操作时封住末项，不把断言分支写成实际添加 WriteRMW。`End` 提交；失败调用 B01 清理并透传 HRESULT。DBG_ANALYSIS 检查宽度；无独立锁或设备操作。

候选 `Direct3D9SoftwareRenderTargetSurface.cs:279–303,321–347` 转发请求并运行 span，`Direct3D9SoftwareScanPipeline.cs:55–77` 通过委托初始化/执行；不证明其操作列表与原相同。NE01 以有效源、效果、AA 和相同目标格式，比较 SourceCopy/SourceOver 的最终像素、透明源与目标保留、失败后能否重新初始化；抖动与补集绑定继续待证。

<a id="q08-closeout"></a>
## B03 · 文字构建与局部组末

- [x] `HRESULT CScanPipelineRendering::InitializeForTextRendering(__inout_ecount(1) CSPIntermediateBuffers &oIntermediateBuffers, MilPixelFormat::Enum fmtDest, __in_ecount(1) CColorSource *pColorSource, MilCompositingMode::Enum eCompositingMode, __inout_ecount(1) CSWGlyphRunPainter &painter, bool fNeedsAA)` · F015:343–548 ↔ F016:75–82 · [B03](#q08-closeout)：重置并用 Builder2 生成画刷，源或目标不在两个 32 位格式时返回 unsupported。效果 alpha 非 1 则插入拥有的定值状态并改为 PBGRA；如需 AA 则加非补集 PPAA 并登记 filler 槽。灰度 Copy 重定向绘制缓冲到 DEST，ClearType Copy 则分别重定向颜色与 alpha 到 DEST/AUX；两模式 Over 均以 painter 操作写 DEST。借用 painter/源，不转移所有权；Finalize 提交，失败删除未移交状态并调用 B01。无局部条件编译或独立设备操作。

候选 `Direct3D9SoftwareRenderTargetSurface.cs:305–319` 与 `Direct3D9SoftwareScanPipeline.cs:61–77` 只证明文字请求/执行委托入口；Q08-NE01 须对照灰度/ClearType 的 Copy/Over、AUX 消费、alpha 顺序及清理后再建，未证分支原样迁移。

支持：F015:22–25 使用 PCH 及 F041 `scanpipelinebuilder.hpp`，物理定义归 Q21，不重计；`sw.vcxproj:65` 列 F015，`precomp.hpp:64` → `sw.h:36` → F016。F016 声明/内联及 DBG 空体见 B01。局部 **8 个独立签名、1 类、2 个支持片**：F015 七个文本体，F016 两个文本体，其中一个与 F015 条件互斥。正式验收待证，不阻塞 Q09。
