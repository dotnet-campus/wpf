# A05-P15 WIC 位图目标创建：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p14-bitmap-target.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p15-next)。

<a id="evidence"></a>

`A05a:349` `STDMETHODIMP CMILFactory::CreateSWRenderTargetForBitmap(__inout_ecount(1) IWICBitmap *pIBitmap, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap)`（349–387；A05b:72–75）。本体对空 bitmap/out 走 `E_INVALIDARG`，成功状态才调用 `CWICWrapperBitmap::Create`；包装成功才以中间 `IWGXBitmap`、`DisplayId::None`、原出参调用软件目标创建；末尾释放中间引用。未见本体预清出参或检查格式；底层包装/创建合同不由本体推导。

K1 `Abi/BitmapRenderTargetExports.cs:41,343–395`：独立入口检查工厂再走槽 6；槽校验 bitmap/out 后才清输出。通过 QI 获得 WIC 引用并探测 MIL 接口，`NoInterface` 时经适配器取 WIC 视图，替换所持引用；检查格式后把引用移交给目标，`finally` 释放仍持有的引用。候选局部格式筛选与原外部包装/创建的有效契约未做等价判断。原包装及目标失败出参、引用移交、格式约束、绑定继续挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)。K2 不另审。

**+0 定位／+1 有限静态 Reviewed**；该键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。原待证、`PendingExpansion`、完整方法分母、正式门、四格 `NotRun` 和 `Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:320` 媒体创建单签名有限审查，限 A05a:320–340、A05b:65–69、K1 工厂槽 7 及其直接 `MediaExports` 创建/释放边；M01 媒体链及候选独立导出只作回链，不结转其他键。
