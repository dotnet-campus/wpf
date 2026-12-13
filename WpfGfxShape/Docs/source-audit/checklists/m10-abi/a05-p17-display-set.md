# A05-P17 显示集读取与初始发布：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p16-media.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p17-next)。

<a id="evidence"></a>

- `A05b:79` `inline bool CMILFactory::IsDisplaySetInitialized() const`（79–82）：仅按 `m_pDisplaySet` 是否非空返回，无局部锁、引用获取或有效性判断；不据此推断调用方纪律。
- `A05a:708` `HRESULT CMILFactory::GetCurrentDisplaySet(const CDisplaySet **ppCurrentDisplaySet)`（708–762）：局部 guard 内检查缓存；为空时用 `CUnGuard` 的词法范围获取最新显示集，随后重查缓存：仍空则用 `SetInterface` 发布，已被填充则 `ReplaceInterface` 取缓存；已初始化路径直接 `SetInterface` 到局部。正常出口写出局部引用并置空；清理释放未移交者。本体没有空 out 判定或预清；并发、错误跳转及引用数需核 guard、接口宏和调用方，不能由注释推出。
- K1 `BitmapRenderTargetExports.cs:17–43,335–342` 的工厂对象布局没有原显示集/锁/最后更新结果对应字段，所见槽分别指向直接 NotImplemented 和能力转发，未见此对内部方法的一一对应。候选状态来源、真实绑定及线程合同挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)，不判整体缺实现。

**+0 定位／+2 有限静态 Reviewed**，两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；未结转更新、能力或候选键。原待证、`PendingExpansion`、正式方法分母、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:400` 显示状态更新单签名有限审查，限 A05a:400–503、A05b:41–44,124–135，P17 两键只作回链；K1 仅接线与槽 3 本体。显示管理器和全局消费者待证，不结转其他键。
