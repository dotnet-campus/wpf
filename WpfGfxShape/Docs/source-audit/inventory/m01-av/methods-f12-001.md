# F12 四定义完整签名短页 001

source根src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；inl1–81、h1–95全文已读。定义唯一owner=M01-F071；F070声明及F11引用不重计。[目录](methods-f12.md) · [类型/支持](types-f12.md) · [真实框](../../checklists/m01-av/methods-f12.md)。

| 唯一methodId | 原完整签名 | 完整定义 / 仅声明 | 状态 / 独立报告 |
|---|---|---|---|
| M01-F071-M001 | `inline HRESULT IsSupportedWmpReturn(__in HRESULT hr)` | util.inl24–39 / util.h26–30 | Reviewed；[报告](../../reviews/m01-av/M01-F12-M001.md) |
| M01-F071-M002 | `inline HRESULT SysAllocStringCheck(__in PCWSTR pszString, __out BSTR *pbstrString)` | util.inl41–58 / util.h42–47 | Reviewed；[报告](../../reviews/m01-av/M01-F12-M002.md) |
| M01-F071-M003 | `template<class T> void SmartRelease(T **ppInstance)` | util.inl60–71 / util.h79–83 | Reviewed；[报告](../../reviews/m01-av/M01-F12-M003.md) |
| M01-F071-M004 | `inline D3DFORMAT FormatFromMediaType(__in IMFVideoMediaType *pIVideoMediaType)` | util.inl73–80 / util.h69–73 | Reviewed；[报告](../../reviews/m01-av/M01-F12-M004.md) |

初始known4 / Reviewed0 / NotReviewed4已先落盘全文读取；四完整体及candidate必要局部审查、四独立报告各自写后立即全文回读后，真实四框才勾。当前known4 / Reviewed4 / NotReviewed0。没有把声明、实例或支持API另造定义。映射CandidateOnly / NeedsEvidence，F12-N01–N04均NeedsEvidence，Confirmed0；支持及父验收Unknown未勾；Stage3GlobalLocked，全部13模块第二阶段结束且另获授权前不解锁、不修复。x86/x64/托管NotRun。完整分母Unknown / MethodInventoryIncomplete，不推等价、不等价或缺实现。
