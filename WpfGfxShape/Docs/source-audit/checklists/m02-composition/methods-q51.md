# M02-S2-Q51：带 Z 标注的矩形

Owner M02/C/Q51 · [组](checklist-002.md#q51-expansion-next) · [原队列](../../plans/m02-composition/queue-002.md#L35) · [物理登记](../../inventory/m02-composition/files-002.md#L54) · [组账](../../reviews/m02-composition/q51-z-ordered-rect.md)。

F091 `ZOrderedRect.h:1–33` 全文：两个类内显式构造定义，无本地模板、排序体、显式实例化、宏生成或条件编译。依赖模板及具体特化只作证据，隐式特殊成员不另造源码定义键；Q12/Q34 仅交叉引用。

- [x] <a id="q51-b01"></a>B01 · **M02-F091-M001** `CZOrderedRect::CZOrderedRect()` · 20–23，类内隐式 inline。[证据](../../reviews/m02-composition/q51-z-ordered-rect.md#q51-b01)
- [x] <a id="q51-b02"></a>B02 · **M02-F091-M002** `CZOrderedRect::CZOrderedRect(const MilRectF &r, int zIndex)` · 25–28，类内隐式 inline；基类分析器配置影响复制。[证据](../../reviews/m02-composition/q51-z-ordered-rect.md#q51-b02)
- [x] <a id="q51-s01"></a>S01 · F091:1–19,29–33 类/字段声明、包含与配置、模板本体/实例边界、排序负证据。[组账](../../reviews/m02-composition/q51-z-ordered-rect.md#q51-s01)
- [x] <a id="q51-reconciliation"></a>组末局部静态对账。[组账](../../reviews/m02-composition/q51-z-ordered-rect.md#q51-reconciliation)
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
