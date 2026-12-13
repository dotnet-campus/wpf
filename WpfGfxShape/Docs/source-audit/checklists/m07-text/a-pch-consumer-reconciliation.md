# M07 A-pch：创建与消费对账

<a id="a-pch-reconciliation"></a>

[物理 F012/F013](../../inventory/m07-text/files-001.md#L26) ↔ [原组](checklist-001.md#a-pch-task) ↔ [正文和零方法证据](support-a-build-pch.md#a-pch-local)。复用既有 14 条头包含清单及两文件零本地定义，不重复逐定义。

- **声明性 PCH 链。** F007:42–52 对 `ClCompile` 默认声明 `Use`/`precomp.h`，追加项目目录并保留继承搜索目录；F012 项覆盖为 `Create`，源语法是 `<precomp.h>`。F007:54–59 的 F008、F001、F004、F010 没有本地项覆盖，各自源首直接引用 `"precomp.h"`，原位置见对应 [存储](s-storage-meter-support.md#s-storage-meter)、[绘制](t-painter-group-reconciliation.md#t-painter-reconciliation)、[位图](d-bitmap-group-reconciliation.md#d-bitmap-reconciliation)、[计量](d-perf-group-reconciliation.md#d-perf-reconciliation) 支持账；这些是可定位的消费边，不是已求值的 `/Yc`、`/Yu` 或产物记录。
- **直达范围。** F013:20 引入 F005，F013:22 引入 F006；F013 不定义 `BITMAP_IO` / `ENABLE_SIMPLE_PERF`，各组保留其有效条件。F013 其他直接包含归原支持账，跨模块传递定义不挪 owner。原树存在多个同名 `precomp.h`（如 `core/fxjit/Collector` 与 `core/glyph`），文件名和字面 include 不足以证明尖括号/引号实际解析到同一头。
- **C0 与待证。** 回链 [A-build 的候选检索](a-build-reference-reconciliation.md#a-build-reconciliation)（含 `PrecompiledHeader`，候选根无匹配）。A-pch 保留有效包含顺序、传递宏、解析目标与创建/消费绑定；后续需同配置的编译项/包含轨迹和实际 PCH 元数据，不把托管项目机制当等价。无本地未展开支持/定义，不增加 Reviewed；不据此关闭正式门。
