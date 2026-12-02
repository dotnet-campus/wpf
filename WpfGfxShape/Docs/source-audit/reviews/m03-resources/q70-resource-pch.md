# M03/S/Q70 · 资源 PCH 支持

[物理 F134/F135](../../inventory/m03-resources/files-002.md#L71) · [组任务](../../checklists/m03-resources/checklist-004.md#q70-expansion)。核 `precomp.cpp:1–6`、`precomp.hpp:1–79`，仅支持，不计方法或类。

- S01/F134：只有包含指令。`resources.vcxproj:44–51` 声明一般项 `Use precomp.hpp`、本编译单元 `Create`。这是静态 producer/consumer 配对，不证明实际配置发射或 include 搜索结果。
- S02/F135：20–28 引入平台、基础类型和公共头，37–39 解除 CreateWindow/UnlockResource/UpdateResource 名宏；47–77 聚合 glyph、geometry、API、targets、SW/HW、AV、UCE/resources、中间面与 fxjit。只属于包含合同，所含文件中的执行定义不迁移到 F135。兼容宏解除不增加方法键。

两支持片已静态归属；实际配置、平台行为和候选构建映射仍待证，不判缺实现。0 定义、0 类、2 支持片。正式门未勾，四格 NotRun，Stage3GlobalLocked。
