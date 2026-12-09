# M08 H82 普通图元软件回退

<a id="h82-software-fallback-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h77-dirty-update)；[队列 H82／R／C7](../../plans/m08-device/queue-001.md#L82) · [原归属 H82a/H82b](../../inventory/m08-device/files-003.md#L14-L15)。按 `CHwSoftwareFallback` 整类审查：同一设备借用、双瓦片状态、软件光栅和硬件提交合同。以下键按文件和定义行唯一登记，签名省略 SAL；头文件声明不重计。

### 瓦片状态与寿命

- [x] H82a:25 · [`CHwSoftwareFallback()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L25-L35)：设备为空、最大瓦片初值 128×128、当前槽指向首项，辅助纹理尚未就绪。
- [x] H82b:46 · [`virtual ~CHwSoftwareFallback()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.h#L45-L49)：内联空体；成员仍按 C++ 析构，裸设备借用不释放。
- [x] H82a:46 · [`HRESULT Init(CD3DDeviceLevel1*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L45-L117)：借用设备、不 `AddRef`，避免循环引用；按设备能力修正主纹理描述和瓦片尺寸；两槽持有 A8R8G8B8 主纹理，再按瓦片宽分配扫描中间缓冲。失败沿 HRESULT 返回，由创建方删除未发布实例。
- [x] H82a:132 · [`HRESULT InitAlphaTextures()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L131-L176)：为两槽按需分配同类辅助纹理，用于 ClearType 向量 alpha；都安装后才置就绪位，失败返回且本体不撤回此前已安装的槽。部分初始化后的再次调用是否可恢复，留普通失败寿命待证。
- [x] H82a:190 · [`BOOL ComputeFirstTile(UINT, UINT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L189-L226)：图元范围与目标相交；空交集无瓦片，非空则更新图元范围并限制首格宽高。
- [x] H82a:798 · [`BOOL ComputeNextTile()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L797-L832)：先沿 X 前进；一行结束再回到左界并沿 Y 前进；裁齐末列／末行，无剩余返回 `FALSE`。
- [x] H82a:558 · [`HRESULT DrawCurrentTile(bool)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L557-L579)：提交当前槽，成功才推进双槽轮换，失败原样返回、不换槽。

### 图元消费

- [x] H82a:239 · [`HRESULT DrawBitmap(const CContextState*, IWGXBitmapSource*, IMILEffectList*, UINT, UINT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L238-L321)：禁用开关命中时成功跳过；否则即时借用位图与效果，读尺寸、变换范围并为像素对齐外扩一像素；逐格锁定清零、软件绘制、退出锁作用域后提交。只登记定义，不推断有生产调用。
- [x] H82a:334 · [`HRESULT FillPath(const CContextState*, const CMatrix<Shape,Device>*, const IShapeData*, CMILBrush*, IMILEffectList*, UINT, UINT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L333-L435)：先取紧边界；空范围成功跳过，取边界失败可早于禁用检查返回。以当前变换提供基础采样，外扩后逐格锁定、裁剪和填充，解锁后提交；本层不保存所借画刷及效果。
- [x] H82a:448 · [`HRESULT DrawGlyphs(DrawGlyphsParameters&, bool, CMILBrush*, FLOAT, CGlyphPainterMemory*, UINT, UINT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L447-L547)：禁用则成功跳过；变换并外扩字形边界。目标支持 ClearType 时才按需建辅助纹理并按此能力锁定；每格实际是否用 ClearType 由软件光栅的输出位决定，提交据此用主槽或双通道。

三路均在本格锁定、软件绘制或提交失败后停止，已提交瓦片不回滚。设备仍负责最终混合，不是切换到全软件目标。

### `CSpanSink` 回调

- [x] H82a:588 · [`void AddDirtyRect(const MilPointAndSizeL*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L588-L592)：有意空操作，不登记脏区。
- [x] H82a:607 · [`void OutputSpan(INT, INT, INT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L606-L651)：按半开 span 取宽度，把当前锁定瓦片的主地址与可选辅地址交给扫描管线；管线收到目标坐标，诊断重着色只作用于主输出。
- [x] H82a:762 · [`UINT CalculateScanlineOffset(INT, INT, UINT) const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L761-L787)：由目标坐标减瓦片原点，按锁定步幅和 `sizeof(ARGB)` 得到偏移；`DBG_ANALYSIS` 附加断言不是独立定义。
- [x] H82a:658 · [`VOID SetAntialiasedFiller(CAntialiasedFiller*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L658-L663)：转交当前抗锯齿填充器给扫描管线，不在本层取得接口所有权。
- [x] H82a:670 · [`HRESULT SetupPipeline(MilPixelFormat::Enum, CColorSource*, BOOL, bool, MilCompositingMode::Enum, CSpanClipper*, IMILEffectList*, const CMatrix<Effect,Device>*, const CContextState*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L670-L705)：用 clip 宽度和中间缓冲初始化，瓦片格式固定 PBGRA32、强制 `SourceCopy`，效果及上下文转交；混合留给硬件，初始化 HRESULT 返回调用方。
- [x] H82a:715 · [`HRESULT SetupPipelineForText(CColorSource*, MilCompositingMode::Enum, CSWGlyphRunPainter&, bool)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L715-L738)：文本专用初始化同样固定 PBGRA32／`SourceCopy`，传递 painter 与 AA 需求并返回 HRESULT。
- [x] H82a:745 · [`VOID ReleaseExpensiveResources()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.cpp#L745-L748)：转交扫描管线清理，不销毁瓦片池或设备。像素地址只在对应瓦片锁内用于同步回调，不作为长期接口。

### 选路与接口交接（直接边，不计键）

- [路径选路](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L1084-L1127)：裁剪为空直接成功；仅 `E_NOTIMPL` 进软件填充。[文字能力与 ClearType](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L1957-L1990)分别决定是否尝试硬件以及目标是否允许 ClearType；[文字选路与收尾](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L2046-L2101)在未尝试硬件时置 `WGXERR_DEVICECANNOTRENDERTEXT`，此码和 `E_NOTIMPL` 才进软件文字；两路末尾均由外层 `IgnoreNoRenderHRESULTs` 处理不绘制类 HRESULT，不把所有错误当回退。
- [软件路径](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L825-L893)与[软件文字](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L1860-L1931)在设备使用上下文内重新实现软件画刷并同步借用结果；文字没有画刷直接跳过。[共享 owner](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L848-L895)先清输出，惰性创建，初始化失败删除并清缓存，成功交付无额外引用的借用；[owner 析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L62-L68)删除实例。`hrReasonForFallback` 在取得实例时用于 ETW 分类，不是重选路条件。
- [纹理对交接与提交](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dlockabletexture.cpp#L225-L317)：主／辅槽各 `AddRef`，H82 随即释放创建者引用，纹理对析构归还持有引用；实际用向量 alpha 时先应用辅通道再加主通道，否则只绘主纹理。[锁记账](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dlockabletexture.cpp#L366-L394)与[锁析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dlockabletexture.h#L157-L167)对应：按成功锁定的槽解锁，包括后一步失败的退出；解锁 HRESULT 不替换原结果。
- 复用 [H77 软件快照／缓存及状态](methods-h77-software-snapshot.md#h77-software-snapshot-review) 与[脏区／更新模式](methods-h77-software-snapshot.md#h77-snapshot-bounded-remainder)：H77 是互操作位图的读回与源引用交接，H82 是图元瓦片绘制。`IWGXBitmapSource` 只是 H82 位图入口的借用参数；不从类型相同推断 H77 缓存直连 H82，也不重审或重计 H77 的 22 键。

**边界：** 读至 cpp836／h173 文件末；普通显式定义 H82a 16、H82b 1，无本地余键。头声明、计量与分配宏、条件诊断、隐式成员和外部边不加计。有效配置／宏展开、`DrawBitmap` 实际消费、ClearType 部分初始化后的再入、生产接口绑定、C7 候选逐键映射与验收留 `NeedsEvidence`；不判等价或缺实现。仅有限静态审计，正式分母与门禁不变。
