# A16-P28 媒体帧更新、关闭与退出直接通知合同

Owner `M10-S2-A16` · [原包装](a16-p28-media-notify.md) · [原问题簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [对象生产](a16-p17-factory-media-delta.md) · [DEF](d05-p06-media-state.md)。原限真实 `CWmpPlayer`，候选限本地身份；共同空媒体短路 `E_INVALIDARG`，三个入口无出参。以下仅核直接返回、消费、排空与引用边，不把通知成功当完成屏障。

| 原键 | 已处置的直接静态差异 |
|---|---|
| `A16:393` NeedUIFrameUpdate | `MediaPlayerState.cs:746–763` 非直接 UCE 通知分支发请求并检查 HRESULT。[M01 M026](../../reviews/m01-av/M01-A10-M026.md) 原合并为 notifier 锁内布尔标志，由 `NotifyComposition` 消费；本地 slot21 按身份与关闭状态判定，置请求及代数，由当前 owner 的 `OnFrame` 清标志，不直接走同名候选 notifier，也不保证每一请求单独交付。 |
| `A16:403` Shutdown | `safemediahandle.cs:28–34` 先对 raw handle 调 Shutdown 并检查 HRESULT，然后才 `MILUnknown.ReleaseInterface`；失败不保证到达 Release。[M01 M027](../../reviews/m01-av/M01-A10-M027.md) 原先置关闭标志、正常同步等待状态线程关闭方法返回，但保留引擎供 dummy renderer，且清理的个别失败不向上冒泡。本地 slot22 终止关闭，摘 owner 并合并异步退役，锁外处置事件/登记引用后返回，不等待该任务结束；两者的返回边不能互换为对象已销毁。 |
| `A16:412` ProcessExitHandler | `MediaPlayerState.cs:1115–1139` 弱引用取到非空句柄才转发，不检查 HRESULT。[M01 M028](../../reviews/m01-av/M01-A10-M028.md) 原只关事件代理闸，锁有效时与锁内执行的回调互斥；不等于排空全部队列。本地 slot23 摘事件和登记并关闭、处置和释放，保存 completion 不等待，不摘 owner；事件代理的锁外已快照回调可越过关闭返回，引用保活不是交付完成。 |

**正式递延决定。** 保留 P28 原簇；另获授权后确认 x86/x64 有效绑定，依次观察无帧/重复帧请求、Shutdown 与最后释放的顺序及失败、在途回调与进程退出交错；分别记录 HRESULT、通知次数、实际排空、最后引用及返回时点，避免误判“通知成功＝释放或排空完成”。当前不执行。3 个既有键的直接静态余差已处置（1 段），不新增签名、候选或问题，不勾正式门，不纳入位图；四格 `NotRun`，`Stage3=GlobalLocked`。
