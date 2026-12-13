# M10／A／A03-P17 线性渐变接口查找

<a id="a03-p17-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p17-next)领取 [P16 登记范围](a03-p16-linear-line-points.md#a03-p17-linear-interface-scope)，仅审[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window)一个既有键。[原签名账](checklist-001.md#a03-p17-linear-interface) · [M10 权威账](index.md#a03-p17-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；`A03b:122` 的 `DECLARE_MIL_OBJECT` 仅配对其中的声明，三个 COM 转发体不计。

<a id="a03-p17-find-interface"></a>

- **`A03a:786–806` `HRESULT CMILBrushLinearGradient::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`**：无显式局部预处理条件。`hr` 从 `S_OK` 开始，输出位置为 `NULL` 则走 `MIL_THR(E_INVALIDARG)`；仅 `SUCCEEDED(hr)` 时把原 IID 和输出位置转给限定调用 `CMILObject::HrFindInterface`，返回该结果。本级不按 IID 分派、不写或清空输出、不增减引用。[A01 基类回退](a01-interface-identity.md#a01-find-interface)仅回链：有效输出位置下回退返回 `E_NOINTERFACE`，本身不改输出。不能把它当成完整 `QueryInterface` 合同；`IID_IUnknown` 快路、失败清空和成功增持属于[共享查询层](a01-interface-identity.md#a01-query-interface)，不在本包重审或计键。

<a id="a03-p17-ne01"></a>

## 候选边界与待证

本地回退和共享查询层不可混同；未扩读候选、调用者或槽表，不据此判等价或缺实现。有效宏／SDK 配置、生产绑定、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。

该键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。**+0 已定位／+1 有限静态 Reviewed**（1 CPP）；A03 **115／50 → 115／51**（未审 **65 → 64**），M10 **150／85 → 150／86**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p18-linear-type-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p18-next)。A03-P18 线性渐变分类查询，仅登记[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window)两个既有未审键 `A03b:126–129` `CMILBrushLinearGradient::GetType`、`A03b:139` `CMILBrushLinearGradient::IsRadial`。拟核返回值与有无状态依赖；不纳入创建包装和宏体。本包未读后继体、不结转、不勾 Reviewed。
