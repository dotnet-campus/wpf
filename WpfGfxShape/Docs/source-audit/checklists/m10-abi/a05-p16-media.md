# A05-P16 媒体创建：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p15-wic-target.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p16-next)。

<a id="evidence"></a>

`A05a:320` `STDMETHODIMP CMILFactory::CreateMediaPlayer(__inout_ecount(1) IUnknown *pEventProxy, bool canOpenAnyMedia, __deref_out_ecount(1) IMILMedia **ppMedia)`（320–340；A05b:65–69）。本体直接以 `IID_IMILEventProxy` 查询代理，随后把代理、布尔值和原出参交给 `CMILAV::CreateMedia`；清理释放本地代理，返回 HRESULT。本体无显式空参判断或出参预清，宏及被调方的失败合同另证。

K1 `BitmapRenderTargetExports.cs:42,397–398` 槽 7 仅返回 `NotImplemented`，既不创建也不写 out；没有从该槽到媒体导出的调用。邻近独立 `MediaExports.cs:11–23` 则先判空 out，再清 out 和检查工厂，调用 `SystemMediaSource.Create` 并传入 `requireVideoOnly: true`，对异常映射 HRESULT。它不是槽 7 的实现；尚未核实际消费者选路、代理身份/寿命、布尔布局或原媒体范围的对应。归 [A05-NE01](a05-p11-create-factory.md#a05-ne01)；M01 和候选不另计，不从槽现状推导整条生产链缺实现。

**+0 定位／+1 有限静态 Reviewed**；该键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。原待证、`PendingExpansion`、完整方法分母、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：显示集读取与初始发布，有限审查 `A05a:708` 与 `A05b:79`。限 A05a:708–762、A05b:77–82,124–135；K1 只核工厂状态布局及显示槽接线，不结转更新、能力或其他方法，不外扩全局显示管理器。
