# I06-P02 原生链表 API、分析宏与聚合支持对账

唯一 owner `M10-S2-I06` · [P01 领取](i06-p01-std-pch-types.md#next) · [物理账 I06](../../inventory/m10-abi/files-002.md#L31) · [队列 I06](../../plans/m10-abi/queue-001.md#L51) · [原账](checklist-003.md#i06-task) · [权威账](index.md#i06-local) · [动态](../../reviews/m01-av/index.md#m10-i06-p02-next) · [规则](../rules.md#模块与全局完成门)。

<a id="i06-p02-signatures"></a>
## 自由内联函数：侵入式双向链表合同

物理来源 `src/Microsoft.DotNet.Wpf/src/WpfGfx/include/std.h`。原键沿用 fileId:签名起行；表中另列声明属性起行至定义结束。八个定义均没有本文件内独立的 DBG/PREFIX 条件；C++ 受 `:169–171` 打开的 C 链接块约束（`:297–299` 关闭），非 C++ 无此包装。`FORCEINLINE`、`LIST_ENTRY`、`BOOLEAN` 的有效展开/布局不从文本推断。共享前提：参数须指向有效节点/哨兵，维护互反的 `Flink/Blink`，调用方负责寿命、节点归属和串行化；函数体不分配、释放、加锁、回调或返回 HRESULT。无空指针、重复插入或断链诊断；不把违反前提时的行为当已验证失败合同。直接消费者为静态源码边，未宣称生产绑定。

| 原键／定义范围 | 完整签名（含源码注解） | 正常、边界、失败与原消费者 |
|---|---|---|
| `I06:175`／173–180 | `FORCEINLINE VOID InitializeListHead(__out PLIST_ENTRY ListHead)` | 两向均指回自身，建立空哨兵；不是已入链节点的摘除操作，对其直接重置会留下旧邻接关系。`common/shared/List.h:35–38` 构造；`core/hw/d3dresource.cpp:904–908` 先摘再重置。 |
| `I06:184`／182–196 | `FORCEINLINE VOID InsertHeadList(__inout PLIST_ENTRY ListHead, __inout __drv_aliasesMem PLIST_ENTRY Entry)` | 缓存旧首，写入新节点两向和旧首反链，再提交哨兵前链；空表旧首就是哨兵。无重复入链检查。`common/shared/List.h:50–57` 包装后做非空指针断言。 |
| `I06:200`／198–212 | `FORCEINLINE VOID InsertTailList(__inout PLIST_ENTRY ListHead, __inout __drv_aliasesMem PLIST_ENTRY Entry)` | 缓存旧尾，写入新节点两向、旧尾前链和哨兵反链；空表对称成立。无重复入链检查。`common/shared/List.h:59–66`；另有 `core/common/memwriter.cpp:515` 文本调用边。 |
| `I06:216`／214–227 | `FORCEINLINE VOID AppendTailList(__inout PLIST_ENTRY ListHead, __inout PLIST_ENTRY ListToAppend)` | 将源参数节点本身连在旧尾之后，把源旧尾接回目标哨兵；不会吞掉/重置源哨兵。按代码推导，源为空且两头独立时也会把源哨兵接入，并非空操作；无同表/别名保护。`core/hw/d3dresource.cpp:904–908` 先检查源非空，拼接后明确摘除并初始化源头。 |
| `I06:231`／229–243 | `PLIST_ENTRY FORCEINLINE RemoveHeadList(IN PLIST_ENTRY ListHead)` | 取首并重接其后继和哨兵；单节点恢复空表，空表返回哨兵而不是 NULL。不会清除摘除节点的链字段。`common/shared/List.h:122–146` 明示边界，先检查空表，之后才转换并可调用 `MarkAsUnlisted`；回调在包装层，不在本函数。 |
| `I06:247`／245–259 | `FORCEINLINE PLIST_ENTRY RemoveTailList(__inout PLIST_ENTRY ListHead)` | 对称地取尾并修复前驱；单节点恢复空表，空表返回哨兵；不清被摘节点链字段。`common/shared/List.h:149–161` 的包装与调用文本；`core/hw/hwdestinationtexturepool.cpp:65,169` 为其他文本调用边。 |
| `I06:263`／261–275 | `FORCEINLINE BOOLEAN RemoveEntryList(__in PLIST_ENTRY Entry)` | 直接重连两邻居，返回 `Flink == Blink`，不是一般错误状态；正常单元素表摘后为真，自环也为真，不能泛解为任意输入均已摘成功。保留摘除节点字段。`core/hw/d3dresource.cpp:906–908` 忽略返回并重置所摘哨兵。 |
| `I06:280`／277–285 | `__checkReturn BOOLEAN FORCEINLINE IsListEmpty(__in const LIST_ENTRY * ListHead)` | 只读比较 `Flink` 与哨兵；不看 `Blink`，也不是结构一致性检查。`common/shared/List.h:40–48` 析构断言及查询；`core/hw/d3dresource.cpp:904–913` 以其做拼接前置与断言。 |

<a id="i06-p02-support"></a>
## 原生声明、分析宏与尾部聚合：同一支持包

| 物理范围 | 签名／条件／生产与消费事实 | 处置 |
|---|---|---|
| 1–172 | [P01 早期聚合](i06-p01-std-pch-types.md)只回链，不重计。`common/shared/GenericTableMap.h:55–61,80–119,130–155` 有继承和 RTL 表 API 调用，并以 `NTAPI` 回调接入比较、`WPFAlloc/WPFFree`；类型声明到消费边已补。 | 不是 I06 定义；有效 RTL ABI 保留待证。 |
| 287–308 | `NTSYSAPI VOID NTAPI RtlAssert(__in PVOID VoidFailedAssertion, __in PVOID VoidFileName, __in ULONG LineNumber, __in_opt PSTR MutableMessage);`，只有声明。`ASSERT(exp)` 在 `#if DBG` 求值一次；假时传表达式文本、文件、行、NULL 并求值 `FALSE`，真返回 `TRUE`；否则展开 `((void) 0)`，不求值实参。`core/dll/wpfgfx.vcxproj:53` 明列 `ntdll.lib`，只证明项目文本链接输入。 | 宏属可执行支持，非新增自由函数；不把外部声明记作缺实现或已绑定。 |
| 314–329 | 先包含 `avalondebugp.h`；`_PREFIX_` 下，C++ 为 `extern "C" void __pfx_assert(bool, __in PCSTR);`、`extern "C" void __pfx_assume(bool, __in PCSTR);`，C 为 `void __pfx_assert(int, __in PCSTR);`、`void __pfx_assume(int, __in PCSTR);`；均无体。否则两同名宏为 `do {} while (UNCONDITIONAL_EXPR(false))`，不使用两个形参。`shared/inc/AvalonDebugP.h:45–58` 提供包装分支；`common/shared/Arithmetic.h:53,59`、`dynarray.h:74,91,98` 有断言文本消费者。`shared/inc/Always.h:104–114` 同名声明/回退是另一物理支持项。 | 宏与工具声明不计方法；实际分析模式和工具解析不从同名文本推断。 |
| 332–374 | `basetsd.h` 后定义 `COM_NO_WINDOWS_H` 再含 `objbase.h`；按需置 `_USE_MATH_DEFINES` 后引 C/C++ 标准头；`intsafe.h` 前保存并去掉 `UnsignedMultiply128`，后恢复；C4005 仅在 D2D/D3D9/DWrite 包含区由 push/pop 局部压制；C++ 下仅将 `wincodec.h` 包在第二个 C 链接块；继而引私有 WIC、SDK、`wgx_core_types.h`、`wgx_render.h`、`avalonutilp.h`。 | 文本聚合，不展开被包含文件；SDK、仓内生成头和邻组另归原主。 |
| 376–433 | `dwmapi.h` 再次包含（首次在 `:96`）；注释要求末段包含并点名 amd64 `UPDATELAYEREDWINDOWINFO` 曾受 pack 影响，不能据此推定有效 include guard 或 pack。后续关闭 C4201、C4100、C4511/12/14，标记旧 4×4 矩阵类型 deprecated。`core/hw/precomp.hpp:15–23` 是直接文本消费者；`hw.vcxproj:29–54,72` 显示原生静态库、PCH Create/Use 与 `d3dresource.cpp` 编译项。 | 已静态记录顺序、条件、诊断和可见性；外部解析见待证。 |

<a id="i06-reconciliation"></a>
## 全物理覆盖及映射处置

I06 仅一个物理键 `I06`、一个组，实际唯一 `WpfGfx/include/std.h`。按 [inventory](../../inventory/m10-abi/files-002.md#L31) → [queue](../../plans/m10-abi/queue-001.md#L51) → [原账](checklist-003.md#i06-task) → [签名](#i06-p02-signatures)/[支持](#i06-p02-support) → [待证](#i06-evidence) ↔ [权威账](index.md#i06-local)/[动态](../../reviews/m01-av/index.md#m10-i06-p02-next) 双向归属。`1–172` 归 P01；`173–285` 为八个自由内联定义；`286–433` 为声明、宏、包含、诊断及空白，已到 EOF。无漏窗、重叠、未分派物理路径；本文件没有成员方法、构析、运算符、模板定义或匿名可执行体。四个回调类型声明（FLS 与三种 RTL）、宏、外部声明、其他文件模板和 include 实例不计定义；本组没有另纳已确认的 CandidateOnly 键。

原侧对 `src/Microsoft.DotNet.Wpf/src` 检索八个链表标识符及 `RtlAssert` 调用形态，并在 `WpfGfx` 交叉检索 RTL/分析宏；读取上表主边，检索结果是定位样本而非全量调用覆盖。`DbgXHelper/minnt.h:22,41,51,60,76,92` 为独立声明/同名定义，`exts/stackcapture.cxx` 的同名调用不据此归到 I06。候选侧仅对 `WpfGfxShape` 搜索同名调用式（八个链表 API、`RtlAssert`、`__pfx_assert`、`__pfx_assume`），无匹配；未建立同语义边，不能判 `NotImplemented` 或排除改名、容器替代、生成或外部绑定。八条签名共享此搜索边界，故静态原方法可 Reviewed，映射发现仍待证。

<a id="i06-evidence"></a>
## 阶段二处置与正式验收差集

- [ ] `I06-NE01` 候选语义映射（**仍可静态补**）：按本地侵入式链表/资源驱逐队列语义找候选字段/容器与消费路线，逐条对照哨兵返回、拼接后摘除、节点寿命与同步；若无对应路径，记录查阅路径、排除理由与下一证据，不能按无同名判缺实现。风险是候选改写遗漏跨帧顺序或错误转换哨兵。静态映射处置未关。
- [ ] `I06-NE02` 项目文本前置（**仍可静态补**）：已有 `Graphics.props:13–42` 的路径、扩展和 `override` 元数据，`eng/WpfArcadeSdk/Sdk/Sdk.props:55` 的 `WpfCppProps` 指向及 `tools/Wpf.Cpp.props:7,10,293` 的工具集、SDK 与 DBG 文本命中；尚未沿这些导入核实实际条件文本闭包、仓内生成头 producer/consumer 及同名覆盖顺序。只读补齐仓内文本后才可宣称此部分静态穷尽；不能用未来运行替代能做的静态分析。风险是误认组合宏、警告和类型可见性。
- [x] `I06-NE03` 有效构建/ABI 的**静态交付处置**：本文件全量词法分支、两处 C 链接块、包含顺序、RTL 字段/回调及直接项目边已审；单靠仓内文本不能观察装机 SDK 的实际搜索命中、PCH 状态、pack/布局、编译器上的调用约定与最终绑定。仅将这些实测结果递延，不递延 NE02 的静态部分。未来独立授权取证：针对 Win32/x64 Debug/Release 采集实际 PCH include/宏痕迹和编译选项，记录 `LIST_ENTRY`、`RTL_SPLAY_LINKS`、`RTL_GENERIC_TABLE`、`UPDATELAYEREDWINDOWINFO` 的 size/alignment/offset，核对回调签名和消费侧，查链接映射/导入表中的 `RtlAssert` 及实际模块。风险是字段解释、回调调用约定或窗口结构错误。**正式验收待证**，不等于 ABI 已证。
- [x] `I06-NE04` 分析工具实际效果的**静态交付处置**：本文件各前缀、断言及回退源码和已定位消费者已核读；源码不能产生实际分析器选中分支和诊断结果。未来独立授权取证：记录有效 `_PREFIX_`/`_PREFAST_`/`DBG` 与工具版本；若配置支持则获取分析分支识别及断言诊断，若不支持则提供确切配置证据及验收方范围决定；分别核对非分析回退不求值实参、DBG 与非 DBG 的差异。风险是分析断言悄然失效或实参在不同配置下行为改变。**正式验收待证**，不伪造运行。

静态可勾范围限于本文件完整盘点、八个原定义及明确递延的静态处置；静态映射/项目文本余项未闭，I06 组父项及 M10 与全局正式验收门不勾。四格均 `NotRun`，`Stage3=GlobalLocked`。唯一调度只见 [M01 动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)；未来实测不是本轮授权或并行任务。