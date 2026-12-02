# M02-S2-Q47：VisualCache 证据账

[签名](../../checklists/m02-composition/methods-q47.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/E/Q47。

<a id="q47-b01"></a>
## B01 · 缓存构析

F084:M001（36–48）保存借用 composition/visual、置 dirty/full、两比例一，软件态及 display set 初值依赖清零。M002（56–61）先释放 display set 再经 ReleaseDeviceResources 释放表面；本体不释放两个借用指针，也没有显式注销 cache mode，不由此推定外层未清理。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:7`、`Direct3D9BitmapCacheLifetime.cs:3` 是缓存寿命近邻，非同一对象。待核构造前提、部分初始化与最终引用顺序。

<a id="q47-b02"></a>
## B02 · 缓存工厂（独占）

F084:M005（110 起）输出非空仅断言；普通 new 加 IFCOOM，成功 AddRef 后移交首引用，失败不写输出。`VisualCacheSet.cpp:243,646` 分别创建节点/刷缓存；本体不设置 cache mode 或实现设备位图。候选 B01 的硬件缓存对象不证同工厂/QI 或失败输出。待核分配失败、未配置缓存与调用者释放责任。

<a id="q47-b03"></a>
## B03 · 类型、变更与缓存模式访问

F084:M003（74 起）FreAssert 后恒 false，不按注释报告被包装类型。M004（91 起）忽略 sender/flags，释放设备资源并返 TRUE 让 Q37 传播；F085:M007（40–43）借出 cache mode，无 AddRef。候选 `GeneratedProtocol.cs:562–619` 有显式 ResourceType 与一般通知，`GeneratedBitmapCacheBrushResource.Hardware.cs:7` 是独立寿命对象，均不证三入口。待核类型分派、嵌套失效及 mode 更换后的借用。

<a id="q47-b04"></a>
## B04 · 缓存模式替换（独占）

F084:M007（174–194）先注销并清旧模式；非空新值仅以断言检查类型，赋指针后注册依赖，注册 HRESULT 未检查。最后无条件释放设备资源。候选 `GeneratedTransformResources.cs:146–168` 先为新依赖加监听再替换旧依赖，属不同提交顺序的近邻。待核 NULL、同对象、注册失败及缓存全量重建时的引用和状态。

<a id="q47-b05"></a>
## B05 · 设备资源与有效性

F084:M006（151 起）释放缓存位图并置 dirty/full、清软件态，不清显示集。M013（407 起）先释放显示集再走 M006；M012（391 起）只测两个状态位均假，不检查位图或设备。候选 `Direct3D9BitmapCacheLifetime.cs:3` 与 `GeneratedBitmapCacheBrushResource.Hardware.cs:7` 为设备生命周期近邻，不证明同一有效门。待核重复丢设备、缓存未建时状态及下一次创建。

<a id="q47-b06"></a>
## B06 · 缓存失效（独占）

F084:M011（355–377）先复制局部范围；缓存非 static 才置 dirty，full 请求才置 full 位，局部请求不会清已有 full。无 mode 或 bounds 空指针保护，既有脏态约束仅断言。候选 B01 缓存路径未证相同的静态模式门与边界写入。待核静态/非静态、缩小范围和既有 full 时的下次更新。

<a id="q47-b07"></a>
## B07 · 缩放膨胀和局部范围

F084:M008（206–220）默认一像素，模式存在且比例不近零时取倒数并与 1 取最大；Q30/B12 用缓存膨胀回传父脏区。F085:M008（104–107）按值复制存储的局部矩形到输出。两者不实现表面或转移所有权。候选硬件缓存近邻见 B01，未定位相同世界脏区膨胀接口。待核比例近零、低于/高于一及局部界更新时点。

<a id="q47-b08"></a>
## B08 · 实现尺寸（独占）

F084:M009（232–316）有效则复用缓存尺寸；否则查目标类型，以硬件显示集纹理能力或软件上限取限，按本地边界×RenderScale×主显示 DPI 计算，靠近整数保持截断值，其他递增。钳制每轴时同比缩系统比例并保存零原点尺寸。GetType 失败不写输出。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:60–80` 核有限/范围后 Ceiling，未在此见相同近整数、主 DPI 或按轴比例修正。待核临界值、DPI、硬软上限及失败输出。

<a id="q47-b09"></a>
## B09 · 表面变换与模式差异

F084:M010（329–342）先置单位矩阵，再按负局部左上平移并按 RenderScale×系统两轴比例缩放，无本地空模式检查。F085:M009（118–122）仅在明确硬/软栅格类型与缓存记录相反时返回真，其他类型不触发。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:60–80` 按设备/尺度/边界键复用，不证同一矩阵和模式判定。待核非零原点、非等比缩放、Dummy 与硬软切换。

<a id="q47-b10"></a>
## B10 · 缓存更新（独占）

F084:M014（424–664）Enter/Leave 防循环；确保显示集后，仅驻留显示或软件父目标立即实现，否则推迟。尺寸/软硬不合时释放旧位图，非空目标按需创建、查内部接口/类型并设置 ClearType。全量清绘；局部逐区变换、膨胀、交表面后绘制，叠色及 ETW 按实际路径。正常路径清 dirty/full（包括推迟或空尺寸），失败可保留已创建表面并绕过 EndFrame/清位；统一释放临时接口和绘制上下文。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:60–82` 按设备键与捕获防重入，显式拒绝 Snaps/ClearType，非相同驻留和局部更新。待核禁入、设备切换、失败后状态与重绘范围。

<a id="q47-b11"></a>
## B11 · 显示集与驻留初始化（独占）

F084:M018（893–908）仅显示集为空时取快照，按显示数重置并追加全 false 驻留数组；追加失败传播且不释放已取显示集，下一次可能跳过数组初始化。现有显示集不重查，设备丢失的释放见 B05。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:46–73` 按设备缓存字典，无此显示数组。待核空显示集前提、追加失败后重试及设备转换。

<a id="q47-b12"></a>
## B12 · 获取缓存目标位图（独占）

F084:M015（675–759）确保显示集后查询目标启用的显示并提交新驻留位；查询基目标类型，新增驻留或软硬模式变化则释放旧缓存并全量更新。成功 AddRef 输出现有位图（或写 NULL）；失败不写输出，始终释放临时基目标，不回滚已设驻留。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:60–82` 按设备键租用/创建，非显示数组。待核多显示、模式切换以及更新失败后的重试与引用。

<a id="q47-b13"></a>
## B13 · 获取位图源（独占）

F084:M016（771–797）从 B12 取持有的目标位图，非空再取 source；成功移交源（可能 NULL），任何 HRESULT 失败跳过输出，统一释放目标位图。SAL 可选但成功路径解引用。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:69–73` 出租 HardwareCache 而非返回 WGX source。待核空缓存、设备失败输出、源/目标引用平衡和 ABI。

<a id="q47-b14"></a>
## B14 · 绘制缓存（独占）

F084:M017（810–881）有效性仅断言，缩放近零或源为空则不绘。源边界由本地→表面矩阵求，启用 snapping 则按世界左上取 floor 后推负偏移，再 DrawBitmap（opacity、源/目的界）。Draw 失败跳过 pop，Cleanup 只释放位图源；不推断外层恢复。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:60–69` 在获取端拒绝 Snaps，非同一绘制合同。待核空/零尺度、像素吸附、透明度及失败后的栈平衡。

<a id="q47-b15"></a>
## B15 · 脏区颜色叠层

F084:M019（921–946）把左右上下转 XYWH，以全局颜色索引取模后绘制；成功才递增，失败保留归一化索引并传播 HRESULT，无本地锁。B10 受诊断开关调用。候选 `GeneratedVisualRenderer.cs:28–55` 有通常绘制会话而非该诊断轮转。待核颜色回绕、矩形边界与绘制失败。

<a id="q47-b16"></a>
## B16 · 清零堆分配与归还

F085:30 展开 `MemUtils.h:229–233`：M001/M002 标量和数组将大小、ProcessHeap 与缓存计量传 WPFAllocClear；M003/M004 分别以 WPFFree 归还同堆，无本地判空或 HRESULT。B02 只证标量/OOM；候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:14–33` 的托管构造/Dispose 非堆匹配证明。待核实际清零、计量及释放绑定。

<a id="q47-b17"></a>
## B17 · 定位构造与删除

F085:M005/M006（30；`MemUtils.h:234–235`）定位 new 清 cb 字节并回同址；配对 delete 忽略第二地址，把首址交 ProcessHeap WPFFree。B02 是普通 new，B16 候选托管边非此绑定。待核实际定位入口、容量与失败释放域。

<a id="q47-s01"></a>
## S01 · F084 编译与诊断支持

F084:12–14 引 PCH、定义 MILRender 计量；`uce.vcxproj:93` 编译，`uce.h:91` 聚合头部。16–29 的调试开关、3 色数组和索引是数据，由 B10/B15 消费。B10 的分配/更新 ETW 是外部跟踪调用；DBG_ANALYSIS 参数及绘制设备依赖归原签名，不增键。候选 B10/B15 未定位同一诊断绑定。待核有效配置、事件载荷、计量/PCH 及调试条件，不运行。

<a id="q47-s02"></a>
## S02 · F085 布局与声明支持

F085:20/30 声明计量并展开堆实例，22–25 前置类型与基类；32–116 配对声明回连 F084，三个有体内联各有签名。126–158 的本地/实现范围和两轴比例由 B06–B10 读写，借用 visual/composition 与显示集/位图寿命由 B01/B05/B11 审查；驻留及状态位消费见 B10/B12。`uce.h:91` 聚合。候选每设备 HardwareKey/租用（B08/B12）不证布局或寿命绑定；待核有效 ABI、计量和所有权。

<a id="q47-reconciliation"></a>
## 局部静态对账

[队列](../../plans/m02-composition/queue-002.md#L31) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q47-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q47.md) ↔ 本账。F084:M001–M019 与 F085:M001–M009 共 28 个已勾定义；F085 的三内联与六宏实例分开，S01/S02 不增键。声明、共用模板、诊断数据及外部消费者不重计；本组无遗漏、重复或未分派。M02/E/Q47 保留硬软实现、脏区、寿命、失效与失败恢复、配置/ABI 及候选映射待证；父门未勾、四格 NotRun、Stage3GlobalLocked。
