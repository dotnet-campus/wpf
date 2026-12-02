# M04/Q22：线形状与标记

[任务](checklist-002.md#L10) · [原队列](../../plans/m04-geometry/queue-001.md#L32) · [清册](../../inventory/m04-geometry/files-001.md#L48)

F037 `lineshape.h`:49–402 的四类整体受 `LINE_SHAPES_ENABLED` 控制。:36–47 的历史库说明不是实际配置或产物证据。以下按本地显式体或宏调用点计；声明、纯虚、meter 和数据字段不计。

## 线形状值与路径

- [x] L56 `CLineShape(REAL rInset, REAL rAnchor, bool fFill, bool fStroke, CPlainPen *pPen)` — 保存距离与填描标志；有笔时赋值复制几何，不保留笔指针，不等同 CPenGeometry 拷贝构造。
- [x] L81 `virtual ~CLineShape()` — 空体，路径和几何成员随对象析构。
- [x] L87 `HRESULT SetPath(const CShape &oShape)` — 交内嵌路径 Copy。
- [x] L94 `const CShape &GetPath() const` — 借用路径，不返回副本。
- [x] L100 `const bool IsStroked() const` — 读描边标志。
- [x] L105 `const bool IsFilled() const` — 读填充标志。
- [x] L110 `REAL GetAnchor() const` — 读锚距。
- [x] L115 `REAL GetInset() const` — 读内缩距。
- [x] L120 `bool OverridesThePen() const` — 读笔覆盖标志。
- [x] L125 `const CPenGeometry &GetPenGeometry() const` — 借用内部值。
- [x] L135 `HRESULT AddPolygon(const MilPoint2F *pPoints, int count)` — 委托路径添加多边形。
- [x] L142 `HRESULT AddEllipse(REAL centerX, REAL centerY, REAL radiusX, REAL radiusY, CR crParameters)` — 中心及半径重载透传。
- [x] L152 `HRESULT AddEllipse(REAL x, REAL y, REAL width, REAL height, OWH owhParameters)` — 外框重载透传。
- [x] L172 `CLineShape(const CLineShape *other)` — 私有指针形参空操作体，不是正常克隆入口。

## 标记职责

- [x] L263 `HRESULT CMarker::SetForStroke(const CWidener &other, CWideningSink *pSink)` — 委托自身 widener，传标记形状与 sink，并由调用写空笔状态。
- [x] L306 `void CMarker::operator=(CMarker &)` — 私有空体，不复制遍历状态。
- [x] L326 `CStartMarker(const CPen &pen, const CLineShape &shape, const CMILMatrix *pMatrix, CWideningSink &sink, double rTolerance)` — 参数转给 CMarker；不在本体定位裁剪点。
- [x] L352 `bool CStartMarker::ThisIsAnEndMarker() const` — 恒假。
- [x] L375 `CEndMarker(const CPen &pen, const CLineShape &shape, const CMILMatrix *pMatrix, CWideningSink &sink, double rTolerance)` — 同基类转发。
- [x] L397 `bool CEndMarker::ThisIsAnEndMarker() const` — 恒真。

## 堆宏：三调用点各六体

共用 `MemUtils.h`:221–227，不重复计模板；签名作用域分别为 `CLineShape` / `CStartMarker` / `CEndMarker`，计量参数取各自类型。

| 签名与正常职责 | CLineShape | CStartMarker | CEndMarker |
|---|---|---|---|
| `operator new(size_t)`：单体 ProcessHeap 分配 | [x] L85/01 | [x] L324/01 | [x] L373/01 |
| `operator new[](size_t)`：同堆数组分配 | [x] L85/02 | [x] L324/02 | [x] L373/02 |
| `operator delete(void *)`：同堆单体归还 | [x] L85/03 | [x] L324/03 | [x] L373/03 |
| `operator delete[](void *)`：同堆数组归还 | [x] L85/04 | [x] L324/04 | [x] L373/04 |
| `operator new(size_t, void *)`：返回 placement 地址 | [x] L85/05 | [x] L324/05 | [x] L373/05 |
| `operator delete(void *, void *)`：配对体交同堆释放 | [x] L85/06 | [x] L324/06 | [x] L373/06 |

<a id="q22-closeout"></a>

**Q22-NE01**：以 `(CLineShape|CMarker|CStartMarker|CEndMarker)::` 在原 WpfGfx 树有界搜索无命中；本地 `Clone`/`GetExtents`、CMarker 构造/定位/回调、首尾锚距与起端遍历等仅见声明，纯虚两项也不计。Q11 的标记构造及复制调用不是实现证据。候选 `NativeStrokeReader.cs`:36–39 在该入口不消费非空标记，不能外推所有入口。实际条件配置、定义可用性、边界与路径消费仍待证。

组末：**38 条本地条件定义，4 类文本审查完成**（20 显式＋18 宏体；20/2/8/8）。不代表上述声明已验收。正式门未勾，四格 NotRun，Stage3GlobalLocked。
