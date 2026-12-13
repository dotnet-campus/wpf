# M10／A01：接口身份第一包（有限静态）

<a id="a01-identity-evidence"></a>

[原队列 A01](../../plans/m10-abi/queue-001.md#L12) · [物理归属](../../inventory/m10-abi/files-001.md#L13-L14) · [逐签名账](checklist-001.md#a01-identity-reviewed) · [模块权威账](index.md#a01-local)

实际核读原 `A01a api_base.cpp:1–54`、`A01b api_base.h:1–176`。本批只审 `CMILObject` 的接口身份及默认查找回退；头中 `CMILObject`（24）与 `LocalMILObject<MILObject>`（69–70）是不同类型，后者只定未审窗口。沿用 `M10-S2-A01`、`A01a`、`A01b`；原组未分配方法号，本页以 fileId:定义行定位，不另造编号。以下相对原路径以 `src/Microsoft.DotNet.Wpf/src/WpfGfx/` 为根。

<a id="a01-query-interface"></a>

## A01b:28 — `HRESULT STDMETHODCALLTYPE CMILObject::QueryInterface(REFIID riid, void **ppvObject)`

- `core/api/api_base.h:24–28` 是 `DECLARE_COM_BASE` 的实际类内调用点；签名与转发体见 `common/shared/milcom.h:53–57`。本地调用点计一键；共享宏模板、`DECLARE_MIL_OBJECT` 包装宏、基类实现和别类调用点不重计。所读定义窗口内没有单独的 `DBG` 分支。
- 转发至 `CMILCOMBase::InternalQueryInterface`（`common/shared/milcom.cpp:63–102`）。有效输出下，`IID_IUnknown` 返回 `static_cast<IUnknown*>(this)` 和 `S_OK`；其余 IID 走虚 `HrFindInterface`。成功由共享层给返回接口增加一次引用，调用方按 COM 约定释放；失败不交付引用，且在输出指针有效时清空输出。没有输出位置时返回 `E_INVALIDARG`。这里只核接口查询的所有权交接，不审引用计数实现。

<a id="a01-find-interface"></a>

## A01a:39 — `HRESULT CMILObject::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`

- `core/api/api_base.cpp:39–52` 为唯一本批本地定义，配对的 `STDMETHOD` 声明在 `core/api/api_base.h:35–39`，不另计；所读定义窗口无条件分支。此基类回退不按 IID 提供额外接口：输出位置有效返回 `E_NOINTERFACE`，无输出位置返回 `E_INVALIDARG`。回退本身不写输出、不移交引用；对外查询的失败输出清理由上一签名的共享层完成。派生类覆盖不在本批。

## K0 边界及待证

- 当前核读 `core/dll/wpfgfx.def:8–12`、`core/api/exports.cpp:31–51` 及 托管侧 `PresentationCore/System/Windows/Media/UnsafeNativeMethodsMilCoreApi.cs:524–534`（仅托管路径相对 `src/Microsoft.DotNet.Wpf/src/`）：原 `MILQueryInterface` 导出转发到对象的虚 `QueryInterface`；托管有 `IntPtr` 与 `SafeMILHandle` 两个入口声明，均为 `ref Guid` 和 `out IntPtr`。导出及导入只作消费边引用，不归 A01 定义。
- 当前核读 K0 `WpfGfxShape/Code/WpfGfxShape/Abi/ComIdentityExports.cs:17–23`：候选 `private static int QueryInterface(nint value, Guid* iid, nint* output)` 标注 `CallConvStdcall`，对有效参数由对应对象的 `IUnknown::QueryInterface` 转发并返回 HRESULT。此窗口仅证实候选导出转发形态，不定位 `CMILObject` 类级实现或 `HrFindInterface` 的直接对应；接口身份和引用交接取决于实际对象。其他候选入口不审。
- <a id="a01-ne01"></a> **A01-NE01（owner M10／A01，验收待证）：** 尚无实际对象到候选实现的绑定证据，也未核有效构建配置及跨架构 ABI；不能据导出同名断言接口身份、引用交接或 ABI 等价。后续须在另行授权下核对象生产者、IUnknown 绑定及 x86/x64 导出和托管导入合同。`mapping=NeedsEvidence`，不判缺实现；x86/x64 原生、x86/x64 托管均 `NotRun`，`Stage3=GlobalLocked`。
