# M04/Q14 紧凑组账：CFigureBase

[任务](checklist-001.md#L58) · [原队列](../../plans/m04-geometry/queue-001.md#L24) · [清册](../../inventory/m04-geometry/files-001.md#L36) · [权威汇总](class-progress.md)

<a id="q14-closeout"></a>

## B01 · 借用接口、遍历与消费

F025 `FigureBase.cpp`:1–278、F026 `FigureBase.h`:1–80 的定义范围：F026 两个显式体及堆宏；F025 四个显式体，含 DBG。Q13 的 `CFigure`、Q15 的任务、Q31 的 shape 消费按原 owner 计，不移入本组。

- [x] F026:L34 `CFigureBase(const IFigureData &data)` — 保存 const 引用，不复制数据；调用方必须让数据活过消费。Q13 `CFigure` 构造绑定内嵌成员，而 `shapebase.cpp`:60–67 的临时包装借用 shape 中的 figure。
- [x] F026:L39 `virtual ~CFigureBase()` — 空体，不释放借用图形。
- [x] F025:L37 `HRESULT UpdateBounds(CBounds &bounds, const CMILMatrix *pMatrix) const` ↔ F026:57–62 — 空形状不更新；无变换且轴对齐时用两对角，其他输入以首点和可选矩阵构造 CBoundsTask 并前向遍历，写入共享 bounds。任务实现归 Q15。
- [x] F025:L86 `HRESULT Populate(IPopulationSink *scanner, const CMILMatrix *pMatrix) const` ↔ F026:64–67 — 无段不发起点；正常先变换起点再 StartFigure。每段先按 gap 设置 stroke 状态，按直线端点或三点曲线变换并发给 sink，随后写 smooth，最终传原 Closed 给 EndFigure。由 `SetToNextSegment` 推进，不消费每段的 stop 返回。
- [x] F025:L159 `HRESULT AddToGpPath(DynArray<MilPoint2F> &rgPoints, DynArray<BYTE> &rgTypes, bool fSkipGaps) const` ↔ F026:43–50 — 无段忽略；追加首点及 Start 类型，直线一项/曲线三项。跳过 gaps 时保存最后 gap 端点，遇下个实段用它重开子路径；末段为被跳过的 gap 时不设闭合位。原 `shapebase.cpp`:43–67 在外层填充路径过滤 NoFill，在描边路径选择跳过 gaps，并非本方法自行判定填充。
- [x] F025:L254 `void Dump() const` ↔ F026:70–72 — `#ifdef DBG` 仅调试；非空打印首点，有段时调用 `CFigureDumper` 遍历，不生成几何输出；实际 DBG 配置待证。

F026:31 本调用点据 `MemUtils.h`:221–227 计六体：

- [x] F026:L31/01 `operator new(size_t)` — 单体 ProcessHeap 分配。
- [x] F026:L31/02 `operator new[](size_t)` — 同堆数组分配。
- [x] F026:L31/03 `operator delete(void *)` — 单体归还同堆。
- [x] F026:L31/04 `operator delete[](void *)` — 数组归还同堆。
- [x] F026:L31/05 `operator new(size_t, void *)` — 直接返回 placement 地址。
- [x] F026:L31/06 `operator delete(void *, void *)` — 配对释放体归还同堆。

**Q14-NE01**：F026:52–55 `Transform(const CMILMatrix &)` 在本组无体；限原 WpfGfx 树按 `CFigureBase::Transform` 文本查无命中，不计入也不标缺实现，更不是 Q13 的 `CFigureData::Transform`。同次 `MtDefine(CFigureBase` 查无命中；F026:25 `MtExtern` 与实际项目/堆计量归属仍待证。`Geometry.vcxproj`:57 / `sources.inc`:15 列 cpp，`geometry.h`:54 聚合头；只证明文本输入。

**Q14-NE02**：候选 `NativeGeneratedPath.cs`:51–92/209–238 是持有点/类型/控制数据的 ABI 快照，并分别暴露 gap、smooth、closed 和段游标；不能据此证明 `Populate` 的回调顺序、可选变换、legacy 类型字节与 gap 重启、轴对齐快捷 bounds 均等价。对照正常的单点、混合段、末尾 gap、矩形与非轴对齐输入，沿 Q15/Q31 找实际消费者。

组末文本 **12 条 / 1 类**（6 显式＋6 宏体），无体声明与调用不复计。正式门不勾；四格 NotRun，Stage3GlobalLocked。
