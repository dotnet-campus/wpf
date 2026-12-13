# I05-P01 字符串注解条件与只读结果族

Owner `M10-S2-I05` · [领取](i04-p01-internal-guids.md#next) · [物理账](../../inventory/m10-abi/files-002.md#L30) · [原账](checklist-003.md#i05-task) · [权威账](index.md#i05-local) · [动态](../../reviews/m01-av/index.md#m10-i05-p01-next)。原 `WpfGfx/include/spec_string.h:1–106`，另取 `:355,358–360,462` 的分支边界及前三个空宏文字命中；不宣称已核整个头文件。

- `:13–19` `#pragma once`；主分析分支要求非 `__midl`、定义 `_PREFAST_` 且 `_MSC_VER >= 1000`。两个 in/out 变体在基础注解上分别把解引用可空条件置于 pre 或 post；fallback 已定位同名空宏，生产宏取值待证。
- `:23–96` 只读结果的 `returnro`、`outro` 和 `deref_outro` 按元素、字节或不可表达计数构造注解；可空变体另加条件，单项别名等价于 `_ecount(1)`。`:56` 辅助宏正文中 `__pre` 被注释；注释明确分析器的只读表述有局限，不能替代生命周期契约或 C++ const 检查。此窗只有宏/注释，无显式方法。
- 直接包含 `wgx_render.h:22`；`core/resources/renderdata.h:88–94` 与 `core/hw/HwBitmapColorSource.h:396` 是 in/out 变体文字消费者，未审其函数体，不结转其他 owner。

仅独立支持 +1，方法 +0／+0；条件有效性、SDK SAL 基础宏、分析器展开及消费者的实际空值/所有权仍 `NeedsEvidence`。I05 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I05-P02：从 `spec_string.h:107` 核指针计数与其后活动注解族，保留 fallback 对照为后窗，不拿首窗代替全文。
