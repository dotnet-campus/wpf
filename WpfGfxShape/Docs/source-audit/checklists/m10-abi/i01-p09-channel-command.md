# I01-P09 普通与分段命令包装

Owner `M10-S2-I01` · [领取](i01-p08-channel-resources.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p09-next)。原 `WpfGfx/include/exports.cs:750–918`，不重计 P03 导入或 P07 闭批。

| 原定义键／独立签名 | 有限静态合同 |
|---|---|
| `I01:757` `internal unsafe void DUCE.Channel.SendCommand(byte* pCommandData, int cSize)` | 以 `false` 转发另一重载，无独立提交、校验或状态。 |
| `I01:774` `internal unsafe void DUCE.Channel.SendCommand(byte* pCommandData, int cSize, bool sendInSeparateBatch)` | 条件编译时先 `VerifyAccess()`，断言指针与正长度后才判零句柄，非零路径在 checked 中转无符号长度，传分批标志并检查 HRESULT。 |
| `I01:818` `internal unsafe void DUCE.Channel.BeginCommand(byte* pbCommandData, int cbSize, int cbExtra)` | 条件编译时先 `VerifyAccess()`，本体仅断言正首段长度；零句柄返回，非零时 checked 转两个无符号长度，再调用并检查 HRESULT。 |
| `I01:863` `internal unsafe void DUCE.Channel.AppendCommandData(byte* pbCommandData, int cbSize)` | 无本地条件 `VerifyAccess`，断言非空、正长度后检查零句柄；非零路径 checked 转长度并检查 HRESULT，无本地已开启状态检查。 |
| `I01:903` `internal void DUCE.Channel.EndCommand()` | 零句柄返回；非零仅结束当前命令并检查 HRESULT，无本地条件 `VerifyAccess`，不等于 `CloseBatch` 或 `Commit`。 |

候选底层对照限 `WpfGfxShape/Code/WpfGfxShape/Abi/UceChannelExports.cs:308–342,357–390`，从 P03 的四个入口名定位。候选入口校验通道后转交状态对象；Send 还有报文形状检查，Append 入口容许空指针且零长度的组合继续到状态检查，原包装则有正长度断言，不能跨调用层宣告等价或实际可达差异。分批语义、输入缓冲寿命、分段错误后的回滚和条件线程检查在生产配置是否启用仍 `NeedsEvidence`；后续核原／候选记录器状态机、调用者与有效配置。只读静态，不计候选方法。

有限方法 +5／+5，支持和导入不增。I01 `PendingExpansion`，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P10：从 `exports.cs:920` 核位图源与媒体两个 SafeHandle 转发体；资源所有权仍单列待证，不重开普通命令。
