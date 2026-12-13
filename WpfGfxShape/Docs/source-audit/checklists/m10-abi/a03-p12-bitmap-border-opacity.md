# M10／A／A03-P12 位图边色与透明度

<a id="a03-p12-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p12-next)领取 [P11 登记范围](a03-p11-bitmap-texture-access.md#a03-p12-bitmap-border-opacity-scope)，仅审[第五窗](a03-remainder-fifth-window.md#a03-remainder-fifth-window)三个既有键。[原签名账](checklist-001.md#a03-p12-bitmap-border-opacity) · [M10 权威账](index.md#a03-p12-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重，三个头内定义均无局部显式条件。

<a id="a03-p12-get-border"></a>

- **`A03b:391–394` `__outro_ecount(1) const MilColorF &CMILBrushBitmap::GetBorderColorRef() const`**：直接返回 `m_BorderColor` 的 const 引用（成员见 `:443`），不是颜色副本，也不延长画刷寿命。不检查当前 wrap mode，不更新令牌；引用随同一成员的后续在位改写而看到新值，不承诺同步。与 [P07 双输出重载](a03-p07-bitmap-tiling-wrap.md#a03-p07-get-wrap-out)按值写出边色不同；[P07 写入端](a03-p07-bitmap-tiling-wrap.md#a03-p07-set-wrap)仅回链，不重审或计键。

<a id="a03-p12-set-opacity"></a>

- **`A03b:396–399` `void CMILBrushBitmap::SetOpacity(FLOAT opacity)`**：直接赋给 `m_opacity`（成员见 `:445`），无范围校验、钳制、同值短路或 `UpdateUniqueCount()`，不改边色或纹理。不能从这一入口推定生产调用方如何限制透明度，也不能以 [P11 令牌](a03-p11-bitmap-texture-access.md#a03-p11-get-token)判定这次赋值发生与否。

<a id="a03-p12-get-opacity"></a>

- **`A03b:401–404` `FLOAT CMILBrushBitmap::GetOpacity() const`**：按值返回 `m_opacity`，无额外计算、状态写入、引用借用或令牌推进；不是将透明度乘入边色或采样结果的入口。

<a id="a03-p12-ne01"></a>

## 限深候选与待证

仅复核 [P06 的 K3 既有候选边](a03-p06-bitmap-lifetime.md#a03-p06-evidence)。`WpfGfxShape/Code/WpfGfxShape/Abi/NativeBitmapBrushLayout.cs:6–19` 有 `Vector4 Border` 和 `float Opacity`；同目录 `NativeImmediateSolidRealization.cs:36–91` 的 `CreateBitmap` 清零分配、在 `:50` 写入入参 `opacity`，该范围没有显式写 `Border`。这是候选布局及创建时初始化线索，不证明 const 借用、创建后透明度存取、不推进令牌或双架构布局等价；未扩读槽表与消费者，不判缺实现。

三键状态为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。有效配置、候选映射、生产绑定及双架构 ABI 仍留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，未关闭。**+0 已定位／+3 有限静态 Reviewed**（3 头）；A03 **115／39 → 115／42**（未审 **76 → 73**），M10 **150／74 → 150／77**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p13-bitmap-local-setter-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p13-next)。A03-P13 位图局部 setter 包装，只登记[第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window)三个既有未审键：`A03b:463–478` 构造、`A03a:617–657` `Initialize`、`A03a:659–663` 析构；`A03b:480,484–491` 仅配对。拟核初始化、退出时状态及 `DBG` 边界，本包不读后继方法体、不结转、不勾 Reviewed。
