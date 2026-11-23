# R03/B07 E004：F080 第四片有限既有文档定义对账

## 范围与逐键核对

仅 [B07](../../plans/m01-av/queue-b.md)及[展开队列 E004](../../plans/m01-av/b07-expansion-queue.md)指定的 F080 `wmpstateengine.cpp` cpp:1255–1290、M01-F080-M036–M037。[物理库存](../../inventory/m01-av/files-002.md#L44-L45)登记 F080/F081。定义唯一 owner 为 F080/B07 的 `CWmpStateEngine`；F081 `WmpStateEngine.h` 的两条配对声明只作支持，计入0。F082 归 B08，不在本片。

D 为[库存004](../../inventory/m01-av/methods-b07-004.md)的唯一 `SourceLocated`、`Reviewed/Reviewed` 定义键，R 为既有报告专属段，C 为[复选页004](../../checklists/m01-av/methods-b07-004.md)真实 `Reviewed[x]`（非验收框）。下表键均带 `M01-F080-` 前缀。

| 键与完整定义签名 | F080 定义（签名）／F081 声明 | D / R / C |
|---|---|---|
| M036 `STDMETHODIMP CWmpStateEngine::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv)` | cpp:1255–1266（1255–1260）；h:220–223 使用 `STDMETHOD(HrFindInterface)` | D11、23 / [R M036](M01-B07-M032-M036.md#m036--hrfindinterface)（43–50）/ C6 `[x]` |
| M037 `__override void CWmpStateEngine::Run(void)` | cpp:1278–1290（1278–1283）；h:228–232 `__override void Run(void);` | D5、24 / [R M037](M01-B07-M037-M040.md#m037--run)（7–14）/ C8 `[x]` |

反查两份报告各一个专属段及两个实勾框，签名、范围、owner 均回到同一库存键。D=R=C={M036,M037}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片既有文档。共享报告其余方法段和候选支持都不计入。保留 SAL、`STDMETHODIMP`/`STDMETHOD` 与 `__override` 拼写；两键均非 static、无 const 方法限定及默认参数。库存记载无显式 `#if/#else` 定义变体；Run 的 `DBG_CODE` 仅为待证配置支持，不增定义键。

## 局部证据与双向缺口

仅转记既有报告，不重新核读原体、候选正文或调用链。[I017 M036](../../issues/m01-av/M01-AV-I017.md#L271)及[I017 M037](../../issues/m01-av/M01-AV-I017.md#L253)和两个方法验收框均未勾。

| 键 | 报告已记录的局部证据 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M036 | 原扩展钩子不读 `riid`、不写 `ppv`，固定 `E_NOINTERFACE`；IUnknown 由 `CMILCOMBase` 处理。候选 `IndependentMediaIdentity.cs` 的 `Query` 898–913 检查并清零输出、筛 IID、成功增引用；`AddRef` 915–919、`Release` 921–933、`FreeIdentityAsync` 935–948 仅为支持 | 核实基类公开 QI 的参数、输出、错误优先级、身份及引用合同，不能从钩子推断公开行为 | 候选公开 QI 的成功路径、身份与引用并发/最终释放，需找回原基类及派生层责任和实际 ABI |
| M037 | 原 `TRACE` 后按 `DBG_CODE` 记录线程 ID，再调用一次 `HandleStateChange`；候选 `IndependentVideoPlaybackOwner.cs` 的 `Run` 327–387 是常驻循环，`Enqueue` 90–106 经 Task 传递命令异常，构造81–88仅为调度支持 | 需核调度、重入、错误、唤醒及关闭排空的可观察对应；单次处理不等于常驻循环 | 候选命令/Pump 失败、资源排空与关闭完成对应到原调度、状态处理及清理责任；DBG 线程记录不证明 MTA 等价 |

实际编译/链接配置、生成、宏展开、SDK/PCH、继承/ABI 与支持闭包仍 Unknown / Pending；CandidateOnly 全量反查及双向覆盖仍 Pending / NeedsEvidence，不填零。最小补证为公开 QI 与引用寿命合同、调度到关闭的可观察合同及对应配置，本片不补证、不修复。物理库存的 `NE/P/待建`、展开队列总述和库存004早期快照不覆盖局部 Reviewed 登记；历史“下一未审”不用于当前对账续接。I017 仍 NeedsEvidence；Confirmed 新增0、NotImplemented 新增0，不判 Equivalent 或 Passed。

## 交付与唯一续接

E004 两个既有键有限对账完成；独立片+1、组+0、known+0/Reviewed+0。B07 E001–E004 四片37键（12+20+3+2）；组仍16/51（255键），余35组含 B07，有限对账累计255+37=292键，不宣称85物理文件均已核。M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。只同步 E004 有限子门；方法验收、B07 整组、R03、M01 及全13模块阶段二父门保持未勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同不变。未读改源码，未运行、构建、测试、使用终端或脚本、再委派或处理 artifacts。

唯一下一待单独领取：**R03/B07 E005-01，F080 cpp:1295–2125，M01-F080-M038–M047**，仅做有限既有文档定义对账，见[展开队列](../../plans/m01-av/b07-expansion-queue.md)及[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)。本次未执行 E005；后续片、F081 定义/宏、B08 和 Balance/Rate 不自动开放。
