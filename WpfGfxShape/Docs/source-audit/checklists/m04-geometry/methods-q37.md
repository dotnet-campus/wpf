# M04/Q37：几何数值与变换支持

[任务](checklist-002.md#L70) · [队列](../../plans/m04-geometry/queue-001.md#L47) · [类进度](class-progress.md)。F059 `utils.cpp`、F060 `utils.h`；下列行号为物理定义起点，签名省略 SAL。不计配对声明、隐式特别成员或传递包含。类内 friend 自由运算符按自由定义计。

<a id="q37-points"></a>

## B01 · 路径标记与双精度构造（5）
- [x] F060:L69 `inline BOOL IsStartType(BYTE type)` — 掩掉其他标记后比较 Start。
- [x] F060:L75 `inline BOOL IsClosedType(BYTE type)` — 独立检测闭合位；Q28 消费，不移归属。
- [x] F060:L92 `GpPointR()` — 空体，默认构造不初始化坐标。
- [x] F060:L96 `GpPointR(const MilPoint2F &point)` — 从单精度坐标扩宽。
- [x] F060:L110 `GpPointR(const GpPointR &point)` — 复制坐标。

## B02 · 构造与赋值（5）
- [x] F060:L115 `GpPointR(GpReal x, GpReal y)` — 直接初始化。
- [x] F060:L121 `GpPointR(const GpPointR &A, const GpPointR &B)` — 构造 B−A，不是 A−B。
- [x] F060:L126 `const GpPointR &operator=(const GpPointR &P)` — 复制并借用返回自身。
- [x] F060:L134 `const GpPointR &operator=(const MilPoint2F &P)` — 扩宽赋值，返回自身。
- [x] F060:L141 `void Set(MilPoint2F &P) const` — 窄化为 REAL，不在本体中拒绝非有限值。

## B03 · 仿射构造与缩放（5）
- [x] F059:L34 `GpPointR::GpPointR(const MilPoint2F &point, const CMILMatrix *pMatrix)` — 空矩阵直接复制，非空走浮点输入重载。
- [x] F059:L47 `GpPointR::GpPointR(const GpPointR &point, const CMILMatrix *pMatrix)` — 同样允许空矩阵，非空走双精度坐标重载。
- [x] F060:L150 `GpPointR operator*(GpReal k) const` — 返回缩放副本。
- [x] F060:L155 `VOID operator*=(const GpReal k)` — 原地缩放。
- [x] F060:L166 `GpReal operator*(const GpPointR &V) const` — 二维点积，不是逐分量乘积。

## B04 · 双精度加减（5）
- [x] F060:L172 `GpPointR operator+(const GpPointR &P) const` — 返回逐分量和。
- [x] F060:L177 `VOID operator+=(const GpPointR &V)` — 原地相加。
- [x] F060:L183 `GpPointR operator-(const GpPointR &P) const` — 返回自身减参数。
- [x] F060:L188 `VOID operator-=(const GpPointR &V)` — 原地相减。
- [x] F060:L195 `friend GpPointR operator-(const GpPointR &P)` — 双分量取负，自由运算符。

## B05 · 范数、除法与相等（5）
- [x] F059:L59 `GpReal GpPointR::Norm() const` — `HYPOT` 是平方和开根，不是防溢出的标准 hypot。
- [x] F059:L64 `GpPointR GpPointR::operator/(GpReal k) const` — 先取倒数，未保护零。
- [x] F059:L70 `VOID GpPointR::operator/=(GpReal k)` — 同式原地写回。
- [x] F060:L201 `bool operator==(const GpPointR &P) const` — 两轴精确相等，NaN 不等。
- [x] F060:L207 `bool operator!=(const GpPointR &P) const` — 任一轴不等即可。

## B06 · 双精度判据与诊断（5）
- [x] F060:L214 `GpReal ApproxNorm() const` — 取两轴绝对值的最大值。
- [x] F060:L220 `void TurnRight()` — 写回 `(-Y,X)`，转向名依坐标手性。
- [x] F060:L235 `void AssertEqualOrNaN(const GpPointR &other) const` — 按轴容许双方 NaN；有效断言条件归配置证据。
- [x] F059:L80 `bool GpPointR::DbgIsOfLength(GpReal r, GpReal rTolerance) const` — DBG，比较平方长度；否定大于判据容许 NaN。
- [x] F060:L246 `inline GpReal Determinant(const GpPointR &a, const GpPointR &b)` — 有符号叉积，Q36 消费。

## B07 · 单精度构造与缩放（5）
- [x] F060:L272 `CMilPoint2F()` — 断言与基结构等尺寸，无坐标初始化，不是 ABI 验证。
- [x] F060:L280 `CMilPoint2F(FLOAT x, FLOAT y)` — 设置基结构坐标。
- [x] F060:L286 `CMilPoint2F(const MilPoint2F &pt)` — 复制基结构坐标。
- [x] F060:L292 `CMilPoint2F(const GpPointR &pt)` — 直接窄化，无显式有限检查。
- [x] F060:L301 `CMilPoint2F operator*(FLOAT k) const` — 单精度缩放副本。

## B08 · 单精度加减与点积（5）
- [x] F060:L306 `VOID operator*=(const FLOAT k)` — 原地缩放。
- [x] F060:L313 `FLOAT operator*(const MilPoint2F &V) const` — 单精度点积。
- [x] F060:L319 `CMilPoint2F operator+(const MilPoint2F &P) const` — 返回和。
- [x] F060:L324 `VOID operator+=(const MilPoint2F &V)` — 原地相加。
- [x] F060:L330 `CMilPoint2F operator-(const MilPoint2F &P) const` — 返回差。

## B09 · 单精度方向与单位化（5）
- [x] F060:L335 `VOID operator-=(const MilPoint2F &V)` — 原地相减。
- [x] F060:L342 `friend CMilPoint2F operator-(const MilPoint2F &P)` — 坐标取负，自由运算符。
- [x] F060:L348 `float Norm() const` — 平方和开根后以 FLOAT 返回。
- [x] F060:L354 `void TurnRight()` — 原地旋转为 `(-Y,X)`。
- [x] F059:L1048 `HRESULT CMilPoint2F::Unitize()` — 长度至少 FUZZ 才写回并成功；低于阈值或 NaN 返回 E_FAIL，不改分量。

## B10 · 单精度自由判据（4）
- [x] F060:L364 `inline FLOAT Determinant(const MilPoint2F &a, const MilPoint2F &b)` — 单精度有符号叉积；与 L246 是不同重载。
- [x] F060:L369 `inline BOOL MilPoint2LsEqual(const MilPoint2F &p1, const MilPoint2F &p2)` — 精确比较两轴，保留源码拼写。
- [x] F060:L377 `inline BOOL EqualOrNaNs(float a, float b)` — 相等或双方 NaN。
- [x] F060:L383 `inline BOOL MilPoint2LsEqualOrNaNs(const MilPoint2F &p1, const MilPoint2F &p2)` — 两轴分别套上述判据。

<a id="q37-transforms"></a>

## B11 · 单点变换（4）
- [x] F059:L89 `VOID TransformPoint(const CMILMatrix &mat, const MilPoint2F &ptF, GpPointR &ptR)` — 仿射行向量约定，单精度输入与双精度输出不共享同一类型。
- [x] F059:L103 `VOID TransformPoint(const CMILMatrix &mat, const MilPoint2D &pt, MilPoint2D &ptOut)` — 暂存结果 X，支持同对象输入/输出。
- [x] F059:L118 `VOID TransformPoint(const CMILMatrix &mat, const GpPointR &pt, GpPointR &ptOut)` — 同样在计算 Y 前保留源 X。
- [x] F059:L130 `VOID TransformPoint(const CBaseMatrix &mat, MilPoint2F &pt)` — 原地，缓存旧 X，旧 Y 在第二次赋值前仍可用。

## B12 · 点数组与缩放界（3）
- [x] F059:L143 `VOID TransformPoints(const CMILMatrix &mat, int count, const MilPoint2F *pptF, GpPointR *pptR)` — 逐项变换到独立输出，无跨数组重叠保证。
- [x] F059:L163 `VOID TransformPoints(const CMILMatrix &mat, int count, MilPoint2F *pptF)` — 原地逐项，count≤0 不进入循环；分配及长度由调用方保证。
- [x] F059:L203 `REAL GetSqScaleBound(const CMILMatrix &mat)` — 不读平移；实现按 `if (r > s) r = s` 对有限平方和返回两倍较小者，不按注释改写为较大者。

<a id="q37-arc"></a>

## B13 · 控制点距离（独占）
- [x] F059:L305 `GpReal GetBezierDistance(GpReal rDot, GpReal rRadius)` — 负半角项、非正分母平方及微小分子回退到零；头声明缺省半径 1，只计实现。

## B14 · 弧角分片（独占）
- [x] F059:L371 `void GetArcAngle(const CMilPoint2F &ptStart, const CMilPoint2F &ptEnd, BOOL fLargeArc, BOOL fSweepUp, FLOAT &rCosArcAngle, FLOAT &rSinArcAngle, int &cPieces)` — 由点积与大小标志选 1–4 片；单片直接保留点积/叉积，多片按 sweep 调整有符号角后均分。

## B15 · 半径早退（1）
- [x] F059:L468 `bool AcceptRadius(FLOAT rHalfChord2, FLOAT rFuzz2, FLOAT &rRadius)` — 否定小于等于判断保留 NaN，接受后才取负半径绝对值；只改形参所指局部半径。

## B16 · 椭圆弧转三次（独占）
- [x] F059:L521 `void ArcToBezier(FLOAT xStart, FLOAT yStart, FLOAT xRadius, FLOAT yRadius, FLOAT rRotation, BOOL fLargeArc, BOOL fSweepUp, FLOAT xEnd, FLOAT yEnd, MilPoint2F *pPt, int &cPieces)` — 极短弦为 −1，半径拒绝为 0，二者均不写点；正片数每片写两控制点和末点，至多 12 点，末片直接保留指定末点。单位圆映射、补偿过短半径、选择圆心和旋转方向均保留。候选见组末，不将 ABI 包装的零片写一点归入本体。

<a id="q37-bounds"></a>

## B17 · 边界状态（5）
- [x] F060:L457 `CBounds()` — 用正负 DBL_MAX 哨兵初始化两轴，清 NaN 标记。
- [x] F060:L464 `~CBounds()` — 空体，无本地资源释放。
- [x] F060:L470 `BOOL NotUpdated() const` — 两轴都反向才返回真；与已遇 NaN 是独立状态。
- [x] F060:L519 `void UpdateNaN(GpReal x)` — 黏性记录标量 NaN，不改变极值。
- [x] F060:L524 `void UpdateNaN(GpPointR pt)` — 任一坐标 NaN 即黏性置位。

## B18 · 点累加与矩形取出（2）
- [x] F059:L743 `void CBounds::UpdateWithPoint(const GpPointR &pt)` — 两轴分别比较最小/最大值，再记录 NaN；一轴非数不阻碍另一轴更新。
- [x] F059:L709 `HRESULT CBounds::SetRect(CMilRectF &rect)` — NaN 优先输出四个 FLOAT_QNAN，否则按有序极值窄化或返回空矩形；本体 HRESULT 为 S_OK，不以失败码表示 NaN。

## B19 · 三次边界（独占）
- [x] F059:L768 `void CBounds::UpdateWithBezier(const GpPointR &pt0, const GpPointR &pt1, const GpPointR &pt2, const GpPointR &pt3)` — 先累加末点、标记控制点 NaN，再按各轴导数零点求值更新极值；不重新累加首点，消费者负责起点。

## B20 · 弧边界（独占）
- [x] F059:L833 `void CBounds::UpdateWithArc(FLOAT xStart, FLOAT yStart, FLOAT xRadius, FLOAT yRadius, FLOAT rRotation, BOOL fLargeArc, BOOL fSweepUp, FLOAT xEnd, FLOAT yEnd)` — 13 点栈缓冲包含起点；−1 不进入循环、0 只累加末点、正片数逐段交三次边界累加。

## B21 · 二次特解（独占）
- [x] F059:L902 `int CBounds::SolveSpecialQuadratic(GpReal a, GpReal b, GpReal c, GpReal *r)` — 仅判别式严格正才求根，只返回正根，最多两项；追踪判别式和候选根 NaN，不承诺重根或通用稳定性。

## B22 · 导数零点（独占）
- [x] F059:L946 `int CBounds::GetDerivativeZeros(GpReal a, GpReal b, GpReal c, GpReal d, GpReal *r)` — 控制值在端值之间时不求，近端点退化也跳过；按首尾系数模选择参数替换，正根回映到参数域。

## B23 · 三次求值（1）
- [x] F059:L1029 `GpReal CBounds::GetBezierPolynomValue(GpReal a, GpReal b, GpReal c, GpReal d, GpReal t)` — 直接计算 Bernstein 基加权和，参数区间只断言，不夹取。

<a id="q37-roots"></a>

## B24 · 求根对象构析（4）
- [x] F060:L554 `CRealFunction()` — 空体，无数据初始化。
- [x] F060:L558 `virtual ~CRealFunction()` — 空体，析构多态。
- [x] F060:L606 `CIncreasingFunction()` — 空体，依基类构造。
- [x] F060:L610 `virtual ~CIncreasingFunction()` — 空体，依基类析构。

## B25 · 一般 Newton（独占）
- [x] F059:L1092 `bool CRealFunction::SolveNewtonRaphson(double from, double to, double seed, double delta, double epsilon, double &root) const` — 从 seed 开始，最多 99 次求值；导数过小、步长过小或同侧再次夹取可结束，但成功只以最后已算残差严格小于 epsilon 判定。夹取标志不复位；失败仍可能改写 root，不能当已验证根。

## B26 · 单调 Newton（独占）
- [x] F059:L1197 `bool CIncreasingFunction::SolveNewtonRaphson(double from, double to, double seed, double delta, double epsilon, double &root) const` — DBG 检查端点符号和导数；按函数值更新括区，导数过小则取中点。Newton 候选越界检测实际用原 from/to，不是当前括区；步宽/次数限制不等于成功，仍需残差达标。

<a id="q37-closeout"></a>

## B27 · 支持与局部对账（不增定义）

- F059:L24–26 定义 NaN 位模式与浮点值，F060:L22–23 为 extern 配对；`CBounds::SetRect` 消费该值。F060:L25–67 是 `GpReal` 别名及数值常量，L85 `HYPOT` 为表达式宏，均不是方法。F060:L562–567 的纯虚 `void GetValueAndDerivative(double t, double &f, double &df) const = 0` 仅登记合同；Q01 派生/消费，不迁 owner。
- F059:L22 含 PCH，F060 由 `geometry.h`:37（Q17）引入；`Geometry.vcxproj`:55（Q18）及 `sources.inc`:13（Q33）均列 `utils.cpp`，不重复计方法。F059:L77–87 的 DBG 定义配对 F060:L228–233；L1219–1231 是已有求根体内 DBG 分支。F059:L994–1019 的 prefast 指令是分析支持；实际 DBG、断言、TOREAL、ABI 和编译产物待证。
- **Q37-NE01（数值/变换）**：M11 只作矩阵合同依赖；待补实际变换消费者、行列约定、窄化及原地别名证据。`GetSqScaleBound` 的两倍较小轴平方和并非一般上界（例如轴缩放 1、3 时结果 2，小于 9）；追实际调用和保守性要求，不据注释改写代码或确认影响。
- **Q37-NE02（弧与包围盒）**：原 Q13/Q28 构造及 Q35 边界消费保留各自 owner。候选 `Abi/GeometryExports.cs`:10–28 → `Core/SoftwareArcConverter.cs`:5–75 为弧转换定位，不代表 CBounds 等价；候选拒绝非有限输入、原半径判据保留 NaN，点/线退化的包装写点与原本体亦分别处理。待核 NaN 矩形、0/−1 片和曲线极值的实际消费者与可观察结果。
- **Q37-NE03（求根）**：原 `AnimationPath.cpp`:690、776–788 有调用；在候选 Core/Abi 按 `SolveNewtonRaphson` 搜索未定位同名体，不推定 NotImplemented。待追动画消费者，核夹取、停机、失败时 root 与调用方回退。

B01–B16 已回读 **60 条／2 类**；B17–B26 净增 **18 条／3 类**。最终 **F059 27＋F060 51＝78 个物理定义**，其中 58 个类成员（26＋14＋12＋3＋3）、20 个自由定义（含 2 个类内 friend）。文本 Reviewed；支持及映射 NeedsEvidence。四格 NotRun，Stage3GlobalLocked，正式门不勾。
