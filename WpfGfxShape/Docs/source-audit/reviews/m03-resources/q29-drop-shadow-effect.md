# M03/E/Q29 · DropShadowEffect 类组账

[物理 F054/F055](../../inventory/m03-resources/files-001.md#L65) ↔ [队列](../../plans/m03-resources/queue-001.md#L39) ↔ [组任务](../../checklists/m03-resources/checklist-002.md#q29-expansion)。核读 `DropShadowEffect.cpp:1–1049`、`DropShadowEffect.h:1–161`；键前缀 M03。`CMilDropShadowEffectDuce` 整类部分。

## F054 · 初始化和绘制

- [x] M001 `CMilDropShadowEffectDuce::~CMilDropShadowEffectDuce()`（31–34）：解绑实例通知，不释放静态 shader 或函数指针。
- [x] M002 `HRESULT CMilDropShadowEffectDuce::Initialize()`（42–76）：静态 shader 未设置时锁定 PS_DropShadow 资源、创建 HardwareOnly shader，成功转交静态引用，失败释放局部接口并传错；本体不加锁，进程/设备生命周期待证。
- [x] M003 `HRESULT CMilDropShadowEffectDuce::ApplyEffectSw(__in CContextState *pContextState, __in CSwRenderTargetSurface *pDestRT, __in CMILMatrix *pScaleTransform, UINT uIntermediateWidth, UINT uIntermediateHeight, __in_opt IWGXBitmap *pImplicitInput)`（87–410）：断言已实现输入，锁整图；近零 opacity 用原图透传，非零时按缩放半径和整数偏移裁工作区，复制不透明段，模糊半透明段后做预乘合成。非平移/缩放时临时线性插值，清理还原并释放位图/锁/brush。第一项 scratch 分配成功而第二项失败时，`IFCOOM` 跳过正常路径的两次释放，清理不含第一项；记录静态清理差项，实际失败可达性及分配余额待证。裁边依赖调用方留足范围，stride/格式及像素舍入另待证。
- [x] M004 `UINT *CMilDropShadowEffectDuce::AdjustSourcePointer(UINT *pBuffer, INT_PTR offsetX, INT_PTR offsetY, UINT width)`（413–419）：正 Y 向上、正 X 向右，按 `offsetY * width - offsetX` 取反向样点，无独立边界校验。
- [x] M005 `HRESULT CMilDropShadowEffectDuce::GaussianBlurLineOfPixels(__in_ecount(sourceWidth * sourceHeight) UINT *pInputBuffer, __in_ecount(nPixels + 2 * radius) UINT *pBlurIntermediateBuffer, __inout_ecount(nPixels) UINT *pOutputBuffer, UINT sourceWidth, UINT sourceHeight, UINT radius, UINT nPixels, __in_ecount(2 * radius + 1) float *pGaussianWeights)`（450–523）：半径正时调用静态 SIMD 入口进行先纵后横两遍，纵向多产两边各 radius；零半径逐像素复制。sourceHeight 未用，宽及缓冲余量是调用约定；固定 S_OK。
- [x] M006 `HRESULT CMilDropShadowEffectDuce::ApplyEffect(__in CContextState *pContextState, __in CHwSurfaceRenderTarget *pDestRT, __in CMILMatrix *pScaleTransform, __in CD3DDeviceLevel1 *pDevice, UINT uIntermediateWidth, UINT uIntermediateHeight, __in_opt CHwTextureRenderTarget *pImplicitInput)`（535–702）：输入必须已实现，失效时跳清理返回初始 S_OK；建 A8R8G8B8 中间面并设置 clamp/最近邻，opacity 精确零用透传，否则先 Gaussian 再 shader 合成。最终采样可线性，两路均 premultiplied src-over。`IFC` 传错并释放 Blur、中间纹理及取得的表面，不释放借用输入；外围设备状态重建合同待证。

## F054 · Bounds、动画、常量

- [x] M007 `HRESULT CMilDropShadowEffectDuce::TransformBoundsForInflation(__inout CMilRectF *bounds)`（716–725）：按输出方向膨胀，转发内部 HRESULT。
- [x] M008 `HRESULT CMilDropShadowEffectDuce::GetLocalSpaceClipBounds(__in CRectF<CoordinateSpace::LocalRendering> unclippedBoundsLocalSpace, __in CRectF<CoordinateSpace::PageInPixels> clip, __in const CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels> *pWorldTransform, __out CRectF<CoordinateSpace::LocalRendering> *pClippedBoundsLocalSpace)`（739–777）：变换并相交，再逆变换、反向扩采样；逆矩阵失败分支虽写原范围，却用 `IFC(S_OK)`，不会跳转失败清理，后续仍使用逆矩阵并可能覆盖输出；奇异矩阵实际输出待证。
- [x] M009 `HRESULT CMilDropShadowEffectDuce::TransformBoundsInternal(__in bool isForClipping, __inout CMilRectF *pBounds)`（792–851）：空矩形原样，非空先双轴扩半径，再按方向扩对应边；裁剪路径反向，固定 S_OK。
- [x] M010 `void CMilDropShadowEffectDuce::CalculateOffset(__in bool isScaled, __in_opt const CMILMatrix *pScaleTransform, __out float *offsetX, __out float *offsetY)`（866–895）：缩放时断言纯 2D scale，以两轴较小量乘深度；角度转弧度后用 cos/sin，正 Y 朝上。
- [x] M011 `double CMilDropShadowEffectDuce::GetBlurRadius()`（907–917）：动画优先，取与零的 max。
- [x] M012 `double CMilDropShadowEffectDuce::GetShadowDepth()`（928–938）：动画优先，负深度钳零。
- [x] M013 `double CMilDropShadowEffectDuce::GetDirection()`（948–957）：动画优先，未归一化角度。
- [x] M014 `double CMilDropShadowEffectDuce::GetOpacity()`（968–980）：动画优先，先 min(1) 后 max(0)；不以此确认非有限数行为。
- [x] M015 `MilColorF CMilDropShadowEffectDuce::GetColor()`（990–999）：动画优先，值拷贝，不作色域转换。
- [x] M016 `HRESULT CMilDropShadowEffectDuce::SetupShader(__in CD3DDeviceLevel1 *pDevice, __in const CMILMatrix *pScaleTransform, __in float destinationWidth, __in float destinationHeight)`（1012–1045）：装共享 shader，c0 写按目标尺寸归一化且反 Y 的偏移，c1 RGBA，c2 opacity；尺寸与 shader 已准备为前提，设备错误透传。

## F055 · 内联和分配

- [x] M007 `CMilDropShadowEffectDuce(__inout_ecount(1) CComposition* pComposition)`（26–29）：转交基类并保存 composition 指针，无显式 AddRef。
- [x] M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（37–40）：本类型或基类。
- [x] M009 `override HRESULT PrepareSoftwarePass(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::DeviceHPC> *pRealizationSamplingToDevice, __inout CPixelShaderState *pPixelShaderState, __deref_out CPixelShaderCompiler **ppPixelShaderCompiler)`（66–73）：固定 E_UNEXPECTED，不写 compiler；不要与 ApplyEffectSw 混同。
- [x] M010 `static inline bool IsOpaque(UINT pixel)`（89–92）：alpha 位全满才真。
- [x] M011 `static inline bool IsTranslucent(UINT pixel)`（94–97）：alpha 位非全满即真，含全透明。
- [x] M012 `static inline UINT ConvertColor(const MilColorF &pixel)`（99–106）：各分量乘 255 后整数转型并打包，未显式钳位或四舍五入。

F055:24 CLEAR 六实例实际计量键为 `CMilBlurEffectDuce`，非本类 `MtDefine`；共享 `MemUtils.h:230–235` 不重计，运行配置待证：

- [x] M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充分配。
- [x] M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] M003 `inline void __cdecl operator delete(void* pv)`：归还计量堆。
- [x] M004 `inline void __cdecl operator delete[](void* pv)`：数组归还计量堆。
- [x] M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用者区间，返原地址。
- [x] M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位失败释放路径。

## 支持与未决

- S01/F054：PCH、计量及 21/23 静态 Shader/SIMD 指针是数据不是执行定义；S02/F055：计量 extern、友元、成员及声明，数据布局归 Q20/F038。着色器实际绑定、SIMD 初始化及锁/设备寿命未验证。
- 原资源目录内类限定名搜索：F055:42–45,84–85 对应 Q51/F097 `marshal_generated.cpp:3402 ProcessUpdate、3539 RegisterNotifiers、3554 UnRegisterNotifiers`，不计。Q30 基类、Q07 Blur 及 M06 执行依赖不迁入。
- 候选搜索限 `WpfGfxShape/Code` 中 `DropShadowEffect`：`GeneratedEffectResources.cs:115–142` 是更新/动画快照候选；`FrozenVisualTree.cs:57–58`、`GeneratedSoftwareBlurEffect.cs:13` 是下游入口定位。待核实际渲染绑定、奇异矩阵反算、SW/HW 零透明度阈值、裁边和舍入、故障时 scratch 数量；不以候选入口证明等价或判缺实现。
- 16 外置＋6 内联＋6 宏＝28 独立定义、2 支持片；正式门未勾，四格 NotRun，Stage3GlobalLocked。
