# M03/E/Q30 · Effect 类组账

[物理 F056/F057](../../inventory/m03-resources/files-001.md#L67) ↔ [队列](../../plans/m03-resources/queue-001.md#L40) ↔ [组任务](../../checklists/m03-resources/checklist-002.md#q30-expansion)。核完 `Effect.cpp:1–348`、`Effect.h:1–150`，键前缀 M03。`CMilEffectDuce` 显式本体已对账；声明缺口不作正式处置。

## F056 · 默认策略、设备与资源

- [x] M001 `HRESULT CMilEffectDuce::GetLocalSpaceClipBounds(__in CRectF<CoordinateSpace::LocalRendering> unclippedBoundsLocalSpace, __in CRectF<CoordinateSpace::PageInPixels> clip, __in const CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels> *pWorldTransform, __out CRectF<CoordinateSpace::LocalRendering> *pClippedBoundsLocalSpace)`（36–52）：复制未裁区域，忽略 clip 和变换，保留整图依赖，固定 S_OK。
- [x] M002 `ShaderEffectShaderRenderMode::Enum CMilEffectDuce::GetShaderRenderMode()`（65–69）：返回 Auto，不自行执行回退或作设备能力判断。
- [x] M003 `HRESULT CMilEffectDuce::CreateIntermediateRT(__in CD3DDeviceLevel1 *pD3DDevice, __in UINT uWidth, __in UINT uHeight, __in D3DFORMAT d3dfmtTarget, __out CD3DVidMemOnlyTexture **ppVidMemOnlyTexture)`（82–153）：default pool、非多重采样；descriptor 返回 S_FALSE 或尺寸改变改报不支持，不采用调整后尺寸。创建一层不可逐出的纹理；失败释放输出槽，本体未先清槽，待核调用方预置和下游失败写回合同。
- [x] M004 `HRESULT CMilEffectDuce::SetupVertexTransform(__in const CContextState *pContextState, __in CD3DDeviceLevel1 *pDevice, float destinationWidth, float destinationHeight, bool passToFinalDestination)`（164–234）：最终目标按尺寸→WorldToDevice→设备投影；中间目标翻 Y 并按宽高倒数加半像素校正；统一转置写四组寄存器，设备错误透传；无零尺寸分支。
- [x] M005 `HRESULT CMilEffectDuce::SetSamplerState(__in CD3DDeviceLevel1 *pDevice, UINT uSamplerRegister, bool setAddressMode, bool useBilinear)`（246–298）：按需写 U/V clamp，再以 linear 或 point 设置 min/mag；部分成功后失败不回滚，待核调用层状态重建。
- [x] M006 `HRESULT CMilEffectDuce::LockResource(__in UINT resourceId, __deref_out_bcount(*pSizeInBytes) BYTE **ppResource, __out UINT *pSizeInBytes)`（315–346）：`g_DllInstance` 按整数 ID 查 RT_RCDATA、加载、取尺寸、锁定；Win32 失败走 IFCW32，空锁指针 E_FAIL；借用模块资源至卸载，不要求释放。失败可能已写尺寸，不承诺同时清空输出；实际资源打包待证。

## F057 · 类内和分配

- [x] M007 `CMilEffectDuce(__in_ecount(1) CComposition* pComposition)`（31–34）：保存 NoRef 指针，不 AddRef。
- [x] M008 `CMilEffectDuce()`（36–38）：空本体，不显式初始化 NoRef；不得脱离派生构造/分配条件推断。
- [x] M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（42–45）：仅匹配 TYPE_EFFECT。
- [x] M010 `virtual bool UsesImplicitInput()`（83）：默认 true，派生可覆写。
- [x] M011 `virtual byte GetShaderMajorVersion()`（85–92）：默认 2，不证实际 shader 版本。
- [x] M012 `__out CComposition *GetCompositionDeviceNoRef()`（96–100）：断言非空后返回借用，不转移所有权。

F057:29 CLEAR 宏，`MemUtils.h:230–235` 共享定义不重计，实际配置待证：

- [x] M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：计量堆零填充数组。
- [x] M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零合法调用区间并返回原址。
- [x] M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造错误释放。

## 支持、声明与待证

- S01/F056：PCH、dxlayer using、模块实例 extern、计量定义和注释；S02/F057：计量 extern、NoRef 字段、友元及声明。四个纯虚只登记声明；派生定义不计。
- 原 WpfGfx 内搜 `CMilEffectDuce::`，无生成成员回挂。F057:129–139 三条非纯虚 cache 声明按名称追加搜索，只见此类声明和签名不同的 `CMilPixelShaderDuce` 实现/调用；未找到本限定类定义或调用，不作定义键、不判 NotImplemented。后续核目标配置/产物可见性；不挪到 Q51 或 PixelShader 类。
- 候选限 `WpfGfxShape/Code` 搜 `GeneratedEffectResource`、`SetupVertexTransform`、`CreateIntermediateRT`、`PS_DropShadow`，仅命中 `GeneratedEffectResources.cs:24` 的依赖资源基类。沿 Q29/Q68/Q86 消费链补证中间尺寸拒绝、投影/半像素、partial sampler 写及模块资源生命周期；不以同名缺失判缺实现。
- 6 外置＋6 内联＋6 宏＝18 定义、2 支持片；显式本体静态已完成，正式门未勾，四格 NotRun，Stage3GlobalLocked。
