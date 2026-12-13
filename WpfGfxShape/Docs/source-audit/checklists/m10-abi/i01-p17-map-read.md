# I01-P17 非泛型映射读取与索引

Owner `M10-S2-I01` · [领取](i01-p16-map-core.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p17-next)。原 `WpfGfx/include/exports.cs:1600–1667`，三定义无条件指令；P16 已读的 Count 支持边在此首次计定义，P15 泛型版本不重计。

- `I01:1604` `public bool DUCE.Map.Get(object key, out DUCE.ResourceHandle value)`：`Find` 后把出参预设为 Null，命中头或列表返回对应值及 true，未中为 false；不以返回的键值是否为零替代命中标志。
- `I01:1632` `public int DUCE.Map.Count()`：空头返回 0，非零头句柄返回 1，否则转换头键为列表并返回其长度。依赖 P16 表示不变量，不建立快照。
- `I01:1651` `public object DUCE.Map.Get(int index)`：同时检查上界与负数，合法单项索引取头键，多项按同一索引取列表键。区别于 P15 的负索引路径，这里正常表示下返回 null；第一次 Count 已在负数判断前执行，非法内部表示不能靠负索引保护。两次 Count 无本地同步。

候选沿 P14 同形类型与常量的搜索边界，未定位同形读取层，不判缺实现。有效头标记、跨读取的一致性和调用者索引域仍 `NeedsEvidence`；下一步核资源拥有者锁与枚举路径。本包不给并发行为或候选等价结论。

有限方法 +3／+3，独立支持和导入不增；I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P18：从 `exports.cs:1669` 起核共享包装与 `DUCE.MultiChannelResource` 的跨通道创建、复制和释放合同，映射读查询另按职责处置。
