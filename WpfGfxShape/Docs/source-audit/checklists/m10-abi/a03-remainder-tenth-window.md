# M10／A／A03 余片第十窗：仅定位与既有定位对账

<a id="a03-remainder-tenth-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-tenth-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-tenth-next)。新读仅 `A03a=core/api/api_brush.cpp:1051–1081`，只回接 `A03a:1043–1050`；`A03b=core/api/api_brush.h` 无新读。沿用[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window)的头声明配对。

| 定义范围 | 完整限定签名 | 配对与闭合 |
|---|---|---|
| `A03a:1043–1061` | `HRESULT CMILBrushShaderEffect::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | [第九窗](a03-remainder-ninth-window.md#a03-remainder-ninth-window)切断未计，本窗闭合才计。`A03b:525` 宏所含声明不另计，不与该调用点的三个转发体或基类被调体混计。 |
| `A03a:1069–1077` | `HRESULT CMILBrushShaderEffect::PreparePass(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::DeviceHPC> *pRealizationSamplingToDevice, __inout CPixelShaderState *pPixelShaderState, __deref_out CPixelShaderCompiler **ppPixelShaderCompiler)` | 闭合；头文件仅配对声明，`RRETURN` 及所转发的被调体不是本组新定义。 |

两键均无局部显式条件，状态为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。CPP `:1078–1081` 无方法（末行空白）；头文件此前已读至物理末行 `:559`。两文件的既定盘点窗均已读至末行；本窗没有仍切断的方法。净增 **+2 已定位（2 CPP 显式体，0 头／宏体／仅 `DBG` 条件键）／+0 有限静态 Reviewed**，不追读支持体、不作候选审查。

<a id="a03-located-reconciliation"></a>

## 已有定位去重对账（仅文档）

以原物理路径、完整限定签名及局部条件为键，对照首片和十窗的签名证据、原签名账及权威账。分开计 CPP 显式体、头内显式体及类内宏方法；宏调用点不是独立键。

| 来源 | CPP 显式 | 头内显式 | 类内宏体 | 定位 | 有限静态 Reviewed |
|---|---:|---:|---:|---:|---:|
| [Solid 首片](a03-solid-inventory.md#a03-solid-inventory) | 7 | 3 | 9 | 19 | 19（P01–P05） |
| [第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window) | 3 | 4 | 9 | 16 | 3（P06） |
| [第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window) | 4 | 4 | 9 | 17 | 0 |
| [第三窗](a03-remainder-third-window.md#a03-remainder-third-window) | 3 | 4 | 9 | 16 | 0 |
| [第四窗](a03-remainder-fourth-window.md#a03-remainder-fourth-window) | 3 | 3 | 0 | 6 | 0 |
| [第五窗](a03-remainder-fifth-window.md#a03-remainder-fifth-window) | 2 | 6 | 0 | 8 | 0 |
| [第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window) | 6 | 1 | 0 | 7 | 0 |
| [第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window) | 4 | 2 | 9 | 15 | 0 |
| [第八窗](a03-remainder-eighth-window.md#a03-remainder-eighth-window) | 4 | 0 | 0 | 4 | 0 |
| [第九窗](a03-remainder-ninth-window.md#a03-remainder-ninth-window) | 5 | 0 | 0 | 5 | 0 |
| [第十窗](#a03-remainder-tenth-window) | 2 | 0 | 0 | 2 | 0 |
| **合计** | **43** | **27** | **45** | **115** | **22** |

既有 **113** 个键与本窗两键无交集；按一次结转后的口径，证据与签名账的定位重复、双向差集均为 **0**（包括原签名账经证据链接承载的键）。五类各有 6 个分配、3 个 COM 宏体，按类内完整签名区分，不重计共享宏源和被调体。仅声明、未闭合前的片段及回接行不重计；`Create` 等不同重载分键，`DBG` 参数或体内分支不拆键。仅 `DBG` 的独立定义两键（`A03b:231`、`A03a:458`）已含在显式体中。

A03 **113／22 → 115／22**，已定位未审 **91 → 93**；M10 **148／57 → 150／57**（A01 **12／12**＋A02 **23／23**＋A03 **115／22**）。既有 22 个有限静态 Reviewed 只归 P01–P06，不把盘点或去重算作已审。物理分母仍 51 组／70 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；[A03-NE01](a03-solid-inventory.md#a03-solid-support) 原归属及待证状态不动。A03 仍 `PendingExpansion`，正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格均 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p07-bitmap-tiling-wrap"></a>

## 首个后继有界审查包：A03-P07 位图画刷平铺与环绕（仅登记）

由[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p07-next)串行领取，**未启动**。仅以下四个已定位未审定义；范围为其完整体，以及既有配对声明与 `DBG` 诊断的直接支持（不转为审查目标）：

| 独占范围 | 完整限定签名 |
|---|---|
| `A03a:234–254` | `bool CMILBrushBitmap::MayNeedNonPow2Tiling() const` |
| `A03a:489–525` | `HRESULT CMILBrushBitmap::SetWrapMode(MilBitmapWrapMode::Enum wrapMode, const MilColorF *pBorderColor)` |
| `A03a:527–547` | `HRESULT CMILBrushBitmap::GetWrapMode(MilBitmapWrapMode::Enum *pWrapMode, MilColorF *pBorderColor) const` |
| `A03b:385–388` | `MilBitmapWrapMode::Enum CMILBrushBitmap::GetWrapMode() const` |

领取后核对平铺判定、模式与边色的输入／输出及失败路径；配对声明限 `A03b:293,310–318`，候选先限 P06 已登记的 K3 位图候选环绕字段和初始化线索，不能绑定则仍待证，不推缺实现或 ABI 等价。排除 P01–P06、位图源引用与变换、着色器及其他组；不另开盘点窗。不新增定位、不勾 Reviewed，不关闭待证。
