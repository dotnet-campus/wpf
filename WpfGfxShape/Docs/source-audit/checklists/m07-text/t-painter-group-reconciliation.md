# M07 T-painter：定义、支持及仅声明边界

<a id="t-painter-reconciliation"></a>

[物理账](../../inventory/m07-text/files-001.md#L15) ↔ [原队列](../../plans/m07-text/queue-001.md#L16) ↔ [组页](checklist-001.md#t-painter-task) ↔ [已审签名及 T1/T2](methods-t-painter.md#cbaseglyphrunpainter)。不重审方法本体。

- **独立定义。** F001 `baseglyphpainter.cpp` 的四个类外定义（16–19、34–167、183–228、242–256）归 F001:M001–M004。F002 `baseglyphpainter.h:58–159` 的构造及八个内联定义（68–71、89–90、93–95、97–109、113–116）归 F002:M001–M009。F002:73,76–80,92,111 四条配对声明归 F001。无条件替代体、独立自由函数、额外显式定义或重复键；两条不配对声明不入分母。
- **本地支持。** F001:12 包含 `precomp.h`，F006 `glyph.h:27` 聚合 F002；F002:51–55 是前置声明（包括重复 realization），118–151 是矩阵/状态字段，158 为缩放面积临界量 45。F001:202 的行列式比较消费该常量，T1 已审；它不是新增方法、实际绘制比例或候选阈值验证。空间注释和 SAL 描述合同，不新建执行体；真实目标包含、SAL/SDK 及布局由 A 域留证。
- **声明与候选缺口。** 在 `src/Microsoft.DotNet.Wpf` 实查 `\bInitForPrecomp\b|CBaseGlyphRunPainter\s*::\s*operator\s+new|sc_uCriticalScaleDown|baseglyphpainter\.h`，前者只见 F002:81 与 129 注释，没有找到调用或定义；F002:65 私有 `void* __cdecl operator new(size_t)` 的限定定义未命中，头注释把这条声明用于限制堆构造，不据此证明所有派生构造或链接配置。候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `InitForPrecomp|sc_uCriticalScaleDown|CBaseGlyphRunPainter|DisableClearType|GlyphRunPainter`，只落托管 painter、使用点和 SW 采样注释，回链 T1/T2 的已读切片。不把 `using` 当原栈约束，不把托管 ClearType 标志当原阈值或预合成合同；不判缺实现。

本地 13 个显式定义及支持已覆盖，未展开定义/支持差集为零；有效配置若引入上述声明的定义/实际使用，再由 T-painter 核来源与签名。T1/T2、候选预合成与配置/链接、状态和 alpha 借用仍待证，正式门不变；定义/Reviewed 净增 0，未做运行。
