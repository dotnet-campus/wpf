# I01-P29 分区策略与 ETW 通知命令

Owner `M10-S2-I01` · [领取](i01-p28-window-settings.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p29-next)。原 `WpfGfx/include/exports.cs:2797–2857`；两个通知包装均无条件指令，发送局部结构地址和对应 `sizeof`，不自行结束批或提交。

- `I01:2807` `internal static void DUCE.NotifyPolicyChangeForNonInteractiveMode(bool forceRender, DUCE.Channel channel)`：写 `MilCmdPartitionNotifyPolicyChangeForNonInteractiveMode` 及 1/0 策略值，无资源键，显式非独立批；注释要求调用方闭批及提交。
- `I01:2837` `internal static void DUCE.ETWEvent.RaiseEvent(DUCE.ResourceHandle, UInt32, DUCE.Channel)`：写 `MilCmdEtwEventResource`、事件资源键和原样 id，经两参发送。不能从发送成功推出实际发出 ETW 记录。

在 `WpfGfxShape/Code` 用两个命令名定位：`Core/SameThreadChannel.cs:533–547` 的策略分支要求 8 字节，按非零标志设置 `SameThreadPartition.RenderWithoutDisplays`，失败走记录与分区失败态；ETW 只定位到 `Core/GeneratedProtocol.cs` 的命令、资源枚举以及 `GeneratedValueResources.cs:319` 的资源创建，未定位事件消费者，不判缺实现。有效消费/路由、策略影响范围、事件观察及调用者批顺序仍 `NeedsEvidence`；后续查路由与原消费者。候选不计定义。

方法 +2／+2，支持与导入不增；I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P30：从 `exports.cs:2860` 核 `DUCE.IResource` 接口声明族，到文件末；单列支持，不计有体方法，之后另做原文件差集对账。
