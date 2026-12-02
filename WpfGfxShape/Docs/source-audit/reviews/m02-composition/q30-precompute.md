# M02-S2-Q30：预计算上下文证据账

[签名与支持](../../checklists/m02-composition/methods-q30.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q30。

<a id="q30-b01"></a>
## B01 · 上下文构析

F054:M002（54–57）空构造体，成员仍按 C++ 默认构造，不显式创建 walker/bounder；指针初态依赖 F055:94 的清零堆实例。M003（61–65）先 delete walker 再 delete bounder，允许空指针，不显式释放借用的 scroll 参数或调用方节点。候选 Core 搜索未见 CPreComputeContext，`GeneratedImageContentBounds.cs:5` 和 `GeneratedVisualRenderer.cs:5` 是静态处理入口，不是同生命周期对象。待核部分初始化、对象重用后的最后释放以及引用归属，不认定缺实现或复刻。

<a id="q30-b02"></a>
## B02 · 工厂（独占）

F054:M001（24–50）依次分配上下文、graph iterator、按 composition 建 content bounder。前两步空指针走 IFCOOM，末步传播 HRESULT；只在成功写出并转移对象，失败删除局部对象并由 B01 清理已分配成员，不清调用者输出。`drawingcontext.cpp:5676` 是惰性创建边。候选 B01 搜索定位静态 bounds/renderer 而非对应工厂，无依据判同样的分步回滚。待核逐步失败下输出哨兵、资源销毁次数和再次创建。

<a id="q30-b03"></a>
## B03 · 预计算入口（独占）

F054:M004（74–160）启用 dirty 优化且无边界时 E_FAIL；初始化根累积/压栈后拒绝滚动与禁优化或既有失效区并存。源码随后无条件解引用边界，不从 SAL 或早期分支推断禁优化+NULL 安全。按条件收目标失效区和禁用累积，清 effect 计数后 `Walk(root, this)`；成功恢复 dirty、清并整理根栈、复位滚动位。Cleanup 无条件清 transform，失败可绕过其余成功清理；不假定重用安全，插值参数未被本体使用。候选 `GeneratedVisualRenderer.cs:16–55` 持根引用、捕获冻结树和绘制命令再开启会话，无原滚动/dirty 入口合同。待核失效输入矩阵、Walker 失败后上下文重用、区域与栈状态。

<a id="q30-b04"></a>
## B04 · 子图前序（独占）

F054:M005（173–328）取 walker 当前节点，累计 effect，按 subtree-dirty/bounds-update 写遍历输出后取脏区栈顶。dirty 节点或带 effect 的脏子图尝试滚动（该调用 HRESULT 不传播），否则在满足条件时收旧范围，再抑制后代脏区。已完成滚动且重叠时收原 bounds 和偏移交集、标已收并禁用累积。按变化与累积状态压 transform/clip，另压 cache，再按需回填内容 bounds；IFC 失败直接返回，不在本体平衡栈。DBG==1 存嵌套计数，DBG 分支清局部借用指针。候选 `GeneratedVisualRenderer.cs:22–28` 冻结树后捕获，未定位等价前序 dirty/scroll 接口。待核剪枝、滚动重叠、缓存压栈及失败后栈平衡。

<a id="q30-b05"></a>
## B05 · 子图后序（独占）

F054:M006（336–505）保留 inner bounds，按需转 outer 并合并给待更新父节点；先用当前 transform/clip 和滚动参数收追加区域，再 PopCache、重取栈顶并按需退属性栈。处理已收 bounds 的标记，dirty 分支在滚动时记录完成/裁剪，否则启用并收新 bounds；必要时按保存的 inner bounds 处理 alpha mask。尾部重置 scroll bag、减 effect、清节点脏位，DBG==1 校验计数。IFC 失败可留下前段副作用并绕过尾部，不从回调返回推定恢复。候选冻结树/绘制捕获 `GeneratedVisualRenderer.cs:22–28` 未定位同一原地标志与 cache 后序提交。待核父范围、重叠滚动、失败与下一帧状态。

<a id="q30-b06"></a>
## B06 · 世界边界与脏区

F054:M008（530–553）取栈顶变换，保守转换局部范围到 PageInPixels，仅 clip 栈非空时求交；输出就地更新，无 HRESULT。M007（510–524）先生成临时世界范围再交累积器 Add，传播失败，不直接持有输入或触碰栈。B04/B05 用它收前后范围。候选 `GeneratedImageContentBounds.cs:108–130` 按记录推进变换/裁剪上下文，非同层 dirty 累积。待核空/非空 clip、旋转与保守边界、累积失败及禁用合同。

<a id="q30-b07"></a>
## B07 · 内外边界转换（独占）

F054:M009（558–607）直接修改节点 bounds，顺序为 effect 扩张、clip 取界并求交、transform 取矩阵并转换、平移；结果非良序置无限范围。此前成功写入遇后续 HRESULT 失败不回滚。B05 随后把结果并入父范围。候选 `GeneratedImageContentBounds.cs:108–120` 以局部遍历栈推进 transform/clip，不证明相同的就地处理、effect 次序或无限矩形回退。待核裁剪与变换换序、异常范围和迟阶段失败的节点状态。

<a id="q30-b08"></a>
## B08 · Alpha Mask 脏区（独占）

F054:M010（623–669）读取 wrapper 旧 inner；仅累积启用、节点未标全脏且 inner 不等价才依次加入新、旧 outer bounds。失败可能已加入第一个区，且绕过两个历史字段更新；正常路径无论是否收区都更新历史 inner/outer。B05 仅对有 wrapper 且待更新 bounds 的节点调用。候选 `GeneratedImageContentBounds.cs:114–120` 在边界遍历中将 mask 做压栈；该边未定位跨帧历史与两次 dirty 添加。待核仅 inner 变化、祖先抑制、新旧区顺序及第二次失败后的历史。

<a id="q30-b09"></a>
## B09 · 边界属性压栈（独占）

F054:M011（676–749）有 scroll bag 时先压吸附到世界像素的特殊 clip，再转换/吸附并压 offset（即使输入为零）；普通节点仅在 offset 非零时压。再压节点变换，最后用新栈顶转换局部普通 clip 并压栈求交。任何受检调用失败立即返回，本体不撤销此前压入项；与 B10 的正常配对不能证明中途失败也平衡。候选 `GeneratedImageContentBounds.cs:108–120` 有 transform/clip 状态栈，未见这条边的滚动像素吸附和双裁剪。待核硬/软分支、零偏移及每级失败的栈深和裁剪结果。

<a id="q30-b10"></a>
## B10 · 边界属性退栈（独占）

F054:M012（757–783）分别从两栈弹出节点变换、普通 clip、非零 offset（或有 scroll bag，即使为零）及特殊 scroll clip。不返回 HRESULT，不检查此前部分 push 的进度；B05 仅在相应变化且累积启用时配对。候选 `GeneratedImageContentBounds.cs:108–120` 使用变换/裁剪快照栈，不证双栈与 scroll clip 的配对。待核有无两种 clip、零偏移及异常中断前后的栈顶。

<a id="q30-b11"></a>
## B11 · 缓存压栈（独占）

F054:M013（794–818）内容已变时不收局部区；否则向缓存借局部累积器并压栈，再压不乘父矩阵的单位变换及不继承旧裁剪的无限区域。后两步 HRESULT 失败可留下前段栈变化，无本地回滚。候选 Core 搜索只定位 BitmapCache 实现近邻（如 `GeneratedBitmapCacheBrushResource.Hardware.cs:5`），未找到 Begin/EndPartialInvalidate；不能据此判缺实现。待核父脏区禁用、部分压栈失败及缓存引用时长。

<a id="q30-b12"></a>
## B12 · 缓存退栈（独占）

F054:M014（825–921）先取局部 inner bounds；内容变化则全量失效，否则弹出缓存累积器、取父累积器并恢复变换/裁剪。父启用且有局部区、世界节点界非空时，把各非空局部脏区转换并按缓存比例膨胀后回传，不用当前节点界截掉历史范围；最后 EndPartialInvalidate。失败可能在出栈或部分回传后且绕过结束调用。候选 B11 的检索未定位对应双层累积/回传。待核缩小或移动缓存、父禁用、嵌套顺序及失败时累积和缓存状态。

<a id="q30-b13"></a>
## B13 · 滚动区域处理（独占）

F054:M015（1066–1251）仅轴对齐且非负缩放变换进入：夹住表面和栈顶 clip、吸附像素并取新旧偏移差，构建纵条与避重横条及相交目标，再反推源。即使目标为空仍写滚动参数；随后设 begun/节点滚动位，再依次加入两条脏区。失败可跳过输出写入并保留已发布状态；未通过矩阵门正常写 false。候选 Core 检索仅定位 `Direct3D9SurfaceRenderTarget.cs:878` 的 ScrollBlt 消费层，未定位同一预计算；待核旋转/空区/双轴与添加失败时的参数、结果及 B04 忽略 HRESULT 的交接。

<a id="q30-b14"></a>
## B14 · 滚动判据与状态查询

F054:M016（1256–1267）短路检查节点可滚动、存在帧参数、scroll bag 已报告运动、无 effect 和尚未 begun；不改变状态，矩阵检查留 B13。F055:M009（133）只检查帧参数非空，M010/M011（134–135）原样返回 completed/begun。B04/B05 区分进入和退出后行为；未见同层候选判据（B13 搜索仅命中 ScrollBlt）。待证重复滚动、effect、节点退出前后以及帧状态复位。

<a id="q30-b15"></a>
## B15 · 脏区访问与效果计数

F055:M007/M008（102–111）分别借出根累积器未膨胀矩形指针和读取计数；不复制或转移所有权。M012（183–186）以计数非零判效果，M013（188–191）递增，M014（193–197）递减后断言非负，非运行时下溢恢复。B03 清零、B04/B05 按节点配对。候选 `GeneratedVisualRenderer.cs:16–55` 持局部绘制列表/图层，不见根区借用或相同计数门。待证结果失效时点、嵌套 effect 及异常再用。

<a id="q30-b16"></a>
## B16 · 清零分配与归还

F055:94 展开 `MemUtils.h:229–233`：M001/M002 标量和数组均将 ProcessHeap、本类计量与字节数传给 WPFAllocClear；M003/M004 将地址交同堆 WPFFree，无本地判空或 HRESULT 转换。B02 只证标量，候选 `GeneratedVisualRenderer.cs:16–28` 的托管集合非同对象堆。待核实际计量、分配失败、清零与匹配释放。

<a id="q30-b17"></a>
## B17 · 定位构造与删除

F055:M005（94；`MemUtils.h:234`）清零调用方缓冲 cb 字节并返回同址，不分配或检查容量；M006（模板 235）忽略第二参数，把首地址交 ProcessHeap 的 WPFFree。B02 为普通 new，候选 B16 托管列表无这对入口。待核实际定位调用与失败时堆责任，不能以同址推导释放安全。

<a id="q30-s01"></a>
## S01 · F054 编译与诊断支持

F054:17–19 引 PCH 并定义 Mem 计量；`uce.vcxproj:81` 编入、Q29 PCH 聚合 `uce.h:76`。计量由 F055:70/94 配对和消费。199–201、497–501 的 DBG==1 分支记录/校验 dirty 嵌套，301 附近 DBG 分支防误用旧局部指针；都归原遍历定义，不增键。候选 `GeneratedVisualRenderer.cs:24–31` 是失败诊断而非这些检查。待证生效配置、计量及实际断言；不从静态工程条目推定两架构。

<a id="q30-s02"></a>
## S02 · F055 声明与布局支持

F055:55–63 的 ScrollArea 由调用方提供、B13 写出、B04/B05 消费，非所有权转移。70/94 配对 F054 计量并展开六个分配实例，83–86 仅 DBG==1 的 friend；其余外部声明回连对应定义，122 的默认 FALSE 不另立键。200–239 的根累积、两坐标栈、walker/bounder 指针、借用 scroll 与 effect 计数由 B01–B15 消费。`uce.h:76` 聚合声明；候选 B03/B13 的冻结树与底层 ScrollBlt 不能代证布局或栈耦合。待证字段/坐标 ABI、复用与失败栈寿命。

<a id="q30-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L17) ↔ [队列](../../plans/m02-composition/queue-002.md#L14) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q30-expansion-next) ↔ [签名及支持](../../checklists/m02-composition/methods-q30.md) ↔ 本账。F054:M001–M016 为 16 个类外定义，F055:M001–M014 为 8 个显式内联及 6 个清零堆实例；B01–B17 共 30 个已勾定义，S01/S02 不增键。声明、条件诊断和共享模板不重计；本组无遗漏、重复或未分派。M02/C/Q30 保留失败与复用、滚动/缓存/dirty、配置/ABI 和候选映射待证。父门不勾，四格 NotRun，Stage3GlobalLocked。
