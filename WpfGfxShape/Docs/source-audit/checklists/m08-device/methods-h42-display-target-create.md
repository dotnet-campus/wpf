# H42／R／C7：窗口显示目标创建、初始化与失败清理

[物理账](../../inventory/m08-device/files-001.md#L67-L68) · [原队列](../../plans/m08-device/queue-001.md#L42) · [签名框](checklist-002.md#h42-display-target-create-review) · [权威账](index.md#h42-display-target-create-local) · [动态入口](../../reviews/m01-av/index.md#m08-h42-display-target-next)

H42a＝[`hwdisplayrt.cpp`][cpp]，H42b＝[`hwdisplayrt.h`][header]。本批以 `CHwDisplayRenderTarget` 工厂为入口，沿实际虚调用确认窗口子类初始化，再沿失败出口确认目标、设备和管理器各自的归还责任。定义键取函数名行；定义范围含独立返回类型行。H46 及其他外组只取直接边，不迁账。

| 新增键／签名 | 完整定义／配对声明 | 静态合同 |
|---|---|---|
| H42a:41 `HRESULT CHwDisplayRenderTarget::Create(HWND, MilWindowLayerType::Enum, CDisplay const *, D3DDEVTYPE, MilRTInitialization::Flags, CHwDisplayRenderTarget **)` | a:40–140／b:38–45 | 断言 HWND 不是运行时校验；先清目标出参，取得管理器租期，再取设备引用、呈现参数与组内适配器序号。按后备缓冲格式检查主测试结果；仅非 `PresentUsingHal` 才检查借用的 GetDC 结果，失败映射为 `WGXERR_NO_HARDWARE_DEVICE`（已测是断言）。以显示 ID 和层类型构造 `CHwHWNDRenderTarget`，判分配失败；成功先 `AddRef`，再虚调 `Init`。 |
| H42a:184 `CHwDisplayRenderTarget::CHwDisplayRenderTarget(CD3DDeviceLevel1 *, D3DPRESENT_PARAMETERS const &, UINT, DisplayId)` | a:184–219／b:49–54 | 复制呈现参数与序号，把设备、转换后的像素格式、原 D3D 格式和显示 ID 交给表面基类；交换链置空，呈现标志为 0，暂启用渲染，显示状态为 `S_OK`。标记内容无效；步进分支设非引用计数的自指父目标；有媒体控制时增加硬件目标计数。不创建链。 |
| H42a:153 `HRESULT CHwDisplayRenderTarget::Init(HWND, CDisplay const *, D3DDEVTYPE, MilRTInitialization::Flags)` | a:152–174／b:58–63 | 断言 HWND，向 `m_MILDC` 写入 HWND 和标志，设置是否禁用脏矩形；步进分支中未设 `PresentRetainContents` 才启用呈现清屏。此实现不用 `pDisplay`／`type`，不借 HDC、不建交换链，返回 `S_OK`。 |
| H42a:228 `CHwDisplayRenderTarget::~CHwDisplayRenderTarget()` | a:228–247／b:56 | 释放并清空成员交换链；步进分支清掉自指父目标，让表面基类不把它当持有引用处理；有媒体控制时减计数。表面和设备引用由后续基类析构处理，不由显示目标重复释放。 |

### 成功交付与失败责任

- **窗口交接：** H46 `hwhwndrt.cpp:45–55,68–129` 的构造转交上述参数并保存层类型；派生 `Init` 先调显示目标 `Init`，再 `UpdateFlippingChain(0,0)`，最后调 `CBaseRenderTarget::Init`，后续按需查询 10 位显示模式、检查线性呈现能力并设置 `D3DPRESENT_LINEAR_CONTENT`。窗口初始化时零尺寸分支在释放旧面／链后禁用渲染，跳过新建链与尺寸写入（H46a:254–291,353–355）；基类尺寸和边界从零起步（`BaseRT.cpp:55–65`）。因此工厂成功交付的是持有一个引用、已初始化但须 `Resize` 才可渲染的窗口目标，不等于有可呈现的链。不审 H46 非零尺寸或重置路径。
- **分配前与分配失败：** 设备取得／主格式检查失败沿原 HRESULT 退出，非 HAL 的 GetDC 失败用上述归一结果，三者不构造目标。`IFCOOM` 处理空分配结果；出参保持空。管理器和设备取得边回链 [H03](checklist-001.md#h03-device-acquisition)，格式和借用槽回链 [H02 B04](checklist-001.md#h02-b04)，不展开探测和归还实现。
- **初始化后退出：** `BaseRT.cpp:107–175` 的区域对象与缓冲设置可在部分完成后失败；后续显示模式查询失败沿调用结果退出，不支持线性转换返回 `WGXERR_DISPLAYFORMATNOTSUPPORTED`。H46 的 `Cleanup` 只返回 HRESULT，错误由工厂接收。H42a:132–139 失败时释放目标引用并清出参；成功保留目标引用；两路都归还工厂临时设备引用（若有），最后归还管理器租期，不用清理结果替换主 HRESULT。`desktoprt.cpp:338–367` 只证调用方在未禁止软件且硬件槽为空时可尝试软件目标，不是工厂内回退。
- **析构链：** `milcom.h:53–57` 转发引用操作，`milcom.cpp:20–60` 从零建计数、释放至零执行 `delete this`；工厂失败归还自己的引用，不据此推出底层设备同步销毁。`hwsurfrt.cpp:39–72,86–106` 表面基类持有独立设备引用，析构在设备作用域释放已持有的面，离开作用域再归还设备；调用侧线程保护是该析构的前提。`BaseRT.cpp:76–82` 删除区域并释放缓冲；`mildc.cpp:47,58–69` 只证上下文析构空体、初始化保存句柄和标志，不拥有窗口或在此借还 HDC。归还宏见 `UtilMisc.h:67–71`；宏、基类、外部 API 和后端资源不增 H42 键。

### 已审回链、未审差集与待证

- [既审 Present 两键](checklist-002.md#h42-present-caller) H42a `{360,537}`（完整定义起于 a:359、536）只回链，不重审、不重计。独立新增仅 H42a `{41,153,184,228}`，头文件配对声明新增 0；局部 known／原生静态 Reviewed 各 2 → 6。
- 可定位的普通类成员余键：H42a `{258,277,306,334,513,589,1079,1112,1149,1188,1222,1250,1284,1314}`，H42b `{156}`。其余 a:26 为自由函数；a:614、997 属步进条件定义，b:209–210／217–219 为条件内联分支；b:211 的 DBG 声明在 `WpfGfx` 同名搜索仅命中声明与另一分支空体，不判缺实现。b:146–150 纯虚声明、b:71 COM 宏及 b:18 诊断声明仅定位，不当独立键。初始化／析构中触及的诊断调用及条件不单独计数。
- 唯一后继可按同一失效职责领取 H42a:513、589 和 H42b:156（矩形失效、清空与可用性判定），本批只定位，不审其合同；其他余项不登记为并行任务。C7 生产选路、DBG／步进配置、x86/x64 原生及托管绑定、失败 HRESULT／持有引用与实际回收时机、候选等价均待证。H42 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.h
