# I01-P19 多通道资源查询

Owner `M10-S2-I01` · [领取](i01-p18-multichannel-lifetime.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p19-next)。原 `WpfGfx/include/exports.cs:1780–1839`，六个同责查询本体均无条件指令；不重计 P17 的 Map 或 P18 的变更层。

- `I01:1783` `public DUCE.ResourceHandle DUCE.MultiChannelResource.GetHandle(DUCE.Channel channel)`：null 通道直返 Null，非空时忽略 Map 的布尔命中、返回其出参；未中时也是 Null。
- `I01:1801` `public bool DUCE.MultiChannelResource.IsOnChannel(DUCE.Channel channel)`：只判断 `GetHandle` 非零，不访问原生句柄表。
- `I01:1811` `public bool DUCE.MultiChannelResource.IsOnAnyChannel.get`：对 `_map.IsEmpty()` 取反，检查结构是否为空，不逐个验证句柄。
- `I01:1817` `public int DUCE.MultiChannelResource.GetChannelCount()`：原样返回 Map 当前计数，不锁定后续枚举。
- `I01:1822` `public DUCE.Channel DUCE.MultiChannelResource.GetChannel(int index)`：读 Map 索引对应的键并用 `as` 转换；越界键为 null，非 Channel 键也得到 null。
- `I01:1828` `public uint DUCE.MultiChannelResource.GetRefCountOnChannel(DUCE.Channel channel)`：调试断言通道和映射命中，随后无替代分支直接调用 P08 的 `GetRefCount`；缺失槽不等于返回零计数。

候选范围沿 P18 的资源类型与 P08 的引用计数入口，仅保留底层边，未确定包装的候选对应；没有本地同步，调用方持锁、映射键域和计数/枚举一致性继续 `NeedsEvidence`，后续核拥有者调用链。不将静态分支当运行证据。

有限方法 +6／+6，同一查询职责合批；支持与导入不增。I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P20：从 `exports.cs:1841` 核 `DUCE.CompositionNode` 起始的视觉属性命令包装，按命令职责划窗，不重复发送层或生成声明。
