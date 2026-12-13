# A07-P11 四个 shader 上传入口：有限静态审查

Owner `M10-S2-A07` · [领取](a07-p10-transforms.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p11-next)。

<a id="evidence"></a>

| 原键 | 有限静态证据（`api_lights.cpp`） |
|---|---|
| A07a:56 `CMILLightAmbient::SendShaderData` | :55–91 上传一个 Float4：RGB 为灯色与材质色逐通道相乘，alpha 直接取材质值；上传使用颜色地址的 `reinterpret_cast`，随后按 Float4 的 helper 结果递增寄存器。 |
| A07a:123 `CMILLightDirectional::SendShaderData` | :122–145 先调用环境灯上传颜色，再上传视图空间反向方向 Float3（附 `0.0` 参数）；按 Float3 的 helper 结果递增，不从源码推定寄存器步数常量。 |
| A07a:235 `CMILLightPoint::SendShaderData` | :234–274 先环境灯色，再位置 Float4（视图空间 xyz、w=1），最后视图衰减 0/1/2 与距离 Float4。每个本地上传后分别递增；不走方向灯上传。 |
| A07a:428 `CMILLightSpot::SendShaderData` | :427–468 先复用点灯上传，再写视图空间反向方向 Float3（附 `0.0`），再写 `(cosφ, cosθ−cosφ, 0, 0)` Float4；两余弦字段为半角值。显式避免调用会重复写颜色的方向灯上传。 |

各定义在上传和基类调用处使用 `IFC`，寄存器增量在相应调用之后；可见清理标签仅 `RRETURN(hr)`，没有回滚已成功写入的槽或已推进的引用。失败跳转、返回修饰及数据指针消费时机受宏和下游合同约束，本包不外推。四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。+0 定位／+4 有限静态 Reviewed；A07 **21／17**，M10 **224／220**。正式门、原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a07-ne04"></a>

**A07-NE04（待证，owner `M10-S2-A07`）：** 另获授权后沿生产 shader 片段与流水线消费者核对常量布局、临时数组指针消费、宏有效定义、失败后部分写入、候选映射及 ABI；不判等价或缺实现。

<a id="next-scope"></a>

唯一后继 A07-P12：只审 A07a:355/372/518/548 的点灯及聚光灯因子和类型查询；不转领 A06 调用者。