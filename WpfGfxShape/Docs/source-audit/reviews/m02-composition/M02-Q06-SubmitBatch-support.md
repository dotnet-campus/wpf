# M02-S2-Q06：IMilBatchDevice::SubmitBatch 声明支持

[声明支持与验收待证](../../checklists/m02-composition/methods-q06.md#submit-batch-support-next) · [组门](../../checklists/m02-composition/checklist-001.md#q06) · [权威进度](../m01-av/index.md#stage2-evidence-blocker)

**范围。** 唯一 owner：M02/A/Q06。源码路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。仅核 `cmdbatch.h:110–114`、`serverchannel.cpp:102` 和下列已登记覆写的 HRESULT／批交接边。不展开或审查实现所属组，不追下游实现或宏展开；revision/hash Unknown，不绑定二进制。

**声明与转发。** `IMilBatchDevice` 继承 `IMILRefCount`，纯虚签名为 `virtual HRESULT SubmitBatch(__in CMilCommandBatch *ppBatch) = 0`。`ppBatch` 虽名带 `pp`，仍是单级输入指针，不是输出槽；`__in` 不规定批的所有权或销毁责任，接口引用计数也不等于批引用计数。`serverchannel.cpp:102` 将批传给 `m_pDevice` 的虚调用，调用结果直接作为 `RRETURN` 的入参，该行无错误重映射或批清理。三处原生覆写声明的返回类型和参数一致：`connection.h:60`、`samethreadcomposition.h:61–63`、`crossthreadcomposition.h:62–64`。这是源码签名一致性证据，不证明实际构建的 ABI 或虚表绑定。

| 已登记覆写边 | HRESULT | 批所有权 |
| --- | --- | --- |
| `CMilConnection`，`connection.cpp:386–397` | `SendBatchToChannel` 经 `IFC` 进入 `Cleanup` / `RRETURN(hr)`，连接上下文的失败沿此路径返回。 | 批连同路由句柄交给连接上下文；调用点注释明确即使失败也由上下文负责清理，不凭失败 HRESULT 把批退给提交方。本批未追下游实际清理。 |
| `CSameThreadComposition`，`samethreadcomposition.cpp:104–137` | 局部 `hr` 初始化为 `S_OK`，末尾 `RRETURN(hr)`；处理结果交给 `MIL_THR`，调用处无显式赋给 `hr` 或把内层处理失败直接返回；之后调用 `FlushChannels(false)`。 | 在当前线程将批交给 `ProcessPartitionCommand(pBatch, true)`；覆写层没有本地删除或退还。具体消费和失败时的最终回收不由该边证明。 |
| `CCrossThreadComposition`，`crossthreadcomposition.cpp:113–172` | `ScheduleBatchProcessing` 返回布尔值；拒收不改初始 `S_OK`。非空通道的 zombie 通知与同步 flush 使用 `m_hrZombieNotificationFailureReason`，该错误码不作为提交 HRESULT 返回。 | 接受分支将批交给工作线程调度路径，覆写层不再删除；拒收分支如有通道则在通知／唤醒后清除批持有的通道引用，无通道跳过这些操作，最后两者都在覆写层 `delete pBatch`。 |

**结论与待证。** 这些静态交接边不能把 `S_OK` 当作“已执行”或“已入队”，也不能把失败当作“调用方仍持有批”。完整 ABI/实际覆写绑定、同线程处理失败和跨线程接受后的最终清理、通知可见性与候选绑定仍为 **NeedsEvidence**。不判 Equivalent 或 NotImplemented，不新增确认问题。

**状态。** 声明支持的定向静态报告已交付，正式支持处置及验收仍未闭。Q06 保持 **16/16 Reviewed、0 未审**（F010 **5/5**、F011 **11/11**）；新增定义、方法 Reviewed、Confirmed、NotImplemented 均为 0。M02 完整方法分母 Unknown / MethodInventoryIncomplete；Q06、A、M02 及全局正式门均未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 **NotRun**，**Stage3GlobalLocked**。
