# M02-S2-Q35：渲染目标基类证据账

[签名与支持](../../checklists/m02-composition/methods-q35.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/D/Q35。

<a id="q35-b01"></a>
## B01 · 基类构析

F064:M001（24–32）保存借用 composition，显式清 context；root 初态未显式赋值，普通分配由 F065:28 或派生清零堆覆盖。M002（38–45）先注销根通知，再释放绘制上下文；本体不直接释放 composition。候选 `GeneratedVisualTargetResources.cs:222–237,354–361` 分配类型资源，末次释放时解绑根监听和释放底层目标，不代表有同种 context/composition 引用。待核未配置或持根析构、同一 composition 的存活及回调顺序。

<a id="q35-b02"></a>
## B02 · 绘制上下文初始化与释放

F064:M003（55–72）断言成员为空，创建失败经 M004 清理；M004（78–85）非空时先解绑 DPI provider，再 ReleaseInterface 清成员，空时无操作。本体无锁，Q24 的重建和 Q32 绘制失败也消费释放边。候选 `GeneratedVisualRenderer.cs:28–55` 每次开、关会话，不证明该长期持有与 DPI 脱钩。待核部分创建失败、重复释放及里外层引用时点。

<a id="q35-b03"></a>
## B03 · 获取绘制上下文（独占）

F064:M005（92–131）无 context 时按 allowCreation 惰性初始化或 E_UNEXPECTED；失败不写输出。已有或建好时尝试 QI IDpiProvider，成功则传给 context 并释放临时接口，QI 失败不传播；最终写借用 context，不 AddRef。Q24 的 DPI 接口和 Q32 的通用绘制是不同消费边。候选 `GeneratedVisualRenderer.cs:28–55` 软件会话无此允许创建门及 DPI 绑定；待核失败哨兵、非 DPI 目标与借用失效时点。

<a id="q35-b04"></a>
## B04 · 根节点替换（独占）

F064:M006（138–167）先注销并清旧根（`resslave.h:97–110`），NULL 命令成功保留空根；非零查 TYPE_VISUAL，非法返回 malformed，注册成功才赋新根。查找/注册失败不恢复旧根。候选 `GeneratedVisualTargetResources.cs:248` 先校验包并解析，引用相同直接成功；否则先添加新监听再替换并移除旧监听。待证非法句柄保留差异、同对象、NULL 及注册失败后的引用和通知顺序。

<a id="q35-b05"></a>
## B05 · 类型与默认绘制入口

F065:M007（44–47）只认 TYPE_RENDERTARGET；Q24/Q32 派生可委托该类型判断。M008（49–55）与 M009（57–61）诊断后返回 E_NOTIMPL，前者不写 present 输出，后者不提交。候选 `GeneratedProtocol.cs:715–724` 按枚举查找，`GeneratedVisualTargetResources.cs:328–351` 则有共用绘制分派，无同一基类失败入口。待核类型层级、默认分派及输出哨兵，不能把原默认失败归入派生实现。

<a id="q35-b06"></a>
## B06 · 显示通知与标志默认项

F065:M010（63–66）忽略显示变化返回 S_OK；M011（68–71）不发送消息但返 TRUE；M012（73–76）不修改标志并返 S_OK。均无对象持有或本地锁。Q24 派生覆盖另计；候选 `GeneratedVisualTargetResources.cs:222–247` 的共用目标命令以及 Q24/B17 所查候选消息范围，未定位同样的基类三无操作。待核默认与 HWND 虚分派时消息、状态与返回值，不以 TRUE 判投递成功。

<a id="q35-b07"></a>
## B07 · 默认命令拒绝

F065:M013–M016（96–128）分别拒绝清色、失效（含 payload）、标志和窗口设置，均返回 E_UNEXPECTED、不读取参数或改状态。候选 `GeneratedVisualTargetResources.cs:237–251,272–304` 为共用命令分派，前三项通过各自校验后可更新，窗口设置另筛 HWND 与长度；不以 Q24 派生覆盖解释基类返回。待核不同目标类型的实际分派、HRESULT 和失败副作用。

<a id="q35-b08"></a>
## B08 · 清零堆分配与归还

F065:28 / `MemUtils.h:229–233`：M001/M002 分别为标量/数组，将 ProcessHeap、本类计量和尺寸交 WPFAllocClear，直接返回；M003/M004 将地址交同堆 WPFFree，不加判空或 HRESULT。此宏是基类实例，不与派生清零堆重计；候选资源构造（B01）非原堆。待核生效计量、派生绑定、OOM 与匹配释放。

<a id="q35-b09"></a>
## B09 · 定位构造与删除

F065:M005/M006（28；`MemUtils.h:234–235`）定位 new 清输入地址 cb 字节并返同址，配对 delete 忽略第二参数并将首地址交 ProcessHeap 的 WPFFree；均无本地校验或额外持有。候选 B08 的托管构造非定位调用，未证实际绑定。待核容量、失败构造时释放责任及堆域。

<a id="q35-s01"></a>
## S01 · F064 编译与根分派支持

F064:16–18 引 PCH 并定义 MILRender 计量；`uce.vcxproj:86` 编入，`precomp.hpp:87` 经 `uce.h:84` 聚合。`generated_process_message.inl:1662` 是根命令分派起点，调用 B04；B02/B03 消费 Q14 context 与 DPI 接口，不重计其定义。候选 B03/B04 证据仅覆盖已定位的会话与命令边。待核生效编译/计量、命令 ABI 和 DPI 分派。

<a id="q35-s02"></a>
## S02 · F065 布局与纯虚声明支持

F065:16/28 配对计量及六清零堆实例，22–24 为基类和 friend；30–40、91–94 回连 F064，78–80 的纯虚 GetBaseRenderTargetInternal 仅声明，Q24/Q32 的覆盖仍归各自物理文件。138–147 的 composition、根、context 由 B01–B04 初始化及消费，三者持有方式不同。候选 nint/根/会话不证 vtable 或字段 ABI；待核包含、配置、引用及双架构布局。

<a id="q35-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L27) ↔ [队列](../../plans/m02-composition/queue-002.md#L19) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q35-expansion-next) ↔ [方法/支持](../../checklists/m02-composition/methods-q35.md) ↔ 本账。F064 六个类外定义、F065 十个显式内联与六个实例共 22 个已勾签名；S01/S02 不增键，配对/纯虚声明、派生覆盖及共享宏不重计。本组无遗漏、重复或未分派。M02/D/Q35 保留根通知、DPI/context 借用、默认虚分派、配置/ABI 与候选映射待证。父门未勾，四格 NotRun，Stage3GlobalLocked。
