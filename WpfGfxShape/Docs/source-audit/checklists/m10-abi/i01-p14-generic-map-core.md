# I01-P14 泛型单项优化映射核心

Owner `M10-S2-I01` · [领取](i01-p13-resource-handle.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p14-next)。原 `WpfGfx/include/exports.cs:1182–1358`，仅 `DUCE.Map<ValueType>` 的表示与查找／变更；读取 API 留后窗。`_first` 内联、`_others` 为引用型列表；`:1208–1209` 内联命中为 -1、未命中为 -2，声明不另计。

- `I01:1198` `public DUCE.Map<ValueType>.Entry.Entry(object k, ValueType v)`：私有嵌套类型的构造器，只保存键和值，无空键验证。
- `I01:1217` `public bool DUCE.Map<ValueType>.IsEmpty()`：仅内联键和列表都为空引用才返 true，不检查列表 Count。
- `I01:1237` `private int DUCE.Map<ValueType>.Find(object key)`：先看内联；存在时作对象引用比较，未中再顺扫列表，返回首个命中索引；内联空时跳过列表，只有 `DEBUG` 分支断言列表应空。
- `I01:1275` `public void DUCE.Map<ValueType>.Set(object key, ValueType value)`：命中时更新相应槽；未命中先填空内联，否则必要时分配容量 2 的列表后追加。未拒绝 null；例：空映射 `Set(null, value)` 后内联键仍是空哨兵，不能按普通键找回。分配失败不在本地捕获。
- `I01:1312` `public bool DUCE.Map<ValueType>.Remove(object key)`：内联命中时用末个外置项补位，若没有外置项则重置内联；移除最后外置项则清列表引用。外置命中删除对应索引；未中为 false。补位可改变索引观察顺序，不承诺稳定排序。

候选搜索限 `WpfGfxShape/Code` 的 `Map`／`MultiChannelResource` 类型声明及 `FOUND_IN_INLINE_STORAGE`，未建立同形映射，不判缺实现。值类型复制会复制内联字段但可共享列表引用；实际调用是否复制后分别修改、空键是否可达、失败是否破坏调用方假设及候选通道关联逻辑仍 `NeedsEvidence`；后续核调用者的键约束、锁与复制路径。`DEBUG` 分支不重复计数。

有限方法 +5／+5，支持与导入不增。I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P15：`exports.cs:1360–1426`，审泛型 Map 的按键读取、计数与按索引读键；非泛型 Map 自 :1428 起另包，不合并原定义键。
