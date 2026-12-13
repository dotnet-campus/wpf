# M10／A／A03 余片第八窗：仅定位

<a id="a03-remainder-eighth-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-eighth-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-eighth-next)。按动态索引，新读仅 `A03a=core/api/api_brush.cpp:851–950`，仅回接 `A03a:843–850` 的径向 factory `Create` 切断体；`A03b=core/api/api_brush.h` 无新读。

## 显式定义（4 键）

| 定义范围 | 完整限定签名 | 配对与闭合 |
|---|---|---|
| `A03a:843–875` | `HRESULT CMILBrushRadialGradient::Create(CMILFactory *pFactory, CMILBrushRadialGradient **ppRadialGradientBrush)` | [第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window)止于 `:850` 未计，本窗闭合才计；`A03b:162–164` 仅声明，`:156–160` 单参转发重载是第一窗旧键。 |
| `A03a:887–903` | `void CMILBrushRadialGradient::SetGradientOrigin(BOOL fHasSeparateOriginFromCenter, __in_ecount(1) const MilPoint2F *pptGradientOrigin)` | 闭合；`A03b:186–189` 仅声明。 |
| `A03a:905–920` | `const MilPoint2F &CMILBrushRadialGradient::GetGradientOrigin() const` | 闭合；`A03b:200` 仅声明。 |
| `A03a:930–950` | `HRESULT CMILBrushRadialGradient::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 在窗末闭合。以 `:931` 限定签名为准，`:925` 注释误写为线性类；`A03b:177` 宏内声明不另计，也不与第二窗已计的三个 COM 转发体或基类被调体混计。 |

声明配对沿用[第二窗记录](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)。按物理路径、完整限定签名及局部条件去重；四个定义均无局部显式条件，新键均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，不推导有效构建配置或 ABI。

## 增量与未读边界

- 净增 **+4 已定位（4 CPP 显式体、0 头、0 宏体、0 个仅 `DBG` 条件键）／+0 有限静态 Reviewed**。既有 82 个已定位未审键不重计、不标审；结转目标 A03 **108／22**（已定位未审 **86**），M10 **143／57**。
- `A03a:950` 是本窗最后一个已闭合定义的右括号，没有仍跨界的定义计入。`A03a:951–1081` 未读，后继仅由动态索引登记；`A03b` 已在第七窗读至物理末行 `:559`。
- [A03-NE01](a03-solid-inventory.md#a03-solid-support) 留原组；余窗、有效配置、候选映射、生产绑定及 ABI 仍待证。A03 保持 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
