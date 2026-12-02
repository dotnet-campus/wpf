# M03/B/Q12 画刷实现器证据账

[签名与待证](../../checklists/m03-resources/methods-q12.md) · [索引](../../checklists/m03-resources/q12-expansion-index.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/B/Q12。

<a id="q12-b01"></a>
## B01 — 三种构造（3 方法）

F022:M008（269–277）置实现及 meta 槽 NULL，将内嵌 solid 设透明；M015（522–528）沿用基初始化，额外借用画刷且清自有 effects 槽；M023（806–811）沿用基初始化，清两个 effect 相关槽。三体不新增引用、HRESULT、设备调用或锁，画刷借用寿命由调用方保证。原 `BrushRealizer.cpp:97–122,135–159` 分别创建资源/即时实现器，工厂负责 AddRef；构造体不负责发布。候选 `Direct3D9ImmediateBrushRealizer.cs:46–93` 接收现成 solid 和委托，验证输入并将 solid 设透明；不证内嵌对象、反向借用或同一 ABI。验收分资源/即时初态、透明色、零效果和借用期限；实际绑定与生命周期待证。静态 Reviewed。

<a id="q12-b02"></a>
## B02 — 基类析构（独占）

F022:M009（289–292）仅对当前非空画刷执行 ReleaseInterfaceNoNULL；不恢复 meta，也不释放派生 effect 字段。`SetRealizedBrush:318` 经 ReplaceInterface 保存引用；先恢复 meta 的协议另见后续批，不能从空指针析构推出失败恢复。无本地 HRESULT、锁或直接设备调用，Release 可间接触发销毁。候选 `Direct3D9ImmediateBrushRealizer.cs:222–230` 先清槽再通过委托归还画刷，完整回收路径不同于原基析构。验收核空/非空、同对象换入及仍有 meta 工作时拥有份额；实际调用时序和 ABI 待证。静态 Reviewed。

<a id="q12-b03"></a>
## B03 — 资源实现器析构（独占）

F022:M016（539–542）仅释放非空 `m_pBrushEffects`，不对所借画刷 Release；构造借用与基析构分别见 B01/B02。F022:756–764 的惰性 `MILCreateEffectList` 是 effects 引用生产边，F015:25–28 是画刷拥有者释放实现器的边。无本地 HRESULT、设备、锁或通知。候选即时实现器生命周期与资源实现器不同，不能证明这一反向借用。验收空/已建列表、外持引用及画刷先后顺序；静态 Reviewed，实际映射待证。

<a id="q12-b04"></a>
## B04 — 即时实现器析构（独占）

F022:M024（823–826）只归还非空 `m_pIEffectList`；随后按语言析构执行 B02，未在本体恢复 effect meta。空效果合法，无错误码、本地锁/设备动作。候选 `Direct3D9ImmediateBrushRealizer.cs:206–229` 在首次 Release 先恢复两个 meta 槽，再清并归还 effects/brush；第二次不重复释放。原析构与候选显式恢复的先后差异须按实际消费链验证，不能从原派生空槽推断整体清理等价。验收核有/无效果、已替换中间纹理及引用次序。静态 Reviewed。

<a id="q12-b05"></a>
## B05 — 资源实现器工厂（独占）

F022:M003（97–122）以画刷借用创建 R，NULL 经 IFCOOM，失败不写有效输出槽；成功 AddRef 并将引用交调用者，清局部后 Cleanup 不重复释放。`brush.cpp:50–59` 以缓存槽接收并额外向外部调用者 AddRef，B03 释放效果而非所借画刷。本地无锁、通知或直接设备请求。候选 `Direct3D9ImmediateBrushRealizer.cs:46–93` 是即时构造，非资源缓存工厂映射。验收核首次成功与内存不足输出、缓存及反向借用期限；实际绑定/ABI 待证。静态 Reviewed。

<a id="q12-b06"></a>
## B06 — 已实现画刷工厂（独占）

F022:M004（135–163）普通 new 即时实现器，空值经 IFCOOM、输出槽不写；成功 AddRef，调用 SetMILBrush 承接所给画刷、可空效果与 skip 标志，然后移交引用。局部指针清零后不重复释放；本体无显式锁或设备动作，引用和 meta 调整交 B23。原 `hwsurfrt.cpp:1633` 实为纯色重载（B07），不能作为本重载的直接调用；已搜索 WpfGfx/core 的限定调用，未定位本重载的直接消费者。候选 `Direct3D9ImmediateBrushRealizer.cs:46–100` 分开验证构造和 SetBrush，不证同一 HRESULT/out ABI。验收核 OOM、空效果、skip 与真实发布/引用余额。静态 Reviewed。

<a id="q12-b07"></a>
## B07 — 纯色即时工厂（独占）

F022:M005（177–199）与 B06 共享 new/IFCOOM/加引用/移交链，仅用 SetSolidColorBrush 配置输入色，不接收 effect/skip 参数。OOM 未写槽，无本地锁、回调或设备调用；具体 solid 处理归 B24。`hwsurfrt.cpp:1633–1646` 实际传颜色，在成功分支才 FillPath。候选 `Direct3D9ImmediateBrushRealizer.cs:46–93` 接收外部 solid 及设色委托，不证该原 factory。核颜色、失败无绘制与所交引用，实际 ABI 待证。静态 Reviewed。

<a id="q12-b08"></a>
## B08 — 空画刷工厂（独占）

F022:M006（212–231）使用 B06 的分配、OOM 与移交协议，但不设置画刷/效果，保留 B01 的空实现与内嵌透明色初态；成功交付的是非空实现器，不是 NULL 对象句柄。`drawingcontext.cpp:101` 将它缓存；候选 `Direct3D9ImmediateBrushRealizer.cs:39–46,92–95` 的默认槽和透明色近似，未证同一缓存消费者。无本地锁、设备或回调；核 OOM 不写槽、成功时空实现与有效对象并存、引用归属。静态 Reviewed。

<a id="q12-b09"></a>
## B09 — 借用 getter（2 方法）

F023:M001（101）直接返回当前画刷的 const 借址，不换透明色；F023:M014（240–246）将当前 effect list 写有效输出槽，NULL 仍成功；都无 AddRef、锁、分配或设备调用。F022:897 的能力查询使用无参 getter；`hwsurfrt.cpp:861,1063` 是 effect 虚消费，不能把资源实现器重载算在本批。候选 `Direct3D9ImmediateBrushRealizer.cs:95,135` 提供效果读取和带布尔选项的画刷获取；未证明相同生命周期或 ABI。核空值、释放/替换后借用边界及两个原重载区别。静态 Reviewed。

<a id="q12-b10"></a>
## B10 — 画刷与不透明度（2 方法）

F022:M011（368–383）正常借出当前画刷；仅空槽且布尔为真时借出内嵌 solid，不写缓存。候选 `Direct3D9ImmediateBrushRealizer.cs:135–142` 同样空值回退，但释放态抛异常、solid 外来。M007（244–258）只读位图画刷 opacity；空或非位图返回 1，`BrushRealizer.cpp:745–752` 据此决定是否需要效果列表。无引用迁移、锁、HRESULT 或直接设备操作。核空/非空与布尔组合、位图/非位图值及借用时长，实际映射仍待证。静态 Reviewed。

<a id="q12-b11"></a>
## B11 — 资源实现器能力查询（3 方法）

F022:M018（656–663）转发布局上下文及非二次幂平铺；M019（676–679）无参转发源裁剪；M020（695–710）调试断言 context 非空，再转发整源裁剪查询。三体依赖 B01 的借用画刷存活，不持有或改对象、无 HRESULT/锁/直接设备动作；虚调可能进入派生逻辑，基类默认值见 [Q08 B01](q08-brush.md#q08-b01)。候选 `Direct3D9ImmediateBrushRealizer.cs:144–148` 用已有实现判断，不能代替资源侧转发。验收区分未实现与已实现、上下文为空前提及裁剪查询顺序；实际映射待证。静态 Reviewed；已补回读证据、三个勾选、待证、计数和续接。

<a id="q12-b12"></a>
## B12 — 即时实现器能力（3 方法）

F022:M027（888–903）不读 context，空实现返回 false，否则询问画刷平铺能力。M028（916–933）仅非空位图才查询裁剪；M029（949–961）断言已确认有裁剪，再取位图的整源标志，不以断言提供发布版拒绝。都借用实现，不持引用、不写状态或直接访问设备。候选 `Direct3D9ImmediateBrushRealizer.cs:143–166` 使用对应委托，释放态均拒绝，且 M029 前提在候选表现为显式异常。核空/非位图、有裁剪、误序及释放态，实际映射待证。静态 Reviewed。

<a id="q12-b13"></a>
## B13 — DBG 效果诊断（独占）

F022:M001 在 DBG（1202–1249）允许空列表，读取条目数、断言不超过三项，再分别计数 AlphaScale/AlphaMask，重复触发断言，未知项 RIPW；读取失败提前结束且不对外提供 HRESULT。非 DBG（31）为空体。`SetMILBrush:845` 是实际调用；该签名无引用接管、本地锁、设备动作或有效列表写入。候选 `Direct3D9ImmediateBrushRealizer.cs:97–100` 的释放态/空画刷检查不是同一诊断；后续核实际构建分支、未知/重复项及读取失败的诊断，不能把断言当发布版校验。静态 Reviewed。

<a id="q12-b14"></a>
## B14 — AlphaScale 提取（独占）

F022:M002（45–85）先把有效输出写 1.0，空/零项成功保留；一项时读取指定大小的参数并写 scale，不钳值；DBG 才断言 CLSID，超过一项仅断言且不读取。GetCount/GetParameters 的 HRESULT 传播，失败输出仍为默认值。列表是借用，无引用迁移、锁或设备动作。WpfGfx/core 同名搜索仅得定义，未证直接消费；候选 C10 的 AlphaScale 邻近处理不能证明此 helper 路由。核空/单/多项、读取失败和标志分支；静态 Reviewed，映射待证。

<a id="q12-b15"></a>
## B15 — 画刷设置与 meta 发现（独占）

F022:M010（308–355）先断言旧 meta 槽为空，再 ReplaceInterface 更新画刷持有引用；仅允许检查时且为非空位图才经纹理 QI 捕获 meta 引用。DBG 强制执行检查，并在原 skip 为真时断言槽仍空；发布版按 skip 跳过。QI 失败不返回 HRESULT，预期 E_NOINTERFACE，画刷已替换，不回滚。无本地锁或设备调用。`SetMILBrush` 与资源实现路径消费本体；候选 `Direct3D9ImmediateBrushRealizer.cs:97–121` 先要求空状态并通过委托查 meta，不承诺替换已占槽。核旧槽前提、普通/位图、skip 与 QI 失败时的引用与状态。静态 Reviewed，实际 ABI 和调用前提待证。

<a id="q12-b16"></a>
## B16 — 基类实现资源清理（独占）

F022:M012（396–408）先虚调 RestoreMetaIntermediates，再 ReleaseInterface 归还并清当前画刷槽；原派生/资源可能仍持独立引用，并非保证对象销毁。`drawingcontext.cpp:1218,1279,1285` 是虚消费，`ShaderEffect.cpp:884` 亦调用。无本地错误码、锁或直接设备操作，虚恢复与 Release 可有间接副作用。候选 `Direct3D9ImmediateBrushRealizer.cs:206–229` 的 Release 也先恢复，但包含效果和最终状态生命周期，不等于本体。核有/无替换、重复清理及外部引用，实际映射待证。静态 Reviewed。

<a id="q12-b17"></a>
## B17 — 基类 meta 恢复（独占）

F022:M013（423–426）仅委派 PutBackBrushMetaIntermediate，不恢复效果槽；即时类另覆写（B26），本体无 HRESULT、加锁或直接设备操作。B16 和 `metart.cpp:816–820,1018` 是虚消费；具体引用移交归 B19。候选 `Direct3D9ImmediateBrushRealizer.cs:200–204,233–247` 恢复双槽且对已释放态拒绝，不等同原基类。核无槽、刷槽和派生有双槽三路，实际调用与寿命待证。静态 Reviewed。

<a id="q12-b18"></a>
## B18 — 画刷 meta 替换（独占）

F022:M014（450–483）无 meta 槽直接 S_OK。有槽时依有效位图前提，用 cache index/目标显示选择借用子目标，再取持引用的位图。任一步 IFC 失败都在替换之前返回；成功才 Release 原纹理并以 NoAddRef 安装所得引用，保存的 meta 槽供 B19 恢复。本体无锁，不证明失败底层是否写临时输出。候选 `Direct3D9ImmediateBrushRealizer.cs:168–185` 传给替换委托，未证相同引用转移与设备行为。核空槽、设备选择、两类失败及换纹理的引用余额。静态 Reviewed，实际绑定待证。

<a id="q12-b19"></a>
## B19 — 画刷 meta 原位归还（独占）

F022:M036（497–511）槽空无操作；非空时依位图画刷前提，Release 当前纹理，NoAddRef 安装保存的 meta 引用并清槽；没有 HRESULT 或设备调用，本地不加锁。B17 为直接调用，B18 提供替换边，B15 是保存引用者。候选 `Direct3D9ImmediateBrushRealizer.cs:233–240` 清槽后调用恢复委托，先后与原不同，重入/异常时不能当等价。核首次、无槽、再次调用及实际引用归还。静态 Reviewed。

<a id="q12-b20"></a>
## B20 — 资源画刷实现（独占）

F022:M017（560–643）虽共享接口允许空 context，本实现断言非空并解引用；重置 creator 使用状态，写 creator、合成模式和适配器，仅非 3D 时覆盖采样变换/裁剪。调用限定基类清理（内部恢复仍为虚调），再借出画刷实现、经 B15 持新引用并做 B18 替换。失败传播但不复原 context 或已保存引用；原资源借用及派生缓存见 [Q08 B07](q08-brush.md#q08-b07)，非本体新锁。候选即时实现 `Direct3D9ImmediateBrushRealizer.cs:168–196` 处理已存画刷，不能替代此 context 生产路。验收核 2D/3D、真实 creator/adapter、取实现及 meta 两阶段失败和引用。静态 Reviewed，实际映射待证。

<a id="q12-b21"></a>
## B21 — 资源实现器清理（独占）

F022:M021（722–727）先走限定 B16，再通过有效借用资源调用画刷的 FreeRealizationResources（[Q08 B02](q08-brush.md#q08-b02)），并不持有该资源引用；先归还当前实现再由派生画刷清临时状态。无独立错误码、锁或直接设备操作。原 `drawingcontext.cpp:1218` 虚消费，候选即时 Release 不具有资源反向调用。验收核外持引用、派生临时面及实际调用先后。静态 Reviewed。

<a id="q12-b22"></a>
## B22 — 资源效果列表借用与重建（独占）

F022:M022（739–795）读 B10 opacity；恰为 1 时写 NULL 并成功（不清已有列表）。否则惰建并持有列表，每次 Clear 后加一条 AlphaScale，成功借出，不 AddRef；创建/Add 失败经 IFC，不写调用者输出，Add 失败时旧列表已清。`hwsurfrt.cpp:861,1063` 为虚调用消费，候选即时 `Effects` getter（`Direct3D9ImmediateBrushRealizer.cs:95`）不重建资源列表。无本地锁或设备动作。验收核默认/异值（含未钳制值）、重复查询和失败的输出与内部状态、借用期限。静态 Reviewed，实际映射待证。

<a id="q12-b23"></a>
## B23 — 即时画刷及效果设置（独占）

F022:M025（838–849）断言效果槽未占用，先作 B13 诊断，再经 B15 设画刷、B27 设效果，两边同传 skip；效果可空。没有 HRESULT、锁或独立回滚，引用变化归被调方法。F022:152–156 是即时工厂消费。候选 `Direct3D9ImmediateBrushRealizer.cs:97–121` 有显式已释放/空画刷/空状态校验，随后加引用和委托探测，区别于原断言及调度。核有效空槽、空效果、skip 和真实引用/ABI，静态 Reviewed。

<a id="q12-b24"></a>
## B24 — 即时纯色设置（独占）

F022:M026（862–874）断言无效果，直接设内嵌 solid，再经 B15 留实现引用并传 skip=true；效果字段最后置空，不为被违反的非空前提释放旧效果。空 pColor 不属有效输入，无 HRESULT、锁或设备动作。F022:191 是纯色工厂使用点；候选 `Direct3D9ImmediateBrushRealizer.cs:124–132` 显式要求未释放和干净状态，再设外来 solid 并增加引用。验收核颜色、旧状态拒绝差异、引用与效果为空。静态 Reviewed，实际映射待证。

<a id="q12-b25"></a>
## B25 — 即时实现（独占）

F022:M030（978–1012）将 InvalidToken 映为软件索引，原目标显示不变；先调用 B18 换画刷，再换效果，第一步失败即停止、第二步失败不撤销第一步。context 和状态未读，creator 未使用，本体不新增锁或持有参数引用。候选 `Direct3D9ImmediateBrushRealizer.cs:168–197` 有同序委托和失败早退，另拒绝释放态。核索引回退、显示传递、两类失败及清理协议；实际资源映射待证。静态 Reviewed。

<a id="q12-b26"></a>
## B26 — 即时双槽恢复（独占）

F022:M031（1024–1030）先限定调用基类恢复画刷，再恢复效果资源；B17/B19 给出刷槽归还，效果归 B29。无独立 HRESULT、锁、直接设备调用或新引用。候选 `Direct3D9ImmediateBrushRealizer.cs:200–204,233–248` 同序恢复但先清各槽才调用委托，且公共入口拒绝已释放态。验收核单槽、双槽、重复恢复及调用失败条件；实际 ABI 待证。静态 Reviewed。

<a id="q12-b27"></a>
## B27 — 效果设置（独占）

F022:M032（1046–1106）在空槽前提下 SetInterface 留效果引用；未跳过且非空时 Verify 取资源数，只在一项时取接口并 QI meta。DBG 强制探测并核原 skip；QI 失败只断言预期，不回滚已存效果。临时 IUnknown 归还，无 HRESULT 或锁。原 B23 调用，候选 `Direct3D9ImmediateBrushRealizer.cs:106–121` 通过委托探测，不能推出原 Verify 失败安全。核空/零项/一项、skip、失败及引用余额；实际调用与 ABI 待证。静态 Reviewed。

<a id="q12-b28"></a>
## B28 — 效果 meta 替换（独占）

F022:M033（1129–1159）有 meta 才按适配器/显示找借用子目标，取得局部位图引用，再 ReplaceResource(0)，所有 IFC 失败统一归还局部引用。无槽 S_OK，不写列表；不保证底层 ReplaceResource 失败无副作用。调用者 B25，候选 `Direct3D9ImmediateBrushRealizer.cs:186–197` 为效果替换委托，不证明本地引用或相同设备选择。无本地锁。核三阶段失败、槽 0 前提与引用余额；静态 Reviewed，实际映射待证。

<a id="q12-b29"></a>
## B29 — 效果 meta 归还（独占）

F022:M034（1174–1187）无槽不做事；有槽时经基类转换借用 meta，Verify 执行 ReplaceResource(0)，再归还并清本槽。没有 HRESULT 传播，不可把 Verify 当失败早退；若 ReplaceResource 失败但诊断允许继续，槽仍会清理，实际列表结果待证。本体无锁；B26 消费，候选 `Direct3D9ImmediateBrushRealizer.cs:242–247` 先清槽再调委托，不证同一失败行为。验收核空槽、成功、失败和重复恢复的引用余额。静态 Reviewed。

<a id="q12-b30"></a>
## B30 — 普通与数组分配（4 方法）

F023:M002/M003（176）使用 R 计量，M008/M009（207）使用 I 计量；各普通/数组重载经 `MemUtils.h:222–223` 把 `cb` 交 WPFAlloc，不保证清零，合同见 [Q06 B10](q06-bitmap-resource.md#q06-b10)。无本地构造、锁、引用或设备动作。原 WpfGfx 搜两类普通/定位 new 命中 R 的 F022:106 及 I 的 146,186,220；IFCOOM 后才交付，见 B05–B08。两数组入口未证可达；候选托管构造不证本地堆。按类核 OOM、字节请求、数组实际发射及 ABI。静态 Reviewed。

<a id="q12-b31"></a>
## B31 — 普通与数组释放（4 方法）

F023:M004/M005（176，R）及 M010/M011（207，I）经 `MemUtils.h:224–225` 将各自普通/数组地址交 ProcessHeap；NULL 与正确堆前提见 [Q06 B11](q06-bitmap-resource.md#q06-b11)。包装不析构或调整数组地址，无 HRESULT、引用变更、锁或直接设备调用。原 B02–B04 是对象析构，不证明数组释放发射；B30 仅证普通分配，候选即时 Release 非归堆入口。验收分别核 R/I 的普通/数组重载和同堆唯一归还。静态 Reviewed，实际发射及 ABI 待证。

<a id="q12-b32"></a>
## B32 — R 定位原址（独占）

F023:M006（176 → `MemUtils.h:226`）原样返回调用者提供的有效地址，不读写缓冲、分配、加锁或交接所有权；`cb` 不参与结果。B30 仅定位 R 普通 new，候选托管构造不证原址。核重载选择、同址、容量与对齐；静态 Reviewed，实际 ABI 待证。

<a id="q12-b33"></a>
## B33 — R 匹配定位释放（独占）

F023:M007（176 → `MemUtils.h:227`）忽略第二参数，首址交 ProcessHeap，NULL 不实际归堆，无状态恢复、HRESULT 或锁。只有选中匹配重载且初始化抛出才可能调用，B30 的普通 new 和候选效果回收不证明该边。核异常配置、同堆来源及失败唯一释放；静态 Reviewed，实际发射待证。

<a id="q12-b34"></a>
## B34 — I 定位原址（独占）

F023:M012（207 → `MemUtils.h:226`）与 B32 同合同，但独立 I 宏实例：只返 pv，不写、分配、加锁或接管所有权。B30 对 I 仅定位三条普通 new；候选即时构造不证定位原址。核 I 的实际选中重载、同址及缓冲容量；静态 Reviewed。

<a id="q12-b35"></a>
## B35 — I 匹配定位释放（独占）

F023:M013（207 → `MemUtils.h:227`）与 B33 同属 ProcessHeap 匹配释放，但独立 I 调用点；忽略第二指针，NULL 不归堆。无错误码、锁、设备或状态复原。B30 的 I 普通工厂不能证明异常匹配释放；候选即时 Release 也不是此边。核实际定位初始化失败、异常配置与堆源；静态 Reviewed。
