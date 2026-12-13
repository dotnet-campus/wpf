# M10／A／A03-P31 着色器 pass 与采样变换

<a id="a03-p31-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p31-next) · [P30 登记](a03-p30-shader-lifetime.md#a03-p31-scope) · [原签名账](checklist-001.md#a03-p31-shader-transform) · [M10 权威账](index.md#a03-p31-local)。仅[第九窗](a03-remainder-ninth-window.md#a03-remainder-ninth-window) `core/api/api_brush.cpp`（A03a）两键；无局部显式条件或运行分支。

- `A03a:1011–1019` `HRESULT CMILBrushShaderEffect::ConfigurePass(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::BaseSampling> &matBitmapToBaseSamplingSpace)`：覆盖缓存矩阵 `m_matBitmapToBaseSamplingSpace`，直接返回 `S_OK`；不验证矩阵，不配置 effect 对象。
- `A03a:1029–1035` `void CMILBrushShaderEffect::GetBitmapToSampleSpaceTransform(__in const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> &matBaseSamplingToSampleSpace, __out CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pMatBitmapToBaseSamplingSpace)`：输出槽直接调用 `SetToMultiplyResult(缓存, 入参)`，先传 RealizationSampling→BaseSampling，再传 BaseSampling→Device；以参数的模板空间为准，输出是 RealizationSampling→Device，不能因变量名误判。无本地输出空检查或缓存就绪检查；矩阵共享实现不重计，[位图变换 P09](a03-p09-bitmap-transform.md#a03-p09-evidence)仅作对照，不据此推定两类路径等价。

<a id="a03-p31-ne01"></a>

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。不扩候选；配置、生产调用顺序、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+2 有限静态 Reviewed**；A03 **115／82 → 115／84**（未审 **33 → 31**），M10 **150／117 → 150／119**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p32-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p32-next)：仅登记[第十窗](a03-remainder-tenth-window.md#a03-remainder-tenth-window) `A03a:1043–1061,1069–1077` 着色器接口查找和 `PreparePass` 两键；头声明、COM 转发及 effect 被调体不纳入。不审、不勾、不结转后继。
