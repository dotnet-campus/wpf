# A05-P14 位图目标创建：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p13-interface.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p14-next)。

<a id="evidence"></a>

`A05a:250` `STDMETHODIMP CMILFactory::CreateBitmapRenderTarget(UINT width, UINT height, MilPixelFormat::Enum format, FLOAT dpiX, FLOAT dpiY, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap)`（250–311；A05b:54–62 配对）。顺序校验零尺寸、非正 DPI 和空出参，再拒绝未知标志及软硬件同时强制，随后仅接受 `PBGRA32bpp` / `PRGBA128bppFloat`。非 HardwareOnly 才把尺寸、格式、DPI、`DisplayId::None` 及出参转给 `CSwRenderTargetBitmap::Create`；否则 `WGXERR_NOTIMPLEMENTED`。本体不预清出参；下游失败输出、参数宏和返回合同需单证。

K1 `Abi/BitmapRenderTargetExports.cs:40,78–93,105–125`：独立导出先判空工厂，再调槽 5；该槽按同一类别顺序检查尺寸/DPI/out、标志掩码和格式白名单，硬件分支返回 NotImplemented。软件体进入后先清出参，以格式字节形成 GUID，分配位图并组装引用数 1 的目标，移交位图引用后写出目标；`finally` 释放未移交位图。早期返回未执行出参清零。这是源码对照，不证明数字与原枚举等值、下游等价、有效 ABI 或全部失败出参；回挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)。K2 未另审。

该键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；**+0 定位／+1 有限静态 Reviewed**。原待证、A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:349` 的 WIC 位图目标创建单签名有限审查，限 A05a:349–387、A05b:72–75；K1 只核工厂槽 6 和其直接创建/释放边，K2 只作资源线索。P14 不重计。
