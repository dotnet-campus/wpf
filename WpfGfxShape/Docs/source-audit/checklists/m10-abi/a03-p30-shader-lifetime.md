# M10／A／A03-P30 着色器画刷生命周期

<a id="a03-p30-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p30-next) · [P29 登记](a03-p29-shader-classification.md#a03-p30-scope) · [原签名账](checklist-001.md#a03-p30-shader-lifetime) · [M10 权威账](index.md#a03-p30-local)。只审[第九窗](a03-remainder-ninth-window.md#a03-remainder-ninth-window) `core/api/api_brush.cpp`（A03a）三键，无显式局部预处理条件，头声明不另计。

- `A03a:958–964` `CMILBrushShaderEffect::CMILBrushShaderEffect(__in CMilEffectDuce *pShaderEffect)`：以空 factory 初始化 `CMILObject`，把入参保存为 `m_pShaderEffectWeakRef`，本体不验证或取得该指针的引用。[A01 基类寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)仅回链。
- `A03a:972–974` `CMILBrushShaderEffect::~CMILBrushShaderEffect()`：空体，本地不释放弱引用；隐式基类拆除沿 A01，不重计。
- `A03a:982–1002` `HRESULT CMILBrushShaderEffect::Create(__in CMilEffectDuce *pShaderEffect, __deref_out CMILBrushShaderEffect **ppShaderEffectBrush)`：初值 `S_OK`；分配后 `IFCOOM` 的空值边（`shared/util/UtilLib/instrumentationapi.h:897`）以 `E_OUTOFMEMORY` 进入清理，不写输出。非空则给画刷加引用，写输出后置空局部指针以移交该引用；尾部 `ReleaseInterface` 对空局部无操作并由 `RRETURN` 返状态。本体没有输出指针检查，也不为 effect 加引用；支持宏和分配体不计，文本路径不证明有效配置。

<a id="a03-p30-ne01"></a>

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）；不扩候选，生产绑定、有效配置、映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+3 有限静态 Reviewed**；A03 **115／79 → 115／82**（未审 **36 → 33**），M10 **150／114 → 150／117**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p31-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p31-next)：仅登记[第九窗](a03-remainder-ninth-window.md#a03-remainder-ninth-window) `A03a:1011–1019,1029–1035` 着色器 pass 与位图采样变换两个既有键；不审、不勾、不结转后继。
