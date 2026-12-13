# M10／A／A03-P15 线性渐变画刷生命周期

<a id="a03-p15-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p15-next)领取 [P14 登记范围](a03-p14-bitmap-interface.md#a03-p15-linear-lifetime-scope)，仅审[第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window)三个既有键。[原签名账](checklist-001.md#a03-p15-linear-lifetime) · [M10 权威账](index.md#a03-p15-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；三个定义无显式局部编译条件。`A03b:113–114,108–110` 仅配对；无 factory 转发重载不纳入。

<a id="a03-p15-ctor"></a>

- **`A03a:694–697` `CMILBrushLinearGradient::CMILBrushLinearGradient(__in_ecount_opt(1) CMILFactory *pFactory)`**：将 `pFactory` 原样传入 `CMILBrushGradient` 的初始化列表，函数体为空。`A03b:113` 的保护构造声明允许默认 `NULL`；本体不检验参数、不独立增持 factory，也不显式设置线性渐变端点。基类构造和成员初始化的实际合同不从空体推定。

<a id="a03-p15-dtor"></a>

- **`A03a:706–708` `CMILBrushLinearGradient::~CMILBrushLinearGradient()`**：`A03b:114` 配对声明为保护的虚析构。本级函数体为空，无显式清理或引用操作；不等于基类或成员没有析构，也不证明生产释放路径/槽位。

<a id="a03-p15-create"></a>

- **`A03a:717–749` `HRESULT CMILBrushLinearGradient::Create(CMILFactory *pFactory, CMILBrushLinearGradient **ppLinearGradientBrush)`**：从 `S_OK` 起，经 `new` 转发 factory；返回空指针时走 `MIL_THR(E_OUTOFMEMORY)`，非空加一次引用。`SUCCEEDED(hr)` 才写 `*ppLinearGradientBrush` 并将临时指针清空以移交该引用；尾部仅在临时指针仍非空时 `Release()`，不撤销已移交的引用。此体显式失败路径不写也不清空输出，成功路径未校验输出位置；不把宏、分配策略或 COM 转发的实现另算键。`A03b:108–110` 仅配对静态声明。

<a id="a03-p15-ne01"></a>

## 候选边界与待证

不以 [P01 实色](a03-p01-create-lifetime.md#a03-p01-evidence)或 [P06 位图](a03-p06-bitmap-lifetime.md#a03-p06-evidence)的引用移交形态证明线性渐变候选等价。未扩读候选、分配/引用宏和调用者，不判缺实现；有效宏／SDK 配置、生产绑定与引用交接、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。

三键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。**+0 已定位／+3 有限静态 Reviewed**（3 CPP）；A03 **115／46 → 115／49**（未审 **69 → 66**），M10 **150／81 → 150／84**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p16-linear-line-points-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p16-next)。A03-P16 线性渐变端点写入，仅登记[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window)的既有未审键 `A03a:761–776` `CMILBrushLinearGradient::SetLinePoints`，`A03b:132–135` 只配对。拟核输入点、写入次序与状态变化；本包未读后继体、不结转、不勾 Reviewed。