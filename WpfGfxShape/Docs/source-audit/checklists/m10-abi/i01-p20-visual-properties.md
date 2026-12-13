# I01-P20 视觉节点首窗属性命令

Owner `M10-S2-I01` · [领取](i01-p19-multichannel-query.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p20-next)。原 `WpfGfx/include/exports.cs:1841–1972`。五个 `DUCE.CompositionNode` 静态包装按固定属性命令职责合批；均写入各自的命令 Type、目标 Handle 和载荷，然后以该结构 `sizeof` 经 P09 的双参 SendCommand 发送；无本地闭批或提交、输入验证或错误处理，无条件指令。

| 原定义键／独立签名 | Type 与特有载荷 |
|---|---|
| `I01:1851` `internal static void DUCE.CompositionNode.SetTransform(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` | `MilCmdVisualSetTransform`，`hTransform` 原样传递。 |
| `I01:1877` `internal static void DUCE.CompositionNode.SetEffect(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` | `MilCmdVisualSetEffect`，`hEffect` 原样传递。 |
| `I01:1903` `internal static void DUCE.CompositionNode.SetCacheMode(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` | `MilCmdVisualSetCacheMode`，`hCacheMode` 原样传递。 |
| `I01:1928` `internal static void DUCE.CompositionNode.SetOffset(DUCE.ResourceHandle, double, double, DUCE.Channel)` | `MilCmdVisualSetOffset`，两个 `double` 分别写 `offsetX/Y`，不裁剪或归一化。 |
| `I01:1954` `internal static void DUCE.CompositionNode.SetContent(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` | `MilCmdVisualSetContent`，`hContent` 原样传递。 |

候选直边：`WpfGfxShape/Code/WpfGfxShape/Core/GeneratedVisualTargetResources.cs:152–167` 的 switch 将 Offset 派给标量处理，Transform、Effect、Content 派给带类型筛选的依赖处理。`GeneratedProtocol.cs:46` 有 CacheMode 标识，但所读 switch 未显式处理该值；只有这段局部反证，不判全链缺实现。候选派发与包装不同层，不另计定义。实际报文 ABI、栈内数据何时复制、零依赖/非有限偏移的消费者行为及 CacheMode 上游派发仍 `NeedsEvidence`；后续核有效协议、路由与依赖更新体。

有限方法 +5／+5，支持包与导入不增；I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P21：自 `exports.cs:1974` 核 `CompositionNode` 的 Alpha、AlphaMask 及相邻视觉属性命令，按实际职责定窗，不重复本包或 P09。
