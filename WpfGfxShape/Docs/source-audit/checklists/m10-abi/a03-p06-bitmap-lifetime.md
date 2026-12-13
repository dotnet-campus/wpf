# M10／A／A03 余片第一窗与 P06 位图画刷创建、生灭

<a id="a03-remainder-first-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-p06-bitmap-lifetime) · [M10 权威账](index.md#a03-remainder-local) · [动态续接](../../reviews/m01-av/index.md#m10-a03-remainder-first-window)。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。逐行盘点仅 `A03a=core/api/api_brush.cpp:151–250`、`A03b=core/api/api_brush.h:89–160`；共享边只查直接支持。键按原物理路径、限定签名及局部条件去重，本窗完整体无局部显式条件。

## 全窗盘点与余项

| 类 | 完整定义及定位 | 声明／边界（不计键） |
|---|---|---|
| `CMILBrushBitmap` | `A03a:155,171,176` 三个 CPP 定义，本次 P06 审查。 | `MayNeedNonPow2Tiling() const` 自 `A03a:234–235` 开始，第 250 行仍在体内；只登记边界，不读窗外尾部、不定位计键、不标 Reviewed。配对头声明在本窗未见。 |
| `CMILBrushLinearGradient` | `A03b:102–106` `Create(CMILBrushLinearGradient **)`、`:126–129` `GetType() const`、`:139` `IsRadial()`；`:118` 六个分配宏体，`:122` 三个 COM 宏体。仅定位，未审。 | `:108–110` 带 factory 的 `Create`、`:113` 构造、`:114` 析构、`:132–135` `SetLinePoints`；`:122` 另含 `HrFindInterface` 声明。上述 5 条在窗内无配对体；`:93` 是计量声明。 |
| `CMILBrushRadialGradient` | `A03b:156–160` `Create(CMILBrushRadialGradient **)` 是闭合的独立体；仅定位，未审。 | `:147` 是计量声明；`:149` 起的类跨窗，`:159` 转发的重载未在本窗声明／定义，不据截断的类推算余额。 |

线性类内宏按签名分别定位：`A03b:118` 对应 `MemUtils.h:221–227` 的标量／数组 `operator new(size_t)`、`operator new[](size_t)`、`operator delete(void *)`、`operator delete[](void *)`，及 placement `operator new(size_t, void *)`、`operator delete(void *, void *)`；`:122` 经 `api_base.h:45–48` 到 `common/shared/milcom.h:53–57`，是 `AddRef()`、`Release()`、`QueryInterface(REFIID, void **)` 三个转发体，并非 `HrFindInterface` 体。`MtExtern`、共享宏模板、被调体和诊断分支均不另计；文本展开不证明有效配置。

盘点共 **16** 个互异定义键（**7 显式：3 CPP＋4 头；9 宏体：6 分配＋3 COM**）。本包审查其中 **3** 键，其余 **13** 键为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。另有 **5** 条未配对方法声明、**2** 个计量声明、**1** 个切断方法体与 **1** 个切断类，均净增 0。

<a id="a03-p06-evidence"></a>

## P06：仅 `CMILBrushBitmap` 创建与生灭

<a id="a03-p06-ctor"></a>

- **`A03a:155–169` `CMILBrushBitmap::CMILBrushBitmap(CMILFactory *pFactory)`**：把 factory 交给 `CMILObject`，初始化 `CObjectUniqueness`（初值 1）；默认世界采样空间、空纹理、单位矩阵、`Tile`、不裁源、透明度 1.0，并清零边色。`MultiOutSpaceMatrix.h:46–50,110–122` 的 `DbgChangeToSpace<RealizationSampling, BaseSampling>` 检查／切换诊断空间标记，不改单位矩阵数据。`api_base.cpp:22–33` 的基类记录指针并维护 DLL 使用期，本体不对 factory 建立 COM 引用；仅回链 [A01](a01-com-lifetime.md#a01-com-lifetime-evidence)。K3 候选 `NativeImmediateSolidRealization.cs:36–56` 是清零分配后初始化单位矩阵、透明度和环绕，未传映射时写 `Border` 而非 `Tile`；不是原构造合同的证明。

<a id="a03-p06-dtor"></a>

- **`A03a:171–174` `CMILBrushBitmap::~CMILBrushBitmap()`**：`UtilMisc.h:71` 的 `ReleaseInterfaceNoNULL` 只在纹理指针非空时调用 `Release`，不把成员重置为空；基类拆除只回链 A01。K3 `NativeImmediateSolidRealization.cs:122–134` 的 `Destroy` 先解除 owner 中的 brush 关联，保存并清零 source、释放 brush 存储，再释放 source 和 owner；静态可见共享的释放职责，但入口、顺序及对象身份不是同一合同。

<a id="a03-p06-create"></a>

- **`A03a:176–220` `HRESULT CMILBrushBitmap::Create(CMILFactory *pFactory, IWGXBitmapSource *piBitmap, CMILBrushBitmap **ppBrushBitmap)`**：普通 `new` 返回空则经 `MIL_THR(E_OUTOFMEMORY)` 设错；非空则先给 brush 加引用。成功才存入位图并在非空时给它加引用；随后才写 `*ppBrushBitmap` 并清空临时指针以移交 brush 引用。尾部释放仍非空的临时 brush；此体除分配空值外未显示其他可返回的失败分支。失败不写出参（不是清零），成功路径不验证出参指针。`instrumentationapi.h:32–44,242–243,304–313` 只作 HRESULT 赋值／检查与返回支持。`drawingcontext.cpp:1587–1604` 文本见另一重载创建并缓存 scratch brush，再临时设置位图；该重载不在本窗，不把调用线索当本签名已绑定证明。
- K3 `NativeImmediateSolidRealization.cs:78–91` 直接调用 source 表槽 1 后存 source，转交的是 realization owner；失败未得到 realization 时在 `finally` 释放已记录的 source 和 brush。它不在槽调用前作原体的空 source 检查，也不是 HRESULT／out 接口。`Core/Direct3D9SoftwareImageRenderer.ImageMask.cs:145–173` 可见候选从查询或直接消费路径获得 source，转交 realization 则清空本地候选，否则释放候选 owner。`Abi/NativeBitmapBrushLayout.cs:6–19` 只作次基类相对布局线索；候选生产根搜 `CMILBrushBitmap` 无命中，不据同名缺失判断缺实现。

<a id="a03-p06-ne01"></a>

三键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。位图类声明配对、实际生产调用与引用绑定、候选映射、有效宏／SDK 与双架构 ABI 仍归原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭、不另派；不宣告等价或缺实现。全窗一次增量 **+16 已定位／+3 有限静态 Reviewed**，A03 **19／19 → 35／22**（已定位未审 **13**），M10 **54／54 → 70／57**。Solid 首片历史账 **19／19** 不变；共享边和声明净增 0。

<a id="a03-remainder-queue"></a>

余项：线性类 12 键与径向类 1 键仅定位；未读取 `A03a:251–1081`、`A03b:161–559`。位图切断体后续须从 `A03a:234` 接回到闭合，径向类续盘从 `A03b:161` 接续 `:149` 的类上下文，已定位 `:156–160` 不重计。唯一后继以[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-next)为准，本文不另派。A03 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-remainder-second-window"></a>

## A03 余片第二窗：仅定位，不审查

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-second-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-next)。新读仅 `A03a=core/api/api_brush.cpp:251–350`、`A03b=core/api/api_brush.h:161–230`；回接仅 `A03a:234–250`、`A03b:149–160`。键按原物理路径、限定签名和局部条件去重，宏以类内调用点为定义位置。以下均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；本窗不作候选审查、不改既有待证。

### 显式定义（8 键）

| 定义范围 | 完整签名 | 闭合／条件 |
|---|---|---|
| `A03a:234–254` | `bool CMILBrushBitmap::MayNeedNonPow2Tiling() const` | 第一窗未计；本窗补齐 switch 的 default 和函数尾。 |
| `A03a:260–272` | `HRESULT CMILBrushBitmap::SetBitmap(IWGXBitmapSource *pBitmapSource)` | 闭合；无局部显式条件。 |
| `A03a:274–302` | `HRESULT CMILBrushBitmap::GetBitmap(IWGXBitmapSource **ppBitmapSource) const` | 闭合；无局部显式条件。 |
| `A03a:313–350` | `void CMILBrushBitmap::SetBitmapToXSpaceTransform(const CBaseMatrix *pmatBitmapToXSpace, XSpaceDefinition xSpaceDefinition DBG_COMMA_PARAM(const CMILMatrix *pmatDBGWorldToSampleSpace))` | 末行闭合；`DBG` 加第三参并包含 `:336–347` 诊断分支，非 `DBG` 仅前两参；同一条件化定义计 1。 |
| `A03b:181–184` | `BrushTypes CMILBrushRadialGradient::GetType() const` | 闭合；无局部显式条件。 |
| `A03b:193` | `BOOL CMILBrushRadialGradient::IsRadial()` | 闭合；无局部显式条件。 |
| `A03b:198` | `BOOL CMILBrushRadialGradient::HasSeparateOriginFromCenter() const` | 闭合；无局部显式条件。 |
| `A03b:202` | `const MilPoint2F &CMILBrushRadialGradient::GetGradientCenter() const` | 闭合；无局部显式条件。 |

`DBG_COMMA_PARAM` 仅回核 `shared/inc/AvalonDebugP.h:809–817`；条件文字不证明实际构建配置。`MayNeedNonPow2Tiling` 同样无局部显式条件。

### 径向类宏定义（9 键）

| 调用点 | 完整限定签名（保留 COM 声明宏） |
|---|---|
| `A03b:173` | `void * __cdecl CMILBrushRadialGradient::operator new(size_t cb)` |
| `A03b:173` | `void * __cdecl CMILBrushRadialGradient::operator new[](size_t cb)` |
| `A03b:173` | `void __cdecl CMILBrushRadialGradient::operator delete(void *pv)` |
| `A03b:173` | `void __cdecl CMILBrushRadialGradient::operator delete[](void *pv)` |
| `A03b:173` | `void * __cdecl CMILBrushRadialGradient::operator new(size_t cb, void *pv)` |
| `A03b:173` | `void __cdecl CMILBrushRadialGradient::operator delete(void *pv, void *)` |
| `A03b:177` | `CMILBrushRadialGradient::STDMETHOD_(ULONG, AddRef)(void)` |
| `A03b:177` | `CMILBrushRadialGradient::STDMETHOD_(ULONG, Release)(void)` |
| `A03b:177` | `CMILBrushRadialGradient::STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` |

仅回核直接展开边：`shared/util/UtilLib/MemUtils.h:221–227` 为 6 个分配体；`core/api/api_base.h:45–48` → `common/shared/milcom.h:53–57` 为 3 个 COM 转发体和 1 条 `HrFindInterface` 声明。调用点无额外局部显式条件；共享宏及被调体不重计，也不证明 ABI。

### 去重与未读边界

- 径向类于 `A03b:208` 闭合；`A03b:156–160` 单参 `Create` 是第一窗键，不重计。本窗未见配对体的 6 条声明：`:162–164` factory 重载、`:168` 构造、`:169` 析构、`:177` `HrFindInterface`、`:186–189` `SetGradientOrigin`、`:200` `GetGradientOrigin`，净增 0。
- `A03b:215` 前置声明、`:217` 计量声明、`:219–224` 枚举不计；`:226–230` 的 `BitmapToXSpaceTransform` 结构体跨窗，止于 `#if DBG`，不推定后续成员，不计任何未闭合键。
- 本窗 **+17 已定位（8 显式＋9 宏体）／+0 有限静态 Reviewed**。第一窗 13 个已定位未审键仍未审。当前总数见[M10 权威账](index.md#a03-remainder-local)；余下未读 `A03a:351–1081`、`A03b:231–559`。正式门与 [A03-NE01](a03-solid-inventory.md#a03-solid-support) 不动。
