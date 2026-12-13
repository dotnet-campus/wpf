# M07 A-export：F006 聚合与候选边界对账

<a id="a-export-reconciliation"></a>

[物理账](../../inventory/m07-text/files-001.md#L20) ↔ [原组](checklist-001.md#a-export-task) ↔ [正文、入口和 ABI 边界](support-a-export.md#a-export-local)。F006 本体零方法、两条前置声明、四条 include；回用已读资源/SW/HW 实际源码调用，不重审方法。

| F006 出边 | 现有审查路径与排除 |
|---|---|
| L25 `glyphruncore.h` | 物理 F009 `GlyphRunCore.h`，见 [S-storage](s-storage-group-reconciliation.md#s-storage-reconciliation)；拼写差异留有效工具链解析。 |
| L26 `baseglyphrun.h` | F003，[S-base](s-base-group-reconciliation.md#s-base-reconciliation)；基类字段和标志不转由 F006 拥有。 |
| L27 `baseglyphpainter.h` | F002，[T-painter](t-painter-group-reconciliation.md#t-painter-reconciliation)；声明边不是虚槽编号或实际符号出口。 |
| L28 `perf.h` | F011，[D-perf](d-perf-group-reconciliation.md#d-perf-reconciliation)；条件定义由原组登记，聚合不启用计量。 |

候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `glyphruncore\.h|baseglyphrun\.h|baseglyphpainter\.h|\bglyph\.h\b|ENABLE_SIMPLE_PERF|CSWGlyphRunPainter`，仅见 `Core/GeneratedGlyphAlpha.cs:40` 注释；核 22–56 可见中心子像素采样，不是 C0 聚合入口、名称可见性或二进制布局证据。旧 C1/C2 邻近功能不替代 F006 支持责任。E1 保留有效包含、构建与 ABI，E2 保留实际候选消费/绑定对照；不判缺实现或等价。

F006 本地未展开定义及支持差集为零；无新增键和 Reviewed。实际产物和运行未证，不勾正式组门。
