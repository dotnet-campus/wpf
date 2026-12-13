# M10／A／A03-P02 `CMILBrushSolid` 颜色、alpha 与类型

<a id="a03-p02-evidence"></a>

唯一 owner `M10-S2-A03`。[首片盘点](a03-solid-inventory.md#a03-solid-inventory) · [原签名账](checklist-001.md#a03-p02-color-alpha-type) · [M10 权威账](index.md#a03-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。

独占五个既有键：`core/api/api_brush.cpp`（A03a）`:94–125` 与 `core/api/api_brush.h`（A03b）`:67–75`。键仍为物理路径＋限定签名＋局部条件，均无局部显式预处理条件。`A03b:77–80` 三条声明及 `:84` 成员只作支持，不增键；不审 COM 身份、引用或分配宏体及原组余窗。

## 原签名与合同

<a id="a03-p02-get-color"></a>

- **`A03a:95`** `void CMILBrushSolid::GetColor(__out_ecount(1) MilColorF *pColor) const`（`:94–100`，声明 `A03b:79`）。把当前 `m_SolidColor` 四分量按值写入调用方提供的一个可写 `MilColorF`，不是借出内部地址；不变更画刷状态，不检查空指针，不清理原槽或返回 HRESULT。

<a id="a03-p02-set-color"></a>

- **`A03a:103`** `void CMILBrushSolid::SetColor(__in_ecount(1) const MilColorF *pColor)`（`:102–108`，声明 `A03b:80`）。从一个有效可读 `MilColorF` 按值覆盖成员，不保留指针；无空检查、`UNALIGNED` 标注、分量校验/钳位、颜色转换或 opacity 乘法，也没有错误状态或所有权移交。

<a id="a03-p02-has-zero-alpha"></a>

- **`A03a:111`** `BOOL CMILBrushSolid::HasZeroAlpha() const`（`:111–125`，声明 `A03b:77`）。只读 alpha，对 `-FLT_EPSILON < a < FLT_EPSILON` 返回真（含正负零及严格落在区间的小非零值）；正负边界排除，按通常浮点比较 NaN 及正负无穷亦为假。注释明确这是避免目标色域选择／转换的保守判定，混合模式另有影响；不判断实际触及的像素，不读 RGB、不改状态。

<a id="a03-p02-get-type"></a>

- **`A03b:67`** `__override BrushTypes CMILBrushSolid::GetType() const`（`:67–70`）。无条件返回 `BrushSolid`；`core/api/api_basebrushes.h:17–25,31` 给出枚举值 `1` 与基类纯虚声明；不读取颜色，也不据此推定 RTTI、枚举底层布局或有效槽号。

<a id="a03-p02-obviously-zero-alpha"></a>

- **`A03b:72`** `BOOL CMILBrushSolid::ObviouslyHasZeroAlpha() const override`（`:72–75`）。直接透传 `HasZeroAlpha()` 的同一阈值判定，无额外条件或合成模式检查；基类默认值只回链 [A02-P01](a02-basebrushes-inventory.md#a02-p01-alpha)，不重审。

## 原生支持边（不计定义）

- 初值、引用寿命、分配及头文件可见性只回链 [A03-P01](a03-p01-create-lifetime.md#a03-p01-evidence) 与[首片支持](a03-solid-inventory.md#a03-solid-support)；本包不把创建默认色视为构造本身保证，也不把该路径的可空或非对齐读合同套到 `SetColor`。
- 仅取三条消费/入值边：`core/resources/solidcolorbrush.cpp:49–64` 在调用 `SetColor` **前**取动画颜色并乘 opacity，输出借用内嵌实现；该文件 `:58` 的颜色查询不作为本类 `GetColor` 证据。`core/resources/brush.cpp:104–124` 只在非空实现且合成为 `SourceOver` 时调用虚 alpha 查询并可将借用输出置空；空实现本来就输出空。`core/hw/HwBrushPool.cpp:700–710` 按 `GetType()` 分派并在 solid 分支直接读 `m_SolidColor`，不经过本类 `GetColor`。只证明这些静态边，不扩审调用方。

## K3 限深候选与反证

- [K3](../../plans/m10-abi/mapping.md#L14) 只取生产候选根的 `Abi/NativeImmediateSolidRealization.cs:10–19,136–149,158–185,230–236,254–262`、`Abi/NativeBrushRealizerReader.cs:5–18`、`Abi/ImmediateSolidBrushRealizer.cs:12–28`、`Abi/BitmapRenderTargetExports.Drawing.cs:268–283,295–303`，以及资源包装的 `Abi/NativeResourceBrushRealization.cs:109–117` 借用边。候选根按 `CMILBrushSolid|HasZeroAlpha|ObviouslyHasZeroAlpha|BrushSolid` 未见名称命中，以 `ImmediateSolidBrushRealizer|ZeroAlpha` 定位表和实际读取者。无同名命中不代表缺实现，未遍历生成、间接调度或其他 K3 类型。
- 候选 `Create` 按值填 owner 内嵌 Red、Green、Blue、Alpha，`GetBrush`／`GetBrushCore` 视位图和空态返回相应地址，solid 返回的是 `&BrushTable` 借用视图；资源包装可经 realizer 槽 10 转借。候选消费路径经 realizer 槽 6、10、11 取得画刷与效果，按画刷槽 3 分支；`DrawBorrowedSolid` 再检类型 1，从表指针后读取四个 float，并在绘制层检查有限值。该读取不是 `GetColor` 的调用方输出槽，初始化写也不是对既有画刷执行 `SetColor`；这些窗口没有这两个原签名的直接绑定。
- solid 表槽 3 返回 `uint` 常量 `1`，与原枚举值局部一致；槽 5 `ZeroAlpha` 返回 `int` 0/1，却比较第四个 float **精确等于零**。例如 `a = ±FLT_EPSILON/2` 原判真、候选槽判假；不能以共同接受正负零证明等价。上述候选绘制片段未调用槽 5，不据此把差异归为已发生的渲染故障，也不能用该片段证明不存在其他消费者或 `SourceOver` 对应路径。表内声明和指针偏移只证代码意图，不证原生对象身份、有效调用约定或双架构布局。

<a id="a03-p02-ne01"></a>

五个原键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，同归未关闭的 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。后续获授权再证原/候选生产绑定、可变颜色读写合同、实际类型与 alpha 槽消费者及合成模式影响，核对有效配置、布局和 x86/x64 ABI；不判等价、缺实现或故障。`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。
