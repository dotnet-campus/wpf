# M02-S2-Q15 / B08：标量、颜色及二维值资源分派

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b08)。唯一 owner M02/E/Q15；独立方法增量 0。已读 F027:320–463。五段共享 `DEBUG` 精确长度门、按类型查目标、空结果报 malformed、`IFC` 传播更新失败；不拆负载、不独立获取引用。

| F027 / 命令 | 原目标与处理器 | 候选定长模板 / 类型 |
| --- | --- | --- |
| 320–347 DoubleResource | `CMilSlaveDouble` / `TYPE_DOUBLERESOURCE` → `ProcessUpdate` | `MilDoubleResourceCommand` / `DoubleResource` |
| 349–376 ColorResource | `CMilSlaveColor` / `TYPE_COLORRESOURCE` → `ProcessUpdate` | `MilColorResourceCommand` / `ColorResource` |
| 378–405 PointResource | `CMilSlavePoint` / `TYPE_POINTRESOURCE` → `ProcessUpdate` | `MilPointResourceCommand` / `PointResource` |
| 407–434 RectResource | `CMilSlaveRect` / `TYPE_RECTRESOURCE` → `ProcessUpdate` | `MilRectResourceCommand` / `RectResource` |
| 436–463 SizeResource | `CMilSlaveSize` / `TYPE_SIZERESOURCE` → `ProcessUpdate` | `MilSizeResourceCommand` / `SizeResource` |

候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:438–442,507–521,859–865`：已绑定时按各自类型的精确长度门后交当前通道表，传 handle 与偏移 8 后的值字段；`GeneratedValueResources.cs:200–204` 分别映射类型。待证：每种值的布局、生产接入、实际 DEBUG 与更新失败的状态。仅交付这五段，不扩审模板或更新方法。正式门未勾，四格 NotRun，Stage3GlobalLocked。
