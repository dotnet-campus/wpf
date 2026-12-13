# I01-P08 通道资源句柄包装

Owner `M10-S2-I01` · [领取](i01-p07-channel-submit.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p08-next)。原 `WpfGfx/include/exports.cs:548–685`，四定义无条件编译分支；只核该包装职责，不重复 P01／P04 导入。

| 原定义键／独立签名 | 有限静态合同 |
|---|---|
| `I01:562` `internal bool DUCE.Channel.CreateOrAddRefOnChannel(object instance, ref DUCE.ResourceHandle handle, DUCE.ResourceType resourceType)` | 先快照 `handle.IsNull`，断言通道非零，原调用可经 `ref` 改句柄；检查 HRESULT 后按开关追踪。返回输入是否原本为空，不是原生返回的创建标志；输入为已有句柄时也调用原生。 |
| `I01:602` `internal DUCE.ResourceHandle DUCE.Channel.DuplicateHandle(DUCE.ResourceHandle original, DUCE.Channel targetChannel)` | 输出先置 `Null`，转交源／目标句柄及原资源，检查 HRESULT 后才返回。没有本地检查同分区或提交源批；空目标引用没有替代路径。注释把源提交流程交给调用者；错误返回不能仅按注释解释成空句柄。 |
| `I01:635` `internal bool DUCE.Channel.ReleaseOnChannel(DUCE.ResourceHandle handle)` | 通道非零断言及非空资源调试断言，检查导入结果后将任意非零删除标志解释为真；仅真且追踪启用时记录。句柄按值传入，无调用端槽清零。 |
| `I01:671` `internal uint DUCE.Channel.GetRefCount(DUCE.ResourceHandle handle)` | 同类断言，HRESULT 与 `out uint` 分开，检查后返回出参，不在包装内锁定后续观察。 |

候选搜索限 `WpfGfxShape/Code` 中四个 `MilResource_…` 入口，读 `Abi/UceChannelExports.cs:257–306,344–355`。创建转交引用槽，复制在入口校验同连接且成功才写目标，释放转写 0/1，计数成功才写非空出参。原注释的同分区要求不能由同连接入口检查证明，更不能忽略下游 `DuplicateTo`。实际封送、失败时句柄槽与引用归属、跨通道复制何时可用、计数的并发观察及调用者更新责任仍 `NeedsEvidence`；下一取证核原／候选句柄表和源批提交边。候选支持不计方法或独立支持包。

有限方法 +4／+4，导入不增。I01 `PendingExpansion`，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P09：从 `exports.cs:750` 核普通 `SendCommand` 重载及 Begin／Append／End 分段职责；`:711` 的 `MarshalType` 留查询与通知职责，不按到达行号误记完成。
