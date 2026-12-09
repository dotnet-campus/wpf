# M08 H77 普通跨设备依赖色源交接

<a id="h77-dependent-color-source-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h77-front-buffer)。只核已装前缓冲到目标缓存的交接、回退及临时引用；按 H77a 定义行计一键。[前缓冲三键](methods-h77-front-buffer.md#h77-front-buffer-review)、[`Present`](methods-h77-present.md#h77-present-review)和[既审状态通知](methods-h77-interop-bitmap-lifetime.md#h77-interop-bitmap-lifetime-review)只回链。

- [x] H77a:928 · [`bool CInteropDeviceBitmap::TryCreateDependentDeviceColorSource(const LUID &luidNewDevice, CHwBitmapCache *pNewCache)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L927-L1013)（[H77b:49–52](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L49-L52)，声明不计）：渲染线程入口，在实例锁内先[清除失效主源信息](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/bitmapofdevicebitmaps.cpp#L670-L684)，再检查是否仍有前缓冲信息、硬件是否启用。`SharedSurface` 只在 LUID 相同时尝试复用句柄；句柄非空是断言，不是另一个运行时分支；创建成功即标全图有效。`BitBlt` 不在此比较 LUID，以 `fIsDependent=true` 建全图目标源，像素更新留给后续 `Realize`。`Software` 不在这里建依赖；无主源、禁用、共享模式 LUID 不同及创建失败均不置成功位。内部 HRESULT 只控制清理，外层仅得 `bool`，无色源输出；共同出口在锁内归还临时引用。`true` 表示建立目标缓存项，不等于已经实现像素或后续一定选用。

**同合同引用与状态（不计键）：**

- 目标缓存的[共享／BitBlt 工厂](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitmapCache.cpp#L832-L906)拒绝覆盖已有设备色源，成功才安装并另持一份引用；归还临时 `pDBCS` 不移除缓存项。缓存[清理](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitmapCache.cpp#L810-L818)归还其自有引用。后续复用[检查有效范围与寻址能力，命中另取引用](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitmapCache.cpp#L238-L328)。[BitBlt `Realize`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitBltDeviceBitmapColorSource.cpp#L80-L128)借用主源及传输表面；无有效传输源则不更新缓存唯一性，保留待更新状态；复制成功才推进唯一性和实现范围。
- [画刷调用点](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwbitmapcolorsource.cpp#L229-L271)在设备位图无现有目标缓存且取得缓存成功时尝试虚调用，忽略 `bool`；[随后先查缓存，未得可用色源才走普通实现](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwbitmapcolorsource.cpp#L303-L343)，并非以 `false` 直接返回绘制错误或保证新建。普通实现的软件取数可经 [`CopyPixels`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwbitmapcolorsource.cpp#L3758-L3788) 取得[主前缓冲的有效像素](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/bitmapofdevicebitmaps.cpp#L536-L600)，不是 H77 软件快照接口。既审适配器通知在失效时[释放缓存项并置禁用](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L512-L547)；[缓存槽清理](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/ResourceCache.cpp#L725-L738)调用 `CacheRelease` 后置空。不要把清除失效主源等同于这条全缓存清理路径，也不推定其他持有者已同步释放。

**候选（不计键）：** [创建与当前性判断](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L334-L362)在 `Gate` 内以禁用／缺硬件前缓冲返回 `1`；共享句柄或 LUID 不满足、或 Software 模式时，有 `Front` 才直接上传快照，否则同样返回 `1`。共享路径开共享纹理；非共享硬件路径[持有主表面并在创建中首次 `Realize`](../../../Code/WpfGfxShape/Core/Direct3D9InteropColorSource.cs#L42-L82)，与原生 BitBlt 延后取像素不同；[快照上传](../../../Code/WpfGfxShape/Core/Direct3D9InteropColorSource.cs#L84-L128)使用系统内存中转，失败不发布源并清理临时对象。[资源层](../../../Code/WpfGfxShape/Core/GeneratedD3DImageResource.cs#L30-L81)按设备缓存对象、失配时移除并释放；[更新命令](../../../Code/WpfGfxShape/Core/GeneratedD3DImageResource.cs#L92-L102)清空该缓存。适配器状态处理[清除前缓冲并置禁用](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L533-L559)，资源缓存通过当前性检查拒用旧源，不据此断言同次清空。所读[渲染消费者](../../../Code/WpfGfxShape/Core/GeneratedHardwareVisualRenderer.cs#L152-L168)传播负 HRESULT、无源则跳过，不等同原生缓存未命中后的普通实现；不外推其他消费者，不判 `NotImplemented`。

**待证：** 有效配置、生产绑定、设备／适配器失效与恢复、引用寿命、像素新鲜度及托管行为映射留 `NeedsEvidence`。获准验收时对照同／异 LUID、创建失败或缓存未命中、BitBlt 首次与后续更新、禁用→恢复时的命中和清理，分别观察返回、持有引用及可见内容。x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`；仅静态文档审计。

<a id="h77-bounded-remainder"></a>

**有界余索引（未审、未计，不作正式分母）：**

| 职责 | 已定位显式定义 |
|---|---|
| 软件快照、状态读取 | H77a [`162` 导出转发](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L161-L176)、[`1032` `GetAsSoftwareBitmap`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1031-L1052)、[`1069` `CopyToSoftwareBitmap`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1068-L1130)、[`1146` `GetSoftwareBitmapSource`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1145-L1161)；H77b [`54` `IsHwRenderingDisabled`、`55` `IsSoftwareFallbackEnabled`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L54-L55) 是可执行内联，不是声明。状态读取只索引至 [`d3dimage.cpp` 源选择](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/d3dimage.cpp#L96-L115)及[提交后更新快照](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/d3dimage.cpp#L258-L275)。 |
| 用户脏区入口与更新模式选择 | H77a [`113` `InteropDeviceBitmap_AddDirtyRect`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L112-L146)、[`576` `AddUserDirtyRect`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L575-L615)、[`205` `GetUpdateMethod`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L204-L236)。 |

范围限 H77a/H77b 已定位的普通显式定义；配对声明、字段、宏／配置和跨组引用不作余键结算。唯一后继仅在[调度索引](../../reviews/m01-av/index.md#m08-serial-after-h77-dependent-color-source)登记。
