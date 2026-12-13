# M10／A／A03-P20 线性渐变 COM 转发

<a id="a03-p20-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p20-next) · [P19 登记范围](a03-p19-linear-create-wrapper.md#a03-p20-linear-com-forwarders-scope) · [原签名账](checklist-001.md#a03-p20-linear-com-forwarders) · [M10 权威账](index.md#a03-p20-local)。仅审[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window) `A03b:122` 的三个既有键。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03b=core/api/api_brush.h`。直接展开为 `core/api/api_base.h:45–48` 的 `DECLARE_MIL_OBJECT` → `common/shared/milcom.h:53–57` 的 `DECLARE_COM_BASE`；三个类内体无显式局部预处理条件或本地运行分支，以物理调用点和限定签名区分。

<a id="a03-p20-addref"></a>

- **`A03b:122` `CMILBrushLinearGradient::STDMETHOD_(ULONG, AddRef)(void)`**：`milcom.h:54` 直接返回 `InternalAddRef()`；不在本地另改计数或处理结果。共享增引用语义只回链 [A01 寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)。

<a id="a03-p20-release"></a>

- **`A03b:122` `CMILBrushLinearGradient::STDMETHOD_(ULONG, Release)(void)`**：`milcom.h:55` 直接返回 `InternalRelease()`；本地不做销毁判断，返回前无附加操作。共享减引用和末次销毁只回链 [A01 寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)。

<a id="a03-p20-query"></a>

- **`A03b:122` `CMILBrushLinearGradient::STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`**：`milcom.h:56–57` 原样转发 IID 与输出槽，直接返回 `InternalQueryInterface(riid, ppvObject)`；本地不检查、不清空、不加引用。空输出、身份和成功引用交付只回链 [A01 身份](a01-interface-identity.md#a01-identity-evidence)；非 `IUnknown` 的类查找只回链 [P17](a03-p17-linear-interface.md#a03-p17-find-interface)，宏生成的查找声明不另计。

<a id="a03-p20-ne01"></a>

不纳入 `A03b:118` 分配宏；既有共享支持仅回链，不重计、不关闭原待证。未扩读候选；有效 SDK／宏配置、生产绑定、候选映射和双架构 ABI 仍留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。三键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。**+0 已定位／+3 有限静态 Reviewed**（3 头）；A03 **115／54 → 115／57**（未审 **61 → 58**），M10 **150／89 → 150／92**。物理分母 51 组／70 文件；完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p21-radial-lifetime-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p21-next)。仅登记径向渐变 ctor/dtor（[第七窗](a03-remainder-seventh-window.md) `A03a:819–823,832–834`）及有 factory 的 `Create`（[第八窗](a03-remainder-eighth-window.md) `A03a:843–875`），`A03b:163–169` 仅配对。无 factory 包装、分配宏和其他方法不纳入。本包未审后继体、不结转、不勾 Reviewed。
