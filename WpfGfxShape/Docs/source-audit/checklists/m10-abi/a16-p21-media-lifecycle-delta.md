# A16-P21 媒体生命周期直接合同

Owner `M10-S2-A16` · [原三个出口](a16-p21-media-lifecycle.md) · [P17 媒体生产](a16-p17-factory-media-delta.md) · [原待证](module-issue-reconciliation-a16-d07.md#a16-issues)。只补源端消费边及本地媒体槽与既有审查的接线。`src/Microsoft.DotNet.Wpf/src/Common/Graphics/wgx_exports.cs:33–47` 三项均收 `SafeMediaHandle`；候选 `Core/Av/IndependentMediaIdentity.cs:1225–1227` 把 P17 创建的身份槽接到三个已审方法；原真实播放器分支接到 `CWmpPlayer`，条件性假播放器不从真实分支推论。

| 原键 | 直接调用／既有本地实现 | 本次静态处置与剩余验收 |
|---|---|---|
| `A16:201` Open | `PresentationCore/System/Windows/Media/MediaPlayerState.cs:805–839` 处理 pack URI、解析并检查权限后传该字符串，清源传 null；导入是 `[MarshalAs(UnmanagedType.BStr)]`。复用 [M01 Open](../../reviews/m01-av/M01-A10-M005.md)：原相同 URL 不复制，差异路径持有堆副本并提交更新；候选非空指针先构造托管字符串（即使随后同串短路），再按实例状态接受或拒绝，null 走清源。 | [x] 字符串消费、null 与同串局部差异已核；成功不证可播。另行授权后观察真实 BSTR/UTF-16、null、空串、同串、无效 URI 与错误/会话时点。 |
| `A16:212` Stop | 反查原 `src/Microsoft.DotNet.Wpf/src` 的 `MILMedia.Stop` 及出口名，定位导入与出口，未定位 PresentationCore 调用；`MediaPlayerState.cs:691–697` 的托管 Stop 走 Pause 加 Position 零，不是该导入。复用 [M01 Stop](../../reviews/m01-av/M01-A10-M006.md)：原排队 Stop 目标且本体不写位置；候选接纳零位置并标记停止意图。 | [x] 直接调用负证及提交差异已核；不将托管 Stop 行为当出口证据。另行授权后直接调用有效出口，对照播放中和关闭中 HRESULT、停止/归零时点及事件。 |
| `A16:221` Close | `MediaPlayerState.cs:706–719` 成功才断开时钟，不释放媒体身份。复用 [M01 Close](../../reviews/m01-av/M01-A10-M007.md)：原先清缓存/URL 再排队卸载；候选普通 Close 设置 Closed、摘事件与 owner 并安排清理，非 terminal 不摘注册代理；末次 Release 的终结路径另回 [P17](a16-p17-factory-media-delta.md)。 | [x] 客户端依赖、普通关闭与终结边界已核；HRESULT 不是退出完成信号。另行授权后观察 Close、重复 Close、重开及末次 Release 的事件、资源排空与错误时点。 |

- [ ] **原正式簇保留：** 两架构有效绑定、假播放器生效配置、会话与事件时序、封送和底层资源实际释放均非直接文本可证；风险是把接纳当完成、错误复用会话或提前释放。只保留上述验收任务，不扩审异步后端；方法不重计，四格 `NotRun`，`Stage3=GlobalLocked`。
