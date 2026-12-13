# M10／A／A03-P13 位图局部 setter 包装

<a id="a03-p13-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p13-next)领取 [P12 登记范围](a03-p12-bitmap-border-opacity.md#a03-p13-bitmap-local-setter-scope)，仅审[第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window)三个既有键。[原签名账](checklist-001.md#a03-p13-bitmap-local-setter) · [M10 权威账](index.md#a03-p13-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；三个定义均非 `DBG` 专有，保留条件参数和体内分支，不拆键。`A03b:480,484–491` 仅配对，不另计。

<a id="a03-p13-ctor"></a>

- **`A03b:463–478` `CMILBrushBitmapLocalSetterWrapper::CMILBrushBitmapLocalSetterWrapper(__in_ecount(1) CMILBrushBitmap *pBrushBitmap, __in_ecount(1) IWGXBitmapSource *pTexture, MilBitmapWrapMode::Enum wrapMode, __in_ecount(1) const CBaseMatrix *pmatBitmapToXSpace, XSpaceDefinition xSpaceDefinition DBG_COMMA_PARAM(__in_ecount_opt(1) const CMultiOutSpaceMatrix<CoordinateSpace::BaseSampling> *pmatDBGWorldToSampleSpace))`**：原样转发给私有 `Initialize`，声明和调用都保留 `DBG_COMMA_PARAM`。构造体本身不验证参数、不保存画刷原状态，也不独立增持引用；转发调用不再计键。

<a id="a03-p13-initialize"></a>

- **`A03a:617–657` `void CMILBrushBitmapLocalSetterWrapper::Initialize(__in_ecount(1) CMILBrushBitmap *pBrushBitmap, __in_ecount(1) IWGXBitmapSource *pTexture, MilBitmapWrapMode::Enum wrapMode, __in_ecount(1) const CBaseMatrix *pmatBitmapToXSpace, XSpaceDefinition xSpaceDefinition DBG_COMMA_PARAM(__in_ecount_opt(1) const CMultiOutSpaceMatrix<CoordinateSpace::BaseSampling> *pmatDBGWorldToSampleSpace))`**：先记下画刷指针，再调用一次 `UpdateUniqueCount()`，直接覆盖纹理指针和环绕模式，无 `AddRef`／`Release` 或同值短路。`:632–645` 在 `XSpaceIsSampleSpace` 时把输入矩阵按 `RealizationSampling → Device` 解释后拷入，否则断言 `XSpaceIsWorldSpace`，按 `RealizationSampling → BaseSampling` 解释后拷入；随后记录传入的空间枚举。不是坐标计算或非法枚举的 HRESULT 回退，不改边色、透明度或源裁剪。`:647–656` 仅在 `#if DBG` 下写诊断矩阵：可选指针非空则复制，否则置单位矩阵；这不是非调试路径的状态写入。计数与纹理借用只回链 [P11](a03-p11-bitmap-texture-access.md#a03-p11-evidence)，不重审共享支持。

<a id="a03-p13-dtor"></a>

- **`A03a:659–663` `CMILBrushBitmapLocalSetterWrapper::~CMILBrushBitmapLocalSetterWrapper()`**：再调用一次 `UpdateUniqueCount()`，然后将画刷纹理指针置 `NULL`。不释放纹理或画刷、不恢复旧纹理，也不回滚环绕、采样矩阵、空间标记或诊断矩阵。与 [P06 画刷自身析构](a03-p06-bitmap-lifetime.md#a03-p06-dtor)释放当时非空的纹理不同；成对可见的是两次令牌更新和离域清指针，不是原状态快照恢复。调用者的借用寿命、嵌套及并发约束不从此体推定。

<a id="a03-p13-ne01"></a>

## 候选边界与待证

只回链 [P06 的 K3 候选](a03-p06-bitmap-lifetime.md#a03-p06-evidence)及 [P11 的字段线索](a03-p11-bitmap-texture-access.md#a03-p11-ne01)。候选的布局、创建时初始化及 owner 清理不证明此包装器的临时借用、退出清指针、两处令牌更新或 `DBG` 签名和矩阵分支等价；未扩读候选方法、槽表或调用者，不判缺实现。

三键状态为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。有效宏配置、候选映射、生产调用及引用配对、双架构 ABI 仍留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+3 有限静态 Reviewed**（2 CPP＋1 头）；A03 **115／42 → 115／45**（未审 **73 → 70**），M10 **150／77 → 150／80**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p14-bitmap-interface-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p14-next)。A03-P14 位图接口查找，仅登记[第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window)既有未审键 `A03a:669–681` `CMILBrushBitmap::HrFindInterface`；`A03b:279` 宏所含声明只配对，三个转发体不纳入。拟核接口选择、输出、引用与基类回退；本包未读后继体、不结转、不勾 Reviewed。
