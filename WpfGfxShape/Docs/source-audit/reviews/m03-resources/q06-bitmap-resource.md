# M03/I/Q06 位图源紧凑静态证据账

[签名及待证](../../checklists/m03-resources/methods-q06.md) · [原队列](../../plans/m03-resources/queue-001.md#L16) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/I/Q06，Q46 等仅交叉引用。

<a id="q06-b01"></a>
## B01 — 内容与类型查询（2 方法）

F012:M007（42–45）仅判断位图接口非空，不等于像素或尺寸有效；`imagebrush.cpp:136` 据内容门判断是否继续。F012:M008（57–60）接受 `TYPE_BITMAPSOURCE`、`imagesource.h:60` 基类 `TYPE_IMAGESOURCE`，拒绝其余及未知值；`marshal_generated.cpp:6212,7291` 有基类查询，句柄表虚调与借用语义见 `htslave.cpp:167–185`。两者不变更引用、无 HRESULT、锁、回调或设备行为。候选 `GeneratedBitmapSourceResource.cs:47–62` 的零指针和具体标签只证状态/构造，不证明所有图像消费等价。验收区别空槽、非空但未证有效像素及错误类型，追真实基类消费和候选空源分支。静态 Reviewed；实际映射、对象寿命和 ABI 待证。

<a id="q06-b02"></a>
## B02 — 空位图源构造（1 方法）

F011:M005（143–146）显式置 m_pIBitmap 为 NULL，不读或保留组合指针，不依赖 F012 的非清零分配；基 `CMilImageSource` 无显式构造，`resslave.h:52–60` 清 flags，`milcom.cpp:20–23` 引用数初为零。本体无 HRESULT、锁、通知或设备操作；`generated_resource_factory.cpp:324–326,341–345` 独立查 OOM，再 AddRef 并发布。候选 `GeneratedBitmapSourceResource.cs:47–62` 空槽得到零指针，只证默认态，不能替代原生布局。验收追两边工厂，确认未设置源时无内容、分配失败不发布且构造不取得组合所有权。静态 Reviewed，实际绑定与 ABI 待证。

<a id="q06-b03"></a>
## B03 — 析构与位图引用（1 方法，独占）

F011:M006（156–159）对自身持有的位图调用 ReleaseInterface，空槽无资源可释放；非空减持有引用，不代表其他引用同时结束。`milcom.cpp:43–60` 的末次资源 Release 进入删除；本体无 HRESULT、显式锁、设备或通知调用，但 COM Release 可间接销毁对象。候选 `GeneratedBitmapSourceResource.cs:141–146` 先脱离源槽再 Retire，与直接 Release 实现形态不同；需续查槽和租约交叠时机。验收区分从未更新、已有位图及消费仍持引用，核两边仅释放自身份额且未提前释放活跃位图。静态 Reviewed，实际寿命、线程及 ABI 待证。

<a id="q06-b04"></a>
## B04 — 位图源替换（1 方法，独占）

F011:M002（59–81）接收传输已持有的包装位图，句柄表参数未用；非空经类型转换及 ReplaceInterface 替换自有引用，空值不替换。无论该方法内成功或空值失败，Cleanup 先通知再归还传输引用，没有本地锁；上游 `generated_process_message.inl:262–289` 的句柄拒绝不同于进入该方法，不能继承清理结论。原生转换依赖已约定的包装类型，不证明候选对象布局。候选 `GeneratedBitmapSourceResource.cs:98–139` 经 QI 获取自有接口，失败保留旧槽，成功换槽并退役旧槽；通知和传输 Release 在 finally，`FrozenBitmapLease.cs:24–50` 对仍被 pin 的旧槽延后归还。未来验收分别核空源、同源/换源、活动租约及接口不受支持时旧状态、通知与引用余额；实际 ABI、线程、传输入口待证。静态 Reviewed。

<a id="q06-b05"></a>
## B05 — 位图失效与通知（1 方法，独占）

F011:M003（83–107）有源才调用 AddDirtyRect；标志非零借用包内矩形，否则传 NULL；不在本层裁剪/复制、不变更持有引用，不增加锁。无源返回成功仍通知；底层 HRESULT 经 IFC 返回且失败仍走通知。`generated_process_message.inl:291–319` 先查句柄，拒绝不进入此合同。候选 `GeneratedBitmapSourceResource.cs:65–90` 在已释放或长度错误时不走本分支，在有效包中据源和标志选择调用、通知及返回码。矩形边界及缓存可见效果属于下游；以空源、有源全量/局部、底层失败区分验收，另证真实接口 ABI、通知轮次和包绑定。静态 Reviewed。

<a id="q06-b06"></a>
## B06 — 位图接口引用交付（2 方法）

F012:M010（80–87）由空局部槽用 SetInterface 为当前位图取得调用者引用；为空时仍返空。M011（89–96）复用同一获取逻辑，写有效输出槽，空源仍是 S_OK，不是未初始化错误。两体不验证像素、无本地锁/通知或设备调用，非空交付须由调用者 Release。候选 `GeneratedBitmapSourceResource.cs:52–62 → FrozenBitmapLease.cs:14–21,59–70` 先 pin 后 AddRef 并解除 pin，空槽返 0；`GeneratedVisualRenderer.cs:924–926` 的类型分派消费，未证同一输出 ABI。验收核空源返回、非空的一次引用交付以及换源期间所得旧引用的寿命；实际线程、ABI 和消费待证。静态 Reviewed。

<a id="q06-b07"></a>
## B07 — 位图像素边界（1 方法，独占）

F011:M004（109–128）不用 pBounder；无源返回 WGXERR_NOTINITIALIZED，不写矩形；有源借指针调用 `rtutils.cpp:344–366`，GetSize 成功后写 `(0,0,float(width),float(height))`；失败未写。此处无 DPI 换算，UINT 转 float 可舍入，不处理零尺寸专门分支。无新增引用、锁、通知或设备动作。候选 B06 提供位图获取，`Direct3D9BitmapColorSource.cs:243–250` 有独立尺寸查询，但未证是原边界 API 的替换边；不能把该查询的调用合同当等价。验收须定位真实构图消费，对比未初始化、底层失败、零尺寸和大尺寸，以及边界单位。静态 Reviewed，实际映射与 ABI 待证。

<a id="q06-b08"></a>
## B08 — 位图 DPI 查询（1 方法）

F012:M009（62–77）无源返回 WGXERR_NOTINITIALIZED，未写两个输出；有源借用接口转发 GetResolution 和 HRESULT，不保证底层失败时两个输出均未变。无引用迁移、锁、通知或设备操作；`imagebrush.cpp:250–268` 才进行 double→float 和近零/负轴回退，不归 getter。候选 `GeneratedBitmapSourceResource.cs:47–62` 仅交付位图接口，Core 的 `GetResolution` 文本搜索未定位匹配 getter；消费可藏在接口调用，不能推断缺实现。验收核无源、底层失败、异向 DPI、零/负轴及真实消费路径，ABI 与映射待证。静态 Reviewed。

<a id="q06-b09"></a>
## B09 — 绘制委托（1 方法，独占）

F011:M001（31–41）直接传借用 `this`、有效 drawing context 及 wrapMode 并返回下游 HRESULT，不改引用或引入锁。`drawingcontext.cpp:1838–1884` 取位图/边界，非空才按原 wrapMode 绘制；取得的局部源引用统一释放，失败跳过后续绘制。设备动作属于下游，不由 wrapper 直接执行。候选 `GeneratedVisualRenderer.cs:924–926` 证明可取得位图源，不证明同一 wrapMode/坐标和输出。验收追绘制调用，比较空、有源、取源或绘制失败和边界采样；静态 Reviewed，映射与实际设备消费待证。

<a id="q06-b10"></a>
## B10 — 非清零分配（2 方法）

F012:M001/M002（34 → `MemUtils.h:221–223`）分别将普通/数组字节数送 WPFAlloc，不承诺清零；`MemUtils.inl:22–28,72–78` 分计量与否，`MemUtils.cxx:153–193,196–221` 证零长内部提升、计量/堆失败返回 NULL。无本地构造、所有权外迁、锁/通知或设备调用。原 WpfGfx 搜普通/定位 new 及限定 operator，仅中 `generated_resource_factory.cpp:325`；OOM 及发布见 B02，数组未证。候选托管构造不证同一堆；核实际重载、清零非合同、失败不交付及数组布局。静态 Reviewed，ABI/映射待证。

<a id="q06-b11"></a>
## B11 — 普通及数组释放（2 方法）

F012:M003/M004（34 → `MemUtils.h:224–225`）均向 ProcessHeap 转发地址；NULL 不进入 HeapFree，有效块须归匹配堆，见 [Q01 B03](q01-affine-transform3d.md#q01-b03)。此层无析构、数组地址调整、HRESULT、引用/锁或设备操作。普通路径由 B03 的最终引用释放交给编译器选重载；B10 的搜索只证普通分配，数组选中/发射仍待证。候选最终释放管位图槽，不证原生对象归堆。验收核有效地址、正确堆与一次释放，区分数组地址调整。静态 Reviewed。

<a id="q06-b12"></a>
## B12 — 定位原址返回（1 方法，独占）

F012:M005（34 → `MemUtils.h:226`）直接返 `pv`，不读写缓冲、`cb` 不参与计算，不同于 CLEAR。返回空值不代表可以在空址构造；对齐与容量由调用方保证。本层不分配、没有 HRESULT、引用、锁或设备动作。B10 仅定位普通工厂；候选托管构造不证明原址路径。若发现实际调用，先核同址及构造前无写入，再核缓冲归属；静态 Reviewed，实际调用和 ABI 待证。

<a id="q06-b13"></a>
## B13 — 匹配定位释放（1 方法，独占）

F012:M006（34 → `MemUtils.h:227`）仅用首址调用 WPFFree(ProcessHeap)，NULL 无实际归堆；第二参数被忽略。无本地 HRESULT、锁或设备调用；只有选中匹配重载的构造异常才可能触发语言清理，不能把非堆借用块交回。B10 无实际定位调用证据，候选位图槽释放不是构造失败清理。验收核异常启用、存储来源及失败释放一次。静态 Reviewed，实际发射/映射待证。

<a id="q06-s01"></a>
## S01 — PCH 与计量（独占）

F011:1–30,42–58,82,108,129–142,147–155,160–162 无额外定义；26 行 PCH、28 行计量初始化。`resources.vcxproj:42–58` 登记 PCH 与输入；`AvalonDebugP.h:192,214–235` 启用时注册 `MILRender → CMilSlaveBitmap`，禁用为空；F012:26 声明、34 分配消费。候选位图资源工厂不证计量映射；核实际配置、注册绑定与归账。

<a id="q06-s02"></a>
## S02 — 声明、包含与持有字段

F012:1–33,35–41,46–56,61,78–79,88,97–122 无额外定义；`resources.h:152` 消费本头，26 行计量声明配对 S01。118 行 `IWGXBitmap*` 由构造置空、B04 替换，读取/绘制及析构各按对应批；F012 的外置声明只回连 F011。注释的 lock/unlock 不构成本组 API。候选 `GeneratedBitmapSourceResource.cs:47–62` 的槽与租约不是原布局。核有效包含、字段布局和实际接口绑定；静态支持已交付，正式验收待证。

<a id="q06-reconciliation"></a>
## 组末局部双向对账

[物理登记 F011/F012](../../inventory/m03-resources/files-001.md#L22) ↔ [Q06](../../plans/m03-resources/queue-001.md#L16) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q06-expansion) ↔ [签名/支持/待证](../../checklists/m03-resources/methods-q06.md)。F011 六定义依序 B09/B04/B05/B07/B02/B03，余行 S01；F012 六宏键 B10–B13，两个布尔查询 B01、DPI B08、两个接口 getter B06，余行 S02。声明不重计，Q46、传输及共享宏本体未迁入。无遗漏或重复的本地静态路径；映射、真实接口/设备、计量和 ABI 保留待证。仅局部对账完成，正式门不勾；原队列转 Q07。
