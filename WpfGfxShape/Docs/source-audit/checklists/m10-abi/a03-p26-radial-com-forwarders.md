# M10／A／A03-P26 径向渐变 COM 转发

<a id="a03-p26-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p26-next) · [P25 登记](a03-p25-radial-create-wrapper.md#a03-p26-radial-com-forwarders-scope) · [原签名账](checklist-001.md#a03-p26-radial-com-forwarders) · [M10 权威账](index.md#a03-p26-local)。只审[第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window) `A03b=core/api/api_brush.h:177` 的三个既有键。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。公共类内调用点经 `core/api/api_base.h:45–48` → `common/shared/milcom.h:53–57` 展开；各体无局部显式预处理条件或运行分支。

- `CMILBrushRadialGradient::STDMETHOD_(ULONG, AddRef)(void)`：直接返回 `InternalAddRef()`，本地无独立计数操作。
- `CMILBrushRadialGradient::STDMETHOD_(ULONG, Release)(void)`：直接返回 `InternalRelease()`，本地无末次判断或销毁步骤。
- `CMILBrushRadialGradient::STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：原样传 IID 与输出槽，直接返回 `InternalQueryInterface(riid, ppvObject)`；本地不检查或清空输出，也不加引用。

共享[计数与寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)、[身份与输出](a01-interface-identity.md#a01-identity-evidence)、[径向查找](a03-p23-radial-interface.md#a03-p23-find)只回链；宏生成的查找声明和 `A03b:173` 分配宏不计。按物理路径、限定签名及局部条件去重，不推断有效宏配置或 ABI。

<a id="a03-p26-ne01"></a>

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）；不扩候选，配置、生产绑定、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+3 有限静态 Reviewed**；A03 **115／68 → 115／71**（未审 **47 → 44**），M10 **150／103 → 150／106**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p27-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p27-next)：仅登记[第三窗](a03-remainder-third-window.md#a03-remainder-third-window) `A03b:254–258,288–291,295–298` 位图单参创建包装和类型、透明分类三个既有键；不审、不勾、不结转后继。
