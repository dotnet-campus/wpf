# M04/Q23：Population sink 合同

[任务](checklist-002.md#L14) · [队列](../../plans/m04-geometry/queue-001.md#L33) · [清册](../../inventory/m04-geometry/files-001.md#L49)

<a id="q23-closeout"></a>

F038 `PopulationSink.h`:1–70，全头一个抽象类，有两个本地定义与七条纯虚声明（`= NULL`），无本地条件体。纯虚声明不计 Reviewed。

- [x] F038:L37 `IPopulationSink()` — 空构造，不创建几何或取得点所有权。
- [x] F038:L41 `virtual ~IPopulationSink()` — 空虚析构；可经基类进入派生清理，但本体不释放外部缓冲。

**接口与生产者**：:45–55 接收首点、直线末点、三次曲线余三点；:57–66 传当前点 smooth、描边状态、闭合与填充规则。`FigureBase.cpp`:98–145 在有段时先 `StartFigure`，每段先设描边状态，再发点并设 smooth，最后传 `EndFigure(IsClosed())`；其本体不设置填充模式。矩阵处理和点存储寿命不从 F038 的签名外推；Q14 生产者、Q24 适配器、Q26 扫描实现均留原组。

**Q23-NE01**：候选 `NativeGeneratedPath.cs`:51–92/209–238 通过快照及枚举属性供应点和 gap/closed 信息，不是完整的逐段回调、填充状态与 HRESULT 合同证明。需按实际生产者追填充模式设置时点、正常闭合及消费方借用；正式配置和 ABI 待证。

组末 **2 条／1 抽象类**，七条声明不复计。正式门不勾，四格 NotRun，Stage3GlobalLocked。
