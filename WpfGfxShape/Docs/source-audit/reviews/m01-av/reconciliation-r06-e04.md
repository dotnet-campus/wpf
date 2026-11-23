# R06/E04：F036 唯一 inline 有限既有文档对账

[队列](../../plans/m01-av/queue-e.md#L12) · [物理库存](../../inventory/m01-av/files-001.md#L47) · [类型与支持](../../inventory/m01-av/types-e03.md) · [I001](../../issues/m01-av/M01-E03-I001.md)。F036 `core/av/mediabuffer.inl` 是唯一物理 owner。

| 定义键与签名 | 唯一库存及报告 | 真实框 |
|---|---|---|
| F036-M001 `inline LONG CMFMediaBuffer::GetContinuity(void) const` | [Reviewed / NeedsEvidence](../../inventory/m01-av/methods-e03-002.md#L10) ↔ [独立段](M01-E03-COM-E04-inline.md#f036-m001-getcontinuity)：inl22–30 返回 `m_continuity`，构造支持 cpp29–56；候选只记录 `SystemVideoSample` 10–17、22–65 的时间戳窗口。 | [Reviewed[x]](../../checklists/m01-av/methods-e03.md#L27) |

反查共享库存、报告与框，F036 各仅此一键，六向差集仅限既有文档为空；F035 的 h114–118 声明、h180 包含是支持，三个 COM 宏仍归 E03，不重计。旧物理库存与 PendingExpansion 不代替真实签名框。

实际包含、生成/PCH、ABI/配置 Unknown；I001 与 E03 共享支持、正式验收未勾。原→候选缺 LONG 连续性生产→读取消费→复用/切换链；候选→原缺 generation/时间戳语义的回指，不把时间戳当连续性标识。最小正式补证为一条两侧同层复用/切换调用链，含生产者、消费者、类型与配置。有限覆盖组 +1、键 +1，组外片及 known/Reviewed/Confirmed/NotImplemented +0。四格 NotRun，Stage3GlobalLocked；下一有限组 E05。
