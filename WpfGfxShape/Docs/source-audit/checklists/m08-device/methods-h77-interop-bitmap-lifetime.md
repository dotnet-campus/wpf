# M08 H77 普通互操作位图：创建、分离与释放

<a id="h77-interop-bitmap-lifetime-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h76)。[H77／D／C4](../../plans/m08-device/queue-001.md#L77) 的 [H77a/H77b](../../inventory/m08-device/files-002.md#L78-L79) 分别为 `InteropDeviceBitmap.cpp/.h`。本片从创建端取得用户表面到分离、设备状态转换及最终销毁；不展开前缓冲创建/更新、脏区或快照实现。两个导出只计本片的创建/分离边界。

## 逐签名：创建与对外交付

- [x] H77a:29 · [`HRESULT WINAPI InteropDeviceBitmap_Create(IUnknown *, double, double, UINT, CInteropDeviceBitmap::FrontBufferAvailableCallbackPtr, BOOL, CInteropDeviceBitmap **, UINT *, UINT *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L28-L75)：检查资源、回调和三个输出指针；任一 DPI 为负返回 `E_INVALIDARG`。规范化回退 `BOOL` 后交工厂；工厂和 `GetSize` 成功才转移实例引用，首错经共同出口释放未交接实例。该导出不预置输出。
- [x] H77a:251 · [`static HRESULT CInteropDeviceBitmap::Create(IUnknown *, double, double, UINT, FrontBufferAvailableCallbackPtr, bool, CInteropDeviceBitmap **)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L250-L386)（H77b:31–39 为声明）：QI 取得表面，检查尺寸上限、两种 32 位格式、渲染目标且非深度模版、默认池。取设备；9Ex 用 `CheckDeviceState`，否则用 `TestCooperativeLevel`，失败归为无效表面设备。非共享路径拒绝 MSAA；取得适配器序号后分配并持一实例引用，依次设 DPI、初始化临界区、注册监听，最后把引用交输出。共同出口归还未交接实例、设备/Ex、表面 QI 引用和管理器租期；未初始化完毕不发布实例。
- [x] H77a:400 · [`CInteropDeviceBitmap::CInteropDeviceBitmap(UINT, FrontBufferAvailableCallbackPtr, bool, UINT, UINT, MilPixelFormat::Enum, FrontBufferUpdateMethod, UINT, IDirect3DSurface9 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L400-L421)（H77b:73–83）：基类取得尺寸/像素格式，本体为用户表面额外 `AddRef`，不同于工厂的临时 QI 引用；保存版本、回调、回退和适配器，初始未禁用硬件、无软件位图、脏区计数及设备 LUID 为零。回调是保存的函数指针，不是 COM 引用。

## 逐签名：分离、释放与设备状态

- [x] H77a:90 · [`void WINAPI InteropDeviceBitmap_Detach(CInteropDeviceBitmap *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L89-L98)：空指针无操作；非空仅借用实例并转发，不归还调用者持有的实例引用。
- [x] H77a:435 · [`CInteropDeviceBitmap::~CInteropDeviceBitmap()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L435-L444)（H77b:29）：向管理器注销后归还管理器租期，再释放软件快照和用户表面，最后反初始化临界区。工厂失败释放实例也进入此析构；注册表及临界区的部分初始化合同不由析构体单独证明。
- [x] H77a:459 · [`void CInteropDeviceBitmap::Detach()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L458-L476)（H77b:45）：持实例锁归还并清空用户表面、清空回调，不注销监听、不清理前缓冲实现化或软件快照。分离不等同于适配器失效，也不等同于析构。
- [x] H77a:491 · [`void CInteropDeviceBitmap::NotifyAdapterStatus(UINT, bool)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L490-L496)（H77b:47）：持实例锁同步转发；定义体不切换线程。
- [x] H77a:512 · [`void CInteropDeviceBitmap::NotifyAdapterStatusInternal(UINT, bool)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L511-L554)（H77b:98）：忽略非本适配器。失效时，启用回退则保留用户表面并尝试软件快照（忽略 HRESULT），否则归还表面；随后释放硬件缓存实现并禁用硬件。有效通知只在启用回退时解除禁用；匹配适配器且回调仍在，则状态更新后通知可用性与版本。经公开通知调用时回调在该锁范围内；不从注释推断 UI 线程切换。

## 支持边与候选（不计定义）

- 原生支持限于 [H77b 成员/锁约定](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L22-L28)、[状态字段](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L102-L139)、[更新策略选择](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L204-L236)、[H03 管理器监听](index.md#h03-device-pool-adapter-listeners-next)、[缓存释放](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/ResourceCache.cpp#L704-L751)及 [ReleaseInterface](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/UtilMisc.h#L67)。监听增删使用管理器锁，本体不为监听者另取 COM 引用；缓存释放逐项归还缓存引用并清槽。策略、支持定义与配对声明不计。
- [快照直接边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1068-L1130)仅核对现有位图借用、新位图成功才转移及临时锁归还；[H74 既审读回与 D3D 分类](methods-h74-texture-transfer.md#h74-texture-transfer-review)沿用原结转，不重计，也不把 `Present` 的 H74 消费边算入本片。
- 候选已定位：[`InteropDeviceBitmapExports.Create`](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L195-L262)把 QI 引用交给 `BitmapState`，对象引用初值为 1，注册后写输出；参数通过指针检查后先清输出，与原生写回时点不同。`finally` 归还未交接表面及设备和未交接的实例存储；该块无注销调用，注册阶段失败及有效诊断配置待证。
- [候选状态/释放](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L75-L149)、[最终 Release](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L181-L193)、[Detach](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L395-L406)与[状态转换](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L533-L562)：最终引用归零注销并释放状态；分离清表面与回调，保留前缓冲。候选通知持临时实例引用、锁内更新、锁外回调；启用回退重新启用硬件时还登记整幅脏区。候选回退成功替换软件位图，原生快照可复用已有对象；这些是静态差异，不判等价。

**待证。** 后续验收需核对有效导出/配置、注册与部分初始化回滚、回调 ABI 与分离后寿命合同、设备恢复时前缓冲及软件位图的消费者可见状态。这里只作普通 COM 生命周期静态审查，不复现漏洞、不判运行行为；其余 H77 定义与支持未计。x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`。
