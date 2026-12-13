# M10／A／A03-P27 位图创建包装与分类

<a id="a03-p27-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p27-next) · [P26 登记](a03-p26-radial-com-forwarders.md#a03-p27-scope) · [原签名账](checklist-001.md#a03-p27-bitmap-create-classification) · [M10 权威账](index.md#a03-p27-local)。仅[第三窗](a03-remainder-third-window.md#a03-remainder-third-window) `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_brush.h`（A03b）的三键，无局部显式预处理条件；按物理路径、限定签名及局部条件去重。

- `A03b:254–258` `static HRESULT CMILBrushBitmap::Create(CMILBrushBitmap **ppBrushBitmap)`：`RRETURN(Create(NULL, NULL, ppBrushBitmap))` 传入空 factory、空位图源，原样传输出槽并返回结果。本体不写输出、不操作引用；三参声明仅配对，[P06 三参定义](a03-p06-bitmap-lifetime.md#a03-p06-create)和返回宏只回链。
- `A03b:288–291` `BrushTypes CMILBrushBitmap::GetType() const override`：无分支返回 `BrushBitmap`，不读取实例状态，也不判断引用是否为空。
- `A03b:295–298` `BOOL CMILBrushBitmap::ObviouslyHasZeroAlpha() const override`：只比较 `GetOpacity() == 0.0f`，不检查位图像素或其他状态；精确等于零，不是阈值检测。[P12 透明度读写](a03-p12-bitmap-border-opacity.md#a03-p12-evidence)只回链。

<a id="a03-p27-ne01"></a>

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。既有支持不重计，不扩候选；配置、生产绑定、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)不关闭。**+0 已定位／+3 有限静态 Reviewed**；A03 **115／71 → 115／74**（未审 **44 → 41**），M10 **150／106 → 150／109**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p28-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p28-next)：仅登记[第三窗](a03-remainder-third-window.md#a03-remainder-third-window) `A03b:279` 位图 `AddRef`、`Release`、`QueryInterface` 三个既有键；分配宏不纳入，[P14](a03-p14-bitmap-interface.md#a03-p14-evidence)只回链。不审、不勾、不结转后继。
