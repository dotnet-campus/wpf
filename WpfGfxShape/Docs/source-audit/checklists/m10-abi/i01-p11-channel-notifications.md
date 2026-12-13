# I01-P11 通道查询与消息

Owner `M10-S2-I01` · [领取](i01-p10-channel-safehandles.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p11-next)。原 `WpfGfx/include/exports.cs:704–726,966–1072`，各本体无条件编译；不重计 P02/P04 导入或 P05 布局。

- `I01:714` `internal ChannelMarshalType DUCE.Channel.MarshalType.get`：断言通道非零，调用查询、检查 HRESULT 后返回枚举出参，不从缓存标志推导。
- `I01:986` `internal void DUCE.Channel.SetNotificationWindow(IntPtr hwnd, WindowMessage message)`：断言通道非零，再转交两个实参，检查 HRESULT；零窗口停通知是注释合同，不是包装自身的分支。
- `I01:1016` `internal void DUCE.Channel.WaitForNextMessage()`：不作零通道局部检查，传 0 个句柄、null 数组、waitAll=1 和无限超时，检查 HRESULT，忽略 `waitReturn`；返回不证明下一次可取到消息。
- `I01:1051` `internal bool DUCE.Channel.PeekNextMessage(out MilMessage.Message message)`：通道非零断言；用 `(IntPtr)sizeof(MilMessage.Message)` 指定缓冲长度，检查 HRESULT 后按非零取得标志返回；不在包装内解读消息，也未实测大小。

候选检索限 `WpfGfxShape/Code` 的四个同名底层入口，实读 `Abi/UceChannelExports.Notifications.cs:18–28,41–80` 及 `Abi/UceChannelExports.cs:121–131`。查询按有无调度器写 2/1；窗口细节交状态；等待先闭批并提交或入队，再在锁外等待；Peek 传给状态的 Span 长度上限为 64，只据此不能判长短缓冲的出队行为。实际封送、断开与无限等待交错、窗口通知停用时序、队列消耗及缓冲尺寸仍 `NeedsEvidence`；后续核原生入口、候选状态体和调用方，不能用四个同名出口宣告等价。

有限方法 +4／+4，支持与导入不增。I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P12：自 `exports.cs:1074` 核 `DUCE.Resource` 单通道资源结构的构造、引用与句柄访问；不重计既有 `Channel` 包装。
