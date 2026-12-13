# C03-P08 三角形读数

Owner `M10-S2-C03` · [领取](c03-p07-frame-composition-metrics.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p08-next)。方法窗口 `core/control/dll/exports.cs:384–418`；字段 :42–44 不计方法。

- `C03:386` `int TrianglesPerFrame.get`：从 `_pFile` 转成的结构指针读当前字段并由 `UInt32` 转 `int`。
- `C03:398` `int TrianglesPerFrameMax.get`：读独立最大值字段并转换，不比较当前值。
- `C03:410` `int TrianglesPerFrameCumulative.get`：读独立累计字段并转换，不累加或清零。

三次读取不构成联合快照，本层未验证数值关系或范围。实际写入者、窗口与复位规则、溢出配置、共享布局和借用期仍 `NeedsEvidence`。

方法 +3／+3，C03 **32／32**，M10 **400／400**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P09：`exports.cs:420–454`，核填充像素当前、最大及累计三项只读访问器。
