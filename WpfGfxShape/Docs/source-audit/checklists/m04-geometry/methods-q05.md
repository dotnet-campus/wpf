# M04/Q05 紧凑组账：定点 Bézier 展平

[组任务](checklist-001.md#L22) · [原队列](../../plans/m04-geometry/queue-001.md#L15) · [清册](../../inventory/m04-geometry/files-001.md#L19) · [权威汇总](class-progress.md) · [唯一入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)

F008 `bezier.cpp`、F009 `bezier.h` 对账；原体分别在 :149–627、:72–167/335–363。F009:210–216、228–236、256–263 都配 F008 定义，不重复。F008:145–147 `_BEZIERCONTROLS` 是四 POINT 布局、无显式方法；F009:323–327 匿名 union 装两个展平器，也无独立方法。均为布局支持，不计完成类。F008:33–53 与 F009:275–289 的 GDI 条件只切换误差常量/宏，不能假定产物启用；32 位实测阈值源码使用 F008:69–86 的 HFD32 常量（不是把两个宏分支重计为定义）。

## `HfdBasis32` · 基表示、转换与递推（F009）

四 LONG 系数；候选 `SoftwareFillBezier.cs`:128–174 用同一个 long Basis 支持两条路线，以下对应是职责对照，不保证位宽和溢出合同等价。

- [x] F009:M001 `LONG HfdBasis32::lParentErrorDividedBy4()` :72–75 — 父误差四分之一，候选 `ParentQuarter`:141。
- [x] F009:M002 `LONG HfdBasis32::lError()` :77–80 — 系数绝对值最大值，对照 `Error`:140。
- [x] F009:M003 `INT HfdBasis32::fxValue() const` :82–85 — 加半单位并右移还原定点值，对照 `Value`:142。
- [x] F009:M004 `BOOL HfdBasis32::bInit(INT p1, INT p2, INT p3, INT p4)` :87–107 — 首次换基成 18.14；两个误差项达阈值即拒，候选 :29–35 将判定放调用处。
- [x] F009:M005 `VOID HfdBasis32::vLazyHalveStepSize(LONG cShift)` :109–113 — 以额外移位延迟误差项重缩放，对照 `LazyHalf`:143–147。
- [x] F009:M006 `VOID HfdBasis32::vSteadyState(LONG cShift)` :115–135 — 18.14 转 15.17；按移位差左右移误差项，对照 `Steady`:148–154。
- [x] F009:M007 `VOID HfdBasis32::vHalveStepSize()` :137–142 — 先合并并缩小误差项，再修正一步增量，对照 `Half`:155–160。
- [x] F009:M008 `VOID HfdBasis32::vDoubleStepSize()` :144–149 — 扩大步长并更新误差项，对照 `Double`:161–166。
- [x] F009:M009 `VOID HfdBasis32::vTakeStep()` :151–158 — 用旧误差项推进四系数，对照 `Step`:167–174。
- [x] F009:M010 `int HfdBasis32::ExactShiftRight(int num, int shift)` :160–167 — 断言往返一致后右移，候选 Half/LazyHalf 无对应断言，保留配置待证。

## `Bezier32` · 初始化、边界与输出（F008）

- [x] F008:M003 `BOOL Bezier32::bInit(const POINT* aptfxBez, const RECT* prcfxClip)` :189–262 ↔ F009:210–212 — 搬移四点至扩展包围盒局部坐标，位掩码/两轴误差拒则交分派回退；不可见时跳初始细分；进入稳态并预走一步。候选 :19–46 同样偏移、作掩码与误差选择，但不收 clip。
- [x] F008:M004 `INT Bezier32::cFlatten(POINT* pptfx, INT cptfx, BOOL* pbMore)` :264–324 ↔ F009:213–216 — 正容量为前置；先写当前点，再按误差半步或偶数余步放大，保存状态供下批；结束与满批分别出 `pbMore=false/true`。候选 :47–55/111–126 同类递推但一次装列表，不暴露恢复协议。

## `HfdBasis64` · 双层展平使用的基（F008）

四 LONGLONG、36.28 表示；八体均配 F009:228–236。

- [x] F008:M005 `void HfdBasis64::vParentError(LONGLONG* peq) const` :357–360 — 输出父误差全量，候选 :120/141 用四分之一对四分之一阈值。
- [x] F008:M006 `void HfdBasis64::vError(LONGLONG* peq) const` :362–365 — 两误差绝对值最大值，候选 :140。
- [x] F008:M007 `INT HfdBasis64::fxValue() const` :367–375 — 加半单位、移位后窄化；候选 :142 显式 checked 窄化。
- [x] F008:M008 `VOID HfdBasis64::vInit(INT p1, INT p2, INT p3, INT p4)` :377–402 — 扩宽后计算差分与六倍误差再转 36.28，候选 :132–138。
- [x] F008:M009 `VOID HfdBasis64::vUntransform(LONG* afx) const` :404–452 — 整数除 18 后恢复中间控制点，四点舍入写 0/2/4/6 交错槽，不改本体；候选 :175–181 直接返回由重建坐标初始化的新 Basis。
- [x] F008:M010 `VOID HfdBasis64::vHalveStepSize()` :454–463 — 将误差合并后右移、再修正 e1/e3，与候选 :155–160 对照。
- [x] F008:M011 `VOID HfdBasis64::vDoubleStepSize()` :465–474 — 扩步后同步 e1/e3/e2，与候选 :161–166 对照。
- [x] F008:M012 `VOID HfdBasis64::vTakeStep()` :476–483 — 推进 e0/e1、滚动两误差系数，与候选 :167–174 对照。

## `Bezier64` · 高低层转换与分批输出（F008）

- [x] F008:M013 `VOID Bezier64::vInit(const POINT* aptfx, const RECT* prcfxVis, LONGLONG eqError)` :485–520 ↔ F009:260–263 — 按值保存可选 clip，设置低层误差，先把两轴高层半分到硬阈值；候选 :59–69 使用固定低阈值，不保留 clip。
- [x] F008:M014 `INT Bezier64::cFlatten(POINT* pptfx, INT cptfx, BOOL* pbMore)` :522–627 ↔ F009:256–259 — 低层用完才把高层子曲线逆换基、舍入，按宽松控制点盒与 clip 决定是否跳初始细分；高低层各自推进，只有两层余步都零才宣布结束，满批可续。候选 :70–99/111–126 用同类两层过程及终止保护，无 clip/缓冲续传；需验临界处采样和顺序，不能据结构宣布等价。

## `CMILBezier` · 分派与消费者（F009）

- [x] F009:M011 `CMILBezier::CMILBezier(const POINT* aptfx, const RECT* prcfxClip)` :335–342 — 先试 32，失败以 `geqErrorLow` 转 64；候选 :11–32/57–63 一入口选择，先验证长度及范围，错误合同不同。
- [x] F009:M012 `INT CMILBezier::Flatten(POINT* pptfx, INT cptfx, BOOL* pbMore)` :350–363 — 仅转发，文档 :344–348 不承诺精确末控制点。原 `aarasterizer.cpp`:2053–2089 转 28.4、消费分批点且跨批保留边界点，未在该段见末控制点修补；候选 `SoftwareFillBezier.cs`:98–100 明确补末点，`NativeShapeReader.cs`:68–89 将列表并入 figure 后再传 clip 至覆盖创建。

## 边界共享支持（F008，不计类）

- [x] F008:M001 `inline VOID vBoundBox(const POINT* aptfx, RECT* prcfx)` :149–176 — 四控制点 min/max 后各向外 16 单位；候选 :19–28 只取左、上作偏移，未据此裁剪。
- [x] F008:M002 `BOOL bIntersect(const RECT* a, const RECT* b)` :179–187 — 双轴严格交叠，碰边不算；候选曲线入口无 clip，后续覆盖 clip 不能替代本体。

<a id="q05-closeout"></a>

## 组末与待证

- **Q05-NE01 表示/转换**：验收 32 位掩码与误差门限两侧、64 位高低层逆转换舍入、极大坐标、负半单位及退化直线；不能用 long 托管表示证明原 LONG 移位、断言或窄化合同。
- **Q05-NE02 输出边界**：对比不可见/碰边/可见 clip、容量 1 和刚满批、末点不同与 figure 闭合的有序采样及失败传播。原容量前置不是返回错误；候选列表与调用者错误转换须另证。
- **Q05-NE03 支持**：`geometry.h`:63、`Geometry.vcxproj`:63、`sources.inc`:21 为支持入口；GDI/Assert 实际宏展开、项目产物、ABI 与跨组 Q04/Q37 不在本次验收。

F008 14 + F009 12 = 26/26 独立定义，五类共 24 体，另 2 自由函数；Confirmed 0 / NotImplemented 0。正式组门未勾；四格 NotRun，Stage3GlobalLocked。
