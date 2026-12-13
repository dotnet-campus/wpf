# A16-P14 引用计数转发

Owner `M10-S2-A16` · [领取](a16-exports-tail.md#p13-next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p14-next)。仅 `A16:16`、`:24`。

- 原 `core/api/exports.cpp:15–29`：两条接收有效 `IUnknown*`，分别只调用一次对象虚方法 `AddRef`、`Release`，直接返回 `ULONG`；不判空、无 HRESULT 转换、不在返回前再次访问对象。引用骤减至零是否销毁由对象实现决定，而非包装器保证。`core/dll/wpfgfx.def:8–11` 列两名，非二进制导出证明。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ComIdentityExports.cs:11–15`：同名 `UnmanagedCallersOnly`，声明 Stdcall，分别调槽 1、2，原样传 `nint`、回 `uint`，不判空。有限证据支持有效 COM 指针的转发形状；不证明各对象寿命、实际调用约定或公开绑定。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。原组待证：实际 DLL x86/x64 绑定、对象来源及最后一次释放的销毁行为；影响引用平衡与客户端可调用性。后续另领取证，核有效导出、实际生产对象与导入调用链；不判缺实现或等价。+0／+2，A16 **57／2**、M10 **353／298**。正式门和正式分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P15：仅 `:32` `MILQueryInterface`，核判空、出参初始化和 HRESULT 转发。
