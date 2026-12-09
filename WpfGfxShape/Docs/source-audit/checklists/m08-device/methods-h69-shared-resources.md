# M08 H69 普通设备共享资源生命周期

<a id="h69-shared-resources-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#h69-shared-resources-next)。仅核 `CHwSurfaceRenderTargetSharedData` 的初值、初始化与失败清理、缓存索引／色彩分量取得、逐图元复用边界和最终归还。下列各键为 `SourceLocated / Reviewed`（原生有限静态），以该类的物理文件键和定义起行区分；签名省略 SAL。

| 定义键 | 静态实证 |
|---|---|
| [H69a:42][ctor] · `CHwSurfaceRenderTargetSharedData()` | 将回退对象、借用设备、暂存位图画刷、BGR/PBGRA 两个目标纹理池、着色器缓存及暂存盒色源指针置空。缓存索引的无效初值来自基类；本体不创建这些资源。 |
| [H69a:62][dtor] · `~CHwSurfaceRenderTargetSharedData()` | 先 `delete` 回退对象，再对非空的暂存位图画刷、着色器缓存和暂存盒色源各 `Release`；按数组的实际条目数归还已入表色源，最后归还两个目标纹理池引用。不 `Release` 借用设备。值成员随后析构，缓存索引基类在其后归还有效索引。这里只证明释放本类持有份额，不保证有外部引用的对象立即销毁。 |
| [H69a:89][init] · `HRESULT InitSharedData(CD3DDeviceLevel1 *)` | 断言原设备指针为空，保存借用指针而不 `AddRef`，避免设备与共享子对象形成环。依次初始化画刷池、纯色纹理源池，创建 BGR/PBGRA 两个目标纹理池，再建立色彩分量源。首次 `IFC` 失败即跳共同出口并返回错误，不撤销先前步骤，也不把设备槽置空；不是可重试或事务式初始化。 |
| [H69a:131][color-init] · `HRESULT InitColorComponentSources()` | 从 `Diffuse` 到 `Total`（不含）依序创建 `Diffuse`、`Specular`。工厂成功交出一个引用；数组只存指针，追加成功后局部置空，已有引用由数组对应条目持有，无额外 `AddRef`。创建失败不尝试本项追加，追加失败由 `Cleanup` 归还尚未交入的局部引用；已追加条目不回滚，由共享对象析构归还。 |
| [H69a:177][reset] · `void ResetPerPrimitiveResourceUsage()` | 仅调纯色纹理源池的 `Clear`。它把取用游标归零，不清数组、不归还引用、不立即改色；下一次取用可从首槽复用，额外引用不会阻止该槽被重新着色。不是设备失效清理。 |
| [H69a:555][color-get] · `void GetColorComponentSource(VertexComponent, CHwColorComponentSource ** const)` | 断言参数为 `Diffuse` 或 `Specular`；按枚举索引读已建条目，写输出并 `AddRef`，调用方须归还自己的引用。无 HRESULT、无本体错误出口；依赖成功初始化和有效入参，断言不是运行时错误合同。 |
| [H69b:57][cache] · `HRESULT GetCacheIndex(IMILResourceCache::ValidIndex *) const` | 非 `InvalidToken` 才写槽并返回 `S_OK`；无效时返回 `E_FAIL`，不写输出。不分配或移交索引。 |
| [H69b:70][realization] · `ULONG GetRealizationCacheIndex() const` | 直接返回原始索引，可为 `InvalidToken`；不校验、不写输出槽、不改状态。 |

## 直接支持与止点（不计键）

- [设备继承][device-base]把共享数据列为第一基类；[共享数据继承][shared-base]再把 `CMILResourceIndex` 列为第一基类。[索引初值][index-init]与[取得、析构][index-life]证实先置 `InvalidToken`，取得时断言当前槽无效再调用分配，析构仅归还非无效索引。[设备初始化][device-init]先 `IGNORE_HR(AcquireIndex())`，再经 `IFC(InitSharedData(this))` 把共享初始化失败传出；[设备工厂][device-create]遇 `Init` 失败删除半初始化设备并清空输出，成功才为调用方 `AddRef`。这是所见创建链的清理边，不将分配失败等同于共享初始化失败，也不推断全部设备关闭／重建顺序。
- [画刷池初始化与析构][brush-pool]、[目标纹理池工厂][dest-pool]、[色源工厂][color-factory]、[枚举][components]、[数组追加][array]及[宏的失败出口][ifc]／[非空释放][release]仅支撑上表，不另计。两只目标池的所有者引用在建立时取得、最终由共享析构归还；不把这一份归还当成池中所有纹理已经销毁。
- [目标状态入口][primitive]在裁剪为空的提前出口之后、设置 3D/2D 状态之前调用复位。[H66 纯色池证据](methods-h66-solid-color-texture-source-pool.md#h66-solid-color-texture-source-pool-review)只回链；不证明所有消费者在复用前停止使用或线程安全。
- [既有着色器包装引用交接](methods-pipeline-shader-ownership.md#pipeline-shader-ownership-review)沿用 H69a:193，不重计。配对声明、池内部、隐式析构、调用边均不计；未扩审画刷／软件回退／着色器派生或发射，也未把纯色取用转发、目标纹理取用和暂存对象出口算进本簇。
- [C7 候选登记](../../plans/m08-device/mapping.md#L18)不证明生产映射；候选绑定、有效配置及设备失效／重建时序留 H69 待证。不判等价或缺实现；正式分母仍 `Unknown / MethodInventoryIncomplete`，运行四格 `NotRun`。[局部权威账](index.md#h69-shared-resources-local)。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L42-L51
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L62-L77
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L88-L119
[color-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L130-L159
[reset]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L176-L181
[color-get]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L554-L566
[cache]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L57-L68
[realization]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L70-L73
[shared-base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L37-L52
[device-base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L86-L93
[device-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L498-L523
[device-create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L182-L222
[index-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/ResourceCache.h#L181-L196
[index-life]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/ResourceCache.cpp#L920-L944
[brush-pool]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrushPool.cpp#L631-L675
[dest-pool]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L115-L134
[color-factory]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwColorComponentColorSource.cpp#L34-L57
[components]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwColorComponentColorSource.h#L38-L43
[array]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarray.h#L143-L176
[ifc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L693-L707
[release]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/UtilMisc.h#L71
[primitive]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L3285-L3308
