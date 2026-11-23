# R04/C02：EvrFilterWrapper 有限既有文档定义、配对声明与宏实例对账

范围：[C02 队列](../../plans/m01-av/queue-c.md#L9)、[物理库存](../../inventory/m01-av/files-001.md#L32)、[类型与去重](../../inventory/m01-av/types-c02.md)。M01/C02，原目录 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`：F021 `EvrFilterWrapper.cpp` 拥有 25 显式定义，F022 `EvrFilterWrapper.h`:28 拥有 6 宏 inline 实例。前序记录文件窗口分别为 1–513、1–151；本轮只读既有文档。`default` 只表示可见文本配置键，不证明实际编译配置；revision/hash Unknown。

## 逐键对账

下表签名中 T=`CEvrFilterWrapper`、SC=`STDMETHODCALLTYPE`。按行反查四页[库存001](../../inventory/m01-av/methods-c02-001.md#L7)/[002](../../inventory/m01-av/methods-c02-002.md#L7)/[003](../../inventory/m01-av/methods-c02-003.md#L7)/[004](../../inventory/m01-av/methods-c02-004.md#L7)和四页[真实框001](../../checklists/m01-av/methods-c02-001.md#L5)/[002](../../checklists/m01-av/methods-c02-002.md#L5)/[003](../../checklists/m01-av/methods-c02-003.md#L5)/[004](../../checklists/m01-av/methods-c02-004.md#L5)，页内均从首行数据对应，分别 8/8/9/6；真实框全部是既有 Reviewed `[x]`。候选锚点均相对 `WpfGfxShape/Code/WpfGfxShape/Core/Av/`：A=`SystemMediaSource.cs`、B=`VideoComposition.cs`、C=`IndependentMediaIdentity.cs`；仅列报告已记录的局部对照，完整读取窗口及待证项见链接，不代表等价映射。

### F021：`M01-F021-` + 表中键

| 键 | 限定签名 | F021 定义 / F022 配对声明 | 报告专属段、待证项与候选锚点 |
|---|---|---|---|
| M001 | `static HRESULT T::Create(__in UINT id, __deref_out CEvrFilterWrapper **ppCEvrFilterWrapper)` | 35–65 / 30–35 | [M001](M01-C02-M001.md#L5) N01–N03；A 1–59（Create 12–29），B 未核 |
| M002 | `void T::SwitchToInnerIMediaSeeking(void)` | 68–76 / 37–40 | [M002](M01-C02-M002-M006.md#L7) N002；A 12–29，B 9–56，C 19–40,65–75 |
| M003 | `ULONG SC T::AddRef(void)` | 83–90 / 45 | [M003](M01-C02-M002-M006.md#L17) N003；C 914–918、槽1，A 12–29 |
| M004 | `ULONG SC T::Release(void)` | 92–111 / 46 | [M004](M01-C02-M002-M006.md#L27) N004；C 920–951、槽2，A 25–28 |
| M005 | `HRESULT SC T::QueryInterface(__in REFIID riid, __deref_out void **ppvObject)` | 113–143 / 47 | [M005](M01-C02-M002-M006.md#L37) N005；C 13–18,897–912、槽0 |
| M006 | `HRESULT SC T::GetCapabilities(__out DWORD *pCapabilities)` | 149–175 / 52–54 | [M006](M01-C02-M002-M006.md#L47) N006；A 12–29，B 9–56，C 6,19–40,1219–1246 |
| M007 | `HRESULT SC T::CheckCapabilities(__in DWORD *pCapabilities)` | 177–188 / 56–58 | [M007](M01-C02-M007-M011.md#L9) N007；C 1079–1092,1219–1247 |
| M008 | `HRESULT SC T::SetTimeFormat(__in const GUID *pFormat)` | 190–201 / 60–62 | [M008](M01-C02-M007-M011.md#L19) N008；C 1023–1044、槽表 |
| M009 | `HRESULT SC T::GetTimeFormat(__out GUID *pFormat)` | 203–214 / 64–66 | [M009](M01-C02-M007-M011.md#L29) N009；C 1023–1044、槽表 |
| M010 | `HRESULT SC T::IsUsingTimeFormat(__in const GUID *pFormat)` | 216–227 / 68–70 | [M010](M01-C02-M007-M011.md#L39) N010；C Position、槽表 |
| M011 | `HRESULT SC T::IsFormatSupported(__in const GUID *pFormat)` | 229–258 / 72–74 | [M011](M01-C02-M007-M011.md#L49) N011；C Position、槽表；原支持 Locks.h 30–151、PostRender 124–178 |
| M012 | `HRESULT SC T::QueryPreferredFormat(__out GUID *pFormat)` | 260–271 / 76–78 | [M012](M01-C02-M012-M016.md#L11) N012；C Position 1022–1043、ValidateSeek 1055–1057、槽表 |
| M013 | `HRESULT SC T::ConvertTimeFormat(__out LONGLONG *pTarget, __in_opt const GUID *pTargetFormat, __in LONGLONG Source, __in_opt const GUID *pSourceFormat)` | 273–288 / 80–85 | [M013](M01-C02-M012-M016.md#L21) N013；C Position、ValidateSeek |
| M014 | `HRESULT SC T::SetPositions(__in_opt LONGLONG *pCurrent, __in DWORD CurrentFlags, __in_opt LONGLONG *pStop, __in DWORD StopFlags)` | 290–305 / 87–92 | [M014](M01-C02-M012-M016.md#L31) N014；C 965–970,761–817,1055–1057 |
| M015 | `HRESULT SC T::GetPositions(__out_opt LONGLONG *pCurrent, __out_opt LONGLONG *pStop)` | 308–321 / 94–97 | [M015](M01-C02-M012-M016.md#L41) N015；C 1022–1043、槽20 边界 |
| M016 | `HRESULT SC T::GetCurrentPosition(__out LONGLONG *pCurrent)` | 323–335 / 99–101 | [M016](M01-C02-M012-M016.md#L51) N016；C 1022–1043、槽6 |
| M017 | `HRESULT SC T::GetStopPosition(__out LONGLONG *pStop)` | 337–349 / 103–105 | [M017](M01-C02-M017-M021.md#L13) N017；C 1219–1247 槽4/6/20 边界 |
| M018 | `HRESULT SC T::SetRate(__in double dRate)` | 351–363 / 107–109 | [M018](M01-C02-M017-M021.md#L23) N018；C 977–982,492–558、槽8 |
| M019 | `HRESULT SC T::GetRate(__out double *pdRate)` | 365–377 / 111–113 | [M019](M01-C02-M017-M021.md#L33) N019；C 1–35,492–558,1111–1126、槽表 |
| M020 | `HRESULT SC T::GetDuration(__out LONGLONG *pDuration)` | 379–391 / 115–117 | [M020](M01-C02-M017-M021.md#L43) N020；C 1197–1217,1059–1076、槽20 |
| M021 | `HRESULT SC T::GetAvailable(__out_opt LONGLONG *pEarliest, __out_opt LONGLONG *pLatest)` | 393–406 / 119–122 | [M021](M01-C02-M017-M021.md#L53) N021；C 1111–1126,1197–1217、槽表边界 |
| M022 | `HRESULT SC T::GetPreroll(__out LONGLONG *pllPreroll)` | 408–420 / 124–126 | [M022](M01-C02-M022-M026.md#L13) N022；C 898–912,1219–1246（Position/Length 仅槽表对照） |
| M023 | `T::CEvrFilterWrapper(__in UINT uiID)` | 427–437 / 130–132 | [M023](M01-C02-M022-M026.md#L23) N023；C 1–75,132–137,139–145，A Create |
| M024 | `virtual T::~CEvrFilterWrapper()` | 439–452 / 134–136 | [M024](M01-C02-M022-M026.md#L33) N024；C 920–933,935–946,948，A 未发布回收 |
| M025 | `HRESULT T::Init(void)` | 464–512 / 138–140（空参） | [M025](M01-C02-M022-M026.md#L43) N025；A Create，C Create/AttachEvents/Query/BuildVtable；原支持 avloader.cpp 279–291,303–306,619–687 |

### F022：`M01-F022-` + 表中键

实例均归 F022:28；下表行号均是共享模板 `shared/util/UtilLib/MemUtils.h` 中的对应体定位，不转移 owner。

| 键 / 别名 | 限定签名 | 共享宏定位 | 报告专属段、待证项与候选锚点 |
|---|---|---|---|
| M001 / H001 | `__allocator inline __bcount(cb) void * __cdecl T::operator new(size_t cb)` | 230 | [M026](M01-C02-M022-M026.md#L55) N026；A Create，C 132–137,139–145,948 |
| M002 / H002 | `__allocator inline __bcount(cb) void * __cdecl T::operator new[](size_t cb)` | 231 | [M027](M01-C02-M027-M031.md#L9) N027；A 12–29，C 132–137,139–145 |
| M003 / H003 | `inline void __cdecl T::operator delete(void *pv)` | 232 | [M028](M01-C02-M027-M031.md#L19) N028；C 143,920–933,935–946,948 |
| M004 / H004 | `inline void __cdecl T::operator delete[](void *pv)` | 233 | [M029](M01-C02-M027-M031.md#L28) N029；C 132–137,143,948 |
| M005 / H005 | `inline __bcount(cb) void * __cdecl T::operator new(size_t cb, __bcount(cb) void *pv)` | 234 | [M030](M01-C02-M027-M031.md#L38) N030；C 132–137 |
| M006 / H006 | `inline void __cdecl T::operator delete(void *pv, void *)` | 235 | [M031](M01-C02-M027-M031.md#L49) N031；C 139–145,948 |

反查七份报告的 31 专属段及四页的 31 个真实 `[x]`：D（唯一定义库存）= R（报告专属段归一到真实键）= C（真实 Reviewed 键）= {F021 M001–M025, F022 M001–M006}。D−R、R−D、D−C、C−D、R−C、C−R 分别为空，仅限本轮所核文档。报告顺序号 M026–M031 一对一回连 H001–H006，不创建 F021 M026–M031；上下文中引用的旧方法、共享支持和相邻实例不是该报告专属段，不重计。

## 声明、支持及待证

- F022 的 25 条配对声明按限定类型、参数、调用约定和 `default` 回连上表 F021 键；按既有类型库存，无剩余本地仅声明方法、纯虚或禁止复制声明。`IMediaSeeking` / `CCriticalSection` 外部类型、F022:149 `CriticalSectionGuard_t`、成员及计量登记单列不增键；STDMETHOD 系列、SAL、隐式成员不作为额外定义。F022 无单独手写 inline 体。
- 共享宏定义 229–235 只作支持。标量/数组 new 走清零分配，标量/数组 delete 走释放；CLEAR placement new 清零调用者缓冲区，placement delete 释放第一个地址，不视为 no-op。`MemUtils.h` 45–50,128–132,247–275、`MemUtils.inl` 22–46,72–98、`MemUtils.cxx` 223–239,294–306 仅为既有局部记录。实际 SDK/PCH、包含/链接、WPP/tmh 生成、DBG/RETAILDEBUGLIB/PERFMETER 选支、heap 绑定与消费者、数组/placement ABI、OOM 及调用配对仍 Unknown / NeedsEvidence。
- 原→候选：N01–N03、N002–N031 均为各报告内独立待证项，无新增问题单或确认。缺 EVR 聚合身份/接口与引用关闭、阶段切换及 IMediaSeeking 能力位、格式/单位、双位置/flags、倍率/时长/可用窗口/preroll 与失败输出合同的实际调用对照。候选→原：A 的注册发布和挂事件、B 的合成职责、C 的槽表/异步关闭及单槽存储仅为局部 CandidateOnly，缺真实消费者、反向归属及覆盖闭包。若另获支持取证授权，先按报告中对应 N 项补双方实际调用边与输出/寿命合同，再独立核配置、生成、allocator 和消费者；本轮不取新证或裁定等价、缺实现。
- 文档状态差异：物理库存 F021/F022 仍列 NE/P/待建，组父清单仍列 PendingExpansion，早期报告中旧计数和“下一”仅为历史。真实逐键库存和 Reviewed 框证明本地有限文档账，不覆盖实际配置、树级声明/消费者、映射或整组状态；原证据页和父框原样保留。

## 计数、门禁与续接

有限文档组 +1、键 +31、组外片 +0：**19/51 组（318 键）+ B07 十二片（113 键）= 431 键**；余 32 组（含 B07），85 物理文件尚未全核。C02 Reviewed31/known31、M01 Reviewed1026/known1026 不变；本轮 known/Reviewed/Confirmed/NotImplemented 均 +0。完整分母 Unknown / MethodInventoryIncomplete。

仅勾阶段二计划 C02 有限文档子门；C02 整组、R04、R03 与 B07/B08 整组、E012/支持闭包、M01、全 13 模块阶段二父验收均不勾。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码，未构建、测试或执行，未用终端或脚本、未再次委派、未处理 artifacts。

唯一下一候选待监督者单独分派：**R04/C03（F026 `fakepp.cpp`、F027 `fakepp.h`）有限既有文档定义、配对声明与宏实例对账**。输入见[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)的 R04/C03 待领项；仅备输入、不执行，不开放 C04–C07、支持闭包验收或 Balance/Rate。
