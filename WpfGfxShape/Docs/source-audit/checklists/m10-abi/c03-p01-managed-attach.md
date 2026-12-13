# C03-P01 托管导入、句柄与附着构造

Owner `M10-S2-C03` · [领取](c02-p01-control-exports.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L15) · [原队列](../../plans/m10-abi/queue-001.md#L37) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p01-next)。仅 `core/control/dll/exports.cs:76–144`；结构、工厂及其余成员不包含在本包。

| 托管定义键 | 静态行为 |
|---|---|
| `C03:78` `MediaControlHandle()` | 调 SafeHandle 基构造 `(IntPtr.Zero, true)`，声明拥有句柄。 |
| `C03:85` `MediaControlHandle.IsInvalid.get` | 原句柄为零才判无效，不以负一为无效。 |
| `C03:91` `bool MediaControlHandle.ReleaseHandle()` | 以原句柄调用 `Imports.Release` 后返回 `true`；本体无独立释放错误状态。 |
| `C03:125` `MediaControl()` | 私有空构造，无本地初始化动作。 |
| `C03:131` `MediaControl(int)` | 以不变区域格式拼接 `wpfgfx_v0400-` 与进程 ID，先 Attach 写 `_debugControl`，再取映射指针写 `_pFile`，两次均经 `IFT`；本体未见第二步失败时显式清理，实际回收与借用期仍待证。 |

:100–117 为四条 `milctrl.dll` 导入声明，非托管方法体，不入本包方法计数：`CanAttach` 用 `LPWStr`、`out bool`；`Attach` 用 `LPWStr`、`out MediaControlHandle`；`Release` 用原始 `IntPtr`；`GetDataPtr` 入参是 `MediaControlHandle`、返回 `out IntPtr`。声明未显式设置 `CallingConvention`。定义边回连 [C02](c02-p01-control-exports.md)，不复审。以 `MediaControlHandle`、`MediaControlFile`、`wpfgfx_v0400-`、`MilCore-` 和 C02 四导入名为界检查 `WpfGfxShape/Code`，未定位对应边；未证明缺实现。有效封送、名称与 producer 的对应、SafeHandle 终结与映射指针期限仍待证。

五项为有限静态 `Reviewed`，映射与 ABI 保持 `NeedsEvidence`。方法 +5／+5，C03 局部 **5／5**，M10 **373／373**；C03 `PendingExpansion`，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P02：只核 `exports.cs:145` 起的 Attach／CanAttach 工厂和紧邻错误处理/取值首窗，最多 5 个定义；共享结构布局与后续属性另留同组，不跳至 C04。
