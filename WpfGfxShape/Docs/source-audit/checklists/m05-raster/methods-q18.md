# M05 Q18：栅格接口 → 扫描选择 → 输出

[组门](checklist-001.md#L91) · [类进度](class-progress.md)。F035=`core/sw/swlib/swrast.cpp`，F036=`core/sw/swrast.h`。正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q18-interfaces"></a>
## B01 · 抽象源、span 接口及预滤入口

- [x] `virtual CColorSource::~CColorSource()` · F036:41 · [B01](#q18-interfaces)：空体；资源释放、扫描操作与格式是纯虚合同（42–44），不计本地实现。
- [x] `virtual COutputSpan::~COutputSpan()` · F036:68 · [B01](#q18-interfaces)：空体；`void OutputSpan(INT y, INT xMin, INT xMax)`（70）只声明回调。Q11 是矩形裁剪的定义归属。
- [x] `virtual CColorSourceCreator::~CColorSourceCreator()` · F036:164 · [B01](#q18-interfaces)：空体；其他纯虚入口描述选择/归还借用色源，不计实现。
- [x] `HRESULT CColorSourceCreator::GetCS_PrefilterAndResample(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, MilBitmapWrapMode::Enum wrapMode, __in_ecount_opt(1) const MilColorF *pBorderColor, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatTextureHPCToDeviceHPC, MilBitmapInterpolationMode::Enum interpolationMode, bool prefilterEnable, FLOAT prefilterThreshold, __inout_ecount_opt(1) IMILResourceCache *pICacheAlternate, __deref_out_ecount(1) CColorSource **ppColorSource)` · F035:1106–1157 ↔ F036:224–234 · [B01](#q18-interfaces)：媒体选项可关闭预滤；复制矩阵，由 Q10 实现器调整副本，随后按 wrap、边色、插值生成借用色源。退出归还临时位图引用，透传 HRESULT；不修改调用者原矩阵，不转移 creator 的对象所有权。

F036:86–91 的 `CSpanClipper` 和 :112–159 的 `CSpanSink` 仅交抽象接口支持，分别描述裁剪转发、管线设置/清理及 AA filler 交接；无本地显式方法，不造隐式析构或计为完成方法类。本片 3 个方法类、4 个定义；物理支持片留组末。**Q18-NE01**：候选 `Direct3D9SoftwareRenderTargetSurface.cs:279–303,321–347` 已见请求和执行，不证明抽象借用合同；需匹配预滤调整后的坐标、目标裁剪与清理顺序，不把借用与引用持有混作等价。

<a id="q18-resample"></a>
## B02 · `CResampleSpanCreator_sRGB`

- [x] `CResampleSpanCreator_sRGB::CResampleSpanCreator_sRGB()` · F035:907–920 ↔ F036:289 · [B02](#q18-resample)：恒等、最近邻、MMX 与当前编译分支双线性槽置空。
- [x] `CResampleSpanCreator_sRGB::~CResampleSpanCreator_sRGB()` · F035:922–936 ↔ F036:290 · [B02](#q18-resample)：删除拥有的采样器；双线性槽随 `ENABLE_INTEL_OPTIMIZED_BILINEAR` 选择，不重计条件分支。
- [x] `HRESULT CResampleSpanCreator_sRGB::GetCS_Resample(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, MilBitmapWrapMode::Enum wrapMode, __in_ecount_opt(1) const MilColorF *pBorderColor, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatTextureHPCToDeviceHPC, MilBitmapInterpolationMode::Enum interpolationMode, __deref_out_ecount(1) CColorSource **ppColorSource)` · F035:938–1104 ↔ F036:292–299 · [B02](#q18-resample)：WIC 包装后对非有效 32 位格式做无抖动 PBGRA 转换；查询尺寸。整数平移且 Tile/Border 优先恒等，否则最近邻或双线性。头文件定义 Intel 路径：仅 x86 取 SSE2 标志；无 SSE2 且启用 MMX 并满足输入范围才选 MMX，否则选 `CBilinearSpan`。另一文本分支为 MMX 或未优化类，实际架构绑定待证。按需创建并复用槽，初始化成功才交借用源；统一释放临时接口，透传 HRESULT。

无本类分配宏、独立设备操作或锁。本类 3 条定义。候选 `Direct3D9SoftwareImageRenderer.Affine.cs:120–149` 可见固定点步进和最近邻选择，不证原恒等优先或格式转换；NE01 对照有效整数平移 Tile/Border、最近邻、普通双线性与非 32 位来源的选点和输出，不要求同名缓存槽。

<a id="q18-srgb-source"></a>
## B03 · `CColorSourceCreator_sRGB`

以下均为本类成员。`M` 为 `const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> *pmatWorldHPCToDeviceHPC`，`O` 为 `OUT CColorSource **ppColorSource`；[共同证据](#q18-srgb-source)。

- [x] `CColorSourceCreator_sRGB()` · F035:1159–1167 ↔ F036:319：构造内嵌采样 creator，五个色源槽置空。
- [x] `~CColorSourceCreator_sRGB()` · F035:1169–1176 ↔ F036:320：删除五个拥有对象，内嵌采样 creator 的清理由 B02 负责。
- [x] `MilPixelFormat::Enum GetPixelFormat() const` · F036:321：报告 PBGRA32bpp。
- [x] `MilPixelFormat::Enum GetSupportedSourcePixelFormat(MilPixelFormat::Enum fmtSourceGiven, bool fForceAlpha) const` · F035:1218–1236 ↔ F036:322–325：仅 BGR32 且不强制 alpha 保持输入；其他用 PBGRA32。
- [x] `VOID ReleaseCS(CColorSource *pColorSource)` · F035:1188–1207 ↔ F036:327：归还借用时释放昂贵资源，保留按类型缓存的对象，不对源做 COM Release。
- [x] `HRESULT GetCS_Constant(const MilColorF *pColor, O)` · F035:1238–1266 ↔ F036:329–332：按需分配定值刷子槽，初始化成功才交出借用。
- [x] `HRESULT GetCS_EffectShader(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::DeviceHPC> *pRealizationSamplingToDevice, __inout CMILBrushShaderEffect* pShaderEffectBrush, __deref_out CColorSource **ppColorSource)` · F035:1270–1294 ↔ F036:334–338：按需建立 Q05 着色槽，转变换和画刷，失败透传。
- [x] `HRESULT GetCS_LinearGradient(const MilPoint2F *pGradientPoints, UINT nColorCount, const MilColorF *pColors, const FLOAT *pPositions, MilGradientWrapMode::Enum wrapMode, MilColorInterpolationMode::Enum colorInterpolationMode, M, O)` · F035:1298–1363 ↔ F036:340–349：由运行时 MMX 标志选择并初始化标量或 MMX 槽，两停点前提为断言；不推断实际构建的 MMX 使用。
- [x] `HRESULT GetCS_RadialGradient(const MilPoint2F *pGradientPoints, const UINT nColorCount, const MilColorF *pColors, const FLOAT *pPositions, MilGradientWrapMode::Enum wrapMode, MilColorInterpolationMode::Enum colorInterpolationMode, M, O)` · F035:1365–1411 ↔ F036:351–360：按需创建同心径向槽，透传停止点/变换与 HRESULT。
- [x] `HRESULT GetCS_FocalGradient(const MilPoint2F *pGradientPoints, UINT nColorCount, const MilColorF *pColors, const FLOAT *pPositions, MilGradientWrapMode::Enum wrapMode, MilColorInterpolationMode::Enum colorInterpolationMode, const MilPoint2F *pptOrigin, M, O)` · F035:1413–1461 ↔ F036:362–372：用独立焦点槽并额外传焦点，成功才发布借用。
- [x] `HRESULT GetCS_Resample(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, MilBitmapWrapMode::Enum wrapMode, __in_ecount_opt(1) const MilColorF *pBorderColor, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatTextureHPCToDeviceHPC, MilBitmapInterpolationMode::Enum interpolationMode, __deref_out_ecount(1) CColorSource **ppColorSource)` · F035:1463–1480 ↔ F036:374–381：原样转 B02，未另取引用。

无本地宏或条件编译，11 条定义。候选 `SoftwareBrushRealization.cs:11–37` 只证 solid/bitmap-cache 捕获，不证每类槽的复用。NE01 以同格式和刷子参数下重复借用、归还后的再次使用、混合预乘结果为判据，不要求同形槽。画刷采样实现仍归 Q05。

<a id="q18-scrgb"></a>
## B04 · 两个 scRGB creator 的已实现与未提供能力

沿用 B03 的 `M`、`O`；`R` 为 B02 `GetCS_Resample` 的完整形参列表。以下每项独立计定义，[共同证据](#q18-scrgb)。

- [x] `CResampleSpanCreator_scRGB::CResampleSpanCreator_scRGB()` · F035:1483–1486 ↔ F036:395：仅断言，无本地初始化。
- [x] `CResampleSpanCreator_scRGB::~CResampleSpanCreator_scRGB()` · F035:1488–1491 ↔ F036:396：仅断言，无本地清理。
- [x] `HRESULT CResampleSpanCreator_scRGB::GetCS_Resample(R)` · F035:1493–1505 ↔ F036:398–405：断言、E_NOTIMPL，不交色源。
- [x] `CColorSourceCreator_scRGB::CColorSourceCreator_scRGB()` · F035:1508–1511 ↔ F036:412：仅断言。
- [x] `CColorSourceCreator_scRGB::~CColorSourceCreator_scRGB()` · F035:1513–1516 ↔ F036:413：仅断言。
- [x] `MilPixelFormat::Enum CColorSourceCreator_scRGB::GetPixelFormat() const` · F036:414：返回 PRGBA128bppFloat。
- [x] `MilPixelFormat::Enum CColorSourceCreator_scRGB::GetSupportedSourcePixelFormat(MilPixelFormat::Enum, bool fForceAlpha) const` · F036:415–421：不看输入，返回 PRGBA128bppFloat；格式报告不等于生成支持。
- [x] `VOID CColorSourceCreator_scRGB::ReleaseCS(CColorSource *pColorSource)` · F035:1528–1533 ↔ F036:423：仅断言，不释放传入色源。
- [x] `HRESULT CColorSourceCreator_scRGB::GetCS_Constant(const MilColorF *pColor, O)` · F035:1535–1544 ↔ F036:425–428：断言、E_NOTIMPL。
- [x] `HRESULT CColorSourceCreator_scRGB::GetCS_EffectShader(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::DeviceHPC> *pRealizationSamplingToDevice, __inout CMILBrushShaderEffect* pShaderEffectBrush, __deref_out CColorSource **ppColorSource)` · F035:1547–1556 ↔ F036:430–434：断言、E_NOTIMPL。
- [x] `HRESULT CColorSourceCreator_scRGB::GetCS_LinearGradient(const MilPoint2F *pGradientPoints, UINT nColorCount, const MilColorF *pColors, const FLOAT *pPositions, MilGradientWrapMode::Enum wrapMode, MilColorInterpolationMode::Enum colorInterpolationMode, M, O)` · F035:1559–1574 ↔ F036:436–445：断言、E_NOTIMPL。
- [x] `HRESULT CColorSourceCreator_scRGB::GetCS_RadialGradient(const MilPoint2F *pGradientPoints, UINT nColorCount, const MilColorF *pColors, const FLOAT *pPositions, MilGradientWrapMode::Enum wrapMode, MilColorInterpolationMode::Enum colorInterpolationMode, M, O)` · F035:1576–1591 ↔ F036:447–456：断言、E_NOTIMPL。
- [x] `HRESULT CColorSourceCreator_scRGB::GetCS_FocalGradient(const MilPoint2F *pGradientPoints, UINT nColorCount, const MilColorF *pColors, const FLOAT *pPositions, MilGradientWrapMode::Enum wrapMode, MilColorInterpolationMode::Enum colorInterpolationMode, const MilPoint2F *pptOrigin, M, O)` · F035:1593–1610 ↔ F036:458–468：断言、E_NOTIMPL。
- [x] `HRESULT CColorSourceCreator_scRGB::GetCS_Resample(R)` · F035:1612–1625 ↔ F036:470–477：断言、E_NOTIMPL。

合计两类 14 条；不因空体造额外布局，也不推断 Q03 浮点采样不可用。实读候选 `Direct3D9SoftwareImageRenderer.Float.cs:76–114` 有浮点取样与复合写出，但不是上述 creator 合同。Q18-NE01 应先核原正常调用是否避开这些不支持入口，再比较对应候选返回/输出；不把原 E_NOTIMPL 标为候选缺实现。

<a id="q18-raster-state"></a>
## B05 · `CSoftwareRasterizer` 寿命、格式与画刷入口

- [x] `CSoftwareRasterizer::CSoftwareRasterizer()` · F035:61–64 ↔ F036:498 · [B05](#q18-raster-state)：默认选内嵌 sRGB creator。
- [x] `CSoftwareRasterizer::~CSoftwareRasterizer()` · F035:66–68 ↔ F036:499 · [B05](#q18-raster-state)：空体，内嵌对象按其析构处理，不经借用指针删除。
- [x] `void CSoftwareRasterizer::SetColorDataPixelFormat(MilPixelFormat::Enum fmtPixels)` · F035:70–81 ↔ F036:559 · [B05](#q18-raster-state)：仅 PBGRA32 重选 sRGB，其他仅断言；不要与一般格式谓词混为一谈。
- [x] `static bool CSoftwareRasterizer::IsValidPixelFormat32(MilPixelFormat::Enum pixelFormat)` · F036:566–571 · [B05](#q18-raster-state)：BGR32 或 PBGRA32。
- [x] `static bool CSoftwareRasterizer::IsValidPixelFormat(MilPixelFormat::Enum pixelFormat)` · F036:573–578 · [B05](#q18-raster-state)：在前项基础上接受 PRGBA128 浮点，不表示本类可选浮点 creator。
- [x] `HRESULT CSoftwareRasterizer::GetCS_Brush(CMILBrush *pBrush, __in_ecount(1) const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> &matWorldHPCToDeviceHPC, const CContextState *pContextState, OUT CColorSource **ppColorSource)` · F035:746–905 ↔ F036:582 起 · [B05](#q18-raster-state)：分派固体、线性、同心/焦点、位图预滤及着色；渐变少于两停点触发 INVALIDPARAMETER，末尾仅将该错误转透明定值源。位图传实际变换、采样参数及备用缓存，着色转其变换；借用输出，不加引用。
- [x] `BOOL IsMatrixIntegerTranslate(const CBaseMatrix *pmat)` · F035:38–59 · [B05](#q18-raster-state)：线性部分在单位阵容差内、平移在整数容差内才真；是 B02 依赖的自由函数，按定义而非注释解释。

候选 `SoftwareBrushRealization.cs:17–37` 实读固体含 opacity 及位图缓存入口；不证明渐变分派、透明回退或格式一致。Q18-NE01 以正常刷子分类、整数平移附近取样和预乘结果作验收；本片无锁/设备或局部预处理，1 部分类、7 定义（自由函数 1），绘制见 B06 起。

<a id="q18-bitmap-clear"></a>
## B06 · 清屏与位图扫描

- [x] `HRESULT CSoftwareRasterizer::Clear(__inout_ecount(1) CSpanSink *pSpanSink, __in_ecount(1) CSpanClipper *pSpanClipper, __in_ecount(1) const MilColorF *pColor)` · F035:98–181 ↔ F036:552–556 · [B06](#q18-bitmap-clear)：缺 creator 报 WRONGSTATE；取得固色后按 clip 矩形、恒等变换、无 AA/补集的 SourceCopy 建管线再栅格化。设置成功才进入扫描及其后清理，无论扫描 HRESULT 均释放 sink 昂贵资源；取色成功即归还色源，即使设置失败。
- [x] `HRESULT CSoftwareRasterizer::DrawBitmap(__inout_ecount(1) CSpanSink *pSpanSink, __in_ecount(1) CSpanClipper *pClipper, __in_ecount(1) const CContextState *pContextState, __in_ecount(1) IWGXBitmapSource *pIBitmap, __in_ecount_opt(1) IMILEffectList *pIEffect)` · F035:193–369 ↔ F036:503–509 · [B06](#q18-bitmap-clear)：显式源矩形优先，否者取源边界；把外包范围变换并取整。Extend 取样，透传插值/预滤、效果、合成及 PPAA；若有非空 snapping frame，先在设备空间 snap 四点，交恒等变换栅格化。设置成功后释放 sink 临时资源；成功借出的色源都归还，末尾归一不绘制 HRESULT。

不转移上下文/源所有权，不另加锁、设备操作或编译分支。候选 `Direct3D9SoftwareImageRenderer.Affine.cs:108–138` 可见按 clip 逐行提交、组合覆盖为零不写；`Direct3D9SoftwareRenderTargetSurface.cs:321–347` 校验并执行。NE01 以普通矩形清屏、源子矩形、snap、有/无 PPAA 和 SourceCopy 局部像素为判据；未证原 Q02 产出路径与候选直接提交在所有场景对应。

<a id="q18-text"></a>
## B07 · 文字扫描与 scratch 清理

- [x] `HRESULT CSoftwareRasterizer::DrawGlyphRun(__inout_ecount(1) CSpanSink *pSpanSink, __in_ecount(1) CSpanClipper *pSpanClipper, __inout_ecount(1) DrawGlyphsParameters &pars, __inout_ecount(1) CMILBrush *pBrush, FLOAT flEffectAlpha, __in_ecount(1) CGlyphPainterMemory *pGlyphPainterMemory, bool fTargetSupportsClearType, __out_opt bool* pfClearTypeUsedToRender)` · F035:380–520 ↔ F036:539–548 · [B07](#q18-text)：先默认输出 false 并按设备裁剪边界粗筛；初始化栈上 painter 后报告其模式，不等于已写像素。可见才借刷子、按轮廓建形并应用 brush clip；文字设置的 PPAA 条件是非 None 且 shape 经修正，栅格化仍用上下文 AA 模式。传 painter 给 Q08，不自行实现 ClearType 写出；正常流扫描后释放 sink 资源，通用 Cleanup 始终重置点/类型 scratch 并归还借出色源，不把提前 IFC 跳转写成必经 sink 清理。

无本地预处理、独立锁或设备操作。候选 `GeneratedGlyphAlpha.cs:34–68` 已读灰度路径，`Direct3D9SoftwareRenderTargetSurface.cs:305–319` 是文字初始化入口；不能据此确认按原 brush clip/轮廓与可见性分派。NE01 比较公共 clip 内普通 run、完全裁掉、ClearType 设置与真实输出；基类 painter/格式及 AUX 消费仍在原组。

<a id="q18-closeout"></a>
## B08 · 路径绘制与局部组末

- [x] `HRESULT CSoftwareRasterizer::FillPathUsingBrushRealizer(__inout_ecount(1) CSpanSink *pSpanSink, MilPixelFormat::Enum fmtTarget, DisplayId associatedDisplay, __inout_ecount(1) CSpanClipper *pSpanClipper, __in_ecount(1) const CContextState *pContextState, __inout_ecount_opt(1) BrushContext *pBrushContext, __in_ecount_opt(1) const IShapeData *pShape, __in_ecount_opt(1) const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *pmatShapeToDevice, __in_ecount(1) CBrushRealizer *pBrushRealizer, __in_ecount(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> &matWorldToDevice DBG_STEP_RENDERING_COMMA_PARAM(__inout_ecount(1) ISteppedRenderingDisplayRT *pDisplayRTParent))` · F035:532–597 ↔ F036:511–523 · [B08](#q18-closeout)：以 Q16 临时目标 creator 请求软件 realization，借用刷子和效果；空刷不绘制，其他转 FillPath，透传失败。宏只切换步进调试参数，不重计。
- [x] `HRESULT CSoftwareRasterizer::FillPath(__inout_ecount(1) CSpanSink *pSpanSink, __inout_ecount(1) CSpanClipper *pSpanClipper, __in_ecount(1) const CContextState *pContextState, __in_ecount_opt(1) const IShapeData *pShape, __in_ecount_opt(1) const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *pmatShapeToDevice, __in_ecount(1) CMILBrush *pBrush, __in_ecount(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> &matWorldToDevice, __in_ecount_opt(1) IMILEffectList *pIEffect, float rComplementFactor, __in_ecount_opt(1) const CMILSurfaceRect *prcComplementBounds)` · F035:603–734 ↔ F036:525–536 · [B08](#q18-closeout)：先裁到安全设备范围（含无限形状），若形状已在设备空间则清变换并重取 bounds。再应用 guidelines、刷子裁剪并转换路径；无点不建管线。按 fill mode、AA、效果、补集标志设置管线并转 Q02，设置成功才扫描/释放 sink；归还已经借出的色源，出口归一不绘制状态并清点/类型缓冲。

无新增设备或锁。候选 `SoftwareBrushRealization.cs:17–37` 与 `Direct3D9SoftwareRenderTargetSurface.cs:279–303` 只证捕获、设置入口；NE01 待匹配同一可见范围下安全裁剪、guidelines、刷子范围及输出，补集保持 Q01 待证。B05 的 GetCS_Brush 定义拼写 `BaseSamplingHPC`、F036:584 声明拼写 `BaseSampling`，仅按同一所属成员归账，不声称实际编译别名绑定已证。

F035:25 PCH，`sw.vcxproj:72` 列源，`precomp.hpp:64` → `sw.h:41` → F036。F036 纯虚接口与转发声明不重计；:284 宏绑定 B02 的条件槽，步进调试宏见 Q14。局部对账 **44 条定义（F035 36、F036 8），8 个有本地显式方法的类、2 个仅接口支持的抽象类、2 个物理支持片**；自由函数不计类。验收仍待证，正式门不动，不阻塞 Q19。
