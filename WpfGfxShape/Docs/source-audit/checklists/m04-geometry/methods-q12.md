# M04/Q12 紧凑组账：精确算术

[任务](checklist-001.md#L50) · [原队列](../../plans/m04-geometry/queue-001.md#L22) · [清册](../../inventory/m04-geometry/files-001.md#L32) · [权威汇总](class-progress.md)

<a id="q12-zbase"></a>

## B01 · `RobustIntersections::CZBase` 数值表示

F022 `ExactArithmetic.h`:45–144 的基类持有固定槽数、独立符号及借用的数字数组指针。F021 `ExactArithmetic.cpp`:990–994 配 F022:107，不重计声明；F022:129–131 是三个私有无体声明，不计定义。派生类接入各自数组的调用点为 F021:517/636/761，留对应类，不作为基类定义。以下签名均限定 `RobustIntersections::CZBase`。

- [x] F022:L50 `CZBase(const UINT nSize)` — 保存固定 3/5/7 槽合同，符号零、指针空；不在基类分配数字数组。
- [x] F022:L59 `SIGNINDICATOR GetSign() const` — 直接读独立符号，不遍历数字。
- [x] F022:L65 `void Negate()` — 只替换符号，零保持零，数字不动。
- [x] F022:L75 `const UINT GetSize() const` — 读固定槽数，不是有效数字数。
- [x] F022:L81 `void SetSign(SIGNINDICATOR sign)` — 单独写符号，不归一化数字。
- [x] F022:L87 `SIGNINDICATOR GetOppositeSign() const` — 数值取负再转回 Q04 枚举。
- [x] F022:L93 `void SetDigitsPointer(UINT *puDigits)` — 接入非空借用地址，不复制、不接管释放。
- [x] F022:L100 `const UINT *GetDigits() const` — 返回同一借用地址的只读视图。
- [x] F022:L110 `void SetToZero()` — 符号置零并清整个固定数组，先有已接入存储的前提。
- [x] F022:L118 `void ReplaceDigitsButKeepSign(const UINT *puDigits, UINT count)` — 覆写前 `count` 槽，保留剩余槽及符号。
- [x] F021:L990 `UINT GetDigitCount() const` — 由 `EaNumDigits` 从高槽跳过零，零值也报至少一槽（F021:55–70）。共享助手本批只引用、未计数。

**Q12-NE01**：候选 `SoftwareBooleanContours.cs`:25–34/118 用 bounds 相对坐标、double 和 `Math.Round` 为拓扑建立工作区；不能把这种舍入对照视为固定多字精确中间表示或符号/存储寿命等价。后续按原 Q12 精确运算追派生数字和共享助手，再核 Q21 具体谓词的消费。B01 新增 1 类、11 条；Q12 未到组末，完整分母未知。正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="q12-signed-arithmetic"></a>

## B02 · 三种定宽有符号整数

以下皆为 F021 定义，F022:161–309 配对声明。各类三个私有无体声明、基类及共享 Ea 助手不重计；低位在前，不把物理槽数当成乘法输入允许位宽。

### `RobustIntersections::CZ64`

- [x] F021:L495 `CZ64(Integer31 value)` :495–518 — 清三槽，按正/负/零设独立符号，绝对值放低槽，基类借用内嵌数组。
- [x] F021:L532 `COMPARISON Compare(const CZ64 &other) const` :532–558 — 先比符号，同正顺序比幅值、同负逆序、双零相等；语义为 `*this ? other`，不是头注释的右操作数表述。
- [x] F021:L575 `CZ64 &Multiply(const CZ64 &other)` :575–592 — 每边仅一有效槽；临时两槽计算，再替换低槽并相乘符号，返回自身。
- [x] F021:L604 `void Dump() const` :604–613 — DBG 受开关控制，读符号及三槽，不改值。

### `RobustIntersections::CZ128`

- [x] F021:L627 `CZ128(Integer53 value)` :627–637 — 清五槽，分解输入后接入内嵌数组。
- [x] F021:L1007 `void SetSignAndFirstTwoDigits(Integer53 v)` :1007–1033 — 保存符号及绝对幅值的低/高字，余槽不改。
- [x] F021:L651 `COMPARISON Compare(const CZ128 &other) const` :651–679 — 符号优先，同正顺序、同负逆序比幅值，同零相等。
- [x] F021:L696 `CZ128 &Multiply(const CZ128 &other)` :696–717 — 各输入一到两槽，四槽临时值；写回两输入槽数之和的前缀，再乘符号，返回自身。
- [x] F021:L729 `void Dump() const` :729–738 — DBG 读五槽与符号，不改值。

### `RobustIntersections::CZ192`

- [x] F021:L752 `CZ192(Integer33 value)` :752–762 — 清七槽，设置符号及低两槽，接入内嵌数组。
- [x] F021:L1046 `void SetSignAndFirstTwoDigits(Integer33 v)` :1046–1072 — 正负以绝对幅值拆低/高字，零两字归零，只更新符号及低两槽。
- [x] F021:L776 `COMPARISON Compare(const CZ192 &other) const` :776–800 — 符号优先，同负反向比幅值，同零相等。
- [x] F021:L817 `CZ192 &Add(const CZ192 &other)` :817–881 — 同号按大幅值预留进位槽相加；异号等幅清零，否则大幅减小幅并保留大幅一方符号。
- [x] F021:L898 `CZ192 &Subtract(const CZ192 &other)` :898–914 — 自减直接清零；非别名时暂改对方符号，调用 Add 后恢复，正常返回时对方数值不变但不是全程只读。
- [x] F021:L931 `CZ192 &Multiply(const CZ192 &other)` :931–951 — 输入槽数之和小于七；临时六槽，写回前缀并乘符号，返回自身。
- [x] F021:L963 `void Dump() const` :963–973 — DBG 打印七槽与符号，上方 CZ128 注释不影响定义归属。

**Q12-NE02**：候选 `SoftwareBooleanContours.cs`:25–34/118 的量化及 :135–146 的浮点射线判别不证明同样的精确排序。正常兼容性应分清同负比较、零积、跨槽进位与异号抵消，再沿 Q21 核近共线符号的消费；实际 DBG 配置仍待证。B02 新增 3 类、16 条；B02 末 Q12 局部 27 条。

<a id="q12-closeout"></a>

## B03 · 共享无符号助手与组末

F021:54–482 为文件内 `inline static` 定义，按物理定义点计数。不把 `MAX_DIGITS`、位宽常量、DBG 开关变量或文件外谓词调用算作函数。

- [x] F021:L54 `UINT EaNumDigits(const UINT *nn, UINT nl)` — 自最高槽略去零，零幅值最少报一槽；B01 的调用不复计。
- [x] F021:L83 `COMPARISON EaCompareDigits(UINT d1, UINT d2)` — 对一槽做无符号三值比较。
- [x] F021:L105 `COMPARISON EaCompare(const UINT *mm, int ml, const UINT *nn, int nl)` — 幅值先比有效长度，相同时自高向低取首个差异。
- [x] F021:L148 `void EaCopyDigitsAndZeroOverflowDigit(UINT *dest, const UINT *source, int nl)` — 复制前缀并清紧邻的进位槽，目的至少多一槽。
- [x] F021:L174 `void EaCopyDigits(UINT *dest, const UINT *source, int nl)` — 仅复制前缀，不初始化进位槽。
- [x] F021:L203 `UINT EaAddCarry(UINT *nn, int nl, UINT uCarryIn)` — 零进位不写，非零时逐槽递增直至不回绕或槽耗尽，报告溢出位。
- [x] F021:L250 `UINT EaSubtractBorrow(UINT *nn, int nl, UINT uBorrowIn)` — 代码按补数后的进位约定：1 不写，0 从低槽递减直至旧值非零或槽耗尽；返回 1 表示未继续欠借。
- [x] F021:L293 `UINT EaAdd(UINT *mm, int ml, const UINT *nn, int nl, UINT uCarryIn)` — 64 位累加低字写回第一数组，高字进位；多余目的槽转 `EaAddCarry`。
- [x] F021:L341 `UINT EaSubtract(UINT *mm, int ml, const UINT *nn, int nl, UINT uBorrowIn)` — 第二数逐槽取反，以 64 位相加写低字；有余槽交 `EaSubtractBorrow`。`CZ192::Add` 异号减幅值传 1，不能将返回进位直接解释为传统借位。
- [x] F021:L395 `UINT EaMultiplyDigit(UINT *pp, int pl, const UINT *mm, int ml, UINT d)` — 乘数 0 不改累加槽，1 走加法，其余逐槽乘加并传播余进位。
- [x] F021:L459 `UINT EaMultiply(UINT *pp, int pl, const UINT *mm, int ml, const UINT *nn, int nl)` — 对第二幅值逐槽执行移位乘加，原地累加到调用方缓冲；B02 的零缓冲调用是其特例。

**Q12-NE03**：原 `LineSegmentIntersection.cpp`:126–129/188–191/833–859 各构造不同精度类作为谓词的中间值，不再计为 Q12 定义，谓词本体留 Q21。候选浮点路径不能仅由同一结果类型证明低槽进位、借位约定或精确回退等价。正式构建条件、配置与数值合同待证。

**组末**：新增 11 个自由定义，Q12 累计 **38 条 / 4 类**：F021 28、F022 10；其中 DBG 3，余 35。Q12-NE01–03 保留。组及上级正式门未勾，四格 NotRun，Stage3GlobalLocked。
