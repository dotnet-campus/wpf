# H46／R／C7：窗口调整尺寸、交换链换代与失败清理

<a id="h46-resize-review"></a>

[原队列](../../plans/m08-device/queue-001.md#L46) · [物理归属 H46a/b](../../inventory/m08-device/files-002.md#L17-L18) · [签名框](checklist-002.md#h46-resize-review) · [权威账](index.md#h46-resize-local) · [动态索引](../../reviews/m01-av/index.md#m08-h46-resize-next)

## 唯一职责和定义边界

- H46a:211 `STDMETHODIMP CHwHWNDRenderTarget::Resize(UINT, UINT)`：[完整定义 a:210–231][resize]，hwhwndrt.h:90–93 仅声明。进入设备作用域，先调用 `DbgSetInvalidContents`（`hwdisplayrt.h:210,218` 的诊断实现写 `FALSE`，另一支为空），再以原尺寸调用助手一次，传播其 HRESULT。此诊断标记不是清像素、清脏区或运行中呈现成功的证明。
- H46a:247 `HRESULT CHwHWNDRenderTarget::UpdateFlippingChain(UINT, UINT)`：[完整定义 a:246–355][update]，hwhwndrt.h:105 为私有声明。断言设备存在；替换附加交换链，不重建设备；无同尺寸短路或旧链回滚。H46 本地无重试；设备内部重试只回链 H02。

## 换代顺序与出口

所有出口共同前序（a:254–281）：归还旧目标面引用并置空，按条件归还中间 MSAA 面，再归还旧链引用并置空。仅当中间面存在且新面积严格小于旧面积整数除以四才丢弃；等于阈值保留。源码先乘 `UINT`／描述字段再赋给 `ULONGLONG`，不是先扩宽运算；零尺寸也经过该判据，并非无条件释放中间面。`ReleaseInterface` 是归还引用并清槽（`UtilMisc.h:67`），不保证驱动对象已同步销毁。

| 路径 | 尺寸、资源与清理结果 |
| --- | --- |
| 任一维为零（a:287–290） | 直接禁用渲染并返回 `S_OK`；不改呈现参数、已存尺寸或边界，不清脏区、不改显示失效缓存；目标面和链已清槽。`Init` 的 `0,0` 走此支，之后才调用 `CBaseRenderTarget::Init`（a:78–91），所以这次零尺寸交接不要求脏区已初始化。 |
| 附加链创建失败（a:297–308,332–347） | 请求尺寸先写入成员呈现参数，参数地址直接传给设备层，不恢复旧参数或保证它未被下层改写。按 H02 出参合同，链未交付，目标面为空；尺寸字段、边界与脏区未因后续步骤改变。 |
| 第零个后备缓冲取得失败（a:314–322,332–347） | 已按请求写入 `(0,0,width,height)` 边界及尺寸；链引用已交付并留在成员，目标面仍为空（H15 失败不写出参）；不清脏区，也不释放新链或恢复旧资源。 |
| 清脏区失败（a:330,353–355） | 链和新增的后备面引用都保留，参数、边界及尺寸不回滚。`IFC` 直接跳最终 `Cleanup`，**保留入场时的渲染开关与显示失效缓存**，返回清区错误；不是下述公共失败分支。基类两次清区域若第二次失败，第一次效果已生效，三个脏区标志只在两次都成功后才清零。 |
| 成功（a:314–355） | 持有新链及第零个后备面独立引用，清空脏区后才启用渲染；不复位显示失效缓存。旧内容不复制到新面，尺寸字段来自请求值，非重新查询后备面描述。 |

前两种失败都用 `IFCSUB1` 到 `SubCleanup1`，禁用渲染，仅遇 `WGXERR_DISPLAYSTATEINVALID` 才更新缓存，保留原失败 HRESULT。`IFC`、`IFCSUB1` 与 `IFGOTO` 的跳转对照 `instrumentationapi.h:507–516,707,948–951`；最终 `Cleanup` 仅返回，没有附加清理。残留的新引用在后续重设时按共同前序归还，或按 H42 目标／表面基类析构路径收尾，并非原子换代。

## 复用既证及候选边界

- [H02 B27](checklist-001.md#h02-b27) 解释可写参数、创建出参与局部原生引用归还；[H15 包装回滚](methods-h15-swapchain-create.md)、[H15 GetBackBuffer](checklist-001.md#h15-dc-pilot) 与[资源释放](methods-h15-swapchain-release.md)分别解释未发布包装、取面加引用与可能延后的最终回收。工厂失败的内部清理不能套到已发布的链上。
- [H42 清脏区及开关判定](checklist-002.md#h42-invalidation-review)只回链；基类两次清区见 `BaseRT.cpp:293–308`。[H42 生命周期](methods-h42-display-target-create.md)给出初始化和析构的接缝；[已审 Present](checklist-002.md#h42-present-caller)在禁用时读取缓存（`hwdisplayrt.cpp:377–381`），不等于一律回传 Resize 的失败。`desktophwndrt.cpp:241–312` 的 `ResizeSubRT` 先试硬件；普通失败才进入软件处理，显示状态失效不走该分支。这是调用方选路，不是 H46 内部回退。
- [候选 Resize][candidate]也先换代，再按非零尺寸建链、设边界、取第零面；但额外结束层并检查初始化错误，面积乘法先扩宽（同文件 4496–4510），已返回的失败走统一清槽而非保留新链，`ClearInvalidatedRectsCore`（3998–4002）没有 HRESULT，与原生可失败的清区不同。[候选 ABI 层][abi]按策略和后端分支调用，不证明 C7 生产实际走硬件路径。待证：生产选路、有效配置、x86/x64 原生槽与托管绑定，以及失败后成员与引用的实际消费者。不给出候选等价、缺实现或运行结果。

## 有限结转范围

仅 H46a `{211,247}` 两个完整本地定义，H46b 0；H42、H15、H02、上下游调用、声明、宏和候选均不重计。普通显式未审余键 H46a `{45,69,142,159,179,192}`（构造、初始化、位置、呈现属性、呈现、滚动包装）；头文件支持与条件绑定仍待证。组仍 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。唯一后继见[动态索引登记](../../reviews/m01-av/index.md#m08-h46-init-next)。

[resize]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwhwndrt.cpp#L210-L231
[update]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwhwndrt.cpp#L246-L355
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L4004-L4092
[abi]: ../../../Code/WpfGfxShape/Abi/HardwareRenderTargetExports.cs#L38-L82
