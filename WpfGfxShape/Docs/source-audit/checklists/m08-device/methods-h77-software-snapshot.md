# M08 H77 普通软件快照与状态读取

<a id="h77-software-snapshot-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h77-dependent-color-source)及其[有界索引](methods-h77-dependent-color-source.md#h77-bounded-remainder)。即时快照、最近一次软件副本与状态读取同包；只计普通显式定义。配对声明见 [H77b:57–58、100](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L57-L58)（[私有复制声明](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L98-L106)），不计键。

- [x] H77a:162 · [`InteropDeviceBitmap_GetAsSoftwareBitmap`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L161-L176)：先验输出指针、再验实例，转发实例方法并返回 HRESULT；转发层未显式清空输出槽。
- [x] H77a:1032 · [`CInteropDeviceBitmap::GetAsSoftwareBitmap`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1031-L1052)：UI 侧在实例锁内以空局部位图请求新副本，成功才包装到 WIC 输出；读回失败不改走前缓冲，也不取最近缓存副本。共同出口归还局部位图引用。
- [x] H77a:1069 · [`CInteropDeviceBitmap::CopyToSoftwareBitmap`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1068-L1130)：UI 或渲染侧均在实例锁内执行；无用户表面返回 `E_FAIL`。目标槽为空则分配系统内存位图，否则借用既有目标。取全图写锁及步幅，将用户表面读回；新引用仅在读回成功后转交。清理归还位图锁与未转交的新引用，不释放借用的目标；复用分支没有像素回滚承诺。
- [x] H77a:1146 · [`CInteropDeviceBitmap::GetSoftwareBitmapSource`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1145-L1161)：渲染侧在锁内清空输出；无缓存返回 `S_OK`/空，有缓存则 `QueryInterface` 取得 `IWGXBitmapSource` 引用并传播失败。只取最近缓存，不触发读回。
- [x] H77b:54 · [`CInteropDeviceBitmap::IsHwRenderingDisabled() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L54)：在实例锁内返回硬件禁用位，不持有或返回位图引用。
- [x] H77b:55 · [`CInteropDeviceBitmap::IsSoftwareFallbackEnabled() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L55)：在同一实例锁内读取回退许可；许可不代表缓存存在。两条查询均是带函数体的定义，不拆薄包，也不视为一次原子组合读取。

**直接边（不计键）：** [原生资源选源](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/d3dimage.cpp#L96-L115)优先资源级软件源，否则仅取未禁用的互操作位图，以 `SetInterface` 设置输出，无源仍返回 `S_OK`。[提交处理](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/d3dimage.cpp#L258-L285)只在断言中查询回退许可；`Present` 和获取缓存源均未失败才替换资源级引用（空值亦替换）并通知，失败转共同清理发信号并关闭事件。既审[失效通知](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L523-L542)与[`Present`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L655-L693)的复制调用可忽略 HRESULT；硬件更新成功且仍启用则释放互操作缓存引用。因此提交成功不保证副本新鲜，不把这两条边再次结算。

**候选对照（不计键）：** [导出快照与读回](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L440-L505)在双参数通过后清空输出、持 `Gate`，从用户表面读回到新软件位图，成功才转交，不以缓存或前缓冲救援导出。候选[适配器失效](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L533-L559)在读回成功时换入新软件副本，不同于原生可复用既有目标；[硬件提交尾部](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L628-L635)另读硬件前缓冲到 `Front` 并清除 `Software`。[源捕获](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L641-L653)在 `Gate` 内优先保留 `Software`，否则仅非 `fallbackOnly` 且未禁用才保留 `Front`；这不等同原生返回互操作对象。[资源层](../../../Code/WpfGfxShape/Core/GeneratedD3DImageResource.cs#L84-L90)优先资源级软件槽；[提交命令](../../../Code/WpfGfxShape/Core/GeneratedD3DImageResource.cs#L130-L147)成功后还校验资源未被替换或释放，再以 `fallbackOnly` 安装，最终通知完成。

**待证：** 有效配置／导出及 WIC 接口绑定、生产消费者与托管映射、无副本／读回失败／硬件恢复时的 HRESULT、引用寿命及像素新鲜度均留 `NeedsEvidence`。四格（x86 Managed／x64 Managed／x86 Native／x64 Native）均 `NotRun`。仅静态文档审计。

<a id="h77-snapshot-bounded-remainder"></a>

### H77 普通用户脏区入口与更新模式选择

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h77-software-snapshot)，仅勾选前批留下的三个 H77a 定义键；H77b 无新增键。

- [x] H77a:113 · [`HRESULT WINAPI InteropDeviceBitmap_AddDirtyRect`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L112-L146)：先验实例，任一坐标或尺寸为负则返回 `E_INVALIDARG`；宽高同时为零才在导出层直接成功，否则用无符号 XYWH 构造矩形并传播实例方法的 HRESULT。
- [x] H77a:205 · [`CInteropDeviceBitmap::FrontBufferUpdateMethod CInteropDeviceBitmap::GetUpdateMethod`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L204-L236)：默认 `Software`；设备能力查询成功且支持从纹理 StretchRect 才考虑硬件路径。有 Ex 设备与共享能力即选 `SharedSurface`；否则只在早于 Vista 且 `GetDC`、`ReleaseDC` 均成功时选 `BitBlt`。探测失败保留 `Software`，此 helper 返回模式而非 HRESULT。
- [x] H77a:576 · [`HRESULT CInteropDeviceBitmap::AddUserDirtyRect(const CMilRectU &rc)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L575-L615)：持实例锁，矩形超出位图边界则返回 `E_INVALIDARG`；已有单条矩形覆盖输入时成功且不改列表；未满则追加，已满则把旧列表与新矩形合并为一条包围矩形。

[前缓冲与提交既审定义](methods-h77-front-buffer.md#h77-front-buffer-review)只回链，不重计。导出／托管映射、有效配置、实际设备模式及脏区呈现验收仍 `NeedsEvidence`。本次结转后 H77a/H77b 已定位的普通显式余键均为 `∅`，不据此推定正式分母；见[权威累计结转](index.md#h77-dirty-update-local)。

<a id="texture-target-interop-static-closure"></a>

## H73／H77 整组静态覆盖矩阵

| 原组 | 本地定义、余项与支持处置 |
| --- | --- |
| H73a/b | [创建至缓存/绘制的原证并集](methods-h73-texture-target-content.md#h73-texture-target-content-review)覆盖 a1–704 的 23 个普通体；b1–188 无手写体。`DECLARE_COM_BASE` 三转发沿同一 `CMILCOMBase` 内部入口，非本地 QI 实现的重复键。创建/Init 的 `DBG_STEP_RENDERING` 参数成对转发；a339–342 成功初始化后保存父目标并增引，a178–181 析构归还并清槽；不据此推定有效步进配置。分配与计量实例留支持。 |
| H77a/b | [生命周期](methods-h77-interop-bitmap-lifetime.md)、[前缓冲](methods-h77-front-buffer.md)、[提交](methods-h77-present.md)、[依赖色源](methods-h77-dependent-color-source.md)与本页按各自物理锚点核合计 22 个普通键；b54/55 两个带锁读状态体已计。其余 b 为回调类型、模式/脏区/引用字段、配对声明和计量分配支持。`BOOL` 回调宽度为源码接口约定，不推断实际托管 ABI；快照借用/交付和前缓冲更新不与 H73 导出合并。 |

两个原组本地差集为空，既有普通键不重计；运行绑定、设备失效时序及验收留原属，正式门不动。
