# M07 Text

选题提示：`glyph-placement`（字形序列的推进量与偏移在绘制中的体现）、`glyph-antialiasing`（字形边缘的灰度或子像素覆盖）。

[阶段二入口](../../plans/m07-text/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M07-0004 [核验] 非空索引遇空滤波覆盖时跳过绘制，下一次有效覆盖能正常绘制
  证据：[S-base B2–B3](../../checklists/m07-text/methods-s-base.md#L31-L32) 记录原版以滤波矩形置 Empty，失效时由消费者清位；候选 `IsEmpty` 按索引数和 `MilRectF Bounds` 即时计算，尚未证实判空时机一致。
  候选入口：`Core/Direct3D9GlyphModel.cs` 的 `Direct3D9GlyphRun.IsEmpty`、`Core/GeneratedGlyphAlpha.cs` 的 `Create`。用同一有索引的 run 先绘制有效覆盖，再使滤波覆盖为空，最后恢复；中间目标像素不变，恢复帧的覆盖边界和像素须与原版一致。
- [ ] M07-0003 [核验] 启用像素对齐时按原版测量模式与变换分支对齐字形
  证据：[T-painter 初始化和变换](../../checklists/m07-text/methods-t-painter.md#L14-L15) 记录原版在显示测量或双值渲染下按变换分支对齐 X 或 X/Y，非空 snapping frame 只回写工作到渲染的 Y 平移；候选对齐坐标未证。
  候选入口：`Core/Direct3D9GlyphModel.cs` 的 `Direct3D9GlyphRunPainter`、`Core/Direct3D9GlyphDrawPipeline.cs` 的 `Direct3D9ProductionGlyphRenderer`。固定字体、DPI，给 X/Y 分数平移，对照纯缩放和平移、近似保轴两支；有无 snapping frame 时的字形落点须分别与原版一致。
- [ ] M07-0002 [核验] ClearType 可用时按有符号面积阈值选择灰度或子像素覆盖
  证据：[T-painter T1](../../checklists/m07-text/methods-t-painter.md#L33) 及[变换记录](../../checklists/m07-text/methods-t-painter.md#L15) 显示原版用工作到渲染变换的有符号行列式与 `0.45` 比较；候选可见入口传递由混合和支持条件得出的标志，未证阈值行为。
  候选入口：`Core/Direct3D9SurfaceRenderTarget.cs` 的字形绘制入口及 `Core/Direct3D9GlyphModel.cs` 的 `Direct3D9GlyphRunPainter`。固定同一字体、RGB 排列及不透明背景，覆盖有效行列式在阈值下、等于和高于阈值以及镜像为负的情形；各自的渲染模式和边缘 RGB 覆盖须与原版一致。
- [ ] M07-0001 [核验] 可变推进量与逐字形偏移按原版落点绘制
  证据：[S-storage](../../checklists/m07-text/methods-s-storage.md#cglyphrunstorage) 记录原版按索引、推进量、可选成对偏移复制，缺省偏移为空；候选解包有标志判断但缺省表示不同，尚未证实绘制消费一致。
  候选入口：`Core/GeneratedGlyphRunResource.cs` 的 `ProcessCreate` 至 `Core/GeneratedGlyphAlpha.cs` 的 `Create`。固定字体、基线和矩阵，以至少三个可区分字形对照非等推进量、不同的非零双分量偏移及无偏移；每个字形相对基线的落点与覆盖须和原版一致。
