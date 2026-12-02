# M03/S/Q80 · 生成资源前置声明

[物理 F151](../../inventory/m03-resources/files-003.md#L19) · [任务](../../checklists/m03-resources/checklist-004.md#q80-expansion)。`resources_generated.h:1–32` 全读，只有生成标识、pragma once 和 18 条 class 前置声明。18 条是声明，不是类型本体或执行定义。

S01：生产路径见 `codegen/mcg/generators/DuceResource.cs:259`，消费者 `resources.h` 先包含此头、再包含 `data_generated.h`；布局由 Q20 记，实际类型和定义各归原物理组。实际生成、包含顺序与构建绑定待证。0 定义、0 类、1 支持片。正式门未勾，四格 NotRun，Stage3GlobalLocked。
