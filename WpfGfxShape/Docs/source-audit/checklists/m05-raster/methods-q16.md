# M05 Q16：软件中间目标创建

[组门](checklist-001.md#L81) · [类进度](class-progress.md)。F031=`core/sw/swlib/SwIntermediateRTCreator.cpp`，F032=`core/sw/SwIntermediateRTCreator.h`。正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q16-closeout"></a>
## B01 · `CSwIntermediateRTCreator` 与局部组末

- [x] `CSwIntermediateRTCreator::CSwIntermediateRTCreator(MilPixelFormat::Enum fmtTarget, DisplayId associatedDisplay DBG_STEP_RENDERING_COMMA_PARAM(__in_ecount_opt(1) ISteppedRenderingDisplayRT *pDisplayRTParent))` · F031:22–34 ↔ F032:16–20 · [B01](#q16-closeout)：保存格式与显示标识；仅步进调试保存借用的显示父指针，不在本体分配中间目标。
- [x] `STDMETHODIMP CSwIntermediateRTCreator::CreateRenderTargetBitmap(UINT width, UINT height, IntermediateRTUsage usageInfo, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap, __in_opt DynArray<bool> const *pActiveDisplays)` · F031:46–93 ↔ F032:25–32 · [B01](#q16-closeout)：任一轴大于 `MAX_INT_TO_FLOAT` 返回尺寸不支持；混合用途选择最佳混合格式，否则沿用目标格式。委托创建时传宽高、格式、96 DPI、关联显示与条件调试父对象，传播 HRESULT；不使用活动显示数组，也不把 `dwFlags` 传入本调用。创建体与输出引用寿命不跨组重复计数。
- [x] `STDMETHODIMP CSwIntermediateRTCreator::ReadEnabledDisplays(__inout DynArray<bool> *pEnabledDisplays)` · F031:104–137 ↔ F032:34–36 · [B01](#q16-closeout)：取得当前显示集，无关联显示则全 false，有关联则查索引后只置该项；查找失败透传并归还显示集引用。数量匹配是断言，不记为发布中的 HRESULT 分支。

**Q16-NE01（owner M05/Q16）**：候选 `Direct3D9SoftwareIntermediateRenderTargetCreator.cs:5–151` 已见尺寸护栏、混合格式选择、96 DPI、显示标识及清理；候选还转发 `initializationFlags` 到请求、显示数组长度不匹配显式返回失败，并经 finally 归还内部表面和显示集。须核接收方是否实际消费标志、格式分支及创建失败的输出/引用合同；不把请求字段多寡当成已证像素差异。普通验收按等于/超过上界、混合与非混合、无显示/单显示及创建失败区分结果。

支持：F031:14 用 PCH，`sw.vcxproj:70` 列源，`precomp.hpp:64` → `sw.h:64` → F032。F032 只有该类声明及条件父指针，无本地内联或分配宏；步进调试宏来源见 Q14。局部 **3 个定义（均 F031）、1 类、2 个支持片**；真实配置与候选验收仍待证，正式门不勾，不阻塞 Q17。
