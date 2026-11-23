# R06/E08：F055 六 inline 有限既有文档对账

[物理库存](../../inventory/m01-av/files-002.md#L20) · [类型/声明](../../inventory/m01-av/types-e08.md) · [I001](../../issues/m01-av/M01-E08-I001.md)。唯一物理 owner：F055 `core/av/SampleQueue.inl`，限定类型 `SampleQueue`。

| 唯一库存键 | 专属报告段（按键顺序） | 真实 Reviewed[x] |
|---|---|---|
| [M001–M003](../../inventory/m01-av/methods-e08.md#L8)，25–43、45–65、67–77 | [解包](M01-E08-M001-M003.md#m01-f055-m001)、[打包](M01-E08-M001-M003.md#m01-f055-m002)、[视图后继](M01-E08-M001-M003.md#m01-f055-m003)；候选限 Playback 状态/命令、Frame 快照窗口。 | [3 框](../../checklists/m01-av/methods-e08.md#L6) |
| [M004–M006](../../inventory/m01-av/methods-e08.md#L11)，81–89、91–105、107–115 | [非负时间](M01-E08-M004-M006.md#m01-f055-m004)、[索引哨兵](M01-E08-M004-M006.md#m01-f055-m005)、[预期时间域](M01-E08-M004-M006.md#m01-f055-m006)；候选限发布/seek 阈值、pending/空帧窗口。 | [3 框](../../checklists/m01-av/methods-e08.md#L9) |

一页库存、两份报告六专属段、六真实框的六向差集仅限既有文档为空。F054 的六个声明及 include、F053 消费者/局部 helper 引用均不重计；两个 TranslateViewState 按形参区分，Assert/DBG 与常量/结构不另计。E07 类型页与 E08 方法/类型页的头声明行域有偏移（包含 285/284、末体至 116/115）；按完整签名与定义专属报告对账，不重新裁定源码行号。类型页旧 NotReviewed、物理 NE/P/待建与组旧 PendingExpansion 不覆盖真实框。

I001 与支持/验收均未勾；实际包含、Assert/DBG、SDK/ABI 与发布配置 Unknown。原→候选缺位域/连续性、两角色占用/CAS 和时间/索引哨兵的对应；候选→原缺对象快照/单 pending/seek 丢弃的原消费路径。最小正式补证是同一条视图预留→选择→提交/归还链，含配置、两角色和哨兵映射。有限组 +1、键 +6，组外片及 known/Reviewed/Confirmed/NotImplemented +0；四格 NotRun，Stage3GlobalLocked。下一仅收束 R06 汇总。
