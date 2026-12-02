# M05 Q03 紧凑组账续页：备用采样类

[主账 B01–B11](methods-q03.md) · [类进度](class-progress.md)。沿用 F005/F006 和 Q03-NE01；仅正常兼容性静态交付，四格 NotRun，Stage3GlobalLocked。

<a id="q03-unoptimized"></a>
## B12 · `CUnoptimizedBilinearSpan`：标量备用采样

- [x] `CUnoptimizedBilinearSpan::CUnoptimizedBilinearSpan()` · F005:2810–2814 ↔ F006:296 · [B12](#q03-unoptimized)：基类构造后置单位采样矩阵。
- [x] `ScanOpFunc CUnoptimizedBilinearSpan::GetScanOp() const` · F005:2829–2832 ↔ F006:299 · [B12](#q03-unoptimized)：返回 F005:2826–2827 对 `ColorSource_Image_ScanOp<CUnoptimizedBilinearSpan,GpCC>` 的绑定，不重计模板。
- [x] `void CUnoptimizedBilinearSpan::GenerateColors(INT x, INT y, __range(1,INT_MAX) UINT uiCount, __out_ecount_full(uiCount) GpCC *pargbDest) const` · F005:2835–2990 ↔ F006:301 · [B12](#q03-unoptimized)：以两端的浮点差分步进，整数邻点由 floor 确定，权重以 11 位小数取整。边界调用 wrap，逐邻点补边色；可相交时四点插值，全在范围外时写边色。借用缓冲，无局部编译分支、额外锁或 HRESULT。

F006:297 与 B02 同宏，使用 `Mt(CBilinearSpan)` 而非本类名；调用点仍属本类：

- [x] `__allocator inline __bcount(cb) void * __cdecl CUnoptimizedBilinearSpan::operator new(size_t cb)` · 展开 222 · [B12](#q03-unoptimized)：ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CUnoptimizedBilinearSpan::operator new[](size_t cb)` · 展开 223 · [B12](#q03-unoptimized)：同 heap 数组分配。
- [x] `inline void __cdecl CUnoptimizedBilinearSpan::operator delete(void *pv)` · 展开 224 · [B12](#q03-unoptimized)：同 heap 释放。
- [x] `inline void __cdecl CUnoptimizedBilinearSpan::operator delete[](void *pv)` · 展开 225 · [B12](#q03-unoptimized)：同 heap 数组释放。
- [x] `inline __bcount(cb) void * __cdecl CUnoptimizedBilinearSpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B12](#q03-unoptimized)：返回原地址。
- [x] `inline void __cdecl CUnoptimizedBilinearSpan::operator delete(void *pv, void *)` · 展开 227 · [B12](#q03-unoptimized)：对应 placement 释放重载。

候选实读界 `Direct3D9SoftwareImageRenderer.Affine.cs:120–143` 是固定点步进和候选四点插值，不能认作此备用类。Q03-NE01 对照普通非整数缩放下邻点、有效精度与逐通道舍入，另追实际选择此备用类的原调用方，再匹配候选入口。类内定义对账 3+6，不宣称分派或行为等价已验收。

<a id="q03-mmx-init"></a>
## B13 · `CBilinearSpan_MMX`：初始化、范围与绑定

- [x] `CBilinearSpan_MMX::CBilinearSpan_MMX()` · F005:3004–3007 ↔ F006:316 · [B13](#q03-mmx-init)：仅构造标量备用基类。
- [x] `HRESULT CBilinearSpan_MMX::Initialize(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, MilBitmapWrapMode::Enum wrapMode, __in_ecount_opt(1) const MilColorF *pBorderColor, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatTextureHPCToDeviceHPC)` · F005:3009–3031 ↔ F006:319–324 · [B13](#q03-mmx-init)：沿用基类源数据与资源寿命合同，成功后建立固定点状态，返回原 HRESULT。
- [x] `BOOL CBilinearSpan_MMX::CanHandleInputRange(UINT uBitmapWidth, UINT uBitmapHeight, MilBitmapWrapMode::Enum wrapMode)` · F005:3043–3079 ↔ F006:328–331 · [B13](#q03-mmx-init)：逐轴以 `FIXED16_INT_MAX` 为含等上界，镜像对应轴改为一半以容纳加倍周期；不替代基类的非零尺寸检查。
- [x] `VOID CBilinearSpan_MMX::InitializeFixedPointState()` · F005:3087–3160 ↔ F006:336 · [B13](#q03-mmx-init)：量化 IPC 系数，缓存 X 步进对应 U/V 增量；设置 Tile 末行/列跳转和镜像加倍周期，镜像轴边增量为零。
- [x] `VOID CBilinearSpan_MMX::SetDeviceOffset()` · F005:3174–3216 ↔ F006:337 · [B13](#q03-mmx-init)：普通可表示平移用原点；触边值时按逆变换尝试就近重定位和重算平移，无额外结果码。
- [x] `ScanOpFunc CBilinearSpan_MMX::GetScanOp() const` · F005:3231–3234 ↔ F006:326 · [B13](#q03-mmx-init)：返回 F005:3228–3229 的同类/GpCC 共享模板绑定，不证明运行选择 MMX。

此片方法无局部预处理；基类持锁/持有源，不另引入设备。候选 `Direct3D9SoftwareImageRenderer.Affine.cs:120–143` 使用 long 步进，不要求复制 FIXED16 选择范围。NE01 按普通可表示变换、单轴及双轴镜像周期和上界两侧的有效输入，比首末源坐标和采样结果；实际原分派仍待核；输出见 B14。

<a id="q03-mmx-output"></a>
## B14 · `CBilinearSpan_MMX`：输出与分配

- [x] `void CBilinearSpan_MMX::GenerateColors(INT x, INT y, __range(1,INT_MAX) UINT uiCount, __out_ecount_full(uiCount) GpCC *pargbDest) const` · F005:3245–3768 ↔ F006:333 · [B14](#q03-mmx-output)：`_X86_` 内按 16.16 步进，常规内部取四邻点，先按 X 后按 Y 以八位分数舍入；Tile/Flip 归约周期、恢复镜像邻点顺序；Border 保留无效邻点的边色，Extend 夹住坐标并复用边邻点。每次写一个像素，正常尾部 `emms`。非 `_X86_` 仅剩对齐断言，不写目标，也未调用基类；不能把这一定义当成非 x86 的回退。片内不取得位数据所有权，不新增锁、设备调用或 HRESULT。

F006:317 同 B02 的宏体，以 `Mt(CBilinearSpan_MMX)` 绑定进程堆：

- [x] `__allocator inline __bcount(cb) void * __cdecl CBilinearSpan_MMX::operator new(size_t cb)` · 展开 222 · [B14](#q03-mmx-output)：返回堆分配结果。
- [x] `__allocator inline __bcount(cb) void * __cdecl CBilinearSpan_MMX::operator new[](size_t cb)` · 展开 223 · [B14](#q03-mmx-output)：同堆数组分配。
- [x] `inline void __cdecl CBilinearSpan_MMX::operator delete(void *pv)` · 展开 224 · [B14](#q03-mmx-output)：同堆释放。
- [x] `inline void __cdecl CBilinearSpan_MMX::operator delete[](void *pv)` · 展开 225 · [B14](#q03-mmx-output)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CBilinearSpan_MMX::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B14](#q03-mmx-output)：placement 返回原地址。
- [x] `inline void __cdecl CBilinearSpan_MMX::operator delete(void *pv, void *)` · 展开 227 · [B14](#q03-mmx-output)：对应 placement 释放重载。

F006:313–358 本类对账为 7 个手写定义加 6 个宏成员；继承成员不重计。候选按仿射 `Direct3D9SoftwareImageRenderer.Affine.cs:130–143` 的选点/插值入口取证；Q03-NE01 对照正常非整数权重下的 X/Y 舍入顺序、Tile/Flip 接缝及 Border/Extend 输出，先追原调用方的实际架构分派，不把非 x86 空体等同缺实现或运行结果。

<a id="q03-constant-alpha"></a>
## B15 · 定值 alpha 两类及其扫描函数

### `CConstantAlphaSpan`（F006:451–471）

- [x] `CConstantAlphaSpan::CConstantAlphaSpan()` · F005:4282–4285 ↔ F006:454 · [B15](#q03-constant-alpha)：置零固定点 alpha。
- [x] `HRESULT CConstantAlphaSpan::Initialize(FLOAT flAlpha)` · F005:4287–4301 ↔ F006:457 · [B15](#q03-constant-alpha)：有限 alpha 夹到 [0,1]，乘 65536 再取整，返回 S_OK。
- [x] `__allocator inline __bcount(cb) void * __cdecl CConstantAlphaSpan::operator new(size_t cb)` · F006:455 / 展开 222 · [B15](#q03-constant-alpha)：用本类 tag 在 ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CConstantAlphaSpan::operator new[](size_t cb)` · F006:455 / 展开 223 · [B15](#q03-constant-alpha)：同堆数组分配。
- [x] `inline void __cdecl CConstantAlphaSpan::operator delete(void *pv)` · F006:455 / 展开 224 · [B15](#q03-constant-alpha)：同堆释放。
- [x] `inline void __cdecl CConstantAlphaSpan::operator delete[](void *pv)` · F006:455 / 展开 225 · [B15](#q03-constant-alpha)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CConstantAlphaSpan::operator new(size_t cb, __bcount(cb) void *pv)` · F006:455 / 展开 226 · [B15](#q03-constant-alpha)：placement 返回传入地址。
- [x] `inline void __cdecl CConstantAlphaSpan::operator delete(void *pv, void *)` · F006:455 / 展开 227 · [B15](#q03-constant-alpha)：对应 placement 释放重载。

### `CConstantAlphaSpan_scRGB`（F006:527–540）

- [x] `CConstantAlphaSpan_scRGB::CConstantAlphaSpan_scRGB()` · F005:4549–4552 ↔ F006:530 · [B15](#q03-constant-alpha)：置零浮点 alpha。
- [x] `HRESULT CConstantAlphaSpan_scRGB::Initialize(FLOAT flAlpha)` · F005:4554–4568 ↔ F006:533 · [B15](#q03-constant-alpha)：有限 alpha 夹到 [0,1]，保留浮点，返回 S_OK。
- [x] `__allocator inline __bcount(cb) void * __cdecl CConstantAlphaSpan_scRGB::operator new(size_t cb)` · F006:531 / 展开 222 · [B15](#q03-constant-alpha)：用本类 tag 在 ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CConstantAlphaSpan_scRGB::operator new[](size_t cb)` · F006:531 / 展开 223 · [B15](#q03-constant-alpha)：同堆数组分配。
- [x] `inline void __cdecl CConstantAlphaSpan_scRGB::operator delete(void *pv)` · F006:531 / 展开 224 · [B15](#q03-constant-alpha)：同堆释放。
- [x] `inline void __cdecl CConstantAlphaSpan_scRGB::operator delete[](void *pv)` · F006:531 / 展开 225 · [B15](#q03-constant-alpha)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CConstantAlphaSpan_scRGB::operator new(size_t cb, __bcount(cb) void *pv)` · F006:531 / 展开 226 · [B15](#q03-constant-alpha)：placement 返回传入地址。
- [x] `inline void __cdecl CConstantAlphaSpan_scRGB::operator delete(void *pv, void *)` · F006:531 / 展开 227 · [B15](#q03-constant-alpha)：对应 placement 释放重载。

### 友元自由函数（不计为类成员）

- [x] `static VOID MIL_FORCEINLINE ConstantAlpha_32bppPARGB_or_32bppRGB_Slow(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP, bool fHasAlpha)` · F005:4303–4339 ↔ F006:467–468 · [B15](#q03-constant-alpha)：借用状态与目标缓冲，按 16 位系数原地缩放三色，乘积加半单位再右移；有源 alpha 一起缩放，无源 alpha 则用缩放后的 255。
- [x] `VOID FASTCALL ConstantAlpha_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F005:4341–4351 ↔ F006:459–460 · [B15](#q03-constant-alpha)：调用有源 alpha 分支。
- [x] `VOID FASTCALL ConstantAlpha_32bppRGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F005:4353–4363 ↔ F006:462–463 · [B15](#q03-constant-alpha)：调用无源 alpha 分支。
- [x] `VOID FASTCALL ConstantAlpha_128bppPABGR(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F005:4570–4594 ↔ F006:535–536 · [B15](#q03-constant-alpha)：借用状态与浮点目标，四通道原地乘 alpha。

方法体无局部配置分支；共享宏体见主账 B02，仅按调用点计成员。扫描函数无独立锁、设备或 HRESULT。候选 `Direct3D9SoftwareImageRenderer.Affine.cs:150–157` 用夹取与 16 位系数缩放四通道，`Direct3D9SoftwareImageRenderer.Float.cs:106–108` 先乘浮点系数再乘覆盖。Q03-NE01 对照 alpha 为 0、1 和中间值且恰近舍入中点，有/无源 alpha 的通道值分别核对；须确认系数来源、覆盖前后的运算顺序及无源 alpha 入口，不能从相似公式推断所有分支等价。

<a id="q03-mask-alpha"></a>
## B16 · 遮罩 alpha 两类及其扫描函数

### `CMaskAlphaSpan`（F006:481–517）

- [x] `CMaskAlphaSpan::CMaskAlphaSpan()` · F005:4376–4380 ↔ F006:484 · [B16](#q03-mask-alpha)：缓冲和长度初始化为空/零。
- [x] `CMaskAlphaSpan::~CMaskAlphaSpan()` · F005:4382–4385 ↔ F006:485 · [B16](#q03-mask-alpha)：释放自有工作缓冲；采样器的持有由内嵌 creator 合同处理，本体不手工 Release。
- [x] `HRESULT CMaskAlphaSpan::Initialize(__in_ecount(1) IWGXBitmapSource *pIMask, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatMaskToDevice, MilBitmapInterpolationMode::Enum interpolationMode, bool prefilterEnable, FLOAT prefilterThreshold, INT spanWidth)` · F005:4387–4424 ↔ F006:489–496 · [B16](#q03-mask-alpha)：检查宽度乘 `sizeof(MilColorB)`，确保容量，在 Extend、无边色下取得 sRGB 遮罩采样器，透传预滤波参数与 HRESULT。
- [x] `__allocator inline __bcount(cb) void * __cdecl CMaskAlphaSpan::operator new(size_t cb)` · F006:487 / 展开 222 · [B16](#q03-mask-alpha)：使用本类 tag 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CMaskAlphaSpan::operator new[](size_t cb)` · F006:487 / 展开 223 · [B16](#q03-mask-alpha)：同堆数组分配。
- [x] `inline void __cdecl CMaskAlphaSpan::operator delete(void *pv)` · F006:487 / 展开 224 · [B16](#q03-mask-alpha)：同堆释放。
- [x] `inline void __cdecl CMaskAlphaSpan::operator delete[](void *pv)` · F006:487 / 展开 225 · [B16](#q03-mask-alpha)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CMaskAlphaSpan::operator new(size_t cb, __bcount(cb) void *pv)` · F006:487 / 展开 226 · [B16](#q03-mask-alpha)：返回传入地址。
- [x] `inline void __cdecl CMaskAlphaSpan::operator delete(void *pv, void *)` · F006:487 / 展开 227 · [B16](#q03-mask-alpha)：对应 placement 释放重载。

### `CMaskAlphaSpan_scRGB`（F006:550–580）

- [x] `CMaskAlphaSpan_scRGB::CMaskAlphaSpan_scRGB()` · F005:4607–4611 ↔ F006:553 · [B16](#q03-mask-alpha)：缓冲和长度初始化为空/零。
- [x] `CMaskAlphaSpan_scRGB::~CMaskAlphaSpan_scRGB()` · F005:4613–4616 ↔ F006:554 · [B16](#q03-mask-alpha)：释放自有工作缓冲，不手工 Release 采样器。
- [x] `HRESULT CMaskAlphaSpan_scRGB::Initialize(__in_ecount(1) IWGXBitmapSource *pIMask, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatMaskToDevice, MilBitmapInterpolationMode::Enum interpolationMode, bool prefilterEnable, FLOAT prefilterThreshold, INT spanWidth)` · F005:4618–4655 ↔ F006:558 起 · [B16](#q03-mask-alpha)：按 `MilColorF` 字节数取容量（缓冲用 sRGB tag），经 scRGB creator 在 Extend、无边色下取样；传播容量、分配与创建失败。
- [x] `__allocator inline __bcount(cb) void * __cdecl CMaskAlphaSpan_scRGB::operator new(size_t cb)` · F006:556 / 展开 222 · [B16](#q03-mask-alpha)：对象使用本类 tag 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CMaskAlphaSpan_scRGB::operator new[](size_t cb)` · F006:556 / 展开 223 · [B16](#q03-mask-alpha)：同堆数组分配。
- [x] `inline void __cdecl CMaskAlphaSpan_scRGB::operator delete(void *pv)` · F006:556 / 展开 224 · [B16](#q03-mask-alpha)：同堆释放。
- [x] `inline void __cdecl CMaskAlphaSpan_scRGB::operator delete[](void *pv)` · F006:556 / 展开 225 · [B16](#q03-mask-alpha)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CMaskAlphaSpan_scRGB::operator new(size_t cb, __bcount(cb) void *pv)` · F006:556 / 展开 226 · [B16](#q03-mask-alpha)：返回传入地址。
- [x] `inline void __cdecl CMaskAlphaSpan_scRGB::operator delete(void *pv, void *)` · F006:556 / 展开 227 · [B16](#q03-mask-alpha)：对应 placement 释放重载。

### 友元自由函数

- [x] `static VOID MIL_FORCEINLINE MaskAlpha_32bpp_Slow_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP, bool fHasAlpha)` · F005:4450–4512 ↔ F006:506–510 · [B16](#q03-mask-alpha)：调用采样器生成工作 span，只取每像素 alpha，以 `257×mask` 缩放并舍入；无源 alpha 时以 255 为基数写 alpha。
- [x] `VOID FASTCALL MaskAlpha_32bppPARGB_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F005:4514–4524 ↔ F006:498–499 · [B16](#q03-mask-alpha)：有源 alpha 分支。
- [x] `VOID FASTCALL MaskAlpha_32bppRGB_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F005:4526–4536 ↔ F006:501–502 · [B16](#q03-mask-alpha)：无源 alpha 分支。
- [x] `VOID FASTCALL MaskAlpha_128bppPABGR_128bppPABGR(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F005:4669–4713 ↔ F006:566 起 · [B16](#q03-mask-alpha)：先调用浮点采样器，再以每像素第四通道原地乘四个目标通道。

无方法内条件编译；宏体见 B02，资源调用点与扫描函数分开计。候选 `Direct3D9SoftwareImageRenderer.ImageMask.cs:9–63` 可见变换、位图/锁以及 Tile 构造时按场景选 Border 或 Extend，但该片未证明遮罩写入合同。NE01 继续追实际 mask 消费者；同变换、同预滤波开关下比较透明/不透明和半透明遮罩通道，特别区分几何 coverage 与重采样 alpha。两类各 3 个手写、6 个宏成员；另 4 个自由函数。

<a id="q03-shared"></a>
## B17 · 共享插值、分段与扫描模板

- [x] `MIL_FORCEINLINE ARGB getBilinearFilteredARGB(__in_bcount(sizeof(ARGB)*4) const ARGB (&colors)[4], INT xFrac, INT yFrac, INT one, INT shift, INT half2, INT shift2)` · F005:88–142 · [B17](#q03-shared)：分解四通道，保留中间精度，仅最终移位时舍入，由调用者给定精度。
- [x] `MIL_FORCEINLINE CXmmWords InterpolateWords_SSE2(__in_ecount(1) CXmmWords const &start, __in_ecount(1) CXmmWords const &finish, __in_ecount(1) CXmmWords const &progress)` · F005:171–191 · [B17](#q03-shared)：`_X86_` 窗内逐通道做 8.8 线性插值；以字节加法还原含负差分的低位。
- [x] `MIL_FORCEINLINE ARGB getBilinearFilteredARGB_Fixed16(__in_bcount(sizeof(ARGB)*4) const ARGB (&colors)[4], INT xFrac, INT yFrac)` · F005:221–275 · [B17](#q03-shared)：`_X86_` 且启用 SSE2 时先 Y 后 X 分步舍入，否则转标量八位权重、最终一次舍入；不假定逐通道恒同。
- [x] `MIL_FORCEINLINE void ClampPointToRectangle(__inout_ecount(1) INT &x, __inout_ecount(1) INT &y, INT w, INT h)` · F005:288 起 · [B17](#q03-shared)：正尺寸内逐轴夹到首末 texel。
- [x] `void ApplyWrapMode(INT WrapMode, __inout_ecount(1) INT &x, __inout_ecount(1) INT &y, INT w, INT h)` · F005:309 起 · [B17](#q03-shared)：Extend 夹取，Tile 归余，Flip 奇数 tile 反射相应轴，Border 保留原坐标由调用方补边色。
- [x] `template <class TResampleClass, class TColor> VOID FASTCALL ColorSource_Image_ScanOp(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F005:645–657 ↔ F006:86–88 · [B17](#q03-shared)：计量、取操作数据后传递 x/y/count 和类型化目标到 GenerateColors；共享定义只计一次。
- [x] `inline ARGB getLinearFilteredARGB(__in_bcount(sizeof(ARGB)*2) const ARGB (&colors)[2], INT Frac)` · F005:998 起 · [B17](#q03-shared)：两点四通道，八位分数加半单位舍入。
- [x] `MIL_FORCEINLINE bool IsInRange(INT s, INT sMin, INT sMax)` · F005:1041 起 · [B17](#q03-shared)：左闭右开。
- [x] `MIL_FORCEINLINE UINT SpanLengthTo(INT sStart, INT sIncrement, INT sLimit)` · F005:1061 起 · [B17](#q03-shared)：要求非零步进且朝向限制，计入首点后按距离除步长。
- [x] `MIL_FORCEINLINE UINT number_pix_insideTexture_s(INT sStart, INT sIncrement, INT sMax, INT sMin)` · F005:1103–1137 · [B17](#q03-shared)：按正负步进选对应端，零步进返回 INT_MAX。
- [x] `MIL_FORCEINLINE __range(1,uiCount) INT number_pix_inside_Texture(__range(uMin,uMax-1) INT u, __range(vMin,vMax-1) INT v, INT uIncrement, INT vIncrement, INT uMax, INT vMax, INT uMin, INT vMin, __range(1,INT_MAX) UINT uiCount)` · F005:1159–1204 · [B17](#q03-shared)：两轴与 count 取最小，DBG 校验尾点仍在内部。
- [x] `MIL_FORCEINLINE INT getdistancefromtexture(INT sStart, INT sMax, INT sIncrement)` · F005:1230–1266 · [B17](#q03-shared)：从外向内才计算到 -1 或 sMax 的长度，其他返回 INT_MAX。
- [x] `MIL_FORCEINLINE __range(1,uiCount) INT number_pix_outside_Texture(INT u, INT v, INT uIncrement, INT vIncrement, INT uMax, INT vMax, __range(1,INT_MAX) UINT uiCount)` · F005:1289–1330 · [B17](#q03-shared)：两轴与 count 取最小，可能低估实际外段；DBG 校验尾点在外，B07 负责再检查。

以上借用数据，无独立锁、设备或 HRESULT。候选读界仍为 `Direct3D9SoftwareImageRenderer.Affine.cs:120–143`。NE01 对照普通步进为正、负、零及分段接缝的选点和逐通道结果，特别区分一次与分步舍入。共享宏与 PCH 的物理归属见 B18。

<a id="q03-closeout"></a>
## B18 · F005/F006 支持及局部组末

- **F005**：:46 使用 `precomp.hpp`，后者 :64 引 `sw.h`，`sw.h:43` 引 F006。实读 `swlib/sw.vcxproj:53–80` 未列 `bilinearspan.cpp`；WpfGfx 根按文件名文本查到头包含，未定位该 cpp 的实际编译项，不据此判未实现或断言所有配置均排除。:48/651 的 `DeclarePerfAcc`/`MeasurePerf` 由 `core/glyph/perf.h:190–198` 给出启用与空展开；只计支持，不计本组方法。:50–63 的计量定义与 B01/B02–B16 的分配调用点相连；外部计量宏体不重复统计。`_X86_` 涉及共享向量插值、快速路由和 MMX 输出（B07、B10、B14、B17），DBG 仅按 B17 的文本条件记录。各 `ScanOpFunc` 常量绑定模板实例，不增定义。
- **F006**：:22–34 的 `MtExtern` 连接计量定义，:118、403 的类型别名不计新类。11 个 `DECLARE_METERHEAP_ALLOC` 调用点各展开六个成员，按类归属、不重计共享模板。:204–227 是 SSE2 条件声明，:172–177 不套这段头条件，但其定义仍落 F005 的 `_X86_` 窗。:229 仅声明的处置见 B11。声明、友元和真实定义配对，不因包含者增加分母。

[物理清单](../../inventory/m05-raster/files-001.md#L16-L17) ↔ [原 Q03](../../plans/m05-raster/queue-001.md#L14) ↔ [检查页](checklist-001.md#L17) ↔ B01–B18 ↔ [类进度](class-progress.md)。本地 **147 个独立定义**：手写成员 58、展开成员 66、自由函数（含共享扫描模板）23，共 12 个完成本地文本的类；F005 80 个、F006 67 个（含 GetPixelFormat 内联）。无新增布局交付，不把两个物理支持片当成零方法文件。本地文本对账闭合；Q03-NE01 的实际编译绑定、候选分派及输出舍入/通道验收仍待证，保留原归属，不开正式门，不阻塞相邻 Q04 的独立静态审查。
