# M02-S2-Q24：HWND 渲染目标证据账

[签名/支持](../../checklists/m02-composition/methods-q24.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/D/Q24。静态交付，不作为运行或复刻结论。

<a id="q24-b01"></a>
## B01 · 窗口目标构造（独占）

**F043:M001**（42–61）：原工厂 `generated_resource_factory.cpp:160–161` 传入 composition；构造器将 DPI 委托绑定到明确的 `CMILCOMBase` IUnknown 子对象。初始无 HWND、窗口矩形为空、透明类型为 opaque、清色 alpha=1、需全绘、不待 present、允许渲染、透明属性 dirty、cookie=0；未显式初始化字段依赖 F044 清零分配，目标指针为空为断言。窗口消息注册结果被保存，没有本地 HRESULT 分支或失败回滚。此处不创建渲染设备。

候选 `GeneratedVisualTargetResources.cs:222–237` 构造只传资源类型并令渲染 enabled，默认零 cookie/窗口/目标；`GeneratedProtocol.cs:640–666,737–742` 将表创建与后续目标注册分开。该范围未定位原构造的消息注册、DPI COM 委托、透明初态与清零堆合同。待验收：首个 enable/cookie=0、消息注册异常结果、初始透明/渲染状态及同一 COM 身份的生命周期，四格未运行。

<a id="q24-b02"></a>
## B02 · HWND 创建命令（独占）

**F043:M008**（398–419）：先复制清色、转换 HWND、更新 DPI 比例及 awareness context，再计算目标标志；计算失败返回 HRESULT，但已写字段在本体不回滚，请求标志只在成功时提交。`composition.cpp:1814–1837` 先确认目标对象，创建命令成功后才尝试登记管理器；本体不立即创建设备（底层新建见 B09）。候选 `GeneratedVisualTargetResources.cs:252–270` 校验类型与 92 字节包，SoftwareOnly/Null 返回 NotImplemented HRESULT，硬件路径先调用 Create，失败直接返回，成功才换指针、窗口/尺寸/标志和颜色，再释放旧目标；`GeneratedProtocol.cs:737–742` 成功后登记。候选此路径不消费 DPI 字段，不能把候选 HRESULT 当全模块缺实现判定。待验收：合法包不同 DPI/context、软件请求及创建失败时，分别核首次设备申请时点、字段提交、旧引用与管理器成员；双架构句柄转换留待证。

<a id="q24-b03"></a>
## B03 · layered 与 DPI 命令

- **F043:M009**（422–428）忽略两个参数，返回 S_OK，不改 layered 状态；`generated_process_message.inl:1583` 起的分派仍有 DEBUG 包长和目标查找前提，不能把方法无操作等同于任意包成功。
- **F043:M010**（431–438）只按命令 X/Y 写 DPI 比例并返 S_OK，不更新 awareness context、不直接重建设备；`DpiProvider.cpp:25–49` 将比例保存，读取时零尺度会失败。原分派 `generated_process_message.inl:1798–1826` 查目标，DEBUG 核长度。

候选 `WpfGfxShape/Code` 两命令名搜索只命中 `GeneratedProtocol.cs:66,73` 枚举；其协议 switch（403 起）与 `GeneratedVisualTargetResources.cs:237–247` 未见两者专门路由。该边界只说明当前所读路由未定位，不判全工程缺实现。未来用合法目标/包与缺目标分别核入站结果，确认 suppress 成功无副作用、DPI 比例变化而 context 保留，以及候选实际入口是否另有适配。

<a id="q24-b04"></a>
## B04 · 窗口矩形计算（独占）

**F043:M011**（451–503）：在 HWND DPI scope 内取 client rect 并分别把两角转换到屏幕坐标；三次 Win32 调用均成功才更新状态，按横向大小重排 RTL 左右边，纵向沿输入顺序。任一失败保留旧矩形、记录跟踪并归为 WGXERR_GENERIC_IGNORE；`hwndtarget.cpp:916–941` 在子窗口刷新位置时先走本方法，成功后方可 SetPosition。候选 `GeneratedVisualTargetResources.cs:272–304` 从包读取位置差、钳制宽高，只在指定分支调整尺寸；未定位该消费层的 DPI scope、屏幕矩形及 RTL 对应。待验收：LTR/RTL、负屏幕坐标、跨 DPI 和失效 HWND 分别核矩形、错误归一化和 SetPosition 次序，继续追实际窗口适配边。

<a id="q24-b05"></a>
## B05 · 更新窗口设置（独占）

**F043:M012**（511–652）：先拒绝越界层类型/未知透明位；子窗口强制 enabled，非子窗口 disable 写 cookie，enable 只有匹配才继续（过期命令 S_OK 无后续修改）。非子窗口或应用管理层子窗口更新透明、alpha、色键和矩形；非分层强制 opaque，系统层屏蔽逐像素 alpha，层变化先释放目标和绘图上下文并置 dirty。之后更新 child/RTL/GDI 属性并重算 flags，失败不回滚前面的变化。

候选 `GeneratedVisualTargetResources.cs:272–304` 有包长、类型、层/掩码及 cookie 门，计算钳制尺寸，有 HWND 且非零尺寸发生变化时 Resize；失败可保留先提交的 enabled/cookie，成功更新尺寸并通知。此方法不保存透明参数、RTL/GDI 及屏幕位置，不把 resize 等同于原层切换重建。待验收：过期 enable、子/非子和三种层、alpha/色键单变及重算/resize 失败的状态、引用释放与可见结果。

<a id="q24-b06"></a>
## B06 · 清色与标志命令

- **F043:M013**（660–681）先复制颜色并标记全绘；alpha < 1 且原先没有目标 alpha 时，通过 SetNewUCETargetFlags 增位，失败不回滚已写颜色及全绘位。候选 `GeneratedVisualTargetResources.cs:249` 要求 24 字节，存色并 NotifyChanged；此入口没有 alpha 条件下的标志重算。待核 alpha 边界、状态及目标换代。
- **F043:M014**（689–713）拒绝允许掩码外的位（E_INVALIDARG），合法包只替换类型/参考光栅/RGB 光栅/禁 dirty rect 位，保留原其他位并交给重算辅助层。候选同文件 :251 对 12 字节及允许掩码作检查，成功直接写 `Flags = flags` 后通知；不保留旧标志中非允许位，也未调用底层重算。待以旧目标含 destination alpha 位的合法更新核保留位、HRESULT、失效和设备引用；不据此判全候选路径。

<a id="q24-b07"></a>
## B07 · 请求标志保留与重算入口

- **F043:M016**（764–779）相同请求直接成功，不重算；不同请求先执行有参重算，成功才更新存储的请求值，失败返其 HRESULT。调用边为 B06 的清色/设标志命令。
- **F043:M017**（788–795）无条件用已存请求重算并返回其 HRESULT，本入口不覆盖请求值；这允许外部渲染策略变化而客户端请求不变。两个入口自身不分配或锁定，具体设备释放归 B08。

候选 `GeneratedVisualTargetResources.cs:251,252–270` 的设标志和创建直接写单独 `Flags` 属性；该范围未定位区分请求与有效 flags 的双入口。待验收：相同请求、不同请求成功/失败与策略单变时，分别核重算调用、请求值、有效值、设备状态及通知时点。

<a id="q24-b08"></a>
## B08 · 有效目标标志重算（独占）

**F043:M018**（802–838）：从请求复制临时 flags；本地软件回退或 composition 强制软件时合入 SoftwareOnly，HardwareOnly 不冲突只是断言前提。持有 factory 引用，依据 HWND、窗口属性与层类型计算有效目标/呈现技术；失败退出不提交本地临时值；成功但有效值不变不释放，变化则写有效值并 ReleaseResources。所有正常 HRESULT 出口释放 factory，无本地锁。调用者包括创建与窗口设置；前者会在成功后提交请求值，后者可能已有窗口状态副作用。

候选 `GeneratedVisualTargetResources.cs:251–270,272–304` 在包层直接存 flags，创建拒绝软件/Null，窗口设置走尺寸更新；在 `WpfGfxShape/Code/WpfGfxShape` 未命中 ComputeRenderTargetTypeAndPresentTechnique、ForceSoftwareForProcess、PresentUsingGdi 的同名边，不把搜索阴性当缺实现。待核硬件限定、软件回退/进程强制、层和 GDI 变化与 factory 失败时的有效值、引用及后续创建模式。

<a id="q24-b09"></a>
## B09 · 延迟创建内部目标（独占）

**F043:M019**（846–907）：zombie 直接返回成功；其他先查 DWM，将 DisableDisplayClipping 随状态置/清并走 B07。仅无目标时记 begin、取得 factory、创建 desktop 目标；创建成功才记 end、置全绘和透明 dirty。已有或刚建成的目标均尝试更新窗口设置；该步骤失败不在本体回收目标。各 HRESULT 出口归还临时 factory，设备/错误处置留上层。

候选 `GeneratedVisualTargetResources.cs:252–270` 在接 Create 包时立即调用导出，不等 render；`HardwareRenderTargetExports.cs:39–44,83,126,173` 有后端与策略换代相关边，不能视为无候选软件机制，也非原 DWM 裁剪/分层重建一对一。待核 zombie、既有目标、DWM 状态变化及创建/位置更新失败，观察设备申请次数、保留旧引用、dirty 与事件配对。

<a id="q24-b10"></a>
## B10 · 下发位置与透明设置（独占）

**F043:M020**（916–961）：断言目标已存在；子窗口先刷新屏幕矩形，随后所有窗口调用 SetPosition。仅 transparency-dirty 时下发透明模式、alpha 和色键，成功后清 dirty 并置待 present；任一失败提前返回，已完成的位置更新不回滚，透明下发失败保留 dirty。B09 在确保目标后调用这一层，不增加引用或本地锁。候选 `GeneratedVisualTargetResources.cs:272–304` 按包与尺寸变化条件 Resize，未见相同的每次 SetPosition 或透明 dirty 下发；`HardwareRenderTargetExports.cs:46–73` 是硬/软尺寸变更边。待验收：只移动不缩放、子窗随父窗移动、透明单变及失败重试，核位置、dirty、待呈现和 HRESULT。

<a id="q24-b11"></a>
## B11 · 失效命令（独占）

**F043:M015**（721–756）：先解开 no-screen-access，不依赖矩形有效；仅宽高均正时把整数边界转浮点入队，返回 InvalidateInternal 的失败，解锁位不回滚。忽略额外 payload/长度参数，不从本体推定路由包校验。候选 `GeneratedVisualTargetResources.cs:244,250` 校验 24 字节后总是存矩形、加失效计数并通知，无正面积门或此处屏幕访问复位。待验收：空/倒置/正常矩形及队列失败时，分别核恢复渲染、是否累计失效、通知和重试边；呈现效果不由此批认定。

<a id="q24-b12"></a>
## B12 · 累积与下发失效区

- **F043:M021**（969–989）NULL 将失效提升至全区；全区标志已置则不再追加局部矩形。局部追加失败绕过置 has-invalid；旧状态不会被清空。本体没有设备调用或锁。
- **F043:M022**（996–1022）全区一次传 NULL，否则按入队顺序逐项下发；全部成功才重置列表及两个失效位并标记待 present。中途失败不回滚已下发前缀，也不清列表，因此重试可能重复下发前缀。目标寿命依赖调用方，未在本体 AddRef。

候选 `GeneratedVisualTargetResources.cs:244,250` 保存最近矩形和计数后通知；所读命令边没有类似的全区覆盖或带失败回退的逐矩形消费。未来核多个局部→全区、分配失败与第 N 项下发失败时的顺序、剩余状态、重复与待 present 位。

<a id="q24-b13"></a>
## B13 · Render（独占）

**F043:M003**（82–251）：先确保内部目标并取 drawing context，再以目标存在、enabled、可访问屏幕且非 zombie 为绘制门。无 swap-chain 内容保留时强制全绘；无根且需全绘时清背缓冲并标全区失效。有根时空目标边界不绘；仅非全绘、无目标失效区且非分层才允许滚动加速。非空边界依次 BeginFrame（含 DBG_ANALYSIS 坐标参数）、Render、EndFrame，随后提交局部 rendered regions 或全区。失败跳转可能绕过该显式 EndFrame，不推断 context 内部恢复。失效区按 B12 下发；不需要 present 时清 full-render。正常路径写输出，早期 HRESULT 失败跳过输出并清内部 needs-present，在 Cleanup 无条件经 HandleWindowErrors，故不能用最终 HRESULT 倒推已写输出。此方法不执行 swap-chain present。

候选 `GeneratedTargetRegistry.cs:23–42` 持快照引用，`GeneratedVisualTargetResources.cs:324–351` 先筛 enabled/非空目标/非零尺寸，临时持有目标与根，在硬件导出中转发 signalPresent，输出是实际 windowPresented 而非待呈现；非硬件且无根直接成功。该层未定位原失效区、retain-contents 与滚动门的逐一对应。待验收：无根、空边界、增量/全绘、BeginFrame 后失败及错误归一化，分别核清屏、失效区、输出哨兵与帧/引用收尾。

<a id="q24-b14"></a>
## B14 · Present（独占）

**F043:M004**（263–304）：无 pending 则不提交；有 pending 先清该位，再以目标、enabled、屏幕访问及非 zombie 为门。底层成功（含非负状态）才按全局测量位 PostMessage(WM_USER,123,456)，不检查 PostMessage 返回。门未过也会清 full-render；底层负 HRESULT 会先跳 Cleanup，不执行该行。所有出口经过 HandleWindowErrors，并允许 S_PRESENT_OCCLUDED 返回。目标由对象持有，本体无临时 AddRef。

候选 `GeneratedVisualTargetResources.cs:328–351` 在硬件绘制路径内进入呈现；`HardwareRenderTargetExports.cs:212–244` 分软/硬后端，`PerformanceInstrumentation.cs:16–19` 另需 signalPresent 且结果非负才发同类消息，`UceChannelExports.cs:101` 可传 false。待证：比较 pending 为空、门未过、遮挡和失败时的调用次数、状态、HRESULT 与窗口消息，区分实际提交与测量信号。

<a id="q24-b15"></a>
## B15 · 窗口错误处置（独占）

**F043:M023**（1034–1134）：负 HRESULT 时，如现有 HWND 已无效则改分类输入为 invalid-window。显存不足且非 HardwareOnly 时设软件回退、放资源、重绘，返回成功；HardwareOnly 保留原错误。重建或显示状态无效时释放并标屏幕拒绝，按错误类型及最近显示可用标志决定重绘，均返回 DISPLAYSTATEINVALID。屏幕拒绝设位后与重试/尺寸错误共走 invalidate 并吞掉错误；无效窗口设 zombie，随后与 generic-ignore、格式不支持、无硬件共走释放并返回成功；默认释放并保留原返回值。所有失败分类均标全绘、透明 dirty；S_PRESENT_OCCLUDED 单独积记全区失效，忽略其 HRESULT，不按失败释放。

候选 `Direct3D9Device.cs:35–45,1510–1547` 有遮挡/设备丢失状态与重建 HRESULT 边，`HardwareRenderTargetExports.cs:212–244` 返回绘制/呈现结果。已定位设备层近邻，不等于 HWND 层按错误转换、zombie/拒绝/重绘联动；该映射仍待证。未来按错误族核返回值、设备释放、回退、下一次帧门和窗口消息，尤其区分显示数量为零与未知时的重新失效。

<a id="q24-b16"></a>
## B16 · 屏幕拒绝与窗口失效

- **F043:M024**（1146–1213）本体只置 no-screen-access，注释的 XPDM/WDDM 与 WM_PAINT 不是本体操作；B15 决定是否发起重绘，B11 收失效命令时清该位。没有 HRESULT 或锁。
- **F044:M012**（89–95）非空 HWND 且 IsWindow 成功才请求整个客户区失效，不擦背景，不检查 InvalidateRect 返回；不保证检查到调用之间窗口仍存活。B15 与显示集变化调用它，不视为同步重绘。

候选 `WpfGfxShape/Code` 搜索 InvalidateRect、NoScreenAccess、DisplayDevicesAvailabilityChanged 只定位 GDI presenter 与表面损坏矩形入口；`GeneratedVisualTargetResources.cs:324–351` 渲染门无对应屏幕拒绝位。待验收：拒绝→失效→恢复顺序、无效 HWND、整区与不擦背景判据；局部候选搜索不等于缺实现。

<a id="q24-b17"></a>
## B17 · 显示可用性消息

**F043:M005**（320–329）：正显示数映射 wParam=1，否则为 0；先更新缓存，再 PostMessage(HWND, 注册消息, 缓存值, 0)，返回 BOOL；没有本地 HWND 校验，也不因发送失败回滚。缓存由 B15 消费，B18 忽略返回值，`rendertargetmanager.cpp:888` 另有发布入口；托管接收位置为原 `PresentationCore/System/Windows/InterOp/HwndTarget.cs:210–211,951`。候选 B16 搜索未定位该注册消息；B14 的 WM_USER 测量消息不是同一协议。待核零/正/负输入、发送失败及接收方未处理时的缓存与重绘行为。

<a id="q24-b18"></a>
## B18 · 显示集变化（独占）

**F043:M006**（350–371）：只对非空且有效 HWND 作处理。invalid 时释放目标/绘图上下文并请求整窗失效；只有 `(invalid || displayCount == 0)` 且数量变化才尝试 B17 消息，忽略投递结果；无条件返回 S_OK。数量不变不排除 invalid 导致重建，此方法不直接创建设备。候选 `HardwareRenderTargetExports.cs:39–44` 以策略代际驱动后端换代；B16/B17 的搜索范围未定位相同 HWND 显示集通知，不能由该换代替代。待证：零↔正数、同数但 invalid、已销毁窗口及发送失败的资源、失效与消息顺序。

<a id="q24-b19"></a>
## B19 · 显示交集与帧查询

- **F043:M007**（377–390）有目标即转发显示编号及输出矩形，否则写空矩形；不看 enabled/zombie。候选同名检索未命中显示交集入口；不可拿 B05 的宽高代替交集。
- **F043:M025**（1226–1245）仅 enabled、非 zombie 且有目标时转发 VBlank HRESULT，否则实际返回 WGXERR_NO_HARDWARE_DEVICE（注释不同）；候选 `Direct3D9SurfaceRenderTarget.cs:808–818` 以 display invalid 作门，守卫内调用 swap-chain 0。
- **F043:M027**（1268–1274）同样三门通过才转发帧号，其他无动作；候选同文件 :820–829 需关联显示且状态有效并使用设备守卫。
- **F043:M028**（1285–1305）同样三门通过则转发输出/失败，否则写零成功；候选同文件 :795–806 以 IsValid 分支，守卫内交设备，否则写零成功。

近邻设备层存在，但 `GeneratedVisualTargetResources.cs:324–351` 未定位同一 HWND 封装。待验收：拆开无目标、禁用、zombie、关联显示变化及下层失败，核输出、HRESULT、帧号和实际转发数；不从包装器推断显示驱动行为。

<a id="q24-b20"></a>
## B20 · 接口与资源类型查询

- **F043:M029**（1315–1332）有目标即 QI `IID_IRenderTargetInternal` 并传 HRESULT/输出，无目标写 NULL 并成功；资源引用来自 QI，不是裸借用。候选 `HardwareRenderTargetExports.cs:266` 只接收 UnknownId/TargetId；`BitmapRenderTargetExports.cs:133–140` 的 internal IID 边属于位图，不证明 HWND。
- **F044:M010**（45–54）匹配 IDpiProvider 则写经多继承调整的指针并成功，本体不 AddRef；未匹配返回 E_NOINTERFACE 且本体不写输出，不等同外层 QI。候选 `WpfGfxShape/Code/WpfGfxShape` 同名检索未定位 IDpiProvider；COM 身份待证。
- **F044:M011**（56–60）HWND 类型短路为真，其余递给基类；原从表 B05 使用该虚查询，候选 `GeneratedProtocol.cs:715–724` 类型重载精确比枚举，零句柄另有成功分支。

待逐个核无内部目标、各 IID 成败、引用/指针调整及基类类型匹配；不以托管枚举或不同目标的 native 表推定此 ABI。

<a id="q24-b21"></a>
## B21 · 析构与资源释放

- **F043:M002**（67–70）虚析构直接走 ReleaseResources，本体无条件、无返回值；不把基类析构重计。候选 `GeneratedVisualTargetResources.cs:354–361` 在最后引用时先摘目标指针，再卸根监听、清根并释放旧目标，不是同一基类链。
- **F043:M026**（1254–1258）先 ReleaseInterface 内部目标，再调用 `rendertarget.cpp:78` 的基类 drawing-context 清理；除析构外也由重算及错误路径调用，因此可能发生在 HWND 资源对象仍存活时。候选 `HardwareRenderTargetExports.cs:39–44` 的换代是内部 backend 清理，外层对象 final release 是另一边。

待按空/有效目标、重建和末次引用核指针清空、上下文/根的保留以及释放次序；未证明设备寿命一致。

<a id="q24-b22"></a>
## B22 · COM 转发

F044:43 实例化 `milcom.h:53–57`，`milcom.cpp:29–103` 提供下层合同：**F044:M007** 转发 InternalAddRef，返回原子递增结果；**M008** 转发 InternalRelease，原子递减归零删除，返回降后计数；**M009** 转发 InternalQueryInterface，空输出地址 E_INVALIDARG，有效地址按 IUnknown 或虚 HrFindInterface 分派，成功对返回接口 AddRef，失败清输出。DPI 委托身份连 B01/B20，宏实例不重计底层定义。

候选 `GeneratedVisualTargetResources.cs:328–361` 托管资源寿命与底层指针引用分开，`HardwareRenderTargetExports.cs:266` 是独立目标 ABI 的 IID 门，不能代证 HWND 资源的多继承 COM 身份。待验收：IUnknown/DPI 往返的身份、失败清输出、增加/减少引用与最后一次释放。

<a id="q24-b23"></a>
## B23 · 清零分配与归还

F044:32 实例化 `MemUtils.h:229–233`：**M001** 标量与 **M002** 数组各向 `WPFAllocClear` 传 ProcessHeap、本类计量及 cb，直接返回底层结果；**M003** 标量与 **M004** 数组各把地址交 `WPFFree` 同一堆，不另作判空或 HRESULT 转换。`generated_resource_factory.cpp:160–161` 为标量调用边；B01 依赖未显式初始化字段的清零，未从此推定数组调用或分配失败行为。候选 `GeneratedVisualTargetResources.cs:222–237` 的托管对象初始化与 `HardwareRenderTargetExports.cs` 的 ABI 目标分属不同对象。待核真实堆绑定、零填充、OOM 与匹配释放，不从托管默认值推定原生 ABI。

<a id="q24-b24"></a>
## B24 · 定位构造与配对删除

F044:32 实例化 `MemUtils.h:234–235`：**M005** 清零调用方提供的 cb 字节并返回同址，不另分配、无本地有效性校验；与 Q23 非清零模板不同。**M006** 忽略第二指针，将首指针交 `WPFFree(ProcessHeap, pv)`，并非空操作；不把配对删除的存在视为已发生构造失败或释放。原工厂 `generated_resource_factory.cpp:160–161` 是普通 new，不是定位调用。候选 `GeneratedVisualTargetResources.cs:222–237` 的托管初始化不接收调用方缓冲，与候选导出目标也不是同一对象。待证：实际调用、同址及清零范围、构造失败时选中的删除及堆归属。

<a id="q24-s01"></a>
## S01 · F043 编译与窗口诊断支持

`uce.vcxproj:77` 编入 `hwndtarget.cpp`；cpp:16–19 消费 PCH/SDK shellscalingapi，`precomp.hpp:87` 聚合 UCE 头，`MtDefine` 配对 F044:16，由 F044:32 分配宏使用。`InstrumentationConfig.h:67–89` 的默认及自定义 HRESULT 列表在 cpp:1228–1230 为 VBlank 排除 WGXERR_NO_HARDWARE_DEVICE；这是数据初始化，不是新方法或返回值过滤。`Shared/Tracing/wpf-etw.man:416` 和生成头 `native/wpf-etw.h:5843,5857` 提供创建 ETW，cpp:880–892 的失败可只有 begin。cpp:44、320–329 的窗口注册/发布由原托管 HwndTarget 接收，不与 cpp:280–290 的测量 WM_USER 混计。DBG_ANALYSIS 参数宏随 Render 定义记证据，不另加键。

分支适用性：ETW 取决于提供器启用，测量消息取决于仪表位，显示通知依赖 HWND/消息泵；候选 B14 仅映射测量消息，未据此认定其他跟踪或显示消息。正式待核双架构生效 PCH/SDK、计量和 HRESULT 仪表、失败时事件时序及跨线程接收。

<a id="q24-s02"></a>
## S02 · F044 布局与聚合支持

`hwndtarget.h:1–214` 非零方法头：显式内联 h:45–60,89–95，清零堆及 COM 转发位于 h:32,43，分别回连 B20/B16 与 B22–B24。其余成员声明配对 F043；h:25–29 的基类及 factory 友元不另计。h:163–211 是 HWND/目标引用、请求与有效标志、cookie/消息缓存、位域及动态矩形数组；生产/消费分别见 B01/B05、B08/B15/B17、B12。`uce.h:83–87` 聚合目标头，`milcom.h:53–57` 与 `MemUtils.h:229–235` 是共享模板；DpiProvider 的委托 IUnknown 由 B01 的明确基类转换接入。头内无局部预处理条件，不推定外层 SDK/堆或 DBG 分支实际生效。

候选 B20–B24 的托管对象及独立 ABI 目标未证同样的布局、位域或 DPI/COM 指针调整。正式待核 x86/x64 布局与身份、实际配置/堆、调用者持有边；支持片仅记静态交付。

<a id="q24-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-001.md#L55) ↔ [队列](../../plans/m02-composition/queue-001.md#L35) ↔ [组门](../../checklists/m02-composition/checklist-001.md#q24-expansion-next) ↔ [签名及支持](../../checklists/m02-composition/methods-q24.md) ↔ 本账。F043:M001–M029 为 29 个类外定义；F044:M001–M012 为 6 个清零堆实例、3 个 COM 转发和 3 个显式内联。B01–B24 的 41 个方法框均链接相应批，S01/S02 按物理文件分别处理且不增键。配对声明、共享宏模板、仪表数组和调用点不重复计；本组范围内无待分派、遗漏或重复定义。

正式待证仍由 M02/D/Q24 持有：窗口/DPI、目标配置与设备申请见 B01–B10，清绘/失效/present/丢设备及显示合同见 B11–B19，ABI、引用、实际堆及配置见 B20–B24/S01–S02。候选近邻及取证判据留各批；不认定通过、复刻或缺实现。局部对账不新增方法或改变正式父门。四格 NotRun，Stage3GlobalLocked。
