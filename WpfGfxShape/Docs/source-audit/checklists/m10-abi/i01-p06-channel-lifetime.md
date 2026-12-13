# I01-P06 通道创建、句柄状态与关闭

Owner `M10-S2-I01` · [领取](i01-p05-message-layout.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p06-next)。原 `WpfGfx/include/exports.cs:345–420,505–531,688–702,728–748`。`:349` 的 `DUCE.ChannelSet` 仅含普通／带外 `Channel` 引用，无方法体，作本片支持边，不单独计包。`:366–375` 的 `ENFORCE_CHANNEL_THREAD_ACCESS` 条件改变 `Channel` 基类；下列本体不在条件块内，不据继承或注释推定运行时线程检查。

| 原定义键／独立签名 | 有限静态合同 |
|---|---|
| `I01:401` `public DUCE.Channel.Channel(DUCE.Channel referenceChannel, bool isOutOfBandChannel, IntPtr pConnection, bool isSynchronous)` | 保存引用、连接和两个标志，空引用传零，否则转交参考通道句柄（无额外非零校验）；`MilConnection_CreateChannel` 写 `_hChannel`，结果交 `HRESULT.Check`，无本地失败清理。 |
| `I01:515` `internal void DUCE.Channel.Close()` | 非零时先 CloseBatch 再 Commit，逐步检查 HRESULT；然后清引用，再对非零句柄 Destroy，检查成功才清句柄。前两步失败会阻止清引用和销毁；销毁检查失败时引用已清、句柄未清。零句柄仍清引用，不走原生调用；没有本地重试。 |
| `I01:698` `internal bool DUCE.Channel.IsConnected.get` | 只读 `MediaContext.CurrentMediaContext.IsConnected`，不是 `_hChannel != 0`，没有局部回退。 |
| `I01:733` `internal bool DUCE.Channel.IsSynchronous.get` | 直接返回构造保存的 `_isSynchronous`，不查询原生状态，关闭不重置。 |
| `I01:744` `internal bool DUCE.Channel.IsOutOfBandChannel.get` | 直接返回构造保存的 `_isOutOfBandChannel`，不查询原生状态，关闭不重置。 |

候选支持边：在 `WpfGfxShape/Code` 以 `class Channel|MilConnection_CreateChannel|MilConnection_DestroyChannel` 定位 `Abi/UceChannelExports.cs:149–218,220–255`，只作为 ctor/Close 的底层对照，不计定义、不判包装等价。其创建先清出参、校验连接及非零参考通道、成功后发布句柄；销毁分直调和调度器路径。特别是候选直调先移除句柄再 `Destroy()`，原托管包装则在成功检查后清 `_hChannel`；实际失败后的可重试性不能从本片定论。三个 getter 未建立候选契约映射；导入的实际绑定、线程约束、关闭失败后的最后所有权与 getter 调用方观察仍 `NeedsEvidence`，下次补证应核连接／分区与 `MediaContext` 调用链及错误返回。

有限方法 +5／+5，支持包和导入数不增。I01 `PendingExpansion`，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P07：回到 `exports.cs:423–503` 加 `:533–546`，审提交、闭批、同步刷新和同线程呈现；不重复 :515 `Close` 或 P02 导入。其余成员仍在原 I01 待审。
