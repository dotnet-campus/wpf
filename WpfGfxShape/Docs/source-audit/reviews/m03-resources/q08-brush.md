# M03/B/Q08 画刷基类组账

[签名及待证](../../checklists/m03-resources/methods-q08.md) · [队列](../../plans/m03-resources/queue-001.md#L18) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。

<a id="q08-b01"></a>
## B01 — 默认能力及类型查询（5 方法）

F016:M008 只匹配 TYPE_BRUSH，具体类型由派生覆写；`htslave.cpp:167–185` 的虚查询借出资源。M009/M010 默认 false，不据此推断派生无需非二次幂平铺或源裁剪；M011 断言虚查询已确认源裁剪，随后恒 true，不能将断言视作发布版拒绝。`BrushRealizer.cpp:655–705` 是三项虚查询转发边。M013 恒 false，不把当前资源视作静态不透明；WpfGfx/core 搜 `->IsConstantOpaque(` 未得此拼写的直接消费者。五体无引用、分配、锁、设备、HRESULT 或状态改变（M011 断言可虚调）。候选 `GeneratedBrushResources.cs:105–121` 为资源类型及枚举判据，不证原五项调度；需追具体软硬消费者，验收基/派生类型域、平铺/裁剪调用前提及不透明默认。静态 Reviewed，映射和 ABI 待证。

<a id="q08-b02"></a>
## B02 — Dirty 与默认状态钩子（4 方法）

F016:M007（30–33）不保留组合，只置 dirty；`resslave.h:166–169` 为位赋值。M012（82–87）无条件 TRUE，`brush.cpp:89–101` 在未 dirty 时仍询问并据真重做。M014（117–119）空体，不能替代派生释放，`BrushRealizer.cpp` 的虚调用按实际类型执行。M015（123–130）忽略发送者/事件位，置 dirty 并返回 TRUE，`resslave.cpp:82–96` 说明返回值控制通知向上冒泡。各体不接管引用，无 HRESULT、锁、直接设备或显式回调调用。候选 `GeneratedProtocol.cs:599–614` 的版本与通知不等于原 dirty 位；`GeneratedBrushResources.cs:267–277,335–349` 显示版本参与缓存键及提交，并非基类恒真规则。验收分别核首次、每次默认重做、通知再次置脏与派生释放路径。静态 Reviewed，实际消费、线程与 ABI 待证。

<a id="q08-b03"></a>
## B03 — 动画与基础值（3 方法）

F016:M016（137–145）有动画时将值复制到局部 double，否则原样返回基础值；`valueres.h:49–53` 当前特化返回 S_OK，本体不传播该状态。M018（170–180）、M019（182–192）有动画时借出内部地址（`valueres.h:55–58`），否则返回原基础地址，不 AddRef 或写对象。实际消费分别见 `radialgradient.cpp:396–399`、`solidcolorbrush.cpp:58`、`lineargradient.cpp:231–232`；后两者立即解引用，非空有效源是调用方前提。无锁/设备或本地分配。候选 `GeneratedBrushResources.cs` 具体画刷及动画值仅作 C1 入口，不推断基类指针合同映射。验收核无动画、有动画、替换后的取值及借址期限；实际 ABI/消费待证。静态 Reviewed。

<a id="q08-b04"></a>
## B04 — 不透明度（独占）

F016:M017（147–168）通过 `CurrentValue.h:76–116,177–188` 先基值再可选动画，类型辅助失败经 IFC，调用方输出不写；成功 ClampAlpha 后转 float，非空输出断言不是错误返回。无所有权、锁、设备。原消费者 `solidcolorbrush.cpp:52–58`、`tilebrush.cpp:619`；候选 `GeneratedBrushResources.cs:260` 仅表达动画回退，实际钳制须按消费者核。验收核有/无动画、异常类型与失败输出，以及边界/非有限不透明度和精度。静态 Reviewed，映射待证。

<a id="q08-b05"></a>
## B05 — Realizer 析构释放（独占）

F015:M001（25–28）析构只释放自有 `m_pBrushRealizer`，NULL 跳过，不归还由派生持有的当前实现（F016:201–206）。`BrushRealizer.cpp:97–122,522–526` 证缓存侧取得引用而反向只借画刷；不能从析构推出外部持有者可安全越过画刷寿命。无本地 HRESULT、锁、通知或直接设备动作。候选 `Direct3D9ImmediateBrushRealizer.cs:20` 为邻近类型，未证同一缓存所有权。验收空/非空缓存及有外部引用时的释放与借用期限；静态 Reviewed。

<a id="q08-b06"></a>
## B06 — Realizer 获取（独占）

F015:M002（40–63）不读 context，缓存空时 `BrushRealizer.cpp:97–122` 创建并交付一份引用给缓存，若 OOM 则不写调用者输出；缓存已有值时不创建。成功写缓存对象再 AddRef，调用方须归还；反向画刷借用见 B05。原消费 `ShaderEffect.cpp:863`、`drawingcontext.cpp:5535`。本地不加锁、不直接接触设备；候选 ImmediateRealizer 只作邻近入口，不证缓存与引用交付。验收首次、复用、OOM 与两份引用余额，实际消费及 ABI 待证。静态 Reviewed。

<a id="q08-b07"></a>
## B07 — 画刷实现及失败重试（独占）

F015:M003（79–144）dirty 或上下文改变才虚调实现；成功清 dirty，不透明优化只在 SourceOver 且明显零 alpha 时置空，其他组合不套用。失败清输出、置 dirty 以便下次重试，不声称还原派生写入。非空输出借用，派生持引用，无本地锁或设备调用；`BrushRealizer.cpp:623` 为消费。候选缓存版本见 B02，不是同一重试或零 alpha 合同。验收核 cache hit、上下文变更、失败后重试、组合模式及借用期限。静态 Reviewed，实际消费待证。

<a id="q08-b08"></a>
## B08 — 普通/数组清零分配（2 方法）

F016:M001/M002（28 → `MemUtils.h:230–231`）分别转发普通/数组字节数，使用本类计量 tag；清零、零长及 NULL 复用 [Q01 B02](q01-affine-transform3d.md#q01-b02)。本体无对象初始化、引用、锁或设备。搜原 WpfGfx 的本类普通/定位 new 和限定 operator 无命中，基类有纯虚（F016:99–101,132–135）；Q04 工厂分配具体类且有自身堆宏，不迁入。候选抽象资源 `GeneratedBrushResources.cs:105–108` 不证原生堆。若定位实际继承分配，核清零、OOM 和数组 ABI。静态 Reviewed。

<a id="q08-b09"></a>
## B09 — 普通/数组释放（2 方法）

F016:M003/M004（28 → `MemUtils.h:232–233`）裸地址归 ProcessHeap，NULL 跳过底层归堆，复用 [Q01 B03](q01-affine-transform3d.md#q01-b03)。不含析构、数组地址调整、HRESULT、锁或设备。B05 是本类析构，`milcom.cpp:43–60` 是普通删除上游，未证明实际发射本类释放；候选托管资源不证裸堆替换。核重载、归堆及数组 ABI，静态 Reviewed。

<a id="q08-b10"></a>
## B10 — 定位清零（独占）

F016:M005（28 → `MemUtils.h:234`）先写 `cb` 字节零再同址返回；零长无写，不证明空址可构造。缓冲容量、对齐与寿命由调用方保证，不转移所有权，不分配、加锁或访问设备。B08 否定本类同名直接调用的已搜索边，候选抽象构造不等价。核实际派生调用、写范围及清零时序；静态 Reviewed，ABI/映射待证。

<a id="q08-b11"></a>
## B11 — 匹配定位释放（独占）

F016:M006（28 → `MemUtils.h:235`）忽略第二指针，把首地址交 ProcessHeap；NULL 不归堆，不撤销清零，无 HRESULT、锁或设备操作。须有已选择的匹配重载才可能因初始化异常调用，非匹配堆的借用块不可交还。B08 未证实际定位入口，候选最终生命周期不是此边。验收定位派生或限定调用，核异常配置、堆源及一次释放；静态 Reviewed，实际绑定待证。

<a id="q08-s01"></a>
## S01 — F015 PCH 与计量（独占）

F015:1–24,29–39,64–78,145–146 无额外定义。19 行 PCH，21/23 行计量初始化；`resources.vcxproj:42–62` 登记输入及 PCH。`AvalonDebugP.h:192,214–235` 启用时挂 `MILRender → BrushResource → CMilBrushDuce`，禁用为空，F016:19 声明、28 堆宏消费。候选抽象画刷资源不是计量入口。核实际配置/绑定及归账。

<a id="q08-s02"></a>
## S02 — F016 声明及布局

签名表所列支持段为注释、访问段、成员和声明，`resources.h:85` 消费。F016:99–101,132–135 两纯虚不计，派生定义另归；43–46,89–92,103 配对 F015。计量声明与 S01 配对，F016:198 缓存 realizer 由 B06 建立和 B05 归还，206 是派生持有的借用地址，由 B07 更新。无额外本地体；候选抽象画刷不是原布局证明。实际包含及 ABI 待证。

<a id="q08-reconciliation"></a>
## 组末局部双向对账

[物理 F015/F016](../../inventory/m03-resources/files-001.md#L26) ↔ [Q08](../../plans/m03-resources/queue-001.md#L18) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q08-expansion) ↔ [签名/支持/待证](../../checklists/m03-resources/methods-q08.md)。F015 三定义归 B05–B07，余行 S01；F016 13 个显式内联归 B01–B04，六堆宏键归 B08–B11，余行 S02。未重复计派生、纯虚、外部占位声明、共享宏体及候选。22 定义各有唯一批锚，两支持片闭环；映射、线程、计量和有效 ABI 未验收。只勾局部对账，队列转 Q09。
