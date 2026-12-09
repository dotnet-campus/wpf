# H16／R／C7：软件 DC 交换链整类有限静态审计

[物理账](../../inventory/m08-device/files-001.md#L28-L29) · [原队列](../../plans/m08-device/queue-001.md#L19) · [组内签名框](checklist-001.md#h16-swdc-lifecycle-review) · [M08 权威账](index.md#h16-swdc-lifecycle-local) · [动态入口](../../reviews/m01-av/index.md#m08-h16-swdc-lifecycle-next)

范围：[`d3dswapchainwithswdc.cpp`][cpp]（H16a:1–217）、[`d3dswapchainwithswdc.h`][header]（H16b:1–73）。`CD3DSwapChainWithSwDC` 整类只有五个普通显式定义，三个生命周期定义本次核全，另外两个只回链。以函数名行作为键，完整体范围包括独立的返回类型行。

| 新增键／签名 | 完整定义／声明 | 静态合同 |
|---|---|---|
| H16a:32 `CD3DSwapChainWithSwDC::CD3DSwapChainWithSwDC(HDC, UINT, IDirect3DSwapChain9 *)` | a:32–45／b:49–53 | 把派生对象尾部（`sizeof(*this)` 之后）的面指针存储、计数及原生链传给基类；基类清槽、持有链引用并尝试获取 Ex 引用。构造保存工厂交来的兼容 HDC，位图与像素指针置空；不建 DIB，也不在构造中写 `m_stride`／`m_cbBuffer`。 |
| H16a:82 `HRESULT CD3DSwapChainWithSwDC::Init(CD3DResourceManager *)` | a:81–140／b:60–62 | 先完成基类初始化；使用第 0 个包装面的描述，至少一面及 A8R8G8B8／X8R8G8B8 为断言。用面宽、负面高、1 plane、32bpp、`BI_RGB` 建 top-down DIB（`DIB_RGB_COLORS`，无映射节）；位图句柄入 `m_hbmpCopiedBackBuffer`，像素地址经出参入 `m_pBuffer`。随后以转换后的像素格式计算 DWORD 对齐 stride 和所需字节数，最后 `SelectObject` 把位图选入成员 DC；不保存旧选入对象。 |
| H16a:58 `CD3DSwapChainWithSwDC::~CD3DSwapChainWithSwDC()` | a:58–69／b:56 | 按非空检查先 `DeleteDC`，再 `DeleteObject`，不检查删除返回值，也不单独释放 DIB 像素指针。之后基类析构处理仍持有的链与面引用；应用层借还不转移成员 HDC 所有权。 |

### 失败分界与所有权（直接边不计）

- H15a:72–95、104–119：非空呈现上下文先建兼容 DC；建 DC 失败不构造，包装分配失败由工厂删除 DC，成功分配后由软件包装体持有。工厂在虚调 `Init` 前给包装加引用；初始化失败释放该引用并清外层出参，不能据此认定对象已同步销毁。[H15 创建与回滚](methods-h15-swapchain-create.md)和[管理器回收](methods-h15-swapchain-release.md)只作接缝。
- H16a:89–139：基类失败不进入 DIB 阶段；`CreateDIBSection` 返回空时，`IFCW32_CHECKOOH(GR_GDIOBJECTS, …)` 走 Win32 HRESULT，必要时进行句柄配额重释；stride／大小计算失败直接传回失败 HRESULT；`SelectObject` 由普通 `IFCW32` 检查（不走配额重释）。各失败均跳到仅返回 HRESULT 的 `Cleanup`，不在 `Init` 内撤销成员；建成的位图和已接管的 DC 留给析构，基类已登记的资源按 H15 回收路径处理。宏边：`instrumentationapi.h:597–611,638–655,737–742,843`。
- [既审软件 DC 借还](checklist-001.md#h16-dc-pilot)：H16a `{155,201}`（完整定义起于 154、200），H16b `{37–41,43–46}` 仅配对声明。`GetDC` 成功借出该成员 HDC，`ReleaseDC` 不销毁它；底层读回、呈现和重置不展开。

### 去重与待证

H16a 已定位定义键 `{32,58,82,155,201}`：既审 2＋本次 3＝5；H16b 只有配对声明、友元工厂声明及字段，无自有定义，新增 0。普通显式余键 `∅`；继承方法、编译指示、聚合头、SAL／诊断宏和外部调用不作 H16 方法计数。局部 known／原生静态 Reviewed 各 2 → 5，不替代正式分母。

C7 各生产配置的选路、x86/x64 原生槽与托管绑定，兼容 DC／DIB 实际身份，失败 HRESULT、析构时机与 GDI 删除结果，以及候选等价仍待证。H16 `PendingExpansion`、映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；四格 `NotRun`，`Stage3=GlobalLocked`，正式门不动。仅静态生命周期与兼容合同，不分析漏洞或利用。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dswapchainwithswdc.cpp
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dswapchainwithswdc.h
