# M02-S2-Q05：F008 原生矩形合同静态补证

[方法与支持账](../../checklists/m02-composition/methods-q05.md#rectangle-contract-support) · [组门](../../checklists/m02-composition/checklist-001.md#q05) · [权威续接](../m01-av/index.md#stage2-evidence-blocker)

**范围。** owner：M02/C/Q05。源路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。只从 F008 的 `Push`、`Top` 消费点核 `CMilRectF::Intersect` 与 `sc_rcInfinite` 的直接声明/定义；不展开辅助函数、宏、其他几何消费者、坐标模板、C6 或 Q25，不重审方法。

| 文件:行 | 直接声明/定义与消费 |
| --- | --- |
| `common/shared/MILRect.h:1171,1043–1044,675–707`；`core/uce/clipstack.cpp:46–64` | `CMilRectF` 是 `TMilRect_<FLOAT, MilRectF, MilPointAndSizeF>` 的别名，经继承取得 `bool Intersect(const TMilRect &rc)`；签名与函数体同处模板定义。函数就地收紧四边：左/上调用 `SetIfGreater`，右/下调用 `SetIfLess`。结果为空时调用 `SetEmpty()` 规范化，最终返回 `!IsEmpty()`；F008 不以此布尔值分支，仍将交集后的局部矩形送入 `m_clipStack.Push`，所以空交集不等于空栈，也不因交集为空而跳过入栈尝试。 |
| `common/shared/MILRect.h:656–707` | 文本断言接收者边有序且对浮点不允许接收者含 NaN；对传入矩形断言没有反序边，注释允许传入 NaN（例如传入左边为 NaN 且二者非空时，左边不变）。此处仅记录函数体及其注释；不展开比较或判空辅助函数、不推定空矩形的坐标元组或实际断言配置。 |
| `common/shared/MILRect.h:1014–1026`；`common/shared/MILRect.cpp:22–26`；`core/uce/clipstack.cpp:112–125` | `TMilRect` 声明 `static const Rect_t sc_rcInfinite`，`CMilRectF` 的类外定义以 `LTRB_Parameters` 传入 `(-FLT_MAX, -FLT_MAX, FLT_MAX, FLT_MAX)`。这是有限极值哨兵，不是 IEEE 无穷，也不宣称覆盖所有极端坐标。仅当栈为空时，`Top` 将整个哨兵值赋给输出矩形；非空从成员取栈顶。空栈后首次 `Push` 经 `Top` 取此值作为交集左操作数，并不绕过交集直接复制入参。 |

**验收待证。** 未求值；不证明极端值/NaN 的实际目标行为、断言分支、双架构 ABI、调用者状态恢复或 C6 等价。[正式支持及映射](../../checklists/m02-composition/methods-q05.md#pending-evidence)仍为 `NeedsEvidence`。

**状态。** Q05 仍 15/15 静态 Reviewed、0 未审；外部支持不计入分母，定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。Q05、C 子域、M02 和全局正式门未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。未用终端、脚本或再委派，未改源码，未构建、测试、运行或处理 artifacts。
