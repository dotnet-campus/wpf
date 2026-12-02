# M02-S2-Q23：从句柄表证据账

[签名/支持](../../checklists/m02-composition/methods-q23.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q23。以下为有限静态交付，不作为运行或复刻结论。

逐批签名及支持：[B01](../../checklists/m02-composition/methods-q23.md#q23-b01) · [B02](../../checklists/m02-composition/methods-q23.md#q23-b02) · [B03](../../checklists/m02-composition/methods-q23.md#q23-b03) · [B04](../../checklists/m02-composition/methods-q23.md#q23-b04) · [B05](../../checklists/m02-composition/methods-q23.md#q23-b05) · [B06](../../checklists/m02-composition/methods-q23.md#q23-b06) · [B07](../../checklists/m02-composition/methods-q23.md#q23-b07) · [B08](../../checklists/m02-composition/methods-q23.md#q23-b08) · [B09](../../checklists/m02-composition/methods-q23.md#q23-b09) · [B10](../../checklists/m02-composition/methods-q23.md#q23-b10) · [B11](../../checklists/m02-composition/methods-q23.md#q23-b11) · [B12](../../checklists/m02-composition/methods-q23.md#q23-b12) · [B13](../../checklists/m02-composition/methods-q23.md#q23-b13) · [S01](../../checklists/m02-composition/methods-q23.md#q23-s01) · [S02](../../checklists/m02-composition/methods-q23.md#q23-s02)

<a id="q23-b01"></a>
## B01 · 构造、类型、条目

- **F041:M002**（112–117）用 `sizeof(HANDLE_ENTRY)` 初始化底层空表，composition 为 NULL、循环链表默认构造；无独立 HRESULT 或本地锁。候选 `GeneratedProtocol.cs:627–638` 为空字典并绑定可选 video/target 服务，无原生槽步长。
- **F041:M004**（151–154）返回底层对象类型并做枚举转换，非法/空槽语义由 [Q21](../../checklists/m02-composition/methods-q21.md) 的底表提供，不自行读取资源实例。候选 `GeneratedProtocol.cs:710–724` 从字典对象取得 `ResourceType`，没有独立的保留槽类型查询。
- **F041:M011**（407–417）`ValidEntry` 成功后以 `ENTRY_RECORD` 借用槽指针，失败返回 NULL；无 AddRef 或地址寿命保护。候选同范围返回托管资源而非槽地址。判据：分空、保留、已绑定、无效槽以及扩容前后核类型、结果和借用寿命；布局和同步契约待证。

<a id="q23-b02"></a>
## B02 · 按指定句柄分配槽

**F041:M006**（197–227）：`AssignEntry` 负责指定索引的保留/扩容；成功才重取槽地址、置资源指针 NULL、写 `ppEntry`，失败不写输出，返回底层 HRESULT。CreateEmptyResource 与 DuplicateHandle 随后才绑定资源，借用槽受扩容和调用串行前提约束，本体不获取锁。候选 `GeneratedProtocol.cs:640–666,695–707` 检查键后直接提交对象，未定位独立的空指针保留槽。未来按无效/已用/扩容失败与成功分别核 HRESULT、输出哨兵、槽状态及重试；底层分配与布局验收待证。

<a id="q23-b03"></a>
## B03 · 绑定槽并取得表引用

**F041:M007**（239–260）：默认 E_HANDLE；`GetEntry` 成功才写资源指针并 AddRef，再返 S_OK。资源非空、类型非空、原指针为空是断言前提而非本体运行时拒绝；不加锁。原调用 F041:M001 在资源 Initialize 后才到此；工厂首引用与表引用分开。候选 `GeneratedProtocol.cs:640–666` 创建对象后入字典，未在入表处另 AddRef；复制 `695–707` 才显式 AddRef，不能据此认定初始引用合同相同。后续核有效保留槽、缺槽与关闭后最后引用的写入和计数；实际所有权与前提待证。

<a id="q23-b04"></a>
## B04 · CreateEmptyResource（独占）

**F041:M001**（33–104）：按命令句柄/类型保留槽，工厂创建 → Initialize → InitializeHandle（表 AddRef）→ 写输出 → 事件 → 转移首引用。HRESULT 失败时若已有保留槽则 DeleteHandle（其状态忽略），再释放本地资源，不写输出；分配失败不删除未取得的槽。`composition.cpp:1479–1508` 断言前后槽状态，外层最终释放返回引用；本体不加锁。

候选 `GeneratedProtocol.cs:408–409,640–666` 分派到协议创建层，先拒绝零键、非法类型及碰撞，媒体可用专门构造，工厂失败不提交字典，成功绑定 shader 回调后插入；该路径没有对应 out、表 AddRef/首引用交接或原 ETW 时点。待验收：逐阶段故障和正常创建核 HRESULT、输出哨兵、重试槽、首引用/表引用与事件顺序，未认定 native/managed 生命周期等同。

<a id="q23-b05"></a>
## B05 · 类型解析与可选句柄

- **F041:M005**（167–185）按有效槽、非空资源、虚调用 IsOfType 逐层判断，成功返回借用指针，不 AddRef；否则 NULL，无 HRESULT 或锁。候选 `GeneratedProtocol.cs:710–724` 无类型重载查字典，带类型重载比对枚举精确相等，零键返回 true/null，类型不符可仍写出对象而返回 false。
- **F042:M007**（h:57–67）零句柄仅在显式允许缺失时短路为真，否则依赖 GetResource；默认要求存在。上述候选带类型查找不携带 must-exist 参数，由调用方语义补足与否待证。判据：空句柄/必需位、找不到、实际子类型与错误类型分别核接受、输出及借用寿命；不将本次签名对照当作全部生成命令覆盖。

<a id="q23-b06"></a>
## B06 · 从表跨通道复制（独占）

**F041:M009**（313–358）：目标表先按原槽类型保留新槽，因为同表扩容可能使旧地址失效；之后重取原槽并检查原槽、资源指针，再共享对象并 AddRef。Cleanup 仅返回，若已成功保留而后续检查失败，本体不回收目标槽；不推断上层最终残留。`pSourceChannel` 在本体未使用；`composition.cpp:1521–1552` 从当前 composition 查目标附接通道、断言前后类型并释放临时通道引用。

候选 `GeneratedProtocol.cs:695–708,848–857` 先查两张表，原对象缺失、零目标键或目标键占用均在 AddRef/字典插入前拒绝。`SameThreadChannel.cs:359–374` 同分区与写包属上游，不替代从表。待验收：同表扩容、跨表成功、目标缺失/占用及原空资源时分别核 HRESULT、目标槽残留、共享对象与引用数；分区约束及异常后清理仍待证。

<a id="q23-b07"></a>
## B07 · 单槽删除（独占）

**F041:M010**（371–394）：默认 E_HANDLE；有效且非 TYPE_NULL 时，即使未绑定对象也销毁槽并返回 S_OK。有对象时先 Release、再清资源指针及销毁槽；不加锁，不能仅据此排除释放时重入。`composition.cpp:2434–2473` 的上层可先禁用 glyph run，再调用此方法；创建失败可直接走本方法。

候选 `GeneratedProtocol.cs:681–693,841–846` 按对象与精确类型拒绝缺失/不匹配，成功先摘键、可摘 target registry，再 Release；不表示保留未绑定槽或同名底层入口。待验收：空槽及已绑定槽、重复删除、类型错误、释放时观察槽/目标登记的顺序；实际回调与设备寿命仍待证。

<a id="q23-b08"></a>
## B08 · 整表释放（独占）

**F041:M012**（429–472）：扫描底表索引，跳过无效及无资源槽。带 composition 时调用 ReleaseResource(..., true) 并忽略 HRESULT；该路径在 `composition.cpp:2434–2473` 可先禁用 glyph run 再删槽。不带 composition 时直接 Release 后 DestroyHandle。结果只表示遇到过资源，不证明每槽成功；没有内部锁。原 shutdown 调用边见 `composition.cpp:2336`，析构传 NULL。

候选 `GeneratedProtocol.cs:669–679` 每次先摘一个字典键再 Release，无逐槽 HRESULT；`SameThreadChannel.cs:670–686` 清包和主表后遍历资源，最后一通道另清目标注册表。待验收：空表、仅保留槽、glyph run、共享引用及释放异常时核遍历顺序、禁用状态、结果和残留；不认定收尾等价。

<a id="q23-b09"></a>
## B09 · 循环资源断链（独占）

**F041:M008**（278–298）：空链表不执行；否则先摘头，再取得对象（非空为断言），临时 AddRef 保护对象，依次注销 notifier、自身变更通知、Release；无失败返回或本地加锁。`resslave.cpp:208–231` 将节点构造注册、销毁摘除，支持先摘头再回调的寿命边；不假定回调不会影响其余节点。

候选 `GeneratedTransformResources.cs:146–178` 在依赖提交时更换监听与发出变更，最终释放时卸监听；`GeneratedProtocol.cs:669–679` 只见表释放。该范围未定位表级摘头、临时持有、强制注销与通知组成的等价序列，不判缺实现。未来核循环孤岛、仍有外部引用、回调摘其他节点时事件顺序和存活计数；关联 Q37 notifier 合同仍待证。

<a id="q23-b10"></a>
## B10 · 从表析构（独占）

**F041:M003**（119–140）：先用 NULL composition 释放遗留对象，布尔值为真才走泄漏诊断，随后无条件断循环链；无 HRESULT 或内部同步。`serverchannel.cpp:29–65,90–94` 由通道接管表首引用，通道析构先释放表再释放 transport；不据此认定表必在此刻归零。

候选 `SameThreadChannel.cs:670–686` 显式清包、主表、资源和末通道目标，无同一次原生析构式的警告/断链边；`GeneratedTransformResources.cs:170–178` 是对象末次释放清监听，不等于表级断链。未来分别核已清空、遗留槽、循环孤岛和外部持有时的诊断、释放与通知顺序；关闭异常和并发寿命仍待证。

<a id="q23-b11"></a>
## B11 · composition 借用与节点登记

- **F042:M008**（h:78）直接写入 composition 指针，无引用操作或校验；`composition.cpp:256` 在处理命令时设置。候选 `SameThreadChannel.cs:340` 在建表时注入分区服务，非可重写的原 composition 借用。
- **F042:M009**（h:79）原样返回指针，允许初始 NULL，不延寿；`core/resources/glyphrunslave.cpp:166` 调用者直接用于 glyph cache。候选 `GeneratedProtocol.cs:627–638` 保存 video/target 服务，没有返回原生 composition 的边。待核初始化、重新设置和关闭后借用寿命。
- **F042:M010**（h:85–90）侵入式插头，不获取资源引用，不检查重复/空值；`resslave.cpp:208–231` 构造标未入链后注册，析构摘除。候选 `GeneratedTransformResources.cs:146–178` 是对象层监听，非节点登记。待核插入/析构在断链前后的顺序及是否仍有活动外部引用。

<a id="q23-b12"></a>
## B12 · 标量/数组分配和归还

`htslave.h:34` 实例化 `MemUtils.h:221–225`，与 [Q22](q22-master-handles.md#q22-b07) 共模板、不重计：**F042:M001** 标量、**M002** 数组均将字节数送 `WPFAlloc(ProcessHeap, Mt(CMilSlaveHandleTable), cb)`，返回其结果，不清零、不本地转换 HRESULT；**M003** 标量、**M004** 数组均把传入地址交 `WPFFree(ProcessHeap, pv)`，不在本体内另判空。`serverchannel.cpp:50–54` 是可见标量构造/IFCOOM 边，不据此推定数组调用。候选 `SameThreadChannel.cs:340` 及 `GeneratedProtocol.cs:627–638` 的托管建表不是 native 堆覆盖。后续核标量/数组大小、分配失败、归还匹配及两架构实际计量，未验收。

<a id="q23-b13"></a>
## B13 · 定位构造与配对删除

**F042:M005**（h:34，`MemUtils.h:226`）返回传入地址，不另分配、不清零、未进行地址/大小检查；**F042:M006**（同调用点，模板 227）忽略第二地址，把首地址交 `WPFFree(ProcessHeap, pv)`，并非空操作。后者是异常构造的配对接口证据，不证明该调用点有异常配置或真实 placement 使用。`serverchannel.cpp:50–54` 是普通 new；候选 `SameThreadChannel.cs:340` 是托管构造，未定位 placement 对应。未来核实际调用、原块堆来源、地址同一性及构造失败是否选中匹配删除；ABI/异常配置待证。

<a id="q23-s01"></a>
## S01 · F041 包含、计量与跟踪支持

`htslave.cpp:18–21`、`uce.vcxproj:76`、`core/uce/precomp.hpp:87` 连到 UCE 编译单元/聚合声明；cpp 的 `MtDefine` 与 F042:22 的 `MtExtern` 配对，供 F042:34 分配计量，非独立函数。事件由 `Shared/Tracing/wpf-etw.man:338,657,1002` 描述，`Shared/inc/WPFEventTrace.h:18–30` 接入生成头；`Shared/Tracing/native/wpf-etw.h:6073–6085` 提供启用条件，开启送对象地址、通道、句柄、资源类型，关闭返回 ERROR_SUCCESS；F041:76 在成功创建写出后调用且不使用返回值。该语句宏为 M001 路径证据，不形成另一方法；F041:128 是析构诊断调用，亦不重计。

候选 B04/B10 的成功建表/清理边未定位对应提供器；支持片静态记录完成。正式待证：实际 PCH 解析、计量绑定、事件开关与载荷/时间点、泄漏诊断可见性；未来对照实际生效配置和跟踪合同，不从源路径推定两架构均启用。

<a id="q23-s02"></a>
## S02 · F042 声明、布局与计量支持

`htslave.h:1–139` 非零方法头：四内联、六分配运算符已按物理定义计；h:24–28、31–54、69–76、81–83、98–101、111–117、135 中类型及配对声明不另计。h:105–109 要求类型是首字段，与 Q21 的 `ENTRY_RECORD` 和 F041 对 `sizeof(HANDLE_ENTRY)` 的消费对应；h:123–133 还包含原生表、借用 composition 与循环节点表。`uce.h:40–51` 将资源声明与此头、工厂、composition 相邻聚合；`core/uce/precomp.hpp:87` 和 `core/resources/precomp.hpp:70` 为静态包含边。h:22 的计量声明依赖 F041:21，h:34 走 B12/B13；无本地条件编译，实际计量宏分支及 ABI 不在此推定。

候选 `GeneratedProtocol.cs:627–638` 为托管对象表，非原生槽布局证明。正式待证：实际包含解析、x86/x64 首字段/步长/对齐、堆入口与借用寿命；按生效声明与布局逐项核验。此片静态交付不代替验收。

<a id="q23-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-001.md#L53) ↔ [原队列](../../plans/m02-composition/queue-001.md#L34) ↔ [组门](../../checklists/m02-composition/checklist-001.md#q23-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q23.md) ↔ 本账：F041:M001–M012 为 12 个类外定义，F042:M001–M006 为 6 个共享模板实例、M007–M010 为 4 个内联；B01–B13 共 22 个独立已勾签名，S01/S02 各覆盖一个物理支持片、不加键。配对声明、语句宏和底表模板不重复计；在本组两文件范围内遗漏、重复和未分派均为 0。

正式待证仍由 M02/A/Q23 持有：B01–B05 核借用、ABI 和创建失败/读类型合同，B06–B11 核复制残留、销毁通知、分区与关闭寿命，B12–B13/S01–S02 核生效堆、PCH、计量与事件。候选边界及后续判据留各批，不将静态方法勾选当作通过、复刻或缺实现结论。权威计数无变化，正式父门不勾，四格 NotRun，Stage3GlobalLocked。
