# R03/B07 S001：F081 010 页本地宏实例有限文档对账

仅 [S001](../../plans/m01-av/b07-expansion-queue.md#L19) 的 F081 `WmpStateEngine.h` h:49、52、746。D=[010 库存](../../inventory/m01-av/methods-b07-010.md#L7)，C=[010 复选页](../../checklists/m01-av/methods-b07-010.md#L5)，R1/R2/R3 分别为[第一批](M01-B07-F081-M001-M005.md)、[第二批](M01-B07-F081-M006-M010.md)、[第三批](M01-B07-F081-M011-M015.md)。I=[I017 适用宏条目](../../issues/m01-av/M01-AV-I017.md#L12-L40)。下表数字为各文档行号；R 指专属段起始。键前缀 `M01-F081-`。物理 owner 均为 F081；A 为 `CWmpStateEngine`，N 为 `CWmpStateEngine::SubArcMethodStack::SubArcMethodItem`。完整类内签名与 owner 分列，保留 SAL、`__cdecl` 和 COM 宏签名。

| 键 | owner / 完整类内签名 | 实例调用点 → 模板体 | D / R / C / I |
|---|---|---|---|
| M001 | A · `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` | h:49 → MemUtils.h:230 | 9 / R1:5 / 7 / 34 |
| M002 | A · `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` | h:49 → MemUtils.h:231 | 10 / R1:9 / 8 / 35 |
| M003 | A · `inline void __cdecl operator delete(void *pv)` | h:49 → MemUtils.h:232 | 11 / R1:13 / 9 / 36 |
| M004 | A · `inline void __cdecl operator delete[](void *pv)` | h:49 → MemUtils.h:233 | 12 / R1:17 / 10 / 37 |
| M005 | A · `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` | h:49 → MemUtils.h:234 | 13 / R1:21 / 11 / 38 |
| M006 | A · `inline void __cdecl operator delete(void *pv, void *)` | h:49 → MemUtils.h:235 | 14 / R2:5 / 12 / 24 |
| M007 | A · `STDMETHOD_(ULONG, AddRef)(void)` | h:52 → milcom.h:53–54 | 15 / R2:9 / 13 / 25 |
| M008 | A · `STDMETHOD_(ULONG, Release)(void)` | h:52 → milcom.h:55 | 16 / R2:13 / 14 / 26 |
| M009 | A · `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` | h:52 → milcom.h:56–57 | 17 / R2:17 / 15 / 27 |
| M010 | N · `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` | h:746 → MemUtils.h:230 | 18 / R2:21 / 16 / 28 |
| M011 | N · `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` | h:746 → MemUtils.h:231 | 19 / R3:5 / 17 / 14 |
| M012 | N · `inline void __cdecl operator delete(void *pv)` | h:746 → MemUtils.h:232 | 20 / R3:9 / 18 / 15 |
| M013 | N · `inline void __cdecl operator delete[](void *pv)` | h:746 → MemUtils.h:233 | 21 / R3:13 / 19 / 16 |
| M014 | N · `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` | h:746 → MemUtils.h:234 | 22 / R3:17 / 20 / 17 |
| M015 | N · `inline void __cdecl operator delete(void *pv, void *)` | h:746 → MemUtils.h:235 | 23 / R3:21 / 21 / 18 |

反查三份报告各五个专属段、15 行真实 source/candidate 双勾（30 个 `[x]`）及 I017 的 15 条未勾关联：均回到唯一 F081 键、实例 owner 和对应重载。D=R=C={M001–M015}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片既有文档。15 键均为 SourceLocated / Reviewed / Reviewed；15 个方法验收框及 I017 仍未关闭。

## 既有证据窗口与双向缺口

V 为各报告中的 `IndependentVideoPlaybackOwner.cs`。表中仅转记直接候选窗口；直接原侧实例体见上表，必要原侧支持见相应报告，不另计键。精确 mapping Unknown，mapping/finding=NeedsEvidence。

| 键 | V 既有窗口 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M001 | 9–40／81–88 | 标量清零、OOM 与构造失败 | 字段初值与普通构造的责任、失败出口 |
| M002 | 9–40／81–88 | 数组总字节、cookie 与元素失败 | 单 owner／集合不证原 owner 数组及释放配对 |
| M003 | 305–325／327–387 | 空值、堆归属、析构配对 | 显式资源清理不证 owner 存储释放 |
| M004 | 305–325／327–387 | 元素析构、偏移及数组 ABI | 关闭清理不证数组存储归属与配对 |
| M005 | 9–40／81–88 | 外部缓冲区容量、归属、清零与失败 | 普通构造及帧字节数组不证 placement 存储 |
| M006 | 9–40／81–88／305–325／327–387 | placement 调用、构造抛出、进程堆归属 | 构造及关闭窗口不证外部缓冲区异常释放 |
| M007 | 9–40／81–88／90–106／327–387 | COM 原子计数返回和对象存活 | 闭包持有与线程上下文不证 COM 引用交接 |
| M008 | 305–325／327–387 | 零引用销毁、返回计数及派生清理 | 显式关闭责任及完成时点不证最后引用释放 |
| M009 | 9–40／81–88／305–325 | 接口身份、HRESULT、输出和成功 AddRef | 具体托管类型及任务交接不证 REFIID 协商 |
| M010 | 9–40／90–106／327–387 | 节点清零、OOM 后不发布及 LIFO | 闭包入队/消费不证节点布局和部分提交合同 |
| M011 | 9–40／81–88／90–106 | 节点数组容量、cookie、清零与元素失败 | 单命令闭包及字节字段不证节点数组 |
| M012 | 90–106／305–325／327–387 | 节点堆配对、先删后回调 | 命令消费及清理不证回调前闭包存储释放 |
| M013 | 9–40／305–325／327–387 | 数组析构顺序、cookie/ABI、释放配对 | 数组字段及清理不证节点数组所有权 |
| M014 | 9–40／81–88／90–106 | 外部缓冲区来源、容量、对齐与清零边界 | 正常托管构造/闭包不证任意 `pv` 存储合同 |
| M015 | 9–40／81–88／305–325／327–387 | 构造失败、异常清理与堆归属 | 普通构造/关闭不证 placement 失败释放 |

## 去重、未验收项与计数

h:49 和 h:746 各以 `ProcessHeap` 及各自 `Mt` 参数调用 `DECLARE_METERHEAP_CLEAR`，不同 owner 的六个重载分别计实例；h:52 的 `DECLARE_COM_BASE` 计三个本地包装入口。共享模板、ALLOC 非 CLEAR 的体、Alloc/Free 底层、计量/非计量支持、COM `Internal*`、基类默认体及 F080-M036 派生 `HrFindInterface` 均不另计。010 类内分配/释放重载不另造隐式 `this` 键；placement 两参数重载不合并到标量重载。四个头仅声明项、F082/B08 inline 不计入，且不判无实现。

SDK/PCH/ABI、宏与实际编译/链接配置、计量/分配、继承/模板/隐式成员、生成实体及全量双向/CandidateOnly 闭包均 Unknown / Pending / NeedsEvidence。未把有限窗口当作 Equivalent、Passed、Confirmed 或 NotImplemented。展开队列和 I017 的早期计数为历史，不覆盖 010 的 15/15、B07 的 113/113 或当前 M01 局部 Reviewed1026/known1026。

独立片 +1、组 +0、known +0、Reviewed +0、Confirmed +0、NotImplemented +0。已交付 16/51 组 255 键，另有 B07 十片 113 键（F080 九片 98 + F081 S001 15），累计 368 键；余 35 组含 B07，85 个物理文件尚未全核。完整分母 Unknown / MethodInventoryIncomplete。只同步 S001 有限子门；B07 整组、R03、M01 和全 13 模块阶段二父门均不勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked。未读改源码、未用终端或脚本、未委派、未构建测试或执行、未处理 artifacts。

唯一下一候选单元，待监督者单独分派：**R03/B07 E006–E008/E012，F081 头声明与配对去重的既有文档对账**，从[展开队列](../../plans/m01-av/b07-expansion-queue.md#L18)和[头声明对账页](../../inventory/m01-av/b07-header-closure.md)开始；本次未领取，不开放 E012/支持闭包验收、B08 或 Balance/Rate。
