# M08 H66 普通纯色纹理色源池：复用、失效与归还

<a id="h66-solid-color-texture-source-pool-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h65)续接 [H66a／H66b](../../inventory/m08-device/files-002.md#L56-L57)（[B／C4](../../plans/m08-device/queue-001.md#L66)）。仅审 `CHwSolidColorTextureSourcePool` 的普通资源生命周期，一次类批。下列各键为 `SourceLocated / Reviewed`（原生有限静态），以原文件键和定义行为定位，不另造正式 methodId。

## H66a · 逐签名证据

- [x] [`CHwSolidColorTextureSourcePool()`][ctor] · h21。设备借用指针置空，取用游标置零；未创建色源。
- [x] [`~CHwSolidColorTextureSourcePool()`][dtor] · h22。按数组实际条目数（不是当前游标）逐项归还池持有的色源引用；空数组无项可还。不归还借用的设备，也不替调用方归还额外引用。
- [x] [`HRESULT Init(__in_ecount(1) CD3DDeviceLevel1 *pD3DDevice)`][init] · h25。断言旧设备指针为空，保存借用指针，不 `AddRef`、不分配、不重置槽位；本体返回 `S_OK`，断言不是运行时 HRESULT 校验。
- [x] [`HRESULT RetrieveTexture(__in_ecount(1) const MilColorF &color, __deref_out_ecount(1) CHwSolidColorTextureSource **ppTexture)`][retrieve] · h37–40。游标达到数组条目数才扩池；扩池失败直接返回首错，不写调用方输出（不保证置空）、不改选中槽的颜色、不递增游标。成功按游标选槽，不按颜色查找；先 `SetColor`（同色也令 H65 实现化失效），再写出色源并为调用方 `AddRef`，最后递增游标。这里只取色源，不实现化、不上传或绑定纹理。
- [x] [`HRESULT AddTexture()`][add] · h43。通过借用设备调用 H65 工厂；创建失败不尝试入数组。入数组成功时池接收工厂引用，清空局部指针，不额外 `AddRef`；入数组失败则由清理归还局部引用。两次 `IFC` 均传递首错；不改变取用游标。[数组追加][array]复制指针值，扩容分支仅在 [Grow 成功][grow] 后复制并提交条目数，不替池增减引用。

## H66b · 逐签名证据

- [x] [`void Clear()`][clear] · h34–35。仅把取用游标归零；不清数组、不改色、不置 H65 有效位、不归还引用，也不逐项检查外部引用。下一次取用从首槽开始并通过 `SetColor` 令该槽失效；持有引用本身不阻止同一色源被重新着色。

## 直接边与待证 · 不计键

- [H65 已审证据](methods-h65-solid-color-texture-source.md#h65-solid-color-texture-source-review)仅回链 `Create`、`SetColor`、延迟实现化和色源析构。归还调用方引用与重置池游标是两件事，池析构也只归还池自身引用；底层可锁定纹理的释放归 H65，不重计。
- H69 共享数据以[成员池][member]接收[设备初始化][shared-init]，在[图元资源重置][primitive]及[新 shader 派生入口][shader]调用 `Clear`；[纯色画刷分支][solid]接收取用引用后交给输出，[显式取用入口][forward]原样转发。另一直接消费旁证：[常量色源 UV8 分支][constant]首次取用并保存引用，已有引用时直接改色，改走非 UV8 分支时归还该引用。以上仅证可见调用边，不证全部消费者均在下一次复用前停止使用，也不证并发安全、设备丢失／重建次序或驱动寿命。
- [C4 候选登记](../../plans/m08-device/mapping.md#L15)只给出位图、画刷、缓存和共享／互操作色源邻域；本批候选定位限于该登记，未建立纯色池的生产对应。不判等价或缺实现。后续需核对有效宏与设备配置、生产调用链、图元／shader 边界及设备失效时的引用与复用顺序，并比对候选首错和输出约定；保持 `NeedsEvidence`。

读至 cpp140、h52 文件末。自有普通显式定义无剩余；配对声明、计量／分配宏、隐式成员和直接边不另计。正式分母仍 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h66-solid-color-texture-source-pool-local)。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesourcepool.cpp#L25-L29
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesourcepool.cpp#L38-L44
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesourcepool.cpp#L53-L63
[retrieve]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesourcepool.cpp#L72-L105
[add]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesourcepool.cpp#L114-L136
[clear]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesourcepool.h#L34-L35
[array]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarray.h#L143-L176
[grow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarrayimpl.cpp#L442-L479
[member]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L217
[shared-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L88-L103
[primitive]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L165-L181
[shader]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L578-L596
[solid]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L456-L479
[forward]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L98-L107
[constant]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwConstantColorSource.cpp#L119-L167
