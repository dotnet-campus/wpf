# M10 候选名称差集：Core 参考与 milctrl 承接处置

[已结转枚举](module-candidate-named-exports.md) · [权威账](index.md#m10-candidate-named-local)。只核名称差集中一条生产候选边与四条 control 原边；K9 两个既有诊断不重计。同名主 DLL 的 106 条逐名定位及原定义归属复用 D05-P03–P10，不复审原方法或修改正式状态。

<a id="core-reference"></a>
## Core：仓内 DEF 之外的参考兼容边

| 来源 | 静态可用结论 |
|---|---|
| [10.0.1/10.0.9 历史记录](../../../history/completed-work/bounds-protection-current-validation.md#发布runtime偏差的真实保留) | 框架依赖轮落到 10.0.1，原版缺入口；换回 10.0.9 才恢复对照。两者为历史输入，不能推广到其他补丁版。 |
| [10.0.9 PublicAbi 历史记录](../../../history/completed-work/two-test-projects-consolidation.md#L67) | x64 官方 `wpfgfx_cor3.dll` SHA256 `098D9CEFACA7B1E36460EB28F2725D7AFDB8E93855C29F8DD3627A1FB692AE8E`；记录的 PresentationCore `MilCoreApi` 导入为 `void(Boolean)`、Winapi、`ExactSpelling=false`、无显式 `MarshalAs`。仅说明当时参考身份及导入侧元数据。 |
| [10.0.13 双架构历史记录](../../../history/completed-work/replacement-supervised-shader-size-boundary-fix.md#原始内容输入与-actual-身份) | 官方 `10.0.13-servicing.26504.104`，记录的 commit `4099f83977f4d29604a9aeb971fb0a7bc1d5f699`；x64/x86 参考 SHA 分别为 `AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1`、`5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834`。历史有限软件 shader 对照支持该版本的参考关联，不是本轮运行、全行为证明或 servicing 源码绑定。 |
| 当前仓库源码 | `Core/BoundsCheckProtection.cs:9–14`：`void SetDisabled(int)`、Stdcall、非零归一化；`Core/SoftwarePixelShaderProgram.cs:22–31`：空输入先换 identity；开关只控制严格大于 1 MiB 的拒绝，此后基础结构检查仍存在。历史“无生产消费者”仅适用旧树。仓内 `src/Microsoft.DotNet.Wpf/src` 复查 `BoundsCheckProtection`/`DisableBoundsCheck` 无命中，`WpfGfxSwitches` 文件名在 `src` 未定位；历史提及的 main 片段不得绑作 servicing 对应源码。 |

**静态处置：** D05/M10 模块保留 1 条「主 DEF 外、历史参考兼容」名称差异；不判 CandidateOnly 产品功能，不给已审原签名增键。现有仓内文本范围内已核版本身份、声明和消费者；原 servicing 原生定义、完整保护语义、有效封送及两架构 PE 待证。未来另行授权时冻结实际参考 DLL/PresentationCore 身份，核导出修饰与 BOOL 参数，再区分阈值、基础语法检查及失败传播；不能从历史结果推出现树通过。

<a id="milctrl-handoff"></a>
## milctrl：原控制共享区与候选异名反查

复用 [C02 四签名](checklist-002.md#c02-task)、[C03 导入/封送](c03-p18-import-export-marshalling.md)、[节名/version](c03-p17-section-name-version.md)、[C04 DEF](checklist-002.md#c04-task)。闭环特征是生产端按 PID 创建命名节，探查/附着按名打开及校验版本，视图指针随句柄借用直到释放。原 `partitionmanager.cpp:219–247` 与附着端使用 `wpfgfx_v0400-`，探查端用 `MilCore-`；两段前缀在整个 `src/Microsoft.DotNet.Wpf/src` 的命中仅为 `exports.cs:141,163` 与 `partitionmanager.cpp:239`，未定位 `MilCore-` 创建或改写边。

| C02/C04 原边 | 候选反查与边界 |
|---|---|
| `CanAttach(PCWSTR, BOOL*)` | 候选生产根未定位节名/版本探查。`SystemPolicyExports.cs:23–28,45–66` 的探查是 Vista 上 DWM GraphicsStreamClient，不检查控制节版本。 |
| `Attach(PCWSTR, void**)` | 未定位按名打开/映射控制节的候选接线。`PartitionManagerExports.cs:58–81` 获取调度器并更新优先级，不创建原控制节或交付控制句柄；HWND attach 是窗口对象绑定，不以节名接入。 |
| `GetDataPtr(void*, void**)` | 未定位控制视图借用。`SystemPolicyExports.cs:34–43,69–76` 的资源指针来自 `FindResourceW`/`LockResource`，不是映射视图；设备共享位图/COM 指针不等于控制布局。 |
| `Release(void*)` | 未定位控制视图解除映射与句柄释放组合；`PartitionManagerExports.cs:90–100` 降初始化引用并释放调度器。进程内 `ProcessRenderPolicy.cs:7–31` 的 bool/generation 加锁状态无跨进程视图或借用。 |

负证边界：对整个候选生产根搜索 `milctrl.dll`、`MediaControl*`、`GraphicsControl*`、两个节名前缀、`DEBUGCONTROL_VERSION`、`GetDataPtr`、`Create/OpenFileMapping*`、`Map/UnmapViewOfFile*`、`MemoryMappedFile` 与 `NtCreate/OpenSection`、`NtMapViewOfSection` 等特征；未定位相应接线。另查动态导入命中为 DWM、D3D、DWrite 等外部消费线索；这不是对任何非字面机制、外部生成/绑定或第三方实现的不存在证明。

**静态处置：** 4 个原名保持 `Unmapped / NeedsEvidence`，不判 `NotImplemented`，不分配给进程内策略的 owner。四条的仓内已知异名路径均有排除理由；独立 DLL 是否被保留、替换或由外部承接以及 `MilCore-` 生产者仍未证。将来另行授权后先确认实际加载的控制 DLL/消费者和生产者，再按四项测命名节、版本拒绝、BOOL、指针借用/释放及失败路径，不以同名或普通 HWND/资源行为代证。

## 限定门裁决

可勾「Core 参考版本与 C02/C04 异名负证静态处置」，不够勾模块静态总门。名称差集不变，正式有效配置、生成/外来链接输入、PE 及绑定继续 `NeedsEvidence`；运行四格独立为 `NotRun`，`Stage3=GlobalLocked`。不增加原方法、不重计 K9、不销问题。
