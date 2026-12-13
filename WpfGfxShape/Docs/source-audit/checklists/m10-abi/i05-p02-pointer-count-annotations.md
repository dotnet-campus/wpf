# I05-P02 指针计数与后续活动注解

Owner `M10-S2-I05` · [领取](i05-p01-string-readonly-annotations.md#next) · [原账](checklist-003.md#i05-task) · [权威账](index.md#i05-local) · [动态](../../reviews/m01-av/index.md#m10-i05-p02-next)。原 `WpfGfx/include/spec_string.h:107–354` 全窗，沿 P01 的活动分析分支，按 `pcount` 同族合批；无本体定义。

- `:107–168` 文档区分外层指针数量与内层元素／字节长度；外层 optional 与解引用对象 optional 是两个层级。helper 分别建立输入及输入输出的指针数组约束，不分开计方法。
- `:171–266` 输入指针数组可指向输入、输出或 inout 缓冲；elem 与 byte 路径用不同 readable/writable 宏，`part` 带有效长度，`full` 以容量作长度。单项族把内层计数化为 1；可空别名标记外层或解引用处，并非所有预期组合都在文本定义。
- `:268–340` 输出指针数组区分仅分配的目标与已初始化内容；外层 `plength` 与内层 `elength/blength` 分账，单项别名为 1。不能仅按名字认定单位：如 `:320` 的 `__out_pcount_part_bcount` 在外层长度处写 `__byte_readableTo(plength)`，`:338–339` 带 `_ecount` 的二级输出族也写 byte 宏；保留实际展开待证，不当成运行错误。
- `:342–354` 活动分支内仍有两个空 inout 宏（`__inout_pcount_in_ecount`／`__inout_pcount_in`）；`__inout_pcount_in_bcount` 则声明调用前后可读。空宏不能作为约束已生效的证据。

支持 +1、方法 +0／+0。有效 SAL 分支、计数单位的分析器语义、消费者及空宏影响继续 `NeedsEvidence`，后续核基础宏和实际声明。I05 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I05-P03：核 `spec_string.h:355` 至 EOF 的 fallback 替代声明与活动族差集，保留条件、签名和遗漏边界。
