# I07 AV schema：定义、生成、消费与静态收口

唯一 owner `M10-S2-I07` · [物理键 I07](../../inventory/m10-abi/files-002.md#L32) · [原队列 K7/G/L](../../plans/m10-abi/queue-001.md#L52) · [原账](checklist-003.md#i07-task) · [权威账](index.md#i07-local) · [唯一动态](../../reviews/m01-av/index.md#m10-i07-next)。沿用 [I06 先例](i06-static-closure.md#i06-disposition)：关闭可裁决的静态缺口，正式验收另列，不把运行待证排成并行任务。

<a id="i07-definitions"></a>
## 全文件定义盘点

原树路径相对 `src/Microsoft.DotNet.Wpf/src`；下文 `AV/` 指 `WpfGfx/core/av/`，`PC/` 指 `PresentationCore/System/Windows/Media/`。候选路径相对 `WpfGfxShape/Code/WpfGfxShape`。行号指本次只读核对的仓内文本。

- 唯一物理文件 `WpfGfx/include/wgx_av_types.w:1–98`。`:25–31,93–95` 是 C# 导入、命名空间和收尾；`:38–40` 是原生 `#pragma once`；`:47–70` 共享 `AVEvent`；`:72–84` 仅原生 `AVEventData`。其余为说明/分隔符或块外文本。
- 块外 `:86` 只有 `;end PUBLIC`，无对应 `;begin PUBLIC`；`gencode.pl:560–590` 在顶层识别这些标记，`end` 只清公开标志，末行块外引号不是输出内容。仓内两份托管枚举均是 `internal`；无配置特化的 I07 方法体、外部模板并入或独立声明待配对。
- 定义集合：1 枚举（14 项）＋1 结构（5 字段），显式方法定义 0。以一个职责支持包结转，不为成员、转引、输出副本或消费方法创建 methodId。

<a id="i07-support"></a>
## NE01：生成、快照与生产输入（静态闭合）

| 边 | 仓内证据与边界 |
|---|---|
| 历史生成合同 | `WpfGfx/include/GraphicsInclude.nativeproj:3,10–36` 明列 I07 `SchemaFile` 与外部 DevDiv 导入，`PrepareForBuild` 依赖 `GenerateCodeFromSchemas`，以 schema 和 `gencode.pl` 为输入，声明中间 `.h/.cs` 与 intra `.cs` 为输出，文本另同时复制 `.h/.cs` 到 intra。`gencode.pl:555–595` 分派 C#、C++、共享块；[I02](index.md#i02-local)／[I03](index.md#i03-local) 只回链。不能由旧项目文本推定当前构建执行它。 |
| 仓内快照合同 | [M12 F118–F120](../../inventory/m12-generation/files-003.md#L35)；`include/processed/README.txt:1–3` 自述快照取自历史中间输出，不证明精确版本或实际生成者。`WpfGfx/Graphics.props:8–30,108–120` 从 `processed` 取两份 I07 快照，`IntermediateOutputPath` 非空时在 `Build` 前安排复制，仅当目标不存在时复制，并声明中间包含路径。已有中间头可与快照竞争；仅凭文本不能认定生效文件。 |
| 原生消费 | `AV/precomp.hpp:70` 引 `wgx_av_types.h`；`AV/av.vcxproj:29–53,63–88` 将 AV 建为静态库，声明 PCH Create/Use、包含目录及主要发布/桥接单元；`core/dll/wpfgfx.vcxproj:106–108` 引该 AV 项目。仓内文件名检索只见 `include/processed/wgx_av_types.h` 同名实体，不排除外部或中间件。 |
| 托管消费 | `PresentationCore/PresentationCore.csproj:40,790` 明列 `Common/Graphics/wgx_av_types.cs` 与 `mediaeventshelper.cs`；直接编译项是 `Common` 副本，不能把被复制的 `processed/*.cs` 当成这个项目的编译输入。`Common` 副本是外部消费证据，不添 M10/M12 物理键。 |
| 双向差集 | 原 `.w:52–68` 对原生快照 `.h:11–27`、快照 `.cs:15–30`、`Common/Graphics/wgx_av_types.cs:9–24`：枚举逐名逐值一致，缺项/多项均 0；两个 C# 副本都在 `System.Windows.Media`，导入/注释不作语义漂移。`.w:76–83` 对 `.h:32–39`：对齐注记、类型、顺序及尾数组一致，字段缺项/多项均 0；C# 不含 struct 是 `CPP_ONLY` 的预期投影。F119/F120 只回链，不因文本匹配宣布生成器重跑一致。 |

<a id="i07-events"></a>
## NE02：逐枚举生产、分派与候选差集（静态闭合）

原生发送点以 `AV/` 为前缀；原托管列 `helper` 指 `PC/mediaeventshelper.cs`。候选 `Identity` 指 `Core/Av/IndependentMediaIdentity.cs`，`Instance` 指 `Core/Av/MediaInstance.cs`。`—` 表示在本次边界未找到相应发布/专用分派，不等于运行不可能。

| `.w` 行／值 | 枚举成员 | 原发送（具名调用） | 原托管静态分派 | 候选生产源码发布 |
|---|---|---|---|---|
| 54／0 | `AVMediaNone` | — | `helper:235` 初始化；无 case | — |
| 55／1 | `AVMediaOpened` | `WmpEventHandler.cpp:372`；`fakepp.cpp:312` | `helper:267–273` Opened，Normal | `Identity:326,436` |
| 56／2 | `AVMediaClosed` | `fakepp.cpp:240` | default | — |
| 57／3 | `AVMediaStarted` | `fakepp.cpp:341,368` | default | — |
| 58／4 | `AVMediaStopped` | `fakepp.cpp:395` | default | — |
| 59／5 | `AVMediaPaused` | `fakepp.cpp:438` | default | — |
| 60／6 | `AVMediaRateChanged` | — | default | —；设置播放速率不是发布事件 |
| 61／7 | `AVMediaEnded` | `WmpEventHandler.cpp:563`；`wmpstateengine.cpp:4284`；`fakepp.cpp:238` | `helper:296–302` Ended，Normal | `Identity:622` → `Notify:77–86` |
| 62／8 | `AVMediaFailed` | `WmpEventHandler.cpp:898`；`wmpstateengine.cpp:898`；`UpdateState.cpp:450`；`DummyPlayer.cpp:303` | `helper:275–278` HRESULT 转异常 | `Identity:370,436,464,488,636,756` |
| 63／9 | `AVMediaBufferingStarted` | `WmpEventHandler.cpp:411` | `helper:280–286` BufferingStarted，Normal | —；状态查询不是事件发布 |
| 64／10 | `AVMediaBufferingEnded` | `WmpEventHandler.cpp:406` | `helper:288–294` BufferingEnded，Normal | —；同上 |
| 65／11 | `AVMediaPrerolled` | `wmpstateengine.cpp:4640` | `helper:304–310` Prerolled，Normal | `Identity:327` |
| 66／12 | `AVMediaScriptCommand` | `WmpEventHandler.cpp:464` | `helper:312–315,349–368` 读长度/字符串并派发 | 有通用双字符串打包入口；未找到生产发布调用 |
| 67／13 | `AVMediaNewFrame` | `CompositionNotifier.cpp:158` | `helper:317–327` NewFrame，Background | `Identity:596`；`Instance:12` 经 `CompositionNotifier.cs:73–84` |

范围：原树按 `AVEventData`、`AVEvent`、14 个成员及文件名查找，区分声明、跟踪标签、转发和发送；候选 `WpfGfxShape/Code` 搜索同名类型/成员和语义词（含 Buffering、ScriptCommand、Prerolled、NewFrame），再在生产根追 `RaiseEvent`、`BuildPacket`、`Notify(owner, …)` 及数值调用。`AV/milav.cpp:117–148,244–255` 证明 FakePP 有 `DBG && PRERELEASE` 及注册表选择条件；不能将 2/3/4/5 的 FakePP 发布写成零售常规路径。

明确差集：原托管 case＝{1,7,8,9,10,11,12,13}；default＝{0,2,3,4,5,6}（0 另作初始值）。候选已定位专用数值发布＝{1,7,8,11,13}，超出原托管 case 的发布未见；原托管处理而候选未定位专用发布＝{9,10,12}。`Abi/MediaExports.cs:40–53` 有速率设置及缓冲查询，不能补成发布边。3 个差项保留“原有发送/分派，候选生产调用未定位”；既不把通用字节转发算专用发布，也不判 `NotImplemented`，更不宣称行为等价。

<a id="i07-packet"></a>
## NE03：逐字段与转发合同（静态闭合）

`AV/mediaeventproxy.cpp:295–308,321–373` 无字符串走结构聚合初始化，以 `sizeof` 送出；字符串分支按 `wcslen`、检查加/乘及 4096 上限（`mediaeventproxy.h:144`）分配，写字段后复制两串。`AV/eventproxy.cpp:158–174` 持锁，未 shutdown 时回调 descriptor；`PC/EventProxy.cs:74–96,109–149` 连接 `MILCreateEventProxy`、委托与 `IInvokable`；`helper:231–265` 以 16 字节为最小头，不要求等于原生结构 `sizeof`。候选 `Core/Av/MediaEventProxy.cs:42–44,110–124,149–171` 经排队打包、`Core/Av/EventProxy.cs:137–161` 转发字节和长度；这是 K7 静态边，不是导出或回调 ABI 验收。

| `.w`／字段 | 原写入 → 原消费 | 候选对应与静态边界 |
|---|---|---|
| 78 `DWORD avEvent` | proxy `:297,350` → helper `:262` 读 UInt32 并按枚举分派 | `BuildPacket:163` 偏移 0，四字节小端；参数为 `uint`，无候选同名枚举。 |
| 79 `HRESULT errorHResult` | proxy `:297,351` → helper `:263,275–278` 保留位模式并仅在 Failed 转异常 | `:164` 偏移 4，四字节有符号值的小端写入。 |
| 80 `ULONG typeLength` | proxy `:297,321,353` → helper `:353,358` 读第一个长度 | `:152–155,165` 偏移 8；长度以 UTF-16 代码单元计，不含终止符。 |
| 81 `ULONG paramLength` | proxy `:297,322,354` → helper `:354,359` 读第二个长度 | `:153,156–158,166` 偏移 12；没有 type 时没有第二段。 |
| 82 `WCHAR typeAndParamStrings[1]` | proxy `:356–365` 从尾数组起点连续写两串；第二次复制复用第一串终止符的位置；helper `:356–366,394–399` 仅有订阅时按长度逐个读 UInt16，不跨过中间终止符 | `:159–170` 从 16 写连续 UTF-16 单元，零填充尾部；按 20＋2×(两长度之和) 分配，不复制 C++ 内存对象。 |

差集：四个头字段及字符段均有候选线格式对应；原 `__declspec(align(4))` 和尾数组是内存声明，候选是显式小端字节布局，不存在 C# struct 可做逐字段 ABI 绑定。原发送端 `sizeof(AVEventData)` 是编译结果，候选常量 20 不是原生实测；原 C++ 路径受 C 字符串终止语义约束，候选显式截断内嵌 NUL，字符串重载又将 null 规整为空。长度门、尾部、异常和实际回调可观察行为不得由文本一致性替代。

<a id="i07-disposition"></a>
## 父项重算与正式待证

- [x] `I07-NE01` 仓内生成/复制/编译输入与投影差集；`I07-NE02` 逐枚举原发布/消费与候选差集；`I07-NE03` 逐字段包线及转发边。三项静态处置闭合，无未登记静态差集。
- [x] I07 静态交付完成。覆盖原组 1、原文件键 1，原分母不变；独立支持包 +1，I07 方法已定位/静态 Reviewed 为 0/0，M10 仍 536/536。Confirmed、NotImplemented 均 +0，M10 完整方法分母仍 `Unknown / MethodInventoryIncomplete`。
- [ ] `I07-NE04` 有效配置与产物（G/L）：仅后续独立授权，核 x86/x64 实际项目项、属性、包含顺序及 PCH 最终来源；记录目标是否复制或因既有文件跳过、快照/有效产物标识和版本、历史生成链是否适用；量测 `sizeof`、对齐和各字段偏移，并核实际加载导出/回调约定。I02/I03/M12 是依赖证据，不重开其范围。
- [ ] `I07-NE05` 真实消费与行为（K7/L）：仅后续独立授权，捕获原/候选实际包与回调记录，核无字符串、双字符串/空串、长度边界、HRESULT、寿命与调度；对照 1/7/8/11/13 的发布、订阅和顺序，对 9/10/12 查所选后端及对应场景，分别记录未触发、未支持或已观察，不把源码负检索当运行结论。FakePP 按实际配置单列。此处只登记取证判据，不启动执行。

正式验收仍 `NeedsEvidence`；I07 正式组门、I 域、M10 和全局门不勾，x86/x64 Managed 与 x86/x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。本交付只写 Docs，源码和脚本只读。唯一后继见[动态登记](../../reviews/m01-av/index.md#m10-i07-next)。
