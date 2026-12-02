# M04/Q04 紧凑组账：RobustIntersections 数值支持

[组任务](checklist-001.md#L18) · [原队列](../../plans/m04-geometry/queue-001.md#L14) · [清册](../../inventory/m04-geometry/files-001.md#L18) · [权威汇总](class-progress.md) · [唯一入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)

## 类型布局与归属

F007 `BaseTypes.h`:1–102 全文核读，与 N 域队列、清册、任务匹配。`RobustIntersections` 是命名空间，不是类。:27–42 两枚举，`SIGNINDICATOR` 的负/零/正为 −1/0/1，`COMPARISON` 另有 `C_UNDEFINED=255`；未显式指定底层类型，不由源文本推断 ABI。:52/62/72/86 四别名全为 double，非四种整数布局。:53/63/73–74/87–88/100 五常量为数值支持，不计定义框。未见本地条件编译、模板、运算符重载、配对声明或可执行宏定义；Assert 为外部宏调用，实际展开另证。`geometry.h`:38 是聚合包含边，不增 owner。

## 比较值反转与范围运算

- [x] F007:M001 `inline COMPARISON RobustIntersections::OppositeComparison(COMPARISON c)` — :44–49；断言排除未定义值，取负并转回枚举，正常三值中负正互换、零不变；无释放配置下的无效值兜底合同。`LineSegmentIntersection.cpp`:471/507 在参数比较中消费，`scanner.cpp`:219/584/860/915 亦引用。
- [x] F007:M002 `inline bool RobustIntersections::IsValidInteger30(double v)` — :55–59；断言非 NaN，检查 floor 相等且在闭区间 ±2³⁰，分数与越界不通过。`scanner.cpp`:2349–2364 在舍入后用返回值拒绝点并传播 `WGXERR_BADNUMBER`，不只是断言。
- [x] F007:M003 `inline bool RobustIntersections::IsValidInteger31(double v)` — :65–69；同形检查，闭区间 ±2³¹；`LineSegmentIntersection.cpp`:99–100/374–376 与 `ExactArithmetic.cpp`:499 的命中处用作断言前提。
- [x] F007:M004 `inline bool RobustIntersections::IsValidInteger33(double v)` — :76–83；同形检查，闭区间 ±2³³；额外断言上限、前一整数及下限的 floor 一致性。`LineSegmentIntersection.cpp`:158–159 与 `ExactArithmetic.cpp`:756/1051 用作断言前提。
- [x] F007:M005 `inline bool RobustIntersections::IsValidInteger53(double v)` — :90–97；同形检查，闭区间 ±2⁵³，且断言上限及近邻；只审可表示的 double，不把已舍入到端点的原数学整数当作可检测。`ExactArithmetic.cpp`:631/1012 命中断言调用。

<a id="q04-closeout"></a>

## 使用方与组末待证

- **Q04-NE01（数值）**：`scanner.cpp`:3391 用 `LARGESTINTEGER26` 算比例，`LineSegmentIntersection.cpp`:73–74 用其限制四个操作数。候选 `SoftwareBooleanContours.cs`:15–34/118 先拒非有限顶点，再按 `67108863 / extent` 缩放并 `Math.Round`；:135–146 用射线和 winding，不把这个比较或舍入视作上述五函数的等价实现。后续追 M11 精度状态及 Q12/Q21 谓词，分别对比 NaN、无穷、负零、分数、闭区间双端和端点外可表示邻值，区分运行校验与断言。
- **Q04-NE02（支持/映射）**：实际配置下的枚举表示、Assert 行为、原/候选的拒绝点及输出状态还未验收；不由同名缺失推断缺实现。消费文件只作依赖证据，不重计。

F007 文本静态组末：5/5 自由函数，0 类；Confirmed 0 / NotImplemented 0。正式父框及三个子框不动，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。
