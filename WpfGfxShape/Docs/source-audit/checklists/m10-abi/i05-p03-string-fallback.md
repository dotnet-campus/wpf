# I05-P03 非分析分支注解差集

Owner `M10-S2-I05` · [领取](i05-p02-pointer-count-annotations.md#next) · [原账](checklist-003.md#i05-task) · [权威账](index.md#i05-local) · [动态](../../reviews/m01-av/index.md#m10-i05-p03-next)。原 `WpfGfx/include/spec_string.h:355–465` 全窗。`:355` 为 P01 主条件的 `#else`，`:462` 结束，余为空行。

- `:358–381` 是 in/out 可空变体与只读结果族；单项别名无参数，计数变体保留相应单参数，替换文本均为空。
- `:382–424` 是输入 `pcount` 族；`:425–460` 是输出、二级输出和 inout 族。保留外层、内层及部分长度的宏参数形状，不产生检查或函数。活跃分支专用 helper `__inner_pre_only_writableTo`、`__inner_in_pcount`、`__inner_in_pcount_opt`、`__inner_inout_pcount` 不在该表；P02 两个活动空宏在 fallback 也为空，活动 byte 变体则在 fallback 不再发出约束。
- 与 P01/P02 三窗合看，文件只含注释、条件和宏声明，文本中无显式源方法。结转一份支持，不为替代分支重复造方法或生成产物；不把宏为空当作消费者安全或生产配置的证明。

支持 +1，方法 +0／+0；SDK 基础宏、消费者配置和真实分析效果仍 `NeedsEvidence`，需追预处理输入与使用位置，但本次不执行。I05 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I06-P01：从 `WpfGfx/include/std.h` 核标准头聚合、条件宏和直接消费者，按有界窗口只读，不重计 I05 或 SDK 实现。
