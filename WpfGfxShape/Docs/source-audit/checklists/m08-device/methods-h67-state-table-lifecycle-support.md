# M08 H67 表槽存储生命周期与 DBG 支持位初始化／标记

<a id="h67-lifecycle-support-review"></a>

[入包边界](methods-h67-state-table-contract.md#h67-state-table-lifecycle-support-package) · [H67 组任务](checklist-003.md#h67-task) · [H67a／H67b 物理归属](../../inventory/m08-device/files-002.md#L58-L59) · [权威局部账](index.md#h67-state-table-lifecycle-support-local)。仅审表槽存储和普通缓存诊断；不展开设备调度、设备能力或 COM 对象生命周期。

## 原定义键与静态证据

- [x] `CStateTable<StateType>::CStateTable()` · [H67b 218–225][ctor]，无外层条件。表指针置空；DBG 尺寸置零。构造不分配槽，不读取设备；空表不是可读写的有效表。
- [x] `CStateTable<StateType>::~CStateTable()` · [H67b 236–240][dtor]，无外层条件。直接 `WPFFree(ProcessHeap, m_rgStateData)`，不是 `delete[]`，不逐槽调用析构、`Release` 或设备接口。共享 `ProcessHeapImpl::Free` 先断言堆已初始化，再对空指针直接返回；非空进入 `HeapFree`。这里只证明表存储释放，不证明槽内指针对象的寿命，也不从源文断言推出目标 ABI 的数组布局。
- [x] `HRESULT CStateTable<StateType>::Init(DWORD)` · [H67b 252–292][init]，无外层条件。`1..999` 是 SAL／断言约束，不是发布态 HRESULT 范围检查；DBG 先记请求尺寸，再分配 `CEntry[]`。非空时由清零分配建立未知且（DBG）未支持的槽，循环只断言初值，不逐槽赋状态；空分配经 [`IFCOOM`][oom] 返回 `E_OUTOFMEMORY`，`Cleanup` 仅返回 HRESULT，不回退 DBG 尺寸。失败表不可消费，不能把 DBG 尺寸当作分配成功标志；首次成功返回 `S_OK`。无重入或重初始化保护，不把覆盖指针的 `Init` 当作清缓存、恢复或重新配置入口。
- [x] `void CStateTable<StateType>::SetSupported(DWORD)` · [H67b 405–425][mark]，`#if DBG`。[111–115][mark-decl] 仅配对声明。先断言索引在诊断尺寸内，再标记单槽；要求表已经成功初始化。不改值、已知位和邻槽，也不询问设备。对同槽重复标记结果不变。
- [x] `void CStateTable<StateType>::CEntry::SetSupported()` · [H67b 193–205][bits]，`#if DBG`。实际写入 `m_fDbgSupported = true`；是外层索引入口调用的独立嵌套定义，不是其声明或另一个运行时分支。
- [x] `bool CStateTable<StateType>::CEntry::IsDbgSupported() const` · [H67b 193–205][bits]，`#if DBG`。只读支持位；初始化时核假、消费时核真，与 `IsKnown()` 无关。非 DBG 不含这对助手及诊断字段。

六键均 `SourceLocated / Reviewed`（仅静态），`mapping=NeedsEvidence`，`finding=NoneRecorded`；没有新问题单。配对声明、函数体内条件、字段、宏及模板实例不另立这六键的变体，不补造 methodId。

## 分配、失败清理与诊断消费

- **分配直边。** `CEntry` 的 [`DECLARE_METERHEAP_CLEAR` 实例点][entry] 展开六个标量／数组／placement 分配与对应释放重载；本路径实际用数组 `new[]`，经过 [宏定义][alloc-macro]、[`WPFAllocClear`／`WPFFree`][alloc-api]、[PERFMETER 与非计量包装][heap-impl]到 [ProcessHeap 清零][heap-clear]／[空值守卫和释放][heap-free]。清零来自堆而非断言循环；未知槽不承诺有效状态值，不能把零字节当成已知的 D3D 默认值。另五个重载只记本地实例归属；共享实现不移组。计量及目标实际展开待证，不按展开或指针类型倍增。
- **正常顺序和失败。** [H57 `Create`][h57-create] 仅在 `Init` 成功后交出管理器；失败经清理释放尚未交付的管理器。各表的 [`Init`、默认状态和 DBG 标记][h57-init] 顺序是逐表成功 → 默认状态成功 → `SetSupportedTable()`，任何 `IFC` 失败均跳到返回，不进入后继标记。已经分配的成员和仍为空的成员走各自析构；[H57 析构体][h57-dtor] 的设备引用释放与 H67 表存储释放分开。默认强写可写成已知而尚未标记支持；`SetSupported` 不会把此前的未知槽变成已知。H57 的定义与标记范围只[回链既有审查](methods-lifecycle-default-state.md#h57-dbg-support-review)，不再记键。
- **诊断消费。** [首包四个入口](methods-h67-state-table-contract.md#h67-state-table-contract-review)在 DBG 用索引和支持位断言（判重、两种读回、显式失效）；`UpdateState` 只断言索引，允许默认强写先于标记。二位独立：标支持可保持未知，写失败或显式失效只失去已知性。非 DBG 无支持位校验；两者都不等于设备能力、发布态错误返回或线程同步。

## 候选对照、边界与验收留项

在 `WpfGfxShape/Code/WpfGfxShape/Core` 以 `_areRenderStatesKnown`、`IsSupportedRenderState` 定位候选，[数组字段][candidate-fields]显示固定长度值数组／已知数组在对象初始化时建立，发布初值也为未知；[Dispose][candidate-dispose]不单独释放这两份托管数组，正常处置后 [标量入口][candidate-access]有 disposed 守卫。它不是可按尺寸调用的原生表 `Init`，不能从字段分配推出原版 OOM HRESULT 或部分初始化清理等价。标量普通读写调用[枚举白名单][candidate-policy]并对拒绝项抛出 `ArgumentOutOfRangeException`，强写只查边界；不是在 DBG 完成默认状态后写入的每槽位，也不是设备能力查询。同名通用表的搜索范围沿用[首包 E1](methods-h67-state-table-contract.md#h67-state-table-contract-pending)，有限候选边不证明六键逐项映射，也不判 `NotImplemented`。

有效 DBG／非 DBG、计量开关、目标数组分配与释放 ABI、候选生产路由和运行验收待证。未来获授权后，应区分：成功分配时未知／未标记与后续邻槽隔离；单表首次 OOM 及多个成员中途 OOM 时的 HRESULT、未发布及释放次数；默认强写在标记前，且标记只影响支持位；DBG 与非 DBG 对相同普通槽请求，以及候选拒绝策略的实际影响。不要把本地槽结果当设备读回。x86 Managed／x64 Managed／x86 Native／x64 Native 四格均 `NotRun`。

**有限尾项对账。** 两个紧邻 DBG 条目助手已随本包独立取证；与首包五个外层入口无重键。其余 `CEntry` 普通读写助手与六个指针读回特化已作为首包支持证据，本包不把它们重列为生命周期定义；H67a 仅 [PCH、计量与六个类显式实例化][h67a]，无新手写生命周期方法。宏实例逐方法、既有支持键的正式盘点与生产绑定仍留 H67，不拆薄入口另派，不推算完整分母。

<a id="h67-static-closure"></a>

## H67 整组静态覆盖矩阵

| 原物理键 | 本地源码集合及去重 |
| --- | --- |
| H67a 1–38 | PCH、`StateTableMemory` 计量定义和六条指针类实例化；无手写方法体。六条实例与头部六种显式读回特化类型一一核对，不把实例当另一套正文。 |
| H67b 1–575，外层表 | [首包](methods-h67-state-table-contract.md#h67-state-table-contract-review)五入口，加本页构造、析构、分配和 DBG 标记，共九个正文。条件内的索引、支持位和初始化断言不重复计。 |
| H67b 143–207，条目 | 149/156 判重与比较，168 写值，175/182 两普通读值，189/190/191 读、置和清已知位；194/195 是已审 DBG 支持位。十个正文既按职责核过，八个普通助手仍作首包支持。 |
| H67b 488–570，指针特化 | 六个 `GetValue(T *&) const` 显式特化，每条写出指针后仅对非空结果增引；与泛型赋值定义不同，不与 a 文件实例化合并，也不把持久引用归给缓存。 |
| H67b 147，分配宏 | [本页分配边](#分配失败清理与诊断消费)已核六个运算符形态，数组清零分配和表析构直接 `WPFFree` 是实际源码接线；宏不按每个 `StateType` 倍增。 |

两文件本地源码闭合：25 个手写正文，保持既有 11 个独立 Reviewed、14 个已覆盖支持正文的账面边界，不把 25 写成正式分母。有效构建展开、ABI、映射与运行待证，不阻塞本次静态出差。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L218-L225
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L236-L240
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L252-L292
[mark]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L405-L425
[mark-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L111-L115
[bits]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L193-L205
[entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L143-L147
[alloc-macro]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h#L229-L235
[alloc-api]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h#L45-L50
[heap-impl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.inl#L22-L98
[heap-clear]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.cxx#L223-L239
[heap-free]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.cxx#L294-L306
[oom]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L897
[h57-create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L43-L78
[h57-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L108-L195
[h57-dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L261-L265
[h67a]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.cpp#L22-L35
[candidate-fields]: ../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L377-L389
[candidate-access]: ../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L2626-L2665
[candidate-policy]: ../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L2678-L2695
[candidate-dispose]: ../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L5296-L5353
