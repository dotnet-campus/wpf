# M07 S-storage：两文件静态覆盖对账

<a id="s-storage-reconciliation"></a>

[物理账 F008/F009](../../inventory/m07-text/files-001.md#L22) ↔ [原队列](../../plans/m07-text/queue-001.md#L14) ↔ [组页](checklist-001.md#s-storage-task) ↔ [独立签名及 L1–L3](methods-s-storage.md#cglyphrunstorage)。只核组覆盖，不重审已交付构析与存储方法。

- **F008 `glyphruncore.cpp`：** 可见定义仅析构及 `InitStorage`（30–38、49–153），回链 M001–M002。22–26 的 PCH、meter 和全局计数回链 [支持证据](s-storage-meter-support.md#s-storage-meter)；条件宏的全局初始化不是自由函数。分配、对齐和失败合同留 L1/L2，分配宏及结构调用边不改 owner。
- **F009 `GlyphRunCore.h`：** 43–140 的唯一类体内有构造与八个访问定义（M001–M009）；52、54–57 的两条声明归 F008。24–30 的 include 防重、计数 extern、前置类与 `FontFaceHandle` typedef 是支持；字段及注释不计定义，注释旧布局不当作产物 ABI。无本地条件替代体或自由定义。两文件合计 11 个原定义键；未展开的显式定义、重复键及未展开本地支持职责均为零。
- **L3／保留一条未配对声明。** F009:60 私有 `HRESULT SecurityCheck();`；原 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 实查 `\bSecurityCheck\s*\(|\bCGlyphRunStorage\s*::\s*SecurityCheck\b` 仅命中该声明；已审 `InitStorage` 的本地检查不是对该方法的调用。候选 `WpfGfxShape/Code/WpfGfxShape` 实查 `\bSecurityCheck\b|\bInitStorage\b|\bCGlyphRunStorage\b` 无匹配；按原账 C1/C2 的字体槽与数据形状回链，不假设候选实现了同名验证，也不判缺实现。若有效配置或生成输入引入定义/调用，由 S-storage 核签名与消费者再登记；当前不凭声明制造定义键。

**验收差集：** L1 字体所有权/缓存及撤销路径，L2 有效命令 ABI、分配与初始化清零合同、计量绑定及候选对照，L3 配置/生成与声明闭包。只结转源码范围覆盖与排查边界，未证明编译/链接产物或运行行为，不勾正式门；定义和 Reviewed 净增 0。
