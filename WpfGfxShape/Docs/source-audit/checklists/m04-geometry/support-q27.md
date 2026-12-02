# M04/Q27 支持账：Scanner.doc

[任务](checklist-002.md#L30) · [原队列](../../plans/m04-geometry/queue-001.md#L37) · [清册](../../inventory/m04-geometry/files-001.md#L54) · [Q26 实现对账](methods-q26.md#q26-closeout)

<a id="q27-closeout"></a>

- **来源与可读范围**：F043 为独立算法说明。直接只读文本尝试返回二进制、截断，仅能辨认 `The Scanner Framework` 开头和对 Scanner.cpp/h 的自述；另以文本搜索取得活跃表、相交切分及头尾奇偶的零散片段。搜索位置不是正式页码或段落索引。没有完整解析文档流、图号、版本或嵌入对象，不以这次读取宣告零方法。
- **扫描合同线索**：可读开头把闭轮廓、奇偶/非零 winding 与边界片分类为正常几何合同；可读片段提及活跃表与候选表、邻链求交拆分、同点头尾计数和奇偶。实现上 [Q26/B03](methods-q26.md#q26-events) 区分链头/候选边尖、同点尾优先；[B07](methods-q26.md#q26-junction) 先收集同点头尾再分类和激活；[B11](methods-q26.md#q26-neighbor-split) 按邻链与重合范围编排拆分。`scanner.h`:46–55 提到交汇链数的偶性及状态检查，仅作代码注释线索。
- **实现关联边界**：`Boolean.cpp`:198–205 明确以文档图号解释头尾奇偶与左侧填充组合；`tessellate.cpp`:272 指向文档图示。本轮只定位两个引用，不宣称核读图示或证明所有分支一一对应。Q26 定义仍归 F042/F044；F043 只在 Q27 登记，未增加类和 Reviewed 计数。

**Q27-NE01**：正文/图示和嵌入内容未完整解析，版本、原图与实际分支适用性、是否有需登记的内容待证。仅交付上述可读证据和引用边，保留 NeedsEvidence。正式门未勾，四格 NotRun，Stage3GlobalLocked。
