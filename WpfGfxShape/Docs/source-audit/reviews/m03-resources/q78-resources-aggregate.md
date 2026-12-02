# M03/S/Q78 · Resources 聚合支持

[物理 F149](../../inventory/m03-resources/files-003.md#L17) · [组任务](../../checklists/m03-resources/checklist-004.md#q78-expansion)。`resources.h:1–185` 全读：0 本地执行定义、0 类、1 支持片。

S01：UCE 基础头，`OFFSET_OF` 条件宏与 `JIT_HEADERS` 条件包含，位图前置声明，以及值/生成声明和布局、几何、画刷、相机、3D、效果、视觉、绘制及 ETW 聚合。`TileBrushUtils.h` 的依赖顺序显式后于 `tilebrush.h`。本文件无函数或类本体；被包含定义留各物理组。Q70/F135:71 是静态包含边；生成声明/布局留 Q80/Q20。实际 include 路径、条件与编译绑定待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。
