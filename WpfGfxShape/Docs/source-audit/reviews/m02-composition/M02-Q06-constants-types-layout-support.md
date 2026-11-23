# M02-S2-Q06：常量、类型与布局支持

[方法与支持账](../../checklists/m02-composition/methods-q06.md#constants-types-layout-support-next) · [组门](../../checklists/m02-composition/checklist-001.md#q06) · [权威续接](../m01-av/index.md#stage2-evidence-blocker)

**范围。** 唯一 owner：M02/A/Q06。下表路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`；外部只读两个已登记的引用锚点及其紧邻空值判断。不重审方法、不扩查目标配置或其他消费者。

| 锚点 | 静态声明与消费 |
| --- | --- |
| `cmdbatch.h:14`；`clientchannel.cpp:628`、`connectioncontext.cpp:75` | `INITIAL_BATCH_SIZE` 定义为 `0x1000`（4096）；两处均在 `m_pCommands == NULL` 时将其作为 `CMilCommandBatch::Create` 的容量实参，输出回到各自的 `m_pCommands`。该数是调用实参，不是对象大小，也不证明实际分配结果。 |
| `cmdbatch.h:16–18,21–29`；`cmdbatch.cpp:38` | `CMilSlaveHandleTable`、`CMilServerChannel`、`IMilBatchDevice` 是前置声明；`CMilCommandBatch` 公开继承 `CMilDataStreamWriter`。非作用域枚举 `PartitionCommandType` 未显式指定底层类型，其四个枚举值依序为 `PartitionCommandTypeInvalid` = 0、`PartitionCommandBatch` = 1、`PartitionCommandOpenChannel` = 2、`PartitionCommandCloseChannel` = 3。F010:38 将 `m_commandType` 设为 `PartitionCommandBatch`。 |
| `cmdbatch.h:77–79,101–107` | 字段按源文本依次声明为 `SLIST_ENTRY m_link`、`PartitionCommandType m_commandType`（public），以及 `CMilServerChannel *m_pChannel`、`HMIL_CHANNEL m_hChannel`、`UINT m_idxFree`（private）；注释将链节点用于设备队列和空闲命令批缓存，不作为外部实际消费证据。 |
| `cmdbatch.h:57–67,87–95` | `SetChannel` 写入 `m_hChannel`，`GetChannel` 读回；`GetChannelPtr` 读取 `m_pChannel`；`SetFreeIndex` 写入 `m_idxFree`，`GetFreeIndex` 读回。这里只核字段访问，不重审签名合同。 |

**布局待证。** 上述类型、继承、枚举值和字段声明次序不等于 x86/x64 实际布局；两架构的目标配置、基类子对象及各成员偏移、大小、对齐和填充均未确认，亦不确认枚举存储宽度、句柄的目标表示、外部字段读写或候选 ABI 等价。正式支持处置及候选绑定仍为 NeedsEvidence。声明和支持锚点不计作新增方法。

**状态。** Q06 仍 16/16 静态 Reviewed、0 未审（F010 5/5，F011 11/11）；定义、Reviewed、Confirmed、NotImplemented 净增均为 0。M02 全量方法分母 Unknown / MethodInventoryIncomplete；Q06、A、M02 和全局正式门均未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。
