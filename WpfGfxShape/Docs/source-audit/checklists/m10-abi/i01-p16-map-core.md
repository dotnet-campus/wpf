# I01-P16 非泛型映射核心

Owner `M10-S2-I01` · [领取](i01-p15-generic-map-read.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p16-next)。原 `WpfGfx/include/exports.cs:1428–1598`，非泛型 `DUCE.Map` 独立于 P14；只把 `:1632–1646` 的 Count 当作本批 Remove 的支持边。空头以 null 键表示；单项内联；多项以头键存列表引用、头值存零句柄，`-1/-2` 分别为内联命中/未中。

- `I01:1444` `public DUCE.Map.Entry.Entry(object k, DUCE.ResourceHandle v)`：私有嵌套类型的构造器，只保存两项，不验证。
- `I01:1462` `public bool DUCE.Map.IsEmpty()`：只判断头键是否为 null。
- `I01:1472` `private int DUCE.Map.Find(object key)`：先以对象引用比较头键，再在非空头且零句柄时转换到列表并顺序查找；未中返 -2。
- `I01:1506` `public void DUCE.Map.Set(object key, DUCE.ResourceHandle value)`：内联命中直接改值，空头直接内联；单项扩为双项时先构造列表、再替换头标记，多项直接追加或按索引替换。未本地拒绝空键或零值；非空普通键与零值若存作头部，之后的列表转换不一定成立，不能把零值当作普通安全内联值。
- `I01:1560` `public bool DUCE.Map.Remove(object key)`：内联命中清头；列表命中若恰有两项则把另一项复制到头，否则按索引删除；未中 false。非泛型实现从两项下降时不修改旧列表本身，与泛型 P14 的内联替补不同。调试断言不算另一定义，无局部条件编译窗口。

候选搜索边界沿 P14 的 `WpfGfxShape/Code` 同形类型／常量检索，未建立候选等价，不判缺实现。空键与零值可达性、列表引用因结构复制而共享的观察、失败后的调用方约束仍 `NeedsEvidence`；后续追 `MultiChannelResource` 变更入口和它的持锁/键域。

有限方法 +5／+5，独立支持和导入不增；I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P17：核非泛型 `DUCE.Map` 的 `exports.cs:1600` 起三个读取定义，保持与 P15 泛型版本的键分离。
