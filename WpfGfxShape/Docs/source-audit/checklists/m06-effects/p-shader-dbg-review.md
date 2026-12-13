# M06 P-shader：DBG 诊断整责

<a id="p-shader-dbg"></a>

[原组](checklist-004.md#p-shader-task) · [对象整责](p-shader-lifetime-review.md#p-shader-lifetime) · [平台适配](l-platform-review.md#l-platform-review)。

- **F124:M001** `void OutputBreakpointTrace(const void* pCode)`（68–94，外层 `#if DBG` 为 67–95）。将指针值格式化到本地宽字符数组：换行、`JIT:` 前缀及八位小写十六进制，最后换行和空字符；只显示低 32 位，不是全宽指针展示。不解引用、不持有传入对象，也不设置断点。输出交 `JIT_TRACE`，平台跟踪实现不重复计数。
- **本地宏支持。** F124:20 `HEX(x)` 转一位十六进制字符；22–26 `JIT_TRACE(msg)` 在 `DBG` 真分支委托 `WarpPlatform::TraceMessage`，假分支为空，不求值实参。F124:2394–2400 在相同条件下调用该诊断，2380 段后的正常发布及清理由 `Compile` 本身负责。其余诊断调用走同一宏；不把调用点计作定义，也不等同 `DEBUG` 或推断实际 Release 配置的 `DBG` 值。
- **结转界限。** 本地显式定义 1/1，宏不增方法分母；有效宏、产物及实际诊断输出待证。P-shader 本地累计 11/17、差 6 个定义。C3、正式门及运行格均不变。
