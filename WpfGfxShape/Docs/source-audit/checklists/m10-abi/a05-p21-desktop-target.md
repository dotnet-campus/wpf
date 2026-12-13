# A05-P21 桌面目标创建：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p20-present-choice.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p21-next)。

<a id="evidence"></a>

`A05a:626` `HRESULT CMILFactory::CreateDesktopRenderTarget(__in_opt HWND hwnd, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetHWND **ppIRenderTarget)`（626–697；A05b:98–104）。先拒绝空 out。注册表值有效、读取成功且非零，并且非 SoftwareOnly 时，合入 UseRefRast 与 HardwareOnly。随后获取显示集、调用 `HrValidateInitializeCall`，再把窗口、显示集、分层与 flags 转交 `CDesktopRenderTarget::Create`；清理释放显示集。本体不预清 out；不由注释判定下游硬件/软件回退，也不由 :634 的 `CMILTestFactory` 宏实参推定方法身份。

K1 `BitmapRenderTargetExports.cs:32–43` 已读槽没有此桌面签名；邻接 `Abi/HardwareRenderTargetExports.cs:173–198` 是带尺寸的硬件创建帮助器，先清 out，要求非零且有效 HWND 和受限尺寸，创建持有者与原生实例并设首引用，并非原 flags/分层/显示集接口。没有证据连接为同一生产入口。注册表生效、辅助调用、失败 out/所有权、有效绑定继续挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)，不判候选整体缺实现。

**+0 定位／+1 有限静态 Reviewed**。原待证、`PendingExpansion`、完整方法分母、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：仅对账 A05 已定位显式集合与有限 Reviewed 集合，逐键核对 P01–P21 证据和签名账，列重复及双向差集，并保留共享宏/有效绑定和正式分母待证。该核对不增键，不复审，不做待证处置。
