# A05-P13 工厂接口查找：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p12-factory-lifetime.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p13-next)。

<a id="evidence"></a>

`A05a:166` `HRESULT CMILFactory::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`（166–190）是受保护的 QI 支持方法（A05b:111–122），不是公共 QI 本体。空出参返回 `E_INVALIDARG`；匹配 `IID_IMILCoreFactory` 写入经 `static_cast` 的接口指针并返回 `S_OK`；不匹配返回 `E_NOINTERFACE`，该分支不写出参；本体无显式 `AddRef`。A05b:26–39 的多继承及 `DECLARE_COM_BASE` 说明需核外层调用与指针调整，不能把本体观察套用到完整 QI。

K1 `Abi/BitmapRenderTargetExports.cs:9–15,32–43,127–148`：工厂表槽 0 直接接 `Query`。有效两个指针时先清输出；工厂分支接受 IUnknown 与 FactoryId，成功加引用并回写本体，不匹配返回 `0x80004002`。原辅助体与候选公共槽并非同层；原 IID 字节、外层清输出/加引用、双架构 COM 布局及绑定继续挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)。本包不将共享宏、候选槽或其他原方法登记为 A05 键。

该键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；**+0 定位／+1 有限静态 Reviewed**。原待证、A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:250` 位图目标创建单签名有限审查，限 A05a:250–311、A05b:54–62，K1 `Abi/BitmapRenderTargetExports.cs` 槽 5、独立转发及直接创建体；K2 仅作线索，不结转其他键。
