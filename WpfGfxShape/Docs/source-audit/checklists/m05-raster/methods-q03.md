# M05 Q03 紧凑组账：采样参数 → 寻址 → 插值输出

[续页 B12 起](methods-q03-002.md) · [组门](checklist-001.md#L17) · [原队列](../../plans/m05-raster/queue-001.md#L14) · [F005/F006](../../inventory/m05-raster/files-001.md#L16-L17) · [类进度](class-progress.md) · [C2](../../plans/m05-raster/mapping.md#L14)。F005=`core/sw/swlib/bilinearspan.cpp`，F006=`core/sw/bilinearspan.h`。以物理定义去重，无预造 methodId；本组未完整展开，四格 NotRun，Stage3GlobalLocked。

<a id="q03-resample-base"></a>
## B01 · `CResampleSpan<TColor>` 公共采样参数与资源

- [x] `CResampleSpan<TColor>::CResampleSpan()` · F005:388–396 ↔ F006:48 · [B01](#q03-resample-base)：锁、位指针和两个接口置空；边色四通道清零，不假定其他采样参数已经初始化。
- [x] `CResampleSpan<TColor>::~CResampleSpan()` · F005:398–402 ↔ F006:49 · [B01](#q03-resample-base)：调用资源释放；不据此推出子类缓存合同。
- [x] `HRESULT CResampleSpan<TColor>::Initialize(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, MilBitmapWrapMode::Enum wrapMode, __in_ecount_opt(1) const MilColorF *pBorderColor, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatTextureHPCToDeviceHPC)` · F005:404–453 ↔ F006:51–56 · [B01](#q03-resample-base)：逆矩阵失败返回 `WGXERR_NONINVERTIBLEMATRIX`；成功改为整数像素中心后取位数据，成功后才 AddRef 源、记 wrap 并初始化边色。
- [x] `HRESULT CResampleSpan<TColor>::InitializeBitmapPointer(__in_ecount(1) IWGXBitmapSource *pIBitmapSource)` · F005:455–556 ↔ F006:66–68 · [B01](#q03-resample-base)：尺寸限 1…INT_MAX，取格式；可查询 bitmap 时用全区 Read lock、保留锁和 bitmap 引用，锁失败不是复制分支；否则按对齐 stride 分配并 CopyPixels。复制失败释放临时区，乘积上界和缺内存各有 HRESULT。锁后 stride/data 查询有成功断言，不写成额外运行时回滚承诺。
- [x] `void CResampleSpan<GpCC>::InitializeColors(__in_ecount_opt(1) const MilColorF *pBorderColor)` · F005:567–577 ↔ F006:82–84 · [B01](#q03-resample-base)：非空时 scRGB 转 sRGB 后预乘，空时不改原值。
- [x] `void CResampleSpan<MilColorF>::InitializeColors(__in_ecount_opt(1) const MilColorF *pBorderColor)` · F005:579–589 ↔ F006:82–84 · [B01](#q03-resample-base)：非空时复制浮点颜色再预乘，空时不改原值。
- [x] `VOID CResampleSpan<TColor>::ReleaseExpensiveResources()` · F005:602–633 ↔ F006:58 · [B01](#q03-resample-base)：锁分支先释放锁再释放 bitmap，不 free 借用位数据；复制分支 free 自有数据；最后释放独立源引用并清空相关指针。无设备资源操作。
- [x] `MilPixelFormat::Enum CResampleSpan<TColor>::GetPixelFormat() const` · F006:60–63 · [B01](#q03-resample-base)：返回初始化记录的格式，无转换；`virtual/override` 保留于类声明。

上述方法体无局部配置分支；两个颜色特化分别计定义，但模板、sRGB/scRGB 别名与重复声明不增类。候选 C2 样本：`Direct3D9SoftwareImageRenderer.cs:325–339` 按相邻源行 CopyPixels；`Direct3D9SoftwareImageRenderer.Affine.cs:120–130` 在 span 入口把 IPC 系数舍入为 16.16 后步进。**Q03-NE01（owner M05/Q03）**：未证此分支与原锁/复制、像素中心逆变换或边色默认相同；从候选源取得与 wrap 调用继续追，在同一光栅坐标、奇异矩阵、透明/非透明边色、两种颜色精度时对照源样本与返回值。不同缓存粒度本身不判不兼容。

<a id="q03-nearest-srgb"></a>
## B02 · `CNearestNeighborSpan`：sRGB 最近邻

- [x] `CNearestNeighborSpan::CNearestNeighborSpan()` · F005:670–673 ↔ F006:131 · [B02](#q03-nearest-srgb)：只调用 sRGB 基类构造，无额外状态。
- [x] `ScanOpFunc CNearestNeighborSpan::GetScanOp() const` · F005:688–691 ↔ F006:134 · [B02](#q03-nearest-srgb)：返回 F005:685–686 的 `ColorSource_Image_ScanOp<CNearestNeighborSpan, GpCC>` 绑定；模板体另行计，不按实例复计类型。
- [x] `void CNearestNeighborSpan::GenerateColors(INT x, INT y, __range(1,INT_MAX) UINT uiCount, __out_ecount_full(uiCount) GpCC *pargbDest) const` · F005:693–770 ↔ F006:135 · [B02](#q03-nearest-srgb)：转换 span 两端，把起点及每步差分分别取整成 16.16；加半单位取最近整数。正常界内直接按 stride 读 ARGB，越界用 wrap 映射，Border 则输出预乘边色；每像素写一次。不取得源所有权，无局部编译分支、独立锁或 HRESULT；正 count 是调用前提。

F006:132 的 `DECLARE_METERHEAP_ALLOC` 在 `shared/util/UtilLib/MemUtils.h:221–227` 展开为以下成员；按调用点计六个操作，不把共享宏体复计为本组类型。分配传 ProcessHeap 与计量 tag，释放回同一 heap；局部未观察到额外错误转换，实际计量配置待证。

- [x] `__allocator inline __bcount(cb) void * __cdecl CNearestNeighborSpan::operator new(size_t cb)` · F006:132 / 展开 222 · [B02](#q03-nearest-srgb)：调用 `WPFAlloc`，返回其结果。
- [x] `__allocator inline __bcount(cb) void * __cdecl CNearestNeighborSpan::operator new[](size_t cb)` · F006:132 / 展开 223 · [B02](#q03-nearest-srgb)：数组分配调用同一 heap 和 tag。
- [x] `inline void __cdecl CNearestNeighborSpan::operator delete(void *pv)` · F006:132 / 展开 224 · [B02](#q03-nearest-srgb)：通过 `WPFFree` 释放。
- [x] `inline void __cdecl CNearestNeighborSpan::operator delete[](void *pv)` · F006:132 / 展开 225 · [B02](#q03-nearest-srgb)：数组释放同一 heap。
- [x] `inline __bcount(cb) void * __cdecl CNearestNeighborSpan::operator new(size_t cb, __bcount(cb) void *pv)` · F006:132 / 展开 226 · [B02](#q03-nearest-srgb)：placement 返回调用者指针，不分配。
- [x] `inline void __cdecl CNearestNeighborSpan::operator delete(void *pv, void *)` · F006:132 / 展开 227 · [B02](#q03-nearest-srgb)：对应 placement 释放重载，源码仍调用 `WPFFree`，不假定常规路径调用。

候选 `Direct3D9SoftwareImageRenderer.Affine.cs:139–149` 在 `ScalingMode == 3` 用 `SamplePoint` 后 floor，走邻点选择；未证明与原两端差分、半单位取整和所有 wrap 等价。Q03-NE01 对照半阈值两侧、负 X、1 像素纹理、跨 span 拼接和透明边色的样本位置/颜色；候选托管对象分配不按原 heap 机制判等价。

<a id="q03-nearest-scrgb"></a>
## B03 · `CNearestNeighborSpan_scRGB`：浮点最近邻

- [x] `CNearestNeighborSpan_scRGB::CNearestNeighborSpan_scRGB()` · F005:4007–4010 ↔ F006:416 · [B03](#q03-nearest-scrgb)：只构造浮点采样基类。
- [x] `ScanOpFunc CNearestNeighborSpan_scRGB::GetScanOp() const` · F005:4025–4028 ↔ F006:419 · [B03](#q03-nearest-scrgb)：返回 F005:4022–4023 的 `ColorSource_Image_ScanOp<CNearestNeighborSpan_scRGB, MilColorF>` 绑定；共享模板不重计。
- [x] `void CNearestNeighborSpan_scRGB::GenerateColors(INT x, INT y, __range(1,INT_MAX) UINT uiCount, __out_ecount_full(uiCount) MilColorF *pcolDest) const` · F005:4030–4099 ↔ F006:421 · [B03](#q03-nearest-scrgb)：转换两端，以单精度差分/步进，每像素 `CFloatFPU::Round`；界内按 `MilColorF` stride 拷贝，越界 wrap 或返回边色。无额外锁、设备或错误码；正 count 和目标容量是前提。

F006:417 调用与 B02 相同的分配宏，仅 tag 改为本类；六个展开成员按调用点逐个归账，范围和失败合同沿用 B02：

- [x] `__allocator inline __bcount(cb) void * __cdecl CNearestNeighborSpan_scRGB::operator new(size_t cb)` · F006:417 / 展开 222 · [B03](#q03-nearest-scrgb)：ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CNearestNeighborSpan_scRGB::operator new[](size_t cb)` · F006:417 / 展开 223 · [B03](#q03-nearest-scrgb)：同 heap 数组分配。
- [x] `inline void __cdecl CNearestNeighborSpan_scRGB::operator delete(void *pv)` · F006:417 / 展开 224 · [B03](#q03-nearest-scrgb)：同 heap 释放。
- [x] `inline void __cdecl CNearestNeighborSpan_scRGB::operator delete[](void *pv)` · F006:417 / 展开 225 · [B03](#q03-nearest-scrgb)：同 heap 数组释放。
- [x] `inline __bcount(cb) void * __cdecl CNearestNeighborSpan_scRGB::operator new(size_t cb, __bcount(cb) void *pv)` · F006:417 / 展开 226 · [B03](#q03-nearest-scrgb)：返回传入地址。
- [x] `inline void __cdecl CNearestNeighborSpan_scRGB::operator delete(void *pv, void *)` · F006:417 / 展开 227 · [B03](#q03-nearest-scrgb)：对应 placement 释放重载调用 `WPFFree`。

候选 `Direct3D9SoftwareImageRenderer.Float.cs:76–114,129–141` 在 `ScalingMode == 3` 以 `Floor(coord+0.5)` 选点、单精度步进，并独立应用覆盖和颜色缩放。Q03-NE01 待核原 Round 在正负半界的对应、目标布局与各 wrap 模式；判据为相同 IPC、跨 span、边界及负坐标下的选点与预乘通道。不把零覆盖跳写与本类的源采样混为一谈。

<a id="q03-bilinear-scrgb"></a>
## B04 · `CBilinearSpan_scRGB`：浮点双线性

- [x] `CBilinearSpan_scRGB::CBilinearSpan_scRGB()` · F005:4111–4114 ↔ F006:435 · [B04](#q03-bilinear-scrgb)：只初始化浮点采样基类。
- [x] `ScanOpFunc CBilinearSpan_scRGB::GetScanOp() const` · F005:4129–4132 ↔ F006:438 · [B04](#q03-bilinear-scrgb)：返回 F005:4126–4127 的 `ColorSource_Image_ScanOp<CBilinearSpan_scRGB, MilColorF>`，不另计实例。
- [x] `void CBilinearSpan_scRGB::GenerateColors(INT x, INT y, __range(1,INT_MAX) UINT uiCount, __out_ecount_full(uiCount) MilColorF *pcolDest) const` · F005:4134–4268 ↔ F006:440 · [B04](#q03-bilinear-scrgb)：单精度两端差分推进，向下取整后分离权重，非 Border 分别 wrap 两端坐标，Border 逐邻点补预乘边色；四通道先水平再垂直插值，无局部条件编译，无独立锁、设备或 HRESULT。正 count 和借用缓冲由调用方保证。

F006:436 的同宏展开（来源及失败合同见 B02），仅 tag 为本类：

- [x] `__allocator inline __bcount(cb) void * __cdecl CBilinearSpan_scRGB::operator new(size_t cb)` · 展开 222 · [B04](#q03-bilinear-scrgb)：ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CBilinearSpan_scRGB::operator new[](size_t cb)` · 展开 223 · [B04](#q03-bilinear-scrgb)：同 heap 数组分配。
- [x] `inline void __cdecl CBilinearSpan_scRGB::operator delete(void *pv)` · 展开 224 · [B04](#q03-bilinear-scrgb)：同 heap 释放。
- [x] `inline void __cdecl CBilinearSpan_scRGB::operator delete[](void *pv)` · 展开 225 · [B04](#q03-bilinear-scrgb)：同 heap 数组释放。
- [x] `inline __bcount(cb) void * __cdecl CBilinearSpan_scRGB::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B04](#q03-bilinear-scrgb)：placement 返回原地址。
- [x] `inline void __cdecl CBilinearSpan_scRGB::operator delete(void *pv, void *)` · 展开 227 · [B04](#q03-bilinear-scrgb)：对应 placement 释放重载。

候选 `Direct3D9SoftwareImageRenderer.Float.cs:76–114` 同样单精度 IPC 步进并采四个整数邻点，但上下插值向量相等时直接用上行；原每通道均运算两项加权。NE01 比较有限浮点通道、四邻点边界（特别是只有一个邻点越界）与相等行在非整数 Y 权重下的结果，区分数值容差和选点一致性；不推断实际舍入相同。

<a id="q03-identity"></a>
## B05 · `CIdentitySpan`：恒等采样

- [x] `CIdentitySpan::CIdentitySpan()` · F005:3783–3786 ↔ F006:373 · [B05](#q03-identity)：只构造 sRGB 基类；偏移及尺寸标志在初始化成功后设定。
- [x] `HRESULT CIdentitySpan::Initialize(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, MilBitmapWrapMode::Enum wrapMode, __in_ecount_opt(1) const MilColorF *pBorderColor, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatTextureHPCToDeviceHPC)` · F005:3788–3816 ↔ F006:376–381 · [B05](#q03-identity)：传播基类初始化结果，成功后识别两轴均为 2 的幂，并保存两轴负的取整平移。此处不自行判定矩阵是否为恒等采样所需的变换。
- [x] `ScanOpFunc CIdentitySpan::GetScanOp() const` · F005:3831–3834 ↔ F006:383 · [B05](#q03-identity)：绑定 F005:3828–3829 的同类型 sRGB 操作；共享模板不重计。
- [x] `VOID CIdentitySpan::GenerateColors(INT x, INT y, __range(1,INT_MAX) UINT uiCount, __out_ecount_full(uiCount) GpCC *pargbDest) const` · F005:3843–3993 ↔ F006:385 · [B05](#q03-identity)：Tile 以掩码或余数处理两轴，先取行尾再循环复制整行片段；另一分支要求 Border，分离整段越界或边色前缀/后缀与中段复制。中段 byte 数用 UIntMult 检查，`VOID` 不传播失败。借用基类位数据；无局部预处理、额外锁或设备操作。

F006:374 分配宏同 B02，使用本类 tag；逐签名计本调用点：

- [x] `__allocator inline __bcount(cb) void * __cdecl CIdentitySpan::operator new(size_t cb)` · 展开 222 · [B05](#q03-identity)：ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CIdentitySpan::operator new[](size_t cb)` · 展开 223 · [B05](#q03-identity)：同 heap 数组分配。
- [x] `inline void __cdecl CIdentitySpan::operator delete(void *pv)` · 展开 224 · [B05](#q03-identity)：同 heap 释放。
- [x] `inline void __cdecl CIdentitySpan::operator delete[](void *pv)` · 展开 225 · [B05](#q03-identity)：同 heap 数组释放。
- [x] `inline __bcount(cb) void * __cdecl CIdentitySpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B05](#q03-identity)：placement 返回原地址。
- [x] `inline void __cdecl CIdentitySpan::operator delete(void *pv, void *)` · 展开 227 · [B05](#q03-identity)：对应 placement 释放重载。

候选实际读界：`Direct3D9SoftwareImageRenderer.cs:144–151,325–339,344–365` 可见整像素条件、逐行复制与相邻采样，不证明绑定同一 Tile/Border 恒等专用入口。Q03-NE01 需找两侧分派，按整数平移、2 的幂/非 2 的幂、跨行尾 Tile 以及正常 Border 前缀/后缀逐像素对照；不以是否整段复制作为判据。

<a id="q03-bilinear-init"></a>
## B06 · `CBilinearSpan`：初始化与固定点参数

- [x] `CBilinearSpan::CBilinearSpan()` · F005:782–786 ↔ F006:151 · [B06](#q03-bilinear-init)：构造 sRGB 基类后将采样矩阵置单位阵，不替代初始化。
- [x] `HRESULT CBilinearSpan::Initialize(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, MilBitmapWrapMode::Enum wrapMode, __in_ecount_opt(1) const MilColorF *pBorderColor, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatTextureHPCToDeviceHPC)` · F005:798–820 ↔ F006:154–159 · [B06](#q03-bilinear-init)：仅在公共基类成功后建立固定点状态，返回基类 HRESULT。
- [x] `void CBilinearSpan::InitializeFixedPointState()` · F005:832–918 ↔ F006:231 · [B06](#q03-bilinear-init)：IPC 线性项/平移先转 16.16，横移每像素用 M11/M12；Tile 的边邻点跳至首列/行，Flip 对应轴周期加倍且边增量置零；预存内部与镜像边界。不由此认定大纹理仍适用 32 位快速路径。
- [x] `VOID CBilinearSpan::SetDeviceOffset()` · F005:932–974 ↔ F006:232 · [B06](#q03-bilinear-init)：平移未触极值时原点偏移为零；触及极值时尝试逆变换找到近原点，重新计算平移；再逆失败或仍溢出没有额外 HRESULT，与常规可表示输入区分。
- [x] `ScanOpFunc CBilinearSpan::GetScanOp() const` · F005:989–992 ↔ F006:161 · [B06](#q03-bilinear-init)：返回 F005:986–987 的 `ColorSource_Image_ScanOp<CBilinearSpan, GpCC>`；引用不重计模板体。

无方法内预处理；所有权/锁沿用 B01, 本片不改变设备或另发回调。候选 `Direct3D9SoftwareImageRenderer.Affine.cs:120–130` 也先取整 IPC 系数并逐像素步进，但未确认原 `CFloatFPU::Round`、极值重定原点或 Flip 周期等价。NE01 先对照同一普通可表示矩阵在 span 首末的坐标与选点，异常极值单列待证。剩余寻址、输出、配置分支和宏调用点未计作该类完成。

<a id="q03-bilinear-dispatch"></a>
## B07 · `CBilinearSpan`：采样路径分派

- [x] `bool CBilinearSpan::IsLargeTexture() const` · F005:1355–1361 ↔ F006:269 · [B07](#q03-bilinear-dispatch)：任一轴大于 `0x3FFF` 即走大纹理路径，等值不触发。
- [x] `bool CBilinearSpan::IsLargeSpan(__int64 u, __int64 v, UINT uiCount) const` · F005:1382–1395 ↔ F006:270 · [B07](#q03-bilinear-dispatch)：检查两轴起点和按 count 推进的端点绝对值是否大于 `0x3FFE0000`；检查点不是最后一个已采样像素。
- [x] `void CBilinearSpan::GenerateColors(INT x, INT y, __range(1,INT_MAX) UINT uiCount, __out_ecount_full(uiCount) GpCC *pgpccDest) const` · F005:1419–1676 ↔ F006:163–168 · [B07](#q03-bilinear-dispatch)：用 B06 区域原点计算 64 位 IPC 起点，大纹理或大 span 由 64 位标量边界例程分段处理；常规范围下 Tile/Flip 先归入周期，再按边界/内部块分段；Extend/Border 不先周期化。`_X86_` 下还要求运行时 SSE2 开关与长度阈值，分别选 Extend 边界、镜像或内部 SSE2，其他走标量。各分段推进坐标、剩余计数与目标指针；只借用源和目标，无独立锁、设备或 HRESULT。

候选 `Direct3D9SoftwareImageRenderer.Affine.cs:120–143` 使用 long 步进及 `Select64BitFallbackTexels`，不以同架构分派为验收点。Q03-NE01 比较普通输入在大小阈值两侧、1 像素纹理、跨镜像/边界及长短 span 接点的选点与颜色；子程序的舍入和架构绑定不从此片推定。

<a id="q03-bilinear-wrap"></a>
## B08 · `CBilinearSpan`：周期寻址与边界判定

- [x] `MIL_FORCEINLINE __int64 getinnofliptile64(__int64 s, UINT tilesize)` · F005:1679–1718 · [B08](#q03-bilinear-wrap)：按整数部分判断是否已在周期内、是否仅差一个周期；对更远正常坐标作余数归约。周期输入以 texel 计，调整量左移 16，保留亚像素部分。
- [x] `MIL_FORCEINLINE INT getinnofliptile(INT s, INT tilesize)` · F005:1721–1752 · [B08](#q03-bilinear-wrap)：周期输入已是 16.16，区间内不变，近邻加减一个周期，其他按余数归约；正周期是前提。
- [x] `MIL_FORCEINLINE void CBilinearSpan::WrapPositionAndFlipState(__inout_ecount(1) INT &u, __inout_ecount(1) INT &v) const` · F005:1767–1775 ↔ F006:254–256 · [B08](#q03-bilinear-wrap)：按 B06 的每轴周期改写 u/v；只归约坐标，未翻转实际 texel。B07 的 Extend/Border 不调用它。
- [x] `MIL_FORCEINLINE bool CBilinearSpan::IsOnBorder(__int64 u, __int64 v) const` · F005:1793–1803 ↔ F006:179 · [B08](#q03-bilinear-wrap)：两轴都严格在最外侧上界之内，且每轴属于未镜像内部或镜像内部时为 false，否则 true。负坐标由 B07 前置判断，不能把本函数单独当通用边界校验。

均无局部条件、资源操作或错误码，两辅助单计自由函数。候选仍以 `Direct3D9SoftwareImageRenderer.Affine.cs:130–143` 的 long 步进及邻点选择为读界。Q03-NE01 以同输入正负周期边界、半 texel 和镜像接缝的邻点索引及分数权重验收，不要求内部归约时机相同。

<a id="q03-bilinear-scalar"></a>
## B09 · `CBilinearSpan`：标量边界与内部插值

- [x] `__range(0,uiCount) UINT CBilinearSpan::Handle_OutsideTexture_C(__inout_ecount(1) INT &u, __inout_ecount(1) INT &v, UINT uiCount, __out_ecount_part(uiCount,uiCount-return) ARGB *pargbDest) const` · F005:1817–1837 ↔ F006:189–195 · [B09](#q03-bilinear-scalar)：扩宽后调用 64 位实现，再回写游标并返回实际已写数；按返回表达式而非注释判读。
- [x] `__range(0,uiCount) UINT CBilinearSpan::Handle_OutsideTexture_C(__inout_ecount(1) __int64 &u, __inout_ecount(1) __int64 &v, UINT uiCount, __out_ecount_part(uiCount,uiCount-return) ARGB *pargbDest) const` · F005:1850–2080↔ F006:181–187 · [B09](#q03-bilinear-scalar)：按 16.16 整数部分选邻点，分数取高八位。Extend 使用四邻点或夹住重复轴后做一维插值；Border 以边色补各无效点，均越界时直接给边色；Tile/Flip 各轴周期归约并镜像，下一点回到内部可早退；返回输入 count 减剩余 count。
- [x] `void CBilinearSpan::FlippedTile_Interpolation_C(INT u, INT v, UINT uiCount, __out_ecount_full(uiCount) ARGB *pargbDest) const` · F005:2092–2167 ↔ F006:197–202 · [B09](#q03-bilinear-scalar)：已分段的内部坐标逐像素取邻点，镜像时交换相应邻点次序保持原权重，调用固定点插值后推进局部游标。不单独承担跨 tile 归约。

均借用位数据与输出目标，无本地条件编译、独立锁、设备操作或 HRESULT。候选仿射读界 `Direct3D9SoftwareImageRenderer.Affine.cs:130–143` 表明选点与插值分离。Q03-NE01 在正常 1×N/N×1、透明 Border 混合、镜像接缝及早退重接处逐像素比原/候选颜色，分别记录选点和舍入差异；共享插值体与 SSE2 不由本片关闭。

<a id="q03-bilinear-sse2"></a>
## B10 · `CBilinearSpan`：SSE2 插值

- [x] `void CBilinearSpan::Handle_Extend_OutsideTexture_SSE2(INT u, INT v, UINT uiCount, __out_ecount_full(uiCount) ARGB *pargbDest) const` · F005:2183–2267 ↔ F006:172–177 · [B10](#q03-bilinear-sse2)：将相邻坐标夹到边界；角点直接复制，边上按仍变化的一轴插值，每次写一个像素。至少一轴邻点重合由调用方保证。
- [x] `void CBilinearSpan::InTile_Interpolation_SSE2_Nonrotated(INT u, INT v, UINT uiCount, __out_ecount_full(uiCount) ARGB *pargbDest) const` · F005:2288–2401 ↔ F006:221–226 · [B10](#q03-bilinear-sse2)：仅 `UIncrement=0x10000,VIncrement=0`，两轴小数不变；相邻像素成对载入，先 Y 后 X，单数尾项单写。
- [x] `void CBilinearSpan::InTile_Interpolation_SSE2(INT u, INT v, UINT uiCount, __out_ecount_full(uiCount) ARGB *pargbDest) const` · F005:2416–2566 ↔ F006:214–219 · [B10](#q03-bilinear-sse2)：单位横移去专用体，否则两像素各取坐标、小数与四邻点，先 Y 后 X；不足一对时按当前坐标单写，不要求 span 偶数。
- [x] `void CBilinearSpan::FlippedTile_Interpolation_SSE2(INT u, INT v, UINT uiCount, __out_ecount_full(uiCount) ARGB *pargbDest) const` · F005:2581–2804 ↔ F006:207–212 · [B10](#q03-bilinear-sse2)：用首点确定片内翻转轴；分 X、Y、双轴反排对应邻点，保留采样分数，每像素写一次；跨镜像边界由 B07 分段。

定义同属 F005:2169–2805 `_X86_` 窗口，分派条件见 B07。只借用源/目标，不另加锁、操作设备或返回 HRESULT。候选仍以 `Direct3D9SoftwareImageRenderer.Affine.cs:130–143` 的逐点整数插值入口为比较边界，不要求复制 SIMD 路径。正常输入按非整数权重、奇偶长度、横移/斜移、镜像三个分支和 Extend 边/角逐通道对照；共享舍入辅助及实际配置仍待核。

<a id="q03-bilinear-close"></a>
## B11 · `CBilinearSpan`：分配与类内对账

F006:152 使用 B02 已核 `DECLARE_METERHEAP_ALLOC`，以本类 tag 归入以下展开定义；不重计共享宏体。

- [x] `__allocator inline __bcount(cb) void * __cdecl CBilinearSpan::operator new(size_t cb)` · 展开 222 · [B11](#q03-bilinear-close)：ProcessHeap 分配并返回结果。
- [x] `__allocator inline __bcount(cb) void * __cdecl CBilinearSpan::operator new[](size_t cb)` · 展开 223 · [B11](#q03-bilinear-close)：数组同 heap。
- [x] `inline void __cdecl CBilinearSpan::operator delete(void *pv)` · 展开 224 · [B11](#q03-bilinear-close)：同 heap 释放。
- [x] `inline void __cdecl CBilinearSpan::operator delete[](void *pv)` · 展开 225 · [B11](#q03-bilinear-close)：数组同 heap 释放。
- [x] `inline __bcount(cb) void * __cdecl CBilinearSpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B11](#q03-bilinear-close)：返回传入地址。
- [x] `inline void __cdecl CBilinearSpan::operator delete(void *pv, void *)` · 展开 227 · [B11](#q03-bilinear-close)：对应 placement 释放重载。

F006:229 `void DeterminePixels_OutBoundary(INT u, INT v, INT UIncrement, INT VIncrement, UINT uiCount, INT *N1, INT *N2)` 在 WpfGfx 根同名搜索仅见声明，未发现体或调用，不计定义或判缺实现。F006:148–271 共对到 17 个手写定义、6 个分配宏成员；B08 的两个辅助是自由函数。候选仍按 B06–B10 的选点与颜色判据，分配策略差异不直接判像素不兼容。类内文本已完成，组支持和配置绑定仍待证。