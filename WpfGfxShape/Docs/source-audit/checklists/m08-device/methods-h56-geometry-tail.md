# M08 H56 坐标换算与几何生成接口尾包

<a id="h56-geometry-tail-review"></a>

[H56 组任务](checklist-003.md#h56-task) · [H56a/H56b 物理键](../../inventory/m08-device/files-002.md#L36-L37) · [局部结转](index.md#h56-geometry-tail-local) · [串行入口](../../reviews/m01-av/index.md#m08-h56-remainder-next)

## 局部差集

按 [H56a 全文件][cpp]、[H56b 全文件][header]的手写显式定义对到文件末，并按物理键与签名去重。H56a 已审 **13**： [两条输出交接](checklist-003.md#h56-raster-geometry-review)、[扫描驱动一条](methods-h56-rasterize-edges.md#h56-rasterize-edges-review)、[终点计算及本地辅助六条](methods-h56-trapezoid-end-scan.md#h56-trapezoid-end-scan-review)、[工作集准备与清理四条](methods-h56-path-edge-setup.md#h56-path-edge-setup-review)；H56b 原已审 **0**。逐项相减所得为 H56a 三条、H56b 两条，恰与初步 18 键的范围相合，不以初步总数补账。以下只计这五个原生静态 `Reviewed` 键。

- [x] **H56a `MIL_FORCEINLINE float CHwRasterizer::ConvertSubpixelXToPixel(INT x, INT error, FLOAT rErrorDown)`** — [cpp 409–418][x] 完整体，[h 136–140][convert-decl] 仅配对。以浮点计算 `(x + error / rErrorDown) * c_rInvShiftSize`，保留有符号误差分量；`rErrorDown > FLT_EPSILON` 是断言，不是运行时兜底。既审 `OutputTrapezoids` 对左右边顶部使用当前 X／误差、底部使用投影结果，两处均传各自 `ErrorDown`。[梯形换算调用][trap-convert]只回链。
- [x] **H56a `MIL_FORCEINLINE float CHwRasterizer::ConvertSubpixelYToPixel(int nSubpixel)`** — [cpp 429–435][y] 完整体，[h 142–144][convert-decl] 以 `INT` 声明同一键。转浮点乘 [共享 `1.0f / 8.0f`][scale]，无误差项或整数移位；顶、底分别取本次梯形的当前与下一子像素 Y，不另调边界。共享常量与调用点不计键。
- [x] **H56a `HRESULT CHwRasterizer::SendGeometryModifiers(CHwPipelineBuilder *pPipelineBuilder)`** — [cpp 763–785][modifiers] 完整体，[h 95–97][modifiers-decl] 仅配对。经借用设备的[基类][device-base]取 `Diffuse` 色分量源，[获取方返回前 `AddRef`][component]；交给 [`Set_AAColorSource`][aa]，该入口检查已有混色，必要时增加混色阶段，成功路径设置 AA 已用标记。本键只有这一处 `IFC`，失败保留该状态码，成功与失败均在 `Cleanup` 归还本地引用；不据此推定下游引用寿命或回滚。
- [x] **H56b `void CHwRasterizer::GetPerVertexDataType(MilVertexFormat &mvfFullyGenerated) const`** — [h 61–74][vertex] 完整内联体。覆盖写 `MILVFAttrXY`，不把仍需乘颜色的浮点 diffuse 衰减标为已完整生成。[原生通用消费边][format-consumer]将输出作为输入掩码，并从可用属性掩码中扣除它。
- [x] **H56b `HRESULT CHwRasterizer::SendLighting(CHwPipelineBuilder *pPipelineBuilder)`** — [h 107–118][lighting] 完整内联体。二维生成器不发送光照，不读写 builder，直接 `S_OK`；[原生通用调度][geometry-consumer]先调用 `SendGeometryModifiers`，成功才调用 `SendLighting`，之后处理裁剪。通用虚调用边不等于已证生产绑定。

## 支持与待证

- **宏与条件。** [H56b 31–32][allocator-use] 的两个宏调用不是两条普通方法声明；[共享宏原文][allocator]生成两个分配运算符及四个删除运算符（单体／数组、普通删除／带 dispenser 参数）。只记录源码层生成形态，不计入普通 18 键；实际展开、选择、调用与分配释放合同仍 `NeedsEvidence`。`MtExtern`／`MtDefine`、诊断 tag、编译指令及既审扫描 `DBG` 分支不作普通键；这五个定义无本体显式预处理分支，不证明断言、内联等宏的实际行为或有效配置。
- **候选。** [托管 `CreateItems`][candidate-pipeline]仅展示通用回调的顺序与首错门控；[3D `SendGeometryModifiers` 同名体][candidate-3d]忽略 builder 并返回成功，不是这里原生 2D diffuse AA 合同的映射。未取得这五键的对应 2D 生产绑定证据，不将名字或通用回调当映射，也不判 `NotImplemented`。
- **边界。** 手写显式定义局部差集归零，不代表完整方法／支持清单。共享边调度、覆盖及下游提交留原归属；有效配置、C5 生产绑定、候选映射及验收继续 `NeedsEvidence`。H56 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1-L1484
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L1-L184
[x]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L409-L418
[y]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L429-L435
[convert-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L136-L144
[trap-convert]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1231-L1257
[scale]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/aacoverage.h#L25-L33
[modifiers]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L763-L785
[modifiers-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L95-L97
[device-base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L86-L93
[component]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L554-L566
[aa]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L849-L881
[vertex]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L61-L74
[format-consumer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L154-L159
[lighting]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L107-L118
[geometry-consumer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L185-L204
[allocator-use]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L31-L32
[allocator]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/BufferDispenser.h#L197-L236
[candidate-pipeline]: ../../../../Code/WpfGfxShape/Core/Direct3D9Pipeline.cs#L2046-L2081
[candidate-3d]: ../../../../Code/WpfGfxShape/Core/Direct3D9GeometryRenderer.cs#L122-L126
