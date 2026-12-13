# M10／A／A03-P14 位图接口查找

<a id="a03-p14-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p14-next)领取 [P13 登记范围](a03-p13-bitmap-local-setter.md#a03-p14-bitmap-interface-scope)，仅审[第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window)一个既有键。[原签名账](checklist-001.md#a03-p14-bitmap-interface) · [M10 权威账](index.md#a03-p14-local)。相对原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；定义无显式局部编译条件。`A03b:279` 的 `DECLARE_MIL_OBJECT` 所含声明仅配对，三个 COM 转发体不纳入。

<a id="a03-p14-find-interface"></a>

- **`A03a:669–681` `HRESULT CMILBrushBitmap::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`**：体内不读取或比较 `riid`，不读取、校验、写入或清空 `ppvObject`，不交付接口、不增减引用，也不调用基类回退。`:679–680` 先调用 `RIP`，若执行继续则经 `RRETURN` 返回 `E_NOINTERFACE`。不从此体断言所有配置下诊断都会继续。注释区分位图基类与需要查询接口的 `CMILTestBrushBitmap`，后者不在本包范围。
- 此结论仅适用于本地 `HrFindInterface`，不能外推为公开 `QueryInterface` 一律失败或保留失败输出；`IID_IUnknown`、失败清空和成功时增持属于共享查询层，只回链 [A01 接口身份](a01-interface-identity.md#a01-identity-evidence)，不重审、不计键。

<a id="a03-p14-ne01"></a>

## 候选边界与待证

仅回链 [P06 位图候选](a03-p06-bitmap-lifetime.md#a03-p06-evidence)：布局、创建与清理线索不能证明本方法的接口身份、拒绝路径、输出或引用行为等价。未扩读候选、子类、调用者或槽表，不判缺实现。有效宏／SDK 配置、实际生产绑定、候选映射及双架构 ABI 仍留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。

本键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。**+0 已定位／+1 有限静态 Reviewed**（1 CPP）；A03 **115／45 → 115／46**（未审 **70 → 69**），M10 **150／80 → 150／81**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p15-linear-lifetime-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p15-next)。A03-P15 线性渐变画刷构造、析构与 factory 创建，仅登记[第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window)的三个既有未审键 `A03a:694–697,706–708,717–749`，配对限 `A03b:113–114,108–110`；无 factory 转发重载不纳入。本包未读后继体、不结转、不勾 Reviewed。