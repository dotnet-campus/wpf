# M04/Q20 紧凑组账：整数闭区间

[任务](checklist-001.md#L82) · [队列](../../plans/m04-geometry/queue-001.md#L30) · [清册](../../inventory/m04-geometry/files-001.md#L45) · [权威汇总](class-progress.md)

## B01 · `RobustIntersections::CIntegralInterval` 表示与顺序

F034 `IntervalArithmetic.h`:1–550，闭区间由两个 double 值表示整数端点。拷贝/赋值为编译器生成，不人为新增显式定义键。两个位掩码是常量宏；不计方法。

- [x] F034:L129 `CIntegralInterval()` — 初值 [0,0]。
- [x] F034:L133 `CIntegralInterval(double v)` — 初值 [v,v]，有效性有断言，非通用数值解析器。
- [x] F034:L140 `CIntegralInterval(double a, double b, double c, double d)` — 对精确输入形成 `a*d−b*c` 的包含区间；乘积绝对值超过 2^53 时先向外扩一浮点步，再交叉相减，结果端超阈值再各向外扩。
- [x] F034:L186 `SIGNINDICATOR GetSign() const` — 全负/全正才确认符号；区间含零返回 SI_ZERO，不等于精确值必为零。
- [x] F034:L208 `COMPARISON Compare(const CIntegralInterval &other) const` — 不相交时按区间位置给严格顺序；相同单点才给 Equal；其余重叠/接触为 Undefined。
- [x] F034:L426 `bool IsValid() const` — 两端均须正常类别或带符号零、等于 floor、低端不高于高端。
- [x] F034:L451 `bool Equals(const CIntegralInterval &other) const` — 两端分别相等，不等于 Compare 的单点相等合同。
- [x] F034:L473 `bool Intersects(const CIntegralInterval &other) const` — 闭区间包含端点接触。
- [x] F034:L495 `bool Contains(const CIntegralInterval &other) const` — 两侧都包住对方端点。
- [x] F034:L517 `bool Contains(double v) const` — 标量在闭端之间即入。
- [x] F034:L535 `bool IsZero() const` — 只判 [0,0]，不同于 GetSign 的含零。

## B02 · 运算与向外扩大

- [x] F034:L241 `CIntegralInterval &Add(const CIntegralInterval &other)` — 就地同侧相加，超整数精确阈值的两端分别向下/上扩大，返回自身。
- [x] F034:L274 `CIntegralInterval &Subtract(const CIntegralInterval &other)` — 就地交叉相减，再向外扩大；源码先写低端再读取对方低端，不外推自别名合同。
- [x] F034:L306 `CIntegralInterval &Multiply(const CIntegralInterval &other)` — 零单点直接归零；按双方全非负/全非正/跨零选择极值乘积，双方跨零比较四个乘积；超阈值端向外扩大，返回自身，不把就地更新当作不可变操作。
- [x] F034:L51 `inline double RobustIntersections::NextDouble(double x)` — 正常有限 double 的位序向较大邻值移动；负零特判到最小正次正规值。非有限输入不在本次合同。
- [x] F034:L80 `inline double RobustIntersections::PreviousDouble(double x)` — 移向较小邻值，正零特判到负次正规值；不推断 NaN/无穷语义。

## B03 · 消费边与组末

`LineSegmentIntersection.cpp`:805–832 构造四个行列式区间；两个分母符号都确定时按同/异号选择乘积比较的次序，若仍未定则走 Q12 `CZ192` 精确补判。从区间包含零不能推出真实交点退化；该谓词本体留 Q21。

**Q20-NE01**：候选 `SoftwareBooleanContours.cs`:25–34/118 与 :135–146 是双精度工作区及射线判断，不能以同为 double 推出外扩、含零/未定信号或精确回退一致。正常对照需覆盖接触、完全分离、双跨零、阈值处的可表示邻值及真实配置；不宣布等价。

<a id="q20-closeout"></a>

组末 **16 条 / 1 类**：14 类内体、2 自由助手；条件/掩码不重计。正式门未勾，四格 NotRun，Stage3GlobalLocked。
