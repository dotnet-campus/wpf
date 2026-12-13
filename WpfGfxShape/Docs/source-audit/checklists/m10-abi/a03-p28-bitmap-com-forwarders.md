# M10／A／A03-P28 位图 COM 转发

<a id="a03-p28-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p28-next) · [P27 登记](a03-p27-bitmap-create-classification.md#a03-p28-scope) · [原签名账](checklist-001.md#a03-p28-bitmap-com-forwarders) · [M10 权威账](index.md#a03-p28-local)。[第三窗](a03-remainder-third-window.md#a03-remainder-third-window) `core/api/api_brush.h:279`（A03b）位于位图类 public 段；直接展开沿 [P26 已核宏链](a03-p26-radial-com-forwarders.md#a03-p26-evidence)，这三个定义键归位图调用点，不重计共享模板。无局部显式条件或运行分支。

- `CMILBrushBitmap::STDMETHOD_(ULONG, AddRef)(void)`：直接返回 `InternalAddRef()`，本地不另改计数。
- `CMILBrushBitmap::STDMETHOD_(ULONG, Release)(void)`：直接返回 `InternalRelease()`，本地无销毁判定。
- `CMILBrushBitmap::STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：直接返回 `InternalQueryInterface(riid, ppvObject)`，不在本地修改 IID 或输出、不操作引用；`HrFindInterface` 声明不计，[位图查找 P14](a03-p14-bitmap-interface.md#a03-p14-evidence)和 [A01 身份](a01-interface-identity.md#a01-identity-evidence)只回链。

<a id="a03-p28-ne01"></a>

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。按物理路径、限定签名及局部条件去重，`A03b:275` 不纳入；未扩候选，配置、映射、生产绑定和双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)不关闭。**+0 已定位／+3 有限静态 Reviewed**；A03 **115／74 → 115／77**（未审 **41 → 38**），M10 **150／109 → 150／112**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p29-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p29-next)：仅登记[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window) `A03b:542–545,547–550` 着色器画刷类型与透明分类；不审、不勾、不结转后继。
