# I01-P10 位图源与媒体 SafeHandle 命令

Owner `M10-S2-I01` · [领取](i01-p09-channel-command.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p10-next)。原 `WpfGfx/include/exports.cs:920–964`，无条件指令；复用 P03 的入口声明。

- `I01:927` `internal void DUCE.Channel.SendCommandBitmapSource(DUCE.ResourceHandle imageHandle, BitmapSourceSafeMILHandle pBitmapSource)`：先断言 SafeHandle 非空且有效，再断言通道非零；按资源键、SafeHandle、通道顺序转交并检查 HRESULT。不同于普通发送，没有关通道短路，也没有本地加引用或清理。
- `I01:948` `internal void DUCE.Channel.SendCommandMedia(DUCE.ResourceHandle mediaHandle, SafeMediaHandle pMedia, bool notifyUceDirect)`：同样先核 SafeHandle 和通道断言；通知标志作为最后一参转交，结果走 HRESULT 检查，没有本地所有权调整或重试。

底层候选定位限 `WpfGfxShape/Code/WpfGfxShape/Abi/UceChannelExports.cs:392–431` 的两个 P03 同名出口。位图入口校验指针／通道、额外 `AddRef`，未成功入队则在 finally 释放；媒体入口不额外 `AddRef`，把通知字节转成 0/1 后入队。包装自身没有显式引用操作不意味着 SafeHandle 封送或原生入口不持有引用。实际绑定、SafeHandle 调用期保护、媒体调用者转交、成功后消费及丢批时最后释放均 `NeedsEvidence`；后续核原生桥接、媒体调用者和两侧丢弃路径。不计候选定义。

有限方法 +2／+2，支持与导入不增。I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P11：核 `exports.cs` 中 `:711` 的 `MarshalType` 属性以及 `:966` 起的 `Channel` 通知、等待和取消息尾窗；不重计 P04 导入或 P05 布局。
