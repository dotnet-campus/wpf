# I01-P13 资源句柄布局与值操作

Owner `M10-S2-I01` · [领取](i01-p12-single-channel-resource.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p13-next)。原 `WpfGfx/include/exports.cs:1159–1180`，三定义均无条件指令。`:1162,1172–1173` 显式布局，唯一实例字段 `UInt32 _handle` 偏移 0；`:1165` `Null` 用零调用构造器，字段初始化不另计方法。

- `I01:1167` `public static explicit operator uint(DUCE.ResourceHandle r)`：直接返回底层值；不校验，不改变所有权。
- `I01:1174` `public DUCE.ResourceHandle.ResourceHandle(UInt32 handle)`：直接保存包括零在内的任意输入，无表查询或加引用。
- `I01:1179` `public bool DUCE.ResourceHandle.IsNull.get`：只比较字段是否等于 0；非零不保证仍存活。

原生声明对照 `processed/wgx_core_types.h:60–63` 的 `UINT32 HMIL_OBJECT` 别名到 `HMIL_RESOURCE`，保留 M12 原归属。沿 [P08](i01-p08-channel-resources.md) 已读的候选出口 `Abi/UceChannelExports.cs:257–306,344–355`，对应资源键用 `uint` 或 `uint*`，不等同于通道 `nint`；不重计这些定义，也不由表示宽度推定实测 ABI、有效绑定或用途等价。实际 `ref` 封送、零哨兵贯穿调用链和资源键随释放失效的观察仍 `NeedsEvidence`；后续核活动绑定和句柄表契约。

有限方法 +3／+3，布局作包内支持，不增加独立支持包或导入。I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P14：从 `exports.cs:1182` 开始核 `DUCE.Map` 的单项优化表示及有限核心操作；按职责划窗，不重复 ResourceHandle。
