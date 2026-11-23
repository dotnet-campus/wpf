# R08/F13 有限既有文档对账：F052 支持图分类

[队列](../../plans/m01-av/queue-f.md#L20)、[物理库存](../../inventory/m01-av/files-002.md#L16)、[支持报告](M01-F13-support.md)、[真实子框](../../checklists/m01-av/support-f13.md)及[组页](../../checklists/m01-av/checklist-003.md#L54-L57)正反对应唯一 M01-F052 `core/av/refdiagram.vsd`、分类 D。报告既有目录命中与 `.vsd` 扩展只证明物理身份；既有非 ClCompile 记录、本地引用范围和无逐项候选映射均不证明内容或无消费者。本轮没有读取、解析或转换 VSD。

S01：报告物理身份/分类行 ↔ 库存分类 ↔ 唯一已勾支持子框一致，反向无未配对的已完成分类。S02–S04 并非逐编号同义：报告按可读引用、读取能力、来源/候选分行；真实框按内容、来源/消费者、候选验收分门。按语义交叉核：图页/容器/嵌入/可执行性保持 Opaque / NeedsEvidence，来源/版本/配置及消费者 Unknown / NeedsEvidence，候选映射 NeedsEvidence；三个真实框均未勾。报告中的 `queue-f20` 与当前 F13 第 20 行一致。

定义键集合不适用：没有可证 methodId、完整签名或定义 Reviewed 框，不做方法差集、不填方法数 0；不将支持键 S01 计为方法。新增 known/Reviewed/Confirmed/NotImplemented 均 0。最小后续证据为受准的只读图页/原容器嵌入证据、来源/版本与真实生产者和消费者；可信导出图也不能替代原容器的嵌入证据。原→候选和候选→原均未闭合。

只交付既有文档中的身份与支持分类；F13 独立 Opaque 门及所有正式父门保持未勾。完整分母 Unknown / MethodInventoryIncomplete；四格 NotRun，Stage3GlobalLocked。下一步仅汇总 R08/F09–F13 五份已落盘短账。
