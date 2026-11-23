# Balance 当前源码核实：读取授权阻塞记录

**SourceVerificationBlocked / CurrentDefectStatusUnknown / ManagedX86NotRun / ManagedX64NotRun / NativeX86NotRun / NativeX64NotRun / OverallOpen**。

## 范围与结论

本记录对应本轮第二个且当前唯一执行子智能体的 Balance 整数百分值量化核实任务。实际仓库根为 `d:\lindexi\Code\dotnetcampus\WpfLab\WpfGfxShape`，文档根为 `WpfGfxShape/Docs`。

本轮完成适用规范及 Balance 历史闭环的文档核读，未读取生产/测试源码，未搜索源码符号，未运行验证。因此不能断言历史修复仍在、当前没有缺陷、已经修复或验证成功。当前缺陷状态为 **Unknown**，而不是 ConfirmedBug 或 Passed。未转入 A07/A08 文档对账，未启动 Rate，未领取 B006 或其他方法审查。

## 精确阻塞与适用边界

- `WpfGfxShape/Docs/current/current-recovery.md:5` 明确：“本轮仅文档落盘回读，不子委派、不运行、不读取或修改源码”；同页第6行规定第三阶段 GlobalLocked，全部13模块第二阶段全局门达成后才可另派修复。
- `WpfGfxShape/Docs/current/next-code-task.md:3` 同样包含“不读取或修改源码”；第5行禁止“执行/构建/测试/发布”，并保留全局修复锁。
- `WpfGfxShape/Docs/source-audit/checklists/rules.md:7–9` 允许第二阶段有限只读排查，但禁止代码修改及运行，并规定全部13模块达全局门前第三阶段 Locked；这不是对任意 Balance 调查的普遍授权。
- `WpfGfxShape/Docs/specifications/charter-evidence-and-continuity.md` §8 要求不绕过当前约束，§12 规定强约束只由用户明确修改。

阻塞静态核实的直接条款是当前入口的“不读取或修改源码”，不是把 GlobalLocked 本身误解为禁止所有静态审查。本轮任务已明确要求：如静态读取也被阶段禁止，则停止并记录最小决策；因此没有把 Balance 优先顺序视为解除该禁止条款。专用构建/测试/沙箱能力的存在亦不构成运行授权。

当前入口仍写 B006，而任务提供的较新进度提示为 M01 局部 Reviewed1026/known1026、完整分母 Unknown；本轮未核对该进度，不选定哪份计数为新事实，不修正全局调度，不扩大成 A07/A08 对账。

## 历史 Balance 结论及证据边界

本轮亲读的历史来源为 [Balance 独立闭环](balance-quantization-independent-closeout.md) 全文。下列仅转述历史报告，不是本轮源码实证或原始收据复核：

- 历史报告称 `WasapiSharedOutput.BalanceGains` 对有限 `[-1,1]` 唯一执行 `(int)(value * 100 + 0.5) / 100.0`，匹配原版32位整数向零截断；例为 `-1→-0.99`、`-0.5→-0.49`、`+1→1`。非有限/越界拒绝不被宣称为原版逐值等价。
- 历史报告称 identity 缓存、owner 初值及后续命令保留原始 double，RenderCore 初始/后续输出共同进入 ApplyBalance，仅输出时量化一次；mono 原始非零先拒绝，不能先量化为零再放行。
- 历史测试使用 COM 缓存及反射调用生产 ApplyBalance，失败 ABI 记录器返回 E_FAIL 并记录增益；不覆盖成功设备初始化及真实 owner 队列消费至成功输出。不能把 InitialAndRepeated 测试名扩大为端到端连续播放验证。
- 本轮未核实上述方法当前定义、所有同级调用、初始/后续路径、mono guard、重复量化或遗漏入口；未核对当前测试实际断言。相关缺口保持 Unknown，不从历史推断无回归。

|证据类别|历史报告所载 x86 / x64|本轮 x86 / x64|
|---|---|---|
|Managed 定向|各44/44，exit0|NotRun / NotRun|
|Managed 相关|各97/97，含定向44，exit0|NotRun / NotRun|
|Native Balance 历史关联场景|两架构均 Failed；初始化关闭场景不含 Balance|NotRun / NotRun|
|真实设备|两架构端点0，0x80070490，DeviceBlocked|NotRun / NotRun，不重试设备|

历史原件定位仅沿报告引用保留，未盘点 artifacts、未打开这些原件：

- `WpfGfxShape/artifacts/balance-quantized/final-{x86,x64}-targeted/TestResults/`：`balance-quantized-targeted.trx`、`process-exit.json`。
- `WpfGfxShape/artifacts/balance-quantized/final-{x86,x64}-related/TestResults/`：`balance-quantized-related.trx`、`process-exit.json`。
- `WpfGfxShape/artifacts/balance-quantized/native-{x86,x64}/Results/audit-summary.json` 及报告引用的角色收据。
- `WpfGfxShape/artifacts/balance-quantized/device-{x86,x64}/TestResults/audio-position-device.json` 及 `device.trx`；历史报告明确设备 OS exit 为 Unknown。

当前对照合同还记录其他历史树的 Native preflight 通过；它们不是 Balance 成功输出证据，也不能覆盖上述失败或认证当前源码。托管结果不替代 Native，量化一致不证明声学、mono 或完整替换等价。

## 最小待决策与下一独立任务

唯一所需最小决策：**是否明确允许下一唯一串行执行者暂时覆盖当前入口的源码读取禁止，仅对 Balance 做一次生产及测试源码的只读核实？** 这项许可不应解除 GlobalStage3Locked，不授权修复、构建、发布、测试、Native 或设备运行，也不授权 Rate。

获准后下一独立任务仅为 Balance 静态核实：定向定位原版整数转换与候选量化入口；追踪所有同级调用、缓存/owner初值/命令、初始及后续输出、mono原始值 guard；核对当前测试断言及遗漏；按历史报告路径定向核读必要收据，区分历史与当前树。交付可定位的源码行及有边界的结论，发现问题只登记待证/待修，不在锁内修复。若未获许可则保持本记录阻塞，不以 A07/A08 或 Rate 替代任务。

以后如另行授权运行，仍须 x86+x64；监督进程零gfx，原版/原版repeat/候选各独立进程且各唯一gfx；同一冻结验收程序/runtime/输入/配置/业务方法与顺序，角色仅DLL身份及证据目录。禁止双加载、原版委托/fallback、候选等待/补偿/分流或宽容判据。沙箱必须显式仅回传 Results 或 TestResults；不移动清理重组 artifacts，不改输出配置，不凭父目录含 Package 判定污染。

## 本轮实际改动与验证

仅新增本文件；历史报告、当前恢复/调度、生产/测试源码及输出配置均未修改。已读关键文件为章程及其 implementation/evidence 两主题页、Docs README、current-recovery、next-code-task、current-comparison-contract、current-validation-matrix前35行、第二阶段 rules，以及 Balance 历史闭环全文。目录/文件名读取仅用于定位文档与适用规范，未枚举 artifacts。

生产源码读取0、测试源码读取0、代码修改0、构建/发布/测试/沙箱运行0、终端/脚本0、再委派0。无本轮TRX、进程退出收据或Native输出。文档验证仅为保存后回读本文件，确认条款定位、链接、历史归属、NotRun矩阵及下一独立任务；不构成代码或产品验证。
