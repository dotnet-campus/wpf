# M10／A／A03-P29 着色器画刷分类

<a id="a03-p29-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p29-next) · [P28 登记](a03-p28-bitmap-com-forwarders.md#a03-p29-scope) · [原签名账](checklist-001.md#a03-p29-shader-classification) · [M10 权威账](index.md#a03-p29-local)。只审[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window) `core/api/api_brush.h`（A03b）的两键。两体无显式局部预处理条件、运行分支、成员访问或调用。

- `A03b:542–545` `BrushTypes CMILBrushShaderEffect::GetType() const override`：固定返回 `BrushShaderEffect`，不根据状态或 shader 内容选择类型。
- `A03b:547–550` `BOOL CMILBrushShaderEffect::ObviouslyHasZeroAlpha() const override`：固定返回 `false`，表示这里不判定“显然为零”；不证明像素 alpha 非零。区别于 [P27 位图分类](a03-p27-bitmap-create-classification.md#a03-p27-evidence)读透明度，该对照只回链。

<a id="a03-p29-ne01"></a>

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）；基类声明、宏和其他 shader 方法不计。不扩候选，配置、生产绑定、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+2 有限静态 Reviewed**；A03 **115／77 → 115／79**（未审 **38 → 36**），M10 **150／112 → 150／114**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p30-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p30-next)：仅登记[第九窗](a03-remainder-ninth-window.md#a03-remainder-ninth-window) `A03a:958–964,972–974,982–1002` 着色器画刷构造、析构与 `Create` 三键；头声明仅配对，不审、不勾、不结转后继。
