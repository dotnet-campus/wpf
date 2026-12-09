# H46／R／C7：HWND 派生目标构造、初始化与整类有限收尾

[队列](../../plans/m08-device/queue-001.md#L46) · [物理账](../../inventory/m08-device/files-002.md#L17-L18) · [逐键签名框](checklist-002.md#h46-hwnd-handoff-review) · [权威账](index.md#h46-hwnd-handoff-local) · [动态入口](../../reviews/m01-av/index.md#m08-h46-init-next)

H46a＝[`hwhwndrt.cpp`][cpp]，H46b＝[`hwhwndrt.h`][header]。接续派生构造与 Init，同轮静态收尾本类四个普通薄入口。H42 工厂／析构、基类及设备上下文只取直接交接，不迁账。

| 归属与签名 | 完整定义／声明 | 本地合同 |
|---|---|---|
| H46a:45 `CHwHWNDRenderTarget::CHwHWNDRenderTarget(CD3DDeviceLevel1 *, D3DPRESENT_PARAMETERS const &, UINT, DisplayId, MilWindowLayerType::Enum)` | a:45–55／b:60–66 | 先把设备、呈现参数、适配器组内序号和显示 ID 交给显示目标基类，再初始化只读层类型，派生构造体为空；本层不创建设备、交换链或引用。层类型在这对文件内仅见初始化与成员声明。 |
| H46a:69 `HRESULT CHwHWNDRenderTarget::Init(HWND, CDisplay const *, D3DDEVTYPE, MilRTInitialization::Flags)` | a:68–129／b:97–102 | 先调显示目标 `Init` 设置 MILDC 和呈现设置，再调既审 `UpdateFlippingChain(0, 0)`，随后才调 `CBaseRenderTarget::Init`。任一步失败即返回相应 HRESULT；派生层 `Cleanup` 不另做归还。 |
| H46a:142 `void CHwHWNDRenderTarget::SetPosition(POINT)` | a:141–145／b:73 | 将原点交给 MILDC，`MILDC.h:72–75` 只更新保存的 `m_ptWindowOrigin`，当下不移动窗口、不呈现。 |
| H46a:159 `void CHwHWNDRenderTarget::UpdatePresentProperties(MilTransparency::Flags, BYTE, COLORREF)` | a:158–166／b:75–79 | 原样转交透明度标志、常量 alpha、色键，显示指针固定为 `NULL`；`mildc.cpp:229–293` 对此调用不查显示位深，逐像素 alpha 仍依赖目标的 `NeedDestinationAlpha`。此边只更新以后呈现使用的属性，不执行呈现。 |
| H46a:179 `STDMETHODIMP CHwHWNDRenderTarget::Present(const RECT *)` | a:178–189／b:81–83 | 原矩形指针直接交给 H42 `Present` 并传播其 HRESULT，派生包装无额外校验、路由或清理。H42 两个既有 Present 键不重计。 |
| H46a:192 `STDMETHODIMP CHwHWNDRenderTarget::ScrollBlt(const RECT *, const RECT *)` | a:191–198／b:85–88 | 不读写两矩形、不复制内容，固定返回 `E_NOTIMPL`。这是此原生入口的静态结果，不作候选 `NotImplemented` 结转。 |

**零尺寸、格式与所有权。** 既审换代路径（a:254–291,353–355）先处理旧引用再禁用渲染，零尺寸分支不写后备缓冲尺寸或边界，不建链；构造时基目标尺寸和边界已经为零。成功交付的对象须再 `Resize` 才可用。仅当后备格式为 `D3DFMT_A2R10G10B10` 时查询所选适配器的显示模式；查询失败传播，显示也为 10 位时只记诊断，否则须设备支持线性到 sRGB 呈现，不支持返回 `WGXERR_DISPLAYFORMATNOTSUPPORTED`，支持才并入 `D3DPRESENT_LINEAR_CONTENT`。即使已执行 `CBaseRenderTarget::Init`，之后的格式失败仍回到 H42 工厂的清理边。

[H42 工厂及析构证据](methods-h42-display-target-create.md)（`hwdisplayrt.cpp:106–140,228–247`）：友元工厂构造后先 `AddRef` 再虚调 Init；成功保留出参引用，失败释放并清出参；两路均归还工厂临时设备引用与管理器租期。H46 无显式析构或自有工厂，隐式析构沿基类归还链、面和独立设备引用；不据此保证底层设备同步销毁。b:49–56 是友元声明，b:58 是类级分配宏：`MemUtils.h:221–227` 的标量 `new/delete` 连接进程堆 `WPFAlloc/WPFFree`，数组及 placement 形式不属于本工厂路径；计量声明／定义（b:26、a:32）、前向声明、包含、宏展开及隐式成员不计普通方法键。

**对账与边界。** a 读至 357，b 读至 112。普通显式定义 H46a `{45,69,142,159,179,192,211,247}`、H46b `∅`，与累计签名框差集为空；[既审 Resize／换代两键](methods-h46-resize.md#h46-resize-review)只回链。净增六键，局部 known／原生静态 Reviewed 各 **2 → 8**（a 8、b 0）；物理账、`Confirmed`／`NotImplemented` 净增 0。该整类收尾只针对普通显式定义，C7 生产选路、有效配置、x86/x64 原生与托管绑定、失败结果消费及候选等价仍待证。组仍 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组／三子门、R、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

下一独立构件仅见[动态登记](../../reviews/m01-av/index.md#m08-h47-startup-next)，本批不审其合同。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwhwndrt.cpp
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwhwndrt.h
