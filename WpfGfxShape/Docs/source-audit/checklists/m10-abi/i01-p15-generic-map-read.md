# I01-P15 泛型映射读取与索引

Owner `M10-S2-I01` · [领取](i01-p14-generic-map-core.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p15-next)。原 `WpfGfx/include/exports.cs:1360–1426`，仅 `DUCE.Map<ValueType>` 的三个读取定义，无局部条件指令；查找与变更沿 P14，不重计。

- `I01:1364` `public bool DUCE.Map<ValueType>.Get(object key, out ValueType value)`：调用 `Find`，将出参先设为 `default(ValueType)`；命中内联或列表则返回 true 并给出对应值，未命中保留默认值并返回 false。不能只凭出参默认值判断未命中。
- `I01:1392` `public int DUCE.Map<ValueType>.Count()`：内联键为空返回 0，否则列表为空返回 1，有列表返回其 Count 加 1；读的是当前实例的表示，不提供跨调用快照。
- `I01:1411` `public object DUCE.Map<ValueType>.Get(int index)`：`index >= Count()` 返回 null，0 取内联键，其余取 `_others[index - 1]` 的键而非值；没有下界校验。负数会走列表访问，缺列表和有列表的失败不能当成上界的 null。P14 的内联删除末项补位也意味着不能假定索引长期稳定。

候选搜索边界沿 [P14](i01-p14-generic-map-core.md)，未建立同形读取契约，不判缺实现。调用者是否总传非负索引、是否持锁维持 Count 与读取的一致性、候选如何暴露通道快照仍 `NeedsEvidence`；后续沿调用方枚举及其同步约束核对。以上是可由本体推出的边界，不是运行结果或已确认缺陷。

有限方法 +3／+3，支持与导入不增。I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P16：自 `exports.cs:1428` 核非泛型 `DUCE.Map` 的内联表示与核心变更；与泛型对照但保持各自定义键，不重复 P14/P15。
