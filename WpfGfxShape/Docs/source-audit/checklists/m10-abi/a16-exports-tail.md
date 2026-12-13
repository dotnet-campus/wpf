# A16 API 导出源有限证据账（续）

[首卷与物理键](a16-exports.md) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local)。

<a id="p12"></a>
## P12 API 导出源第十二窗：仅盘点

[领取](a16-exports.md#p11-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p12-next)。实读 A16:881–960，四条闭合 `HRESULT` 定义：

- `:873` `MILCreateStreamFromStreamDescriptor(CStreamDescriptor*, IStream** const)`（:872–890，跨窗只计一次）。
- `:895` `MILCreateEventProxy(CEventProxyDescriptor*, CEventProxy** const)`（:894–909；事件代理类的实现不归本键）。
- `:917` `MILIStreamWrite(IStream*, const VOID*, ULONG, ULONG*)`（:916–929；不与 :777 成员合并）。
- `:932` `MILUpdateSystemParametersInfo()`（:931–936）。

`:948` `IWICColorContext_GetProfileBytes_Proxy(IWICColorContext*, UINT, BYTE*, UINT*)` 自 :947 起，体跨窗未计，:941 注释名不计键。+4／+0，A16 **54／0**、M10 **350／296**；不勾审查，不推定出口绑定。

<a id="p12-next"></a>
唯一后继 A16-P13：盘点 `exports.cpp:961–EOF`，衔接 :948。

<a id="p13"></a>
## P13 API 导出源尾窗：仅盘点

[领取](#p12-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p13-next)。实读 A16:961–1020 至 EOF，三条闭合 `HRESULT` 定义：

- `:948` `IWICColorContext_GetProfileBytes_Proxy(IWICColorContext*, UINT, BYTE*, UINT*)`（:947–964，跨窗只计一次）。
- `:976` `IWICColorContext_GetType_Proxy(IWICColorContext*, WICColorContextType*)`（:975–990）。
- `:1002` `IWICColorContext_GetExifColorSpace_Proxy(IWICColorContext*, UINT*)`（:1001–1016）。

`:1017–1020` 空行，无跨窗余项。+3／+0，A16 **57／0**、M10 **353／296**。显式定义盘点到 EOF 不代表生成宏已展开、支持或导出绑定已验收；正式分母及正式门不动。

<a id="p13-next"></a>
唯一后继 A16-P14：有限静态审查 `:16` `MILAddRef` 与 `:24` `MILRelease` 的引用计数转发；仅核这两条签名及必要原／候选出口证据，`MILQueryInterface` 留独立职责批。