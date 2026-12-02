# M02-S2-Q32：通用/打印渲染目标证据账

[签名与支持](../../checklists/m02-composition/methods-q32.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/D/Q32。

<a id="q32-b01"></a>
## B01 · 通用目标构析

F058:M001（25–32）把 composition 交基类，显式清目标及尺寸；不取外部目标引用。M002（38–41）释放当前目标，基类清理另归 Q35。候选 `GeneratedVisualTargetResources.cs:222–237,354–361` 先构造类型资源，最后释放时清指针并解绑根监听再释放旧目标，不据此推断基类顺序。待核未配置对象、目标替换后最后释放及关闭时引用计数。

<a id="q32-b02"></a>
## B02 · 配置与目标替换（独占）

F058:M005（136–147）先写尺寸，再用 `UtilMisc.h:69` 的 ReplaceInterface：先 Release 旧目标，赋新值，非空才 AddRef；本体不查句柄表或校验尺寸，返回 S_OK。`composition.cpp:1853–1882` 在上层查类型并随后尝试登记，登记失败不由本体回滚。候选 `GeneratedVisualTargetResources.cs:307–322` 校验类型/包尺寸，先 AddRef 新目标再换指针和释放旧目标。待证同指针、NULL、最后旧引用与登记失败时的尺寸及引用次序，不推定等价。

<a id="q32-b03"></a>
## B03 · 通用目标绘制（独占）

F058:M003（47–115）先取 drawing context，再要求目标/根非空（缺失仅断言）；尺寸上限仅断言，非空矩形才 BeginFrame、全绘并 EndFrame。NULL 清色保留既有图像，无额外失效区或滚动，DBG_ANALYSIS 带 Device 坐标。不写 pfPresentNeeded；受检失败释放 drawing context，可能绕过显式 EndFrame。候选 `GeneratedVisualTargetResources.cs:328–351` 初始化 windowPresented=false、先筛非零尺寸并临时持有根/目标，非硬件才转 `GeneratedVisualRenderer.cs:16–55`；硬件分支另行绘制，掩码输出不证明没有底层 present。待核缺根、零/极端尺寸、保留底图、BeginFrame 后失败与输出哨兵。

<a id="q32-b04"></a>
## B04 · 呈现与接口查询

F058:M004（125–128）恒返 S_OK，不提交表面或更新状态；候选共用 Render，过滤 windowPresented 不证明相同的空 present（B03）。M006（157–174）有目标则向它 QI `IID_IRenderTargetInternal`，转发错误，成功引用由 QI 给出；缺目标成功写 NULL，失败本体无额外清输出。候选 `BitmapRenderTargetExports.cs:133–140` 有位图 internal IID，但不同于此包装。F059:M007（36–39）先认 generic，其他委托基类；候选 `GeneratedProtocol.cs:715–724,737–742` 有精确枚举查找及单独注册，不等于虚类型层次。待核缺/有目标、未知 IID、基类类型及实际 present 和引用。

<a id="q32-b05"></a>
## B05 · 清零堆分配与归还

F059:29 / `MemUtils.h:229–233`：M001/M002 标量/数组都把字节数、ProcessHeap 与本类计量传 WPFAllocClear，直接返回；M003/M004 将地址交同堆 WPFFree，无本地判空或 HRESULT。候选 `GeneratedVisualTargetResources.cs:222–237` 的托管分配不能证明原堆。待核标量/数组实际选择、计量、OOM/清零与释放匹配。

<a id="q32-b06"></a>
## B06 · 定位构造与删除

F059:M005/M006（29；`MemUtils.h:234–235`）：定位 new 清给定地址的 cb 字节并回同址，不另分配；配对 delete 忽略第二参数，把第一个地址交 ProcessHeap 的 WPFFree。候选 B05 托管对象非此绑定。待核实际定位调用、缓冲边界及构造失败时释放域；不推定必有此调用。

<a id="q32-s01"></a>
## S01 · F058 编译与绘制分派支持

F058:17–19 的 PCH、MILRender 计量由 `uce.vcxproj:83` 编译、F059:17/29 声明消费；`precomp.hpp:87` 经 `uce.h:86` 聚合。83 的 DBG_ANALYSIS Device 参数仅是 BeginFrame 调用分支，不立键。生成工厂 `generated_resource_factory.cpp:164` 的 generic 类型入口与 B02 的 composition 分派不重计。候选 B02/B03 已定位包与绘制入口，仍待证实际编译开关、计量及打印/表面的输出合同。

<a id="q32-s02"></a>
## S02 · F059 布局与声明支持

F059:17/29 计量回连 F058，六运算符按物理调用点归 B05/B06；23–25 为基类与工厂关系，31–60 的外部声明回连 F058，36–39 内联归 B04。63–65 的目标引用及尺寸由 B01/B02 初始化，B03/B04 消费，析构释放。`uce.h:86` 聚合；候选的尺寸及 nint 字段不证明 COM/vtable 或双架构布局。待核生效 PCH、堆计量、ABI 与目标持有边。

<a id="q32-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L21) ↔ [队列](../../plans/m02-composition/queue-002.md#L16) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q32-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q32.md) ↔ 本账。F058 六个类外定义、F059 一个内联及六个堆实例合计 13，B01–B06 全勾有据；S01/S02 不增键，配对声明、共享宏、基类与工厂不重计。局部遗漏、重复、未分派均为 0。M02/D/Q32 保留绘制结果/呈现、引用顺序、ABI/配置及候选映射待证。父门未勾、四格 NotRun、Stage3GlobalLocked。
