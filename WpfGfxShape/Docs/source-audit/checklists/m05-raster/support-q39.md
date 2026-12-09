# M05 Q39：固定点颜色常量支持

[组门](checklist-002.md#L82) · [类进度](class-progress.md)。F066=`common/scanop/srgb.h:1–36` 全读；四格 NotRun，Stage3GlobalLocked。

<a id="q39-closeout"></a>
## B01 · 来源与消费

F066:28–33 仅六个常量宏：分数 13 位、整数含符号部分 3 位，`SRGB_ONE=8192`、`SRGB_HALF=4096`，边界 −32768/32767（上界为 unsigned 字面量）。此前的 union 说明没有相应类型体，标题虽提转换，文件无 LUT 数据、函数体、外部表声明或本地架构分支。F073 `scanop.h:13` 聚合；Q32 F058:288–293,351–354 使用缩放与半单位，Q34 F060:609–612 用单位常量，Q38 F065:237–248,357 用边界/分数位。Gamma LUT 留其外部定义归属，不从此头补计。

`Core/Direct3D9SoftwareRenderTargetSurface.cs:1086–1103` 是浮点到 8 位的传递函数，并非这套定点宏；实际映射需找混合/量化的对应常量、类型转换及静态绑定，不能由 sRGB 命名判断。**局部 0 定义、0 类、1 支持片。** 正式门未勾。
