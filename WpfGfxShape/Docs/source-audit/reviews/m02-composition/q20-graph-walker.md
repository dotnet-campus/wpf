# M02-S2-Q20：图遍历证据账

[方法清单](../../checklists/m02-composition/methods-q20.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q20。

逐批签名：[B01](../../checklists/m02-composition/methods-q20.md#q20-b01) · [B02](../../checklists/m02-composition/methods-q20.md#q20-b02) · [B03](../../checklists/m02-composition/methods-q20.md#q20-b03) · [B04](../../checklists/m02-composition/methods-q20.md#q20-b04) · [B05](../../checklists/m02-composition/methods-q20.md#q20-b05) · [B06](../../checklists/m02-composition/methods-q20.md#q20-b06) · [B07](../../checklists/m02-composition/methods-q20.md#q20-b07) · [B08](../../checklists/m02-composition/methods-q20.md#q20-b08)

<a id="q20-b01"></a>
## B01 · 遍历状态初始化与复位

原生 `core/uce/graphwalker.cpp:31–96`，四个独立签名：

- **M001** 保存方向再 Initialize；复位不覆盖方向。判据：构造两种方向并在复用后分别核首子顺序。
- **M002** 归零深度、清当前节点和父节点、清栈；仅 DBG 将可遍历标志置 false，不写当前子索引。判据：回到无节点状态，不把旧索引视作可读结果。
- **M003** 非空根、已复位及空栈是断言；直接写根、无父、深度/索引为零，DBG 标为可遍历，不获取节点引用。判据：新根的初始状态及不满足前提时的诊断。
- **M004** Initialize 后 Optimize；本层不对节点做 LeaveNode，不能代证 Walk 的失败退栈。判据：中断后核栈复位、下次遍历根及方向；容量变化单看下游栈。

候选在 `WpfGfxShape/Code` 对 walker 类型的定向搜索只定位近邻 `Core/FrozenVisualTree.cs:32–45,99–114`：每次捕获新建快照、按调用栈递归，并在 finally 移除 active 标志及清理失败快照；未定位可复用 walker 的同职责状态入口。实际 DBG、栈容量、借用节点寿命与生产映射待证，四格 NotRun，Stage3GlobalLocked。

<a id="q20-b02"></a>
## B02 · GotoFirstChild（独占）

F035:105–162。DBG 断言已开始遍历；无子时写 NULL 并返回 S_FALSE，游标不变。有子时先压入旧父指针和子索引；Push 失败直接传播，不更新游标或输出。成功按方向取 0 或 count−1，更新父、当前节点和深度并写出借用指针；本层不复验 GetChildAt 的非空合同。候选 `Core/FrozenVisualTree.cs:99–108` 快照子列表后正序递归，失败直接返回，不存在此游标输出或方向选择。判据：多子双向、叶节点、压栈失败分别核输出哨兵、游标和栈；有效子节点、栈分配失败绑定及候选映射待证。

<a id="q20-b03"></a>
## B03 · 兄弟与父节点导航

- **M006（174–218）**：非根才可移兄弟，右行检查 UINT_MAX 及父节点的子数，左行检查索引大于零；成功借用兄弟并更新当前节点/索引，不改深度或栈。无兄弟写 NULL、返回 S_FALSE，游标保留。非空兄弟仅断言，不跳过无效项。判据：双向端点、根及中心节点分别核 HRESULT、指针、索引和深度。
- **M007（226–260）**：根仅写 NULL、DBG 禁用可遍历；局部 S_FALSE 不作为返回值（签名为 VOID）。非根以 Verify 包住 Pop，恢复祖父及原索引，当前改为父并减深度，输出借用指针。判据：多层下降后依次回退，核栈、父链及回到根的游标/输出区别。

候选沿 B02 的递归和快照，不定位可比较的兄弟游标或显式 Pop；实际断言、父链不变量和生产映射待证。

<a id="q20-b04"></a>
## B04 · Walk（独占）

F035:276–403：以根 BeginWalk；EnterNode 成功后调用 Pre，实际只有 visitChildren 为真才下探（不按注释里的相反描述）。正常上行每个已访问节点调用 Post 后 Leave；EnterNode 返回 false 时跳过 Pre/Post 和下探，但源码仍执行 LeaveNode，不能推定各节点实现如何处理。导航 S_FALSE 归一为 S_OK；失败沿父链仅对 CanEnterNode 为假的节点执行 Leave，不补发 Post，统一 EndWalk，不续走原游标。

候选 `Core/FrozenVisualTree.cs:32–45,99–114` 用 active 集和递归，重入或深度门返回 NotImplemented，finally 移除 active 并清理失败快照，未见通用 Pre/Post sink。判据：分别核正常、跳过子树、循环或共享子图，以及 Pre/Post/Push 失败时的回调顺序、节点标志、HRESULT 与下一次新根复用；实际节点标志与生产映射待证。

<a id="q20-b05"></a>
## B05 · 节点与父节点借用

F036:76–90、148–149：四条均返回借用指针，不改变引用或遍历状态。M001 读游标节点（`graphwalker.cpp:287`）；M002 读当前父，根时为空；两条仅 DBG 断言可遍历。M011 转发父访问器（`precompctx.cpp:340`）；M012 转发节点访问器（`precompctx.cpp:341`、`drawingcontext.cpp:251`），不加检查。候选沿 B04 的递归近邻，以参数传节点、快照持有 owner（`FrozenVisualTree.cs:32–45`），未定位公开同职责游标借用边。

判据：在根、下降和回退后的回调中分别核当前与父指针；两层访问结果须对应且不增引用。遍历外调用只核实际 DBG 诊断，不当作有效访问。生产绑定和指针寿命待证。

<a id="q20-b06"></a>
## B06 · 普通分配与释放

F036:143 实例化 `MemUtils.h:221–225`：M003 标量 new 与 M004 数组 new[] 各转 WPFAlloc、固定 ProcessHeap 和计量键，不请求清零、不改返回；M005 标量 delete 与 M006 数组 delete[] 各转同堆 WPFFree。`drawingcontext.cpp:106,126,146` 和 `precompctx.cpp:37,63` 定位标量路径，未定位本类数组消费。候选沿 B01 的托管快照创建和清理，非类级原生堆运算符。判据：分开核标量/数组分配失败、尺寸、堆和对应释放地址，不从包装推定数组 cookie。实际分配器与 ABI 待证。

<a id="q20-b07"></a>
## B07 · 放置分配与清理

F036:143 / `MemUtils.h:226–227`：M007 返回调用方提供的 pv，不分配也不清零，cb 不参与结果；区别于 Q19 的 CLEAR 宏。M008 匹配两指针 delete，忽略第二参数，经 ProcessHeap 释放第一个指针；不是成功构造后的析构。B06 原版搜索定位标量路径，未找到本类放置调用，候选同样无对应的托管快照入口。判据：若实际绑定，检查返回同址、缓冲内容保持，以及构造失败时的释放域和次数；编译器匹配与生产可达性待证。

<a id="q20-b08"></a>
## B08 · 迭代器构造

F036:144–145：M009 默认以 RightDirection 初始化内嵌 walker，M010 原样转发调用方方向；两个构造体均为空，不开始遍历，没有根、sink 或独立结果。状态初始化复用 B01。`drawingcontext.cpp:106`、`precompctx.cpp:37` 可见默认构造；不由此排除显式方向生产调用。候选沿 B01 的逐次快照捕获，未定位可配置方向的迭代器构造。判据：默认和显式右行应首取索引 0，显式左行首取末索引；开始前均未绑定根，复用后方向保持。实际消费及构造 ABI 待证。

<a id="q20-reconciliation"></a>
## 局部静态对账

[原队列](../../plans/m02-composition/queue-001.md#L31)、[物理登记](../../inventory/m02-composition/files-001.md#L47)和[方法清单](../../checklists/m02-composition/methods-q20.md)均指向 F035/F036。F035 八个类外定义，F036 六个显式类内方法和六个宏运算符，全部勾选并链接 B01–B08；纯虚/配对声明、PCH、计量和栈模板不重计。`uce.vcxproj:73` 只是静态编译条目；实际 DBG/宏与堆、借用节点、栈复用、回调和候选映射仍待正式验收。只关闭局部静态对账，正式门未勾，四格 NotRun，Stage3GlobalLocked。
