# H15／R／C7：普通交换链创建、初始化与部分失败回滚

[物理账](../../inventory/m08-device/files-001.md#L26-L27) · [原队列](../../plans/m08-device/queue-001.md#L18) · [H15 签名框](checklist-001.md#h15-swapchain-create-review) · [M08 权威账](index.md#h15-swapchain-create-local)

边界：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/` 下 H15a `d3dswapchain.cpp`、H15b `d3dswapchain.h`。五个显式定义；工厂包含共享软件分支，仅记选路及 HDC 移交接缝，不展开 H16。回滚路径上的通用释放、池管理和表面工厂仅作边证，不计；[既审普通 DC 三项](checklist-001.md#h15-dc-pilot)只回链，不重计。不审呈现或重置。

## 五个独立签名（原生静态 Reviewed）

| 键／签名 | 完整体／配对声明 | 本地合同 |
|---|---|---|
| H15a:42 `HRESULT CD3DSwapChain::Create(CD3DResourceManager *, IDirect3DSwapChain9 *, UINT, CMILDeviceContext const *, CD3DSwapChain **)` | a:41–119／b:52–58 | 先清出参；计数为 0 时查询原生呈现参数，查询失败不分配。空上下文构造普通链；非空上下文先建兼容 DC，分配失败时工厂删除该 DC，分配成功后交软件包装体持有。空分配映射 `E_OUTOFMEMORY`；非空包装先写出参并加一引用，再虚调用 `Init`。因此“成功发布”指返回边界，非函数中途才首次写出参。失败时释放包装引用并清空出参，返回失败 HRESULT。 |
| H15a:132 `void * __cdecl CD3DSwapChain::operator new(size_t, size_t)` | a:131–158／b:46–47 | 在对象尾部为面指针数组留空间；先乘指针大小再比较 `cbExtraData > cBackBuffers`，总和另检 `cb >= cbExtraData`。不满足检查则返回空，否则用 `ProcessHeap` 分配；这些是源码检查，不当作已证明跨位宽的完整算术合同。 |
| H15a:172 `CD3DSwapChain::CD3DSwapChain(IDirect3DSwapChain9 *, UINT, CD3DSurface ** const)` | a:172–193／b:92–96 | 固定保存计数；普通分支用紧随对象的尾数组，子类可提供存储。将全部槽清零，持有原生链的一份引用；Ex 槽初始为空，尝试 `QueryInterface`，忽略其 HRESULT，成功取得的 Ex 引用独立归还。 |
| H15a:204 `CD3DSwapChain::~CD3DSwapChain()` | a:204–213／b:97 | 按槽释放仍非空的包装面，再释放仍非空的原生链和 Ex；这里是兜底析构，不能据此认定工厂失败时同步执行，或与管理器回调重复释放。 |
| H15a:223 `HRESULT CD3DSwapChain::Init(CD3DResourceManager *)` | a:222–259／b:100–102 | 以大小 0 注册基类，再按索引取 MONO 后备面并包装进相应槽。原生取面失败直接跳清理，未调用当前槽的包装工厂；取面成功后，`MIL_THR` 记录包装 HRESULT，先释放该轮临时原生面引用，再按失败退出。此前成功的槽保留给外层回收，不在本体循环中撤销。 |

## 失败状态、引用归还与直接边（不计）

- **分配前或分配失败：** 原生计数查询失败传播；空分配 `E_OUTOFMEMORY`；普通链均未接管原生链引用，出参保持空。普通调用所持的原生链引用仍由调用方归还。
- **注册后部分失败：** `d3dsurface.cpp:29–89,98–138` 的包装工厂先清槽，成功包装持有独立原生面引用，失败释放包装体并清槽；`GetDesc` 失败在注册表面之前。取面失败的 HRESULT 走 `IFC`，不执行当前轮临时引用释放；源码依赖原生 `GetBackBuffer` 失败不转交有效引用，不能宣称独立清理失败时非空的输出。此前槽的包装引用与当轮临时原生引用是两笔账。`UtilMisc.h:67,71` 区分释放并清空与仅对非空释放；`instrumentationapi.h:33–45,707,897` 对应记值、失败跳转及空指针 HRESULT。
- **失败返回与延迟回收：** `d3dresource.cpp:75–93` 注册时置有效并保存管理器；`core/common/ResourcePool.cpp:43–74` 的最后一次外部 `Release` 通知管理器，`d3dresource.cpp:484–523` 入延迟回收链。回收时 a:303–322 接缝清掉链／Ex 与已填面槽；管理器随后解除登记并删除包装体（`d3dresource.cpp:743–782,792–853`），空槽不会再释放。H15 工厂返回失败且出参为空，不意味着面和链已同步销毁；表面自身的最终释放也可能由管理器延后。a:304、b:45、b:48 已由[同一释放生命周期包](methods-h15-swapchain-release.md)逐签结转，在此不重计。
- **原生调用接缝：** `d3ddevice.cpp:1797–1825` 传计数 0／空上下文、独立归还原生链并经 `HandleDIE` 返回；`2033–2078` 在 HAL、非扩展设备或非指定 32bpp 格式时清上下文，传请求计数并独立归还原生链；其上层设备错误映射不等于 H15 工厂 HRESULT。只记录静态调用点，不推出生产选路或绑定。

## 待证（不关门）

按 C7 在各生产配置核对普通分支选择、计数来源与分配合同、原生取面失败的出参责任、成功时链／Ex／面引用身份、首槽及中途失败时的 HRESULT／出参／延迟回收顺序；x86/x64 原生槽、托管实际绑定与候选等价未确认。没有运行观测、不作漏洞或缺实现结论。局部新增 H15a 五键；H15 仍 `PendingExpansion`、映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；四格 `NotRun`，`Stage3=GlobalLocked`，正式门不动。
