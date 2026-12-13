# M07 S-base：F003 静态覆盖对账

<a id="s-base-reconciliation"></a>

[物理账](../../inventory/m07-text/files-001.md#L17) ↔ [原组](../../plans/m07-text/queue-001.md#L15) ↔ [组页](checklist-001.md#s-base-task) ↔ [签名及 B1–B3](methods-s-base.md#cbaseglyphrun)。复核 `core/glyph/baseglyphrun.h:23–104`，旧方法不重审。

- **定义。** F003 唯一类 `CBaseGlyphRun`，31–34 构造 1 个，37–45 访问 8 个，50–54 包装 5 个，61–62 私有掩码操作 2 个，覆盖原 M001–M016。无条件替代体、独立自由函数、配对声明或仅声明成员；友元不另计，隐式成员不造键。显式定义和重复键差集均为零。
- **非方法支持。** F003:23–24 定义宏而非执行方法；48–49,101 为友元（painter 重复），56,59,65–71,97–99 是矩形、标志与动画字段。`WpfGfx` 中实查 `SCALE_RATIO_MAX|SCALE_RATIO_MIN|m_uLastBumpTime|m_rLastGivenY|m_rLastActualY`，除本头仅见 `core/common/guidelinecollection.cpp:1343` 注释同名，不建立可执行消费边。`core` 按 `baseglyphrun\.h|\bCBaseGlyphRun\b` 定位 `glyph.h:26` 聚合、两个派生头和 painter 的 alpha 入口；[B1–B3](methods-s-base.md#共享合同兼容边界与待证) 已证局部清零、写/读与借用边。局部支持已展开，不凭搜索判死代码；实际 SDK 下 RECT/ULONG、派生布局及初始化绑定待证。
- **候选边界。** `WpfGfxShape/Code/WpfGfxShape` 实查 `CBaseGlyphRun\b|SCALE_RATIO_(MAX|MIN)|m_uLastBumpTime|m_rLastGivenY|m_rLastActualY` 未命中；已有 C1 值模型、动态空值及字体租约只回链 B1–B3，不当作同一状态机、位布局或动画字段消费。由 S-base 核实际派生分配、alpha/几何/设备失效路径及候选更新顺序，再按有效 ABI 和调用边确认遗漏或兼容；不判缺实现。

F003 本地定义及支持范围对账完成，无净增定义或 Reviewed。正式静态待证 B1–B3 不关闭，不推产物布局或运行结果。
