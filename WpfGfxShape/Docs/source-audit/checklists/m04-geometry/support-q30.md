# M04/Q30：图形构建接口

[任务](checklist-002.md#L42) · [原队列](../../plans/m04-geometry/queue-001.md#L40)

<a id="q30-closeout"></a>

F049 `ShapeBuilder.h`:1–57 全文核对：`IFigureBuilder`:25–52 有六条纯虚声明，`IShapeBuilder`:55 是 CShape 的别名，不是第二个接口体；无本地方法定义或宏实例。六条声明按职责分列：`StartAt`:28–29 起点、`LineTo`:31–35 末点与默认 false 的 smooth、`BezierTo`:37–45 两控制点加末点与 smooth、`SetStrokeState`:47、`Close`:49、`SetFillable`:51。签名本身不证明状态生效时点、所有权或失败时清理。

**接合证据**：Q24 `PopulationSinkAdapter.h`:66–119/138–195 通过 CShape 的 `AddNewFigure` 获得 builder，起点立即发出，线/曲线缓存到下一段或 EndFigure 冲刷；描边状态在成功提交旧段后更新，填充规则另转发给 shape，非本图形的 SetFillable。Q28 `shape.cpp`:147–186/196–208 的创建与接口返回、Q13 的具体 figure 体都留原组。

**Q30-NE01**：候选 `NativeGeneratedPath.cs`:42–92/113–135 是阶段性快照及集中释放，不证明原可变 builder、属性时序、借用或 ABI 等价。保留实际调用链及产物待证。文本组末零本地定义、六声明，类与 Reviewed 不增。正式门未勾，四格 NotRun，Stage3GlobalLocked。
