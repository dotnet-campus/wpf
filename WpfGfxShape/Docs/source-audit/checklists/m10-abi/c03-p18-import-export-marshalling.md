# C03-P18 四个导入的出口与封送对照

Owner `M10-S2-C03` · [领取](c03-p17-section-name-version.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p18-next)。对照 `core/control/dll/exports.cs:98–117`、`milctrl.def:7–13` 与 `exports.cpp:17–75`；只计支持。

| 入口 | 托管声明 / 原生边 |
|---|---|
| `MediaControl_CanAttach` | cs:100–103 / def:11 / cpp:17–33。`LPWStr` 对 `PCWSTR`，`out bool` 对 `BOOL*`，`int` 对 `HRESULT`；布尔出参未显式标注 `MarshalAs`，原生探查布尔与出口 HRESULT 分开。 |
| `MediaControl_Attach` | cs:105–108 / def:10 / cpp:35–53。`LPWStr` 对 `PCWSTR`，`out MediaControlHandle` 对 `void**`，`int` 对 `HRESULT`；成功才交付对象指针，托管句柄释放边见 P15。 |
| `MediaControl_Release` | cs:110–112 / def:12 / cpp:55–58。`IntPtr` 对 `void*`，均无返回值；原生删除对象。 |
| `MediaControl_GetDataPtr` | cs:114–117 / def:13 / cpp:60–75。`MediaControlHandle` 入参对 `void*`，`out IntPtr` 对 `void**`，`int` 对 `HRESULT`；出参是借用指针，不是新的拥有句柄。 |

四项 DLL 名与 `.def` 库名相合，显式入口名同名；原生用 `WINAPI`，托管未覆写 `CallingConvention` 或 `ExactSpelling`。这不是对平台调用约定、名称解析、实际布尔／句柄封送或运行时加载的证明；以上以及实际 PE 导出、共享布局与借用期仍 `NeedsEvidence`。声明与 C02/C04 定义面仅交叉引用。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P19：对 `exports.cs` 原文件做方法键去重与非方法支持边界对账，核项目纳入的可见源码证据并列出剩余取证动作；不合并到 C04，不提前关闭父项。
