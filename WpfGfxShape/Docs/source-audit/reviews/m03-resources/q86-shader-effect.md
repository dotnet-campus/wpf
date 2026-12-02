# M03/E/Q86 · ShaderEffect

[物理 F162/F163](../../inventory/m03-resources/files-003.md#L30) · [任务](../../checklists/m03-resources/checklist-005.md#q86-expansion)。本片 `ShaderEffect.cpp:1–193`；以下属 `CMilShaderEffectDuce`。

- [x] F162:M001 `~CMilShaderEffectDuce()`（30–37）：释放软件效果 brush，清 sampler 数据，再调用生成解绑，各层所有权分开。
- [x] F162:M002 `void FreeSamplerData()`（47–63）：逐项撤 brush 通知并 Free 项内状态，释放数组、清指针和计数；项内 Free 实现留后继头内片。
- [x] F162:M003 `HRESULT ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_SHADEREFFECT* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（75–139）：先清旧 samplers，再委派生成更新；两种项数各按上限截断后须一致，非空建零填充数组，按序转换寄存器/采样模式、查 Brush、登记并初始化项。错误透传，本体不恢复旧 sampler 或生成状态；实际寿命须跟后续消费。生成三键回接 [Q51 M091–M093](q51-shader-image-transform-group.md)，不重计。
- [x] F162:M004 `ShaderEffectShaderRenderMode::Enum GetShaderRenderMode()`（154–158）：委派当前 PixelShader，成功绑定是调用前提，本体无空分支。
- [x] F162:M005 `HRESULT TransformBoundsForInflation(__inout CMilRectF *bounds)`（171–182）：四边按 padding 窄化扩张，固定 S_OK，不钳数值。

候选沿 Q51 的 `GeneratedEffectResources.cs:150–180`；候选验证后提交与原生分别更新生成字段及 sampler 的阶段不同，实际状态消费/引用余额待证。5 手写定义、0 支持片，类和组均部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。

## 硬件绘制入口与软件采样准备（F162:194–536）

以下均属 `CMilShaderEffectDuce`，签名省略 SAL。

- [x] F162:M006 `HRESULT ApplyEffect(CContextState *pContextState, CHwSurfaceRenderTarget *pDestRT, CMILMatrix *pScaleTransform, CD3DDeviceLevel1 *pDevice, UINT uIntermediateWidth, UINT uIntermediateHeight, CHwTextureRenderTarget *pImplicitInput)`（194–299）：借用隐式输入纹理，先送 sampler，再按 shader 版本准备流水线、绑定目标和着色器、写变换及常量。仅在有效寄存器索引时写 UV 导数；逆矩阵失败传 NONINVERTIBLEMATRIX。以 premultiplied src-over 画 strip，成功后清纹理槽；此前失败不在本层再调用清槽。
- [x] F162:M007 `HRESULT ResetTextureStagesHw(CD3DDeviceLevel1 *pDevice)`（307–322）：按登记的 sampler 寄存器逐一置空纹理，首错返回，不重设其他设备状态。
- [x] F162:M008 `HRESULT SendShaderSamplersSw(CContextState *pContextState, CSwRenderTargetSurface *pDestRT, IWGXBitmap *pImplicitInputTexture, float implicitInputWidth, float implicitInputHeight, const CMILMatrix *pScaleTransform)`（333–411）：空 brush 跳过，隐式输入直接设置；Visual/Image 走中间面，BitmapCache 走缓存，设置以后释放临时纹理引用。未支持类型仅断言；首个准备错误退出，本体不回滚此前槽。
- [x] F162:M009 `HRESULT PrepareCacheBrushSamplerSw(CMilBitmapCacheBrushDuce *pBrush, CSwRenderTargetSurface *pDestRT, IWGXBitmap** ppBrushSwTexture)`（419–484 附近）：借兼容子目标或直接取软件目标，取得 bitmap 后移交引用；无缓存成功返空。探测 meta 接口失败回走普通目标，统一释放临时接口。
- [x] F162:M010 `HRESULT PrepareTileBrushSamplerSw(CContextState *pContextState, CMilBrushDuce *pBrush, CSwRenderTargetSurface *pDestRT, float implicitInputWidth, float implicitInputHeight, const CMILMatrix *pScaleTransform, IWGXBitmap** ppBrushSwTexture)`（493 附近至 526）：委派中间绘制，取位图后移交，统一释放局部引用。

本片新增 5 个手写定义，累计 10；支持片不增，Q51 不重计。候选待核 sampler 的正常类型分流、透传和设备状态寿命，未证等价；类和组仍部分。

## 硬件采样、常量及软件绘制（F162:537–1025）

- [x] F162:M011 `HRESULT SendShaderSamplersHw(CContextState *pContextState, CD3DDeviceLevel1 *pDevice, CHwSurfaceRenderTarget *pDestRT, CD3DVidMemOnlyTexture* pImplicitInputTexture, float implicitInputWidth, float implicitInputHeight, const CMILMatrix *pScaleTransform)`（536–653）：先按隐式输入、Visual/Image 或缓存 brush 准备各纹理，再集中绑定设备槽，避免准备中间面的绘制覆盖绑定。Clamp；nearest 独立，其余用双线性。成功或失败均清项内临时 D3D 引用；不等同回滚已绑定设备槽。
- [x] F162:M012 `HRESULT PrepareCacheBrushSamplerHw(CMilBitmapCacheBrushDuce *pBrush, CD3DDeviceLevel1 *pDevice, CHwSurfaceRenderTarget *pDestRT, CD3DVidMemOnlyTexture** ppBrushTexture)`（661 起）：无缓存时建同设备兼容的透明 1×1；有缓存时按设备索引及显示 ID 取兼容子目标。加引用交纹理，统一释放局部目标接口。
- [x] F162:M013 `HRESULT PrepareTileBrushSamplerHw(CContextState *pContextState, CMilBrushDuce *pBrush, CHwSurfaceRenderTarget *pDestRT, float implicitInputWidth, float implicitInputHeight, const CMILMatrix *pScaleTransform, CD3DVidMemOnlyTexture** ppBrushTexture)`（749 起）：借助中间绘制，取目标纹理并 AddRef 后交出，释放局部中间目标；依赖同硬件目标类型。
- [x] F162:M014 `HRESULT DrawIntoIntermediate(CContextState *pContextState, CMilBrushDuce *pBrush, IRenderTargetInternal *pDestRT, float implicitInputWidth, float implicitInputHeight, const CMILMatrix *pScaleTransform, IMILRenderTargetBitmap** ppTexture)`（792 起）：继承 render state，建兼容面并清透明，准备 bounder 与 realizer，绘制后移交目标。清理释放局部接口、删 bounder，并在释放 realizer 前清逐图元实现。该本体未使用 scale transform。
- [x] F162:M015 `HRESULT SendShaderConstantsHw(CD3DDeviceLevel1 *pDevice)`（901 起）：按照各寄存器表送 float/int 四元组再送 bool 单值，首错返回、不撤销先前常量；配对布局依赖前置状态合同。
- [x] F162:M016 `HRESULT ApplyEffectSw(CContextState *pContextState, CSwRenderTargetSurface *pDestRT, CMILMatrix *pScaleTransform, UINT uIntermediateWidth, UINT uIntermediateHeight, IWGXBitmap *pImplicitInput)`（953 起）：延迟建软件效果 brush，算像素矩形及采样变换，准备 samplers，配置效果 brush 后 DrawPath。统一清 sampler 的软件纹理和锁；不把准备阶段等同于实际绘制。

本片 6 手写定义、累计 16，未增支持及生成键。候选沿 Q51/Q47 已定位的软硬件消费，核透明空缓存、同设备兼容面、常量布局和软件锁寿命；不判等价。类和组仍部分。

## 软件 pass、通知与头内寿命（F162:1026–1273；F163:1–295）

- [x] F162:M017 `HRESULT CMilShaderEffectDuce::PrepareSoftwarePass(const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::DeviceHPC> *pRealizationSamplingToDevice, CPixelShaderState *pPixelShaderState, CPixelShaderCompiler **ppPixelShaderCompiler)`（1026–1207）：按 float 寄存器四元组写常量，索引超限返回错误；空纹理用共享空白 1×1，非空纹理取尺寸并以项内保存的读锁维持位图数据寿命。软件仅显式 Bilinear 才双线性，与硬件 Auto 不同。逆变换生成 UV 起点及步幅，按需写导数，再取 compiler；空 shader 输出空。锁清理由 M016 负责。
- [x] F162:M018 `BOOL CMilShaderEffectDuce::OnChanged(CMilSlaveResource *pSender, NotificationEventArgs::Flags e)`（1216–1225）：置 dirty、返回 TRUE 传播，不读参数。
- [x] F162:M019 `bool CMilShaderEffectDuce::UsesImplicitInput()`（1234–1249）：逐项查非空 ImplicitInputBrush，有则短路。
- [x] F162:M020 `byte CMilShaderEffectDuce::GetShaderMajorVersion()`（1257–1269）：非空转 shader，否则默认 2。

F163 外层（宏完整限定回链 Q40）：

- [x] F163:M001 `void* operator new(size_t cb)`：CLEAR 同堆零填充。
- [x] F163:M002 `void* operator new[](size_t cb)`：同堆零填充数组。
- [x] F163:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F163:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F163:M005 `void* operator new(size_t cb, void* pv)`：清调用区间返址。
- [x] F163:M006 `void operator delete(void* pv, void*)`：匹配定位失败释放。
- [x] F163:M007 `CMilShaderEffectDuce(__in_ecount(1) CComposition* pComposition)`：仅转交 Effect 基类。
- [x] F163:M008 `STDMETHOD_(ULONG, AddRef)(void)`：委派 InternalAddRef。
- [x] F163:M009 `STDMETHOD_(ULONG, Release)(void)`：委派 InternalRelease。
- [x] F163:M010 `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：委派 InternalQueryInterface。
- [x] F163:M011 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`：本类型或 Effect 基类。
- [x] F163:M012 `static HRESULT InitializeJitterLock()`：断言全局锁未建，CreateLock 后检查空；清理固定返回 S_OK，不把本地 E_FAIL 当作已传播。模块初始化合同待证。
- [x] F163:M013 `static void DeInitializeJitterLock()`：DeleteLock，不在本体清全局句柄。

F163 嵌套 `CMilShaderEffectDuce::SamplerData`（233 附近至 280）：

- [x] F163:M014 `void Init(DWORD samplerRegister, DWORD samplingMode, __in_opt CMilBrushDuce* pBrush)`：一次性初始化，持有 brush 引用，记标量并清纹理/锁槽。
- [x] F163:M015 `void Free()`：逐槽释放 brush、D3D、软件位图和锁；通知在外层 M002 解除。
- [x] F163:M016 `void SetD3DTexture(__in_opt CD3DVidMemOnlyTexture* pD3DTexture)`：ReplaceInterface 配对替换。
- [x] F163:M017 `__out CD3DVidMemOnlyTexture* GetD3DTextureNoRef()`：借出槽值。
- [x] F163:M018 `void SetSwTexture(__in_opt IWGXBitmap* pSwTexture)`：配对替换软件位图引用。
- [x] F163:M019 `__out_opt IWGXBitmap *GetSwTextureNoRef()`：借出可空软件位图。
- [x] F163:M020 `void SetSwTextureLock(__in_opt IWGXBitmapLock* pSwTextureLock)`：配对替换读锁引用。
- [x] F163:M021 `DWORD GetSamplerRegister() const`：读寄存器。
- [x] F163:M022 `DWORD GetSamplingMode() const`：读模式。
- [x] F163:M023 `CMilBrushDuce* GetBrushNoRef()`：借出 brush。

S01/F162：PCH、计量、全局空白数据和锁、条件调试参数及使用注释；S02/F163：计量/锁 extern、采样常量、声明及状态字段。SamplerData 私有构造只有声明；本组实际项由零填充分配与 Init 建立，不虚计其构造。生成包三键仍归 Q51。候选沿 Q47/Q51 的 SW/HW 路径核 Auto、锁、设备及状态释放，实际等价待证。本片净增 27 定义、2 支持片；Q86 共 43 手写定义（外层 33、嵌套 10），两类显式本体对账完成。正式门未勾，四格 NotRun，Stage3GlobalLocked；下一组 Q87。
