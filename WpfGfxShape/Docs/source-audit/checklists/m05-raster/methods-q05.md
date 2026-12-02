# M05 Q05 紧凑组账：刷子状态 → span 生成 → 清理

[检查页](checklist-001.md#L27) · [类进度](class-progress.md) · [原队列](../../plans/m05-raster/queue-001.md#L16)。F009=`core/sw/swlib/brushspan.cpp`，F010=`core/sw/brushspan.h`。仅正常兼容性静态交付，四格 NotRun，Stage3GlobalLocked。

<a id="q05-solid"></a>
## B01 · `CConstantColorBrushSpan` 与常量扫描函数

- [x] `CConstantColorBrushSpan::CConstantColorBrushSpan()` · F009:54–56 ↔ F010:43 · [B01](#q05-solid)：空构造体，不替代颜色初始化。
- [x] `HRESULT CConstantColorBrushSpan::Initialize(__in_ecount(1) const MilColorF *pColor)` · F009:70–77 ↔ F010:46–48 · [B01](#q05-solid)：scRGB 转字节 sRGB 后预乘，保存颜色，返回 S_OK；借用输入。
- [x] `ScanOpFunc CConstantColorBrushSpan::GetScanOp() const` · F010:56 · [B01](#q05-solid)：绑定常量填充。
- [x] `MilPixelFormat::Enum CConstantColorBrushSpan::GetPixelFormat() const` · F010:57 · [B01](#q05-solid)：报告 PBGRA32bpp。
- [x] `virtual VOID CConstantColorBrushSpan::ReleaseExpensiveResources()` · F010:59–61 · [B01](#q05-solid)：空操作，本类无额外资源。
- [x] `VOID FASTCALL ColorSource_Constant_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F009:58–68 ↔ F010:51–54 · [B01](#q05-solid)：借用操作数据和目标，将一份预乘色写满 count，不做目标混合；友元单计自由函数。

F010:44 的宏按 Q03 B02 的共享展开计本类调用点：

- [x] `__allocator inline __bcount(cb) void * __cdecl CConstantColorBrushSpan::operator new(size_t cb)` · 展开 222 · [B01](#q05-solid)：用本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CConstantColorBrushSpan::operator new[](size_t cb)` · 展开 223 · [B01](#q05-solid)：同堆数组分配。
- [x] `inline void __cdecl CConstantColorBrushSpan::operator delete(void *pv)` · 展开 224 · [B01](#q05-solid)：同堆释放。
- [x] `inline void __cdecl CConstantColorBrushSpan::operator delete[](void *pv)` · 展开 225 · [B01](#q05-solid)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CConstantColorBrushSpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B01](#q05-solid)：返回给定地址。
- [x] `inline void __cdecl CConstantColorBrushSpan::operator delete(void *pv, void *)` · 展开 227 · [B01](#q05-solid)：对应 placement 释放重载。

方法体无局部预处理，未新增锁或设备操作。候选 `SoftwareBrushRealization.cs:11–30` 证实 solid 捕获时把 opacity 乘入 alpha 并转 immediate realization；未证写 span 的量化和混合次序。**Q05-NE01（owner M05/Q05）**：追实际颜色写入者，对照同一有限颜色、opacity、预乘格式下的透明/半透明/不透明像素，分开记录产生颜色与目标混合；分配机制不作为像素等价判据。类内 5 个手写体、6 个宏成员；友元扫描函数另计。

<a id="q05-gradient-base"></a>
## B02 · `CGradientBrushSpan` 共享渐变纹理

- [x] `CGradientBrushSpan::CGradientBrushSpan()` · F010:81–83 · [B02](#q05-gradient-base)：空构造体，不预填纹理或 wrap 状态。
- [x] `MilPixelFormat::Enum CGradientBrushSpan::GetPixelFormat() const` · F010:85 · [B02](#q05-gradient-base)：报告 PBGRA32bpp。
- [x] `HRESULT CGradientBrushSpan::InitializeTexture(__in_ecount(1) const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> *pmatWorldHPCToDeviceHPC, __in_ecount(3) const MilPoint2F *pGradientPoints, __in BOOL fRadialGradient, __in_ecount(uCount) const MilColorF *pColors, __in_ecount(uCount) const FLOAT *pPositions, __in UINT uCount, __in MilGradientWrapMode::Enum wrapMode, __in MilColorInterpolationMode::Enum colorInterpolationMode, __out_ecount(1) CMILMatrix *pmatDeviceIPCtoGradientTextureHPC)` · F009:83–194 ↔ F010:89–99 · [B02](#q05-gradient-base)：根据空间、渐变类型与 wrap 计算映射/尺寸，保存 texel 数和端点，对输入坐标做半像素平移，最终取样空间校正留给子类。由生成器填内嵌起点数组，终点数组取下一 texel，末项接首项；返回生成器 HRESULT，不保证失败回滚。大小、2 的幂由调用合同及断言限定。

F010:110–133 两个无标签 union 是同一类内的存储视图（ARGB/AGRB），仅注明布局，不计为独立已审结构；无本类分配宏或显式清理体。该片无局部配置分支、额外锁或设备操作，对渐变生成器只记录直接调用。候选 `GeneratedBrushResources.cs:150–175` 实读到停止点、颜色插值与 spread 的资源提交；尚未绑定软件采样者。Q05-NE01 对照正常线性/径向同一停止点、像素中心和 Pad/Repeat/Reflect 接缝的实际颜色，不能以数据字段同名宣告等价。

<a id="q05-linear"></a>
## B03 · `CLinearGradientBrushSpan`：坐标与标量采样

- [x] `CLinearGradientBrushSpan::CLinearGradientBrushSpan()` · F009:196–199 ↔ F010:152 · [B03](#q05-linear)：仅构造基类。
- [x] `CLinearGradientBrushSpan::~CLinearGradientBrushSpan()` · F009:201–203 ↔ F010:153 · [B03](#q05-linear)：空体，无独立资源释放。
- [x] `HRESULT CLinearGradientBrushSpan::Initialize(__in_ecount(1) const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> *pmatWorldHPCToDeviceHPC, __in_ecount(3) const MilPoint2F *pGradientPoints, __in_ecount(uCount) const MilColorF *pColors, __in_ecount(uCount) const FLOAT *pPositions, __in UINT uCount, __in MilGradientWrapMode::Enum wrapMode, __in MilColorInterpolationMode::Enum colorInterpolationMode)` · F009:205–258 ↔ F010:156–164 · [B03](#q05-linear)：传播线性纹理初始化结果，成功才缓存 16.16 系数；平移扣半 texel 转 IPC，每设备像素横移增量取 M11。
- [x] `INT CLinearGradientBrushSpan::MatrixValueToFix16(FLOAT value)` · F009:271–296 ↔ F010:173 · [B03](#q05-linear)：Extend 乘 65536 后饱和舍入；周期模式按纹理长度取浮点余数再舍入。
- [x] `void CLinearGradientBrushSpan::GenerateColorsInit(__in INT nX, __in INT nY, __in INT nCount, __out_ecount(1) INT *pnTexturePositionIPC, __out_ecount(1) INT *pnXIncrement)` · F010:222–274 ↔ 175–181 · [B03](#q05-linear)：Extend 扩宽起点计算，超出固定点表示时用首或末色并置零步进；常规范围返回起点与缓存步进。周期模式沿用已归约的系数。
- [x] `void CLinearGradientBrushSpan::GenerateColors(__in INT nX, __in INT nY, __in INT nCount, __out_ecount_full(nCount) ARGB *pArgbDest)` · F009:333–430 ↔ F010:185–190 · [B03](#q05-linear)：每点取八位小数，Extend 外侧固定端色，周期模式以掩码寻址；用两个 texel 的互补权重、每通道加半单位舍入，写后推进。正 count 是前提。
- [x] `virtual ScanOpFunc CLinearGradientBrushSpan::GetScanOp() const` · F010:167 · [B03](#q05-linear)：绑定标量友元。
- [x] `VOID CLinearGradientBrushSpan::ReleaseExpensiveResources()` · F009:327–331 ↔ F010:169 · [B03](#q05-linear)：空操作，纹理为内嵌数组。
- [x] `VOID FASTCALL ColorSource_LinearGradient_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F009:299–315 ↔ F010:192–195 · [B03](#q05-linear)：借用操作数据并传递坐标、count 与目标；单计自由函数。

F010:154 的堆宏同 B01，仅 tag 与类不同：

- [x] `__allocator inline __bcount(cb) void * __cdecl CLinearGradientBrushSpan::operator new(size_t cb)` · 展开 222 · [B03](#q05-linear)：ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CLinearGradientBrushSpan::operator new[](size_t cb)` · 展开 223 · [B03](#q05-linear)：同堆数组分配。
- [x] `inline void __cdecl CLinearGradientBrushSpan::operator delete(void *pv)` · 展开 224 · [B03](#q05-linear)：同堆释放。
- [x] `inline void __cdecl CLinearGradientBrushSpan::operator delete[](void *pv)` · 展开 225 · [B03](#q05-linear)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CLinearGradientBrushSpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B03](#q05-linear)：返回传入地址。
- [x] `inline void __cdecl CLinearGradientBrushSpan::operator delete(void *pv, void *)` · 展开 227 · [B03](#q05-linear)：对应 placement 释放重载。

无本地预处理或独立锁/设备操作；输出只写调用方 span，不做目标混合。B02 候选资源读取不证明采样实现，NE01 按同一变换、停止点、负步进、两端和周期接缝逐像素对照半像素校正与舍入。类内 8 个手写体及 6 个宏成员，单独的扫描函数不计入类。

<a id="q05-linear-mmx"></a>
## B04 · `CLinearGradientBrushSpan_MMX`：布局转换与输出

- [x] `CLinearGradientBrushSpan_MMX::CLinearGradientBrushSpan_MMX()` · F009:432–435 ↔ F010:290 · [B04](#q05-linear-mmx)：仅构造标量父类。
- [x] `HRESULT CLinearGradientBrushSpan_MMX::Initialize(__in_ecount(1) const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> *pmatWorldHPCToDeviceHPC, __in_ecount(3) const MilPoint2F *pGradientPoints, __in_ecount(uCount) const MilColorF *pColors, __in_ecount(uCount) const FLOAT *pPositions, __in UINT uCount, __in MilGradientWrapMode::Enum wrapMode, __in MilColorInterpolationMode::Enum colorInterpolationMode)` · F009:437–517 ↔ F010:293–301 · [B04](#q05-linear-mmx)：透传基类结果；`_X86_` 成功时交换 R/G 布局，再把结束项改为差分、起点项预加舍入量；非 x86 不做此转换。
- [x] `virtual ScanOpFunc CLinearGradientBrushSpan_MMX::GetScanOp() const` · F010:303 · [B04](#q05-linear-mmx)：返回专用扫描入口，不证明架构选择。
- [x] `VOID CLinearGradientBrushSpan_MMX::GenerateColors(__in INT nX, __in INT nY, __in INT nCount, __out_ecount_full(nCount) ARGB *pArgbDest)` · F009:537–812 ↔ F010:307–312 · [B04](#q05-linear-mmx)：`_X86_` 沿用 B03 起点/步进，按需单写对齐首点、成对写中段、单写奇数尾点；Extend 固定端色，其他掩码寻址，以差分乘分数再加预置起点，结束清 MMX 状态。非 x86 体不产生像素且不调用父类；不据此断言该架构会选中此入口。
- [x] `VOID FASTCALL ColorSource_LinearGradient_32bppPARGB_MMX(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F009:519–535 ↔ F010:314–317 · [B04](#q05-linear-mmx)：借用操作数据并传坐标、count 和目标，单计自由函数。

F010:291 同 B01 共享堆宏，计本类 tag：

- [x] `__allocator inline __bcount(cb) void * __cdecl CLinearGradientBrushSpan_MMX::operator new(size_t cb)` · 展开 222 · [B04](#q05-linear-mmx)：ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CLinearGradientBrushSpan_MMX::operator new[](size_t cb)` · 展开 223 · [B04](#q05-linear-mmx)：同堆数组分配。
- [x] `inline void __cdecl CLinearGradientBrushSpan_MMX::operator delete(void *pv)` · 展开 224 · [B04](#q05-linear-mmx)：同堆释放。
- [x] `inline void __cdecl CLinearGradientBrushSpan_MMX::operator delete[](void *pv)` · 展开 225 · [B04](#q05-linear-mmx)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CLinearGradientBrushSpan_MMX::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B04](#q05-linear-mmx)：返回传入地址。
- [x] `inline void __cdecl CLinearGradientBrushSpan_MMX::operator delete(void *pv, void *)` · 展开 227 · [B04](#q05-linear-mmx)：对应 placement 释放重载。

借用目标、内嵌纹理，无额外锁、设备或输出 HRESULT。候选证据仍止于 B02 资源提交。NE01 先绑定两端软件入口，再以正常奇偶宽度、颜色通道非对称、Extend 端点及周期接缝对照本片与 B03 的预乘输出；不把 SIMD 表示当验收要求。类内 4 手写＋6 宏成员。

<a id="q05-radial"></a>
## B05 · `CRadialGradientBrushSpan`：同心径向采样

- [x] `CRadialGradientBrushSpan::CRadialGradientBrushSpan()` · F009:814–817 ↔ F010:334 · [B05](#q05-radial)：仅构造基类。
- [x] `CRadialGradientBrushSpan::~CRadialGradientBrushSpan()` · F009:819–821 ↔ F010:335 · [B05](#q05-radial)：空体。
- [x] `HRESULT CRadialGradientBrushSpan::Initialize(__in_ecount(1) const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> *pmatWorldHPCToDeviceHPC, __in_ecount(3) const MilPoint2F *pGradientPoints, __in_ecount(uCount) const MilColorF *pColors, __in_ecount(uCount) const FLOAT *pPositions, __in UINT uCount, __in MilGradientWrapMode::Enum wrapMode, __in MilColorInterpolationMode::Enum colorInterpolationMode)` · F009:823–865 ↔ F010:338–346 · [B05](#q05-radial)：以径向标志调 B02，成功才缓存六个浮点矩阵分量；传播初始化结果。
- [x] `virtual ScanOpFunc CRadialGradientBrushSpan::GetScanOp() const` · F010:348 · [B05](#q05-radial)：绑定径向友元。
- [x] `VOID CRadialGradientBrushSpan::ReleaseExpensiveResources()` · F009:926–930 ↔ F010:350 · [B05](#q05-radial)：空操作，纹理内嵌。
- [x] `template<typename TPlatform> VOID CRadialGradientBrushSpan::GenerateColors(__in INT nX, __in INT nY, __in INT nCount, __out_ecount_full(nCount) ARGB *pArgbDest)` · F009:932–1092 ↔ F010:366–372 · [B05](#q05-radial)：沿两轴步进，欧氏距离减半 texel后限上界并转 16.16；按模板标记选择 SSE 或标量运算。首个半 texel 固定首色，Extend 固定末色，周期路径用掩码；每像素使用八位权重舍入。模板定义只计一次。
- [x] `VOID FASTCALL ColorSource_RadialGradient_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F009:870–914 ↔ F010:374–377 · [B05](#q05-radial)：借用目标及状态，x86 查 SSE、AMD64 取 SSE，其余用标量；友元另计。

F010:336 堆宏同 B01，绑定本类 tag：

- [x] `__allocator inline __bcount(cb) void * __cdecl CRadialGradientBrushSpan::operator new(size_t cb)` · 展开 222 · [B05](#q05-radial)：ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CRadialGradientBrushSpan::operator new[](size_t cb)` · 展开 223 · [B05](#q05-radial)：同堆数组分配。
- [x] `inline void __cdecl CRadialGradientBrushSpan::operator delete(void *pv)` · 展开 224 · [B05](#q05-radial)：同堆释放。
- [x] `inline void __cdecl CRadialGradientBrushSpan::operator delete[](void *pv)` · 展开 225 · [B05](#q05-radial)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CRadialGradientBrushSpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B05](#q05-radial)：返回传入地址。
- [x] `inline void __cdecl CRadialGradientBrushSpan::operator delete(void *pv, void *)` · 展开 227 · [B05](#q05-radial)：对应 placement 释放重载。

F009:867–868 的 `TypeSSE`、`TypeNoSSE` 各是一个模板分派标记类，无显式方法，仅计两个布局/标记类型，不增方法完成类。其一有 SSE 成员、其二为空。无独立锁或设备操作。候选 `GeneratedBrushResources.cs:183–189` 仅证径向资源入口；Q05-NE01 需将实际同心采样入口绑定后，对照中心半 texel、正常变换与周期接缝的取色，并区分标量/SSE 取整。径向类 6 手写＋6 宏成员，友元另计。

<a id="q05-focal-init"></a>
## B06 · `CFocalGradientBrushSpan`：焦点初始化

- [x] `CFocalGradientBrushSpan::CFocalGradientBrushSpan()` · F009:1094–1097 ↔ F010:393 · [B06](#q05-focal-init)：仅构造径向基类。
- [x] `CFocalGradientBrushSpan::~CFocalGradientBrushSpan()` · F009:1099–1101 ↔ F010:394 · [B06](#q05-focal-init)：空体，无独立资源释放。
- [x] `void CFocalGradientBrushSpan::TransformPointFromWorldHPCToGradientCircle(__in_ecount(1) const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> *pmatLocalHPCtoDeviceHPC, __in_ecount(1) const MilPoint2F *pptWorldHPC, __out_ecount(1) FLOAT *pflXUnitCircle, __out_ecount(1) FLOAT *pflYUnitCircle) const` · F009:1113–1131 ↔ F010:422–427 · [B06](#q05-focal-init)：先变换到设备 HPC，双轴减半像素后应用缓存的径向矩阵，写非归一化渐变圆坐标；借用输入。
- [x] `HRESULT CFocalGradientBrushSpan::Initialize(__in_ecount(1) const CMatrix<CoordinateSpace::BaseSamplingHPC,CoordinateSpace::DeviceHPC> *pmatWorldHPCToDeviceHPC, __in_ecount(3) const MilPoint2F *pGradientPoints, __in_ecount(uCount) const MilColorF *pColors, __in_ecount(uCount) const FLOAT *pPositions, __in UINT uCount, __in MilGradientWrapMode::Enum wrapMode, __in MilColorInterpolationMode::Enum colorInterpolationMode, __in_ecount(1) const MilPoint2F *pFocalPoint)` · F009:1133–1185 ↔ F010:397–406 · [B06](#q05-focal-init)：透传父类初始化；成功后变换焦点，以 `0.5/spanEnd` 缩放焦点到首色区域中心所需的位置，不在此写输出 span。
- [x] `virtual ScanOpFunc CFocalGradientBrushSpan::GetScanOp() const` · F010:408 · [B06](#q05-focal-init)：绑定焦点扫描入口；友元和输出体留下一片。

无方法内预处理或独立锁/设备操作。候选径向资源读界仍为 B05，尚未证焦点采样绑定。Q05-NE01 以同一普通可逆变换、偏心焦点、正的渐变长度，比较变换后的焦点与首色区域；像素验收须再核输出。分配宏不在本片计数。

<a id="q05-focal-output"></a>
## B07 · `CFocalGradientBrushSpan`：焦点采样与分配

- [x] `VOID CFocalGradientBrushSpan::GenerateColors(__in INT nX, __in INT nY, __in INT nCount, __out_ecount_full(nCount) ARGB *pArgbDest)` · F009:1419–1617 ↔ F010:429–434 · [B07](#q05-focal-output)：从焦点相对坐标步进；靠近焦点且落入首色区域时直接取首色，否则解射线与渐变圆交点所得参数，减半 texel 转 IPC。无有效非负交点或参数超出固定点上界时选末 texel；负 IPC 索引选首色，Extend 夹末端，Tile/Flip 掩码寻址。按八位权重插值预乘通道并舍入；正 count 为调用前提。
- [x] `VOID FASTCALL ColorSource_FocalGradient_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F009:1187–1203 ↔ F010:436 起 · [B07](#q05-focal-output)：借用操作数据，传坐标、数量与目标；友元单计自由函数。

F010:395 与 B01 同源的分配宏，按本类调用点计：

- [x] `__allocator inline __bcount(cb) void * __cdecl CFocalGradientBrushSpan::operator new(size_t cb)` · 展开 222 · [B07](#q05-focal-output)：本类 tag，ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CFocalGradientBrushSpan::operator new[](size_t cb)` · 展开 223 · [B07](#q05-focal-output)：同堆数组分配。
- [x] `inline void __cdecl CFocalGradientBrushSpan::operator delete(void *pv)` · 展开 224 · [B07](#q05-focal-output)：同堆释放。
- [x] `inline void __cdecl CFocalGradientBrushSpan::operator delete[](void *pv)` · 展开 225 · [B07](#q05-focal-output)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CFocalGradientBrushSpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B07](#q05-focal-output)：返回传入地址。
- [x] `inline void __cdecl CFocalGradientBrushSpan::operator delete(void *pv, void *)` · 展开 227 · [B07](#q05-focal-output)：对应 placement 释放重载。

无方法内预处理，不操作设备或独立锁，采样不返回 HRESULT。B05/B06 候选读界仅证资源，不证焦点输出。NE01 对照正常可逆变换下的偏心焦点、首色半 texel、圆外交线两侧及三种 wrap，比较取色与最终预乘像素。本类本地签名对账 6 手写＋6 宏，扫描函数另计。

<a id="q05-shader"></a>
## B08 · `CShaderEffectBrushSpan`

- [x] `CShaderEffectBrushSpan::CShaderEffectBrushSpan()` · F009:1644–1649 ↔ F010:447 · [B08](#q05-shader)：编译器、画刷借用指针与生成函数弱引用置空。
- [x] `CShaderEffectBrushSpan::~CShaderEffectBrushSpan()` · F010:448 · [B08](#q05-shader)：空体，不等于调用显式资源清理。
- [x] `HRESULT CShaderEffectBrushSpan::Initialize(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::DeviceHPC> *pRealizationSamplingToDevice, __inout CMILBrushShaderEffect* pShaderEffectBrush)` · F009:1674–1694 ↔ F010:452–454 · [B08](#q05-shader)：借用画刷并重置像素状态，调用 PreparePass 获取编译器，成功才取生成函数；失败透传，不声称回滚。
- [x] `ScanOpFunc CShaderEffectBrushSpan::GetScanOp() const` · F010:457 · [B08](#q05-shader)：选专用扫描函数。
- [x] `MilPixelFormat::Enum CShaderEffectBrushSpan::GetPixelFormat() const` · F010:458 · [B08](#q05-shader)：报告 PBGRA32bpp。
- [x] `void CShaderEffectBrushSpan::ReleaseExpensiveResources()` · F009:1657–1663 ↔ F010:459 · [B08](#q05-shader)：清弱引用、释放编译器接口与清借用画刷指针，不 Release 借用画刷。
- [x] `void CShaderEffectBrushSpan::GenerateColors(__in INT nX, __in INT nY, __in INT nCount, __out_ecount_full(nCount) ARGB *pArgbDest)` · F009:1705–1722 ↔ F010:463–468 · [B08](#q05-shader)：把状态、坐标、长度和借用目标打包给已初始化的生成函数；不负责混合。
- [x] `VOID FASTCALL ColorSource_ShaderEffect_32bppPARGB(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F009:1620–1636 ↔ F010:470–472 · [B08](#q05-shader)：从操作数据取实例，再转发扫描参数；友元单计。

F010:450 同 B01 堆宏：

- [x] `__allocator inline __bcount(cb) void * __cdecl CShaderEffectBrushSpan::operator new(size_t cb)` · 展开 222 · [B08](#q05-shader)：本类 tag，ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CShaderEffectBrushSpan::operator new[](size_t cb)` · 展开 223 · [B08](#q05-shader)：同堆数组分配。
- [x] `inline void __cdecl CShaderEffectBrushSpan::operator delete(void *pv)` · 展开 224 · [B08](#q05-shader)：同堆释放。
- [x] `inline void __cdecl CShaderEffectBrushSpan::operator delete[](void *pv)` · 展开 225 · [B08](#q05-shader)：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CShaderEffectBrushSpan::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226 · [B08](#q05-shader)：返回传入地址。
- [x] `inline void __cdecl CShaderEffectBrushSpan::operator delete(void *pv, void *)` · 展开 227 · [B08](#q05-shader)：对应 placement 释放重载。

无方法内预处理、额外锁或设备操作；只记录正常调用合同，不展开编译器实现。候选 `Direct3D9SoftwareImageRenderer.cs:344–349` 有效果 span 调用，`.Affine.cs:150–158` 有逐点效果入口，尚未绑定到本类。NE01 以同一已准备效果、坐标与宽度对照预乘输出，再核状态与资源释放的调用顺序；不以回调名称或实现机制判断等价。7 手写＋6 宏成员，另 1 自由函数。

<a id="q05-closeout"></a>
## B09 · 支持与局部组末

- F009:23–30 的 PCH/计量：`swlib/sw.vcxproj:63` 列 F009；`precomp.hpp:64` → `sw.h:44` → F010。六个 tag 连接 F010:23–28 和分配宏；计量条件沿用 Q01 B06。F009:34/39/44 的 16.16 宏分别定义精度、整数索引和八位分数；是 B03/B05/B07 的表达式依赖，不计定义。
- F010：五组采样类加着色类的分配宏按六个调用点展开；基类无该宏。声明、友元与 F009 实体配对，不按包含者增计。内嵌 union 两个只记录视图，不新增独立完成类型。MMX `_X86_` 分支和径向 x86/AMD64/其他分派分别回链 B04/B05；实际构建绑定未验证。

局部物理对账：F009 32 条（26 个成员、6 个自由函数），F010 49 条（13 个手写内联、36 个分配宏成员），合计 **81 条、7 个方法文本完成类、2 个标记类、2 个物理支持片**。两个文件均含可执行内容。Q05-NE01 保留实际配置、软件采样入口及效果状态寿命和像素输出的可比判据，不宣称正式验收；不阻塞相邻 Q06 独立静态片。
