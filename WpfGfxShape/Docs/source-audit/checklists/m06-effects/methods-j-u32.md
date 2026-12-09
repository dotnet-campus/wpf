# J-C_u32 · F018/F049 · 有限静态证据账

[组任务](checklist-002.md#j-u32-task) · [模块现行账](index.md#j-u32-local) · [F018](../../inventory/m06-effects/files-001.md#L29) / [F049](../../inventory/m06-effects/files-002.md#L21)。本片以物理定义位置和完整限定签名标识，不另造 methodId。

<a id="j-u32-immediate-shift"></a>
## 常量移位：结果与原对象回写

F049:15、26–104：`C_u32` 公开派生 `C_Variable`，类声明无自有实例字段或显式对齐；接口的 32 位无符号数值合同不等于包装对象的 `sizeof`、对齐或 ABI。基类仅回连[既有证据](support-j-public.md#j-variable)，不重审。本片四个声明位于 F049:82–86，分别与下列 F018 定义配对，不计第二次；声明和所审定义窗口未见局部条件编译分叉，不代表实际配置已绑定。

- [x] `C_u32 C_u32::operator>>(UINT32 shift) const` · F018:292–309 ↔ F049:82。非零计数记录逻辑右移，目标是临时结果，源是当前对象；零计数记录向临时结果复制，仍按值返回，不在此方法里回写源。
- [x] `C_u32& C_u32::operator>>=(UINT32 shift)` · F018:324–335 ↔ F049:83。非零计数记录逻辑右移，源和目标为同一对象；零计数不登记操作；两路均返回 `*this` 引用。
- [x] `C_u32 C_u32::operator<<(UINT32 shift) const` · F018:350–368 ↔ F049:85。非零计数记录逻辑左移，目标是临时结果，源是当前对象；零计数记录向临时结果复制，仍按值返回，不在此方法里回写源。
- [x] `C_u32& C_u32::operator<<=(UINT32 shift)` · F018:383–394 ↔ F049:86。非零计数记录逻辑左移，源和目标为同一对象；零计数不登记操作；两路均返回 `*this` 引用。

普通数值验收判据（未运行）：以 `0x80000001` 为例，右移 1 预期 `0x40000000`，左移 1 预期 `0x00000002`。按值式应保留源值；复合式应更新源，并返回对原包装对象的引用。零计数两类结果数值应相同，但按值式记录复制，复合式不记录操作。四个本体只区分零与非零，非零计数按原值记入操作；未见对 `shift >= 32` 的本地裁剪、拒绝或失败返回，不推断其最终数值，也不推断外部失败处理。

<a id="j-u32-object-shift"></a>
## 值对象计数移位：结果与原对象回写

- [x] `C_u32 C_u32::operator<<(C_u32 const& other) const` · F049:88。经 `BinaryOperation` 记录逻辑左移，按值返回临时结果，不回写左操作数。
- [x] `C_u32& C_u32::operator<<=(C_u32 const& other)` · F049:89。经 `BinaryAssignment` 记录逻辑左移，回写左操作数并返回其引用。
- [x] `C_u32 C_u32::operator>>(C_u32 const& other) const` · F049:91。经 `BinaryOperation` 记录逻辑右移，按值返回临时结果，不回写左操作数。
- [x] `C_u32& C_u32::operator>>=(C_u32 const& other)` · F049:92。经 `BinaryAssignment` 记录逻辑右移，回写左操作数并返回其引用。
- [x] `C_u32 C_u32::BinaryOperation(OpType ot, C_u32 const& other) const` · F018:147–154 ↔ F049:99。目标为新临时值，第一源为当前对象，第二源为计数对象，返回 `tmp`。
- [x] `C_u32& C_u32::BinaryAssignment(OpType ot, C_u32 const& other)` · F018:236–242 ↔ F049:101。当前对象同时作为目标和第一源，计数对象作为第二源，返回 `*this`。

普通数值验收判据（未运行）：左操作数 `0x80000001`、计数对象取值 1 时，左移预期 `0x00000002`，逻辑右移预期 `0x40000000`。按值式应保留左操作数的原数值；复合式应更新其数值并返回同一对象引用。计数对象若与左操作数为不同对象，不是回写目标。与常量计数路径不同，本片没有零计数特判：计数对象取值为 0 时仍登记移位，数值判据为结果等于原值。计数越界结果、左右操作数为同一对象时的实际执行行为均未确认。

本批新增 6 个定义键（F049 内联 4、F018 辅助 2）；F049:99、101 仅配对，不重计。两个辅助方法仅就移位调用记录。同一移位职责含前批共 10 项，未超过 12 项上限。

<a id="j-u32-ne01"></a>
**J-U32-NE01（NeedsEvidence）：** 两片仅 `SourceLocated / Reviewed`，C2 候选映射与对应图形调用边、实际配置/ABI、计数边界及外部失败合同均未核；不是等价、缺实现或运行通过的结论。其他职责和消费者未审、未勾。正式门不动；x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。调度仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u32-init"></a>
## 构造与初始化：普通无符号标量的初始状态

核读 F018:20–91 与 F049:26–39，并检查 F049:73–104 的类尾声明；在 `core/fxjit` 内定向搜索 `C_u32::C_u32`，显式定义命中下列三项。F049 的三个声明与 F018 定义逐一配对，不计第二次；构造声明及本体没有局部条件分支，不代表实际配置已经绑定。F018:64–70 ↔ F049:31 仅定位已有对象赋值的职责边界，留下一片，不作本片审查或计数。布局沿用[前片](#j-u32-immediate-shift)与 [F084 基类证据](support-j-public.md#j-variable)：基类先将标识置零，构造体再用当前程序分配的 `vtUINT32` 标识覆盖它；标识不是被表示的数值，不据此推断包装对象物理大小、对齐或 ABI。

- [x] `C_u32::C_u32()` · F018:29–33 ↔ F049:29。向当前程序申请 `vtUINT32` 标识并写入 `m_ID`，本体没有登记初值。普通判据（未运行）：新对象可作为后续数值写入的目标；不能把默认构造当成标量零初始化，也不把未写入时的数值列作可读合同。
- [x] `C_u32::C_u32(C_u32 const& src)` · F018:46–51 ↔ F049:30（形参名 `origin`）。为目标另申请 `vtUINT32` 标识，以目标标识和源标识登记数值复制；不直接把源标识赋给目标，也不在本体修改源。普通判据（未运行）：由已初始化的源（如值 `127`）拷贝，目标初值为 `127`；随后改写源不应连带改写目标。此判据不涉及调用点是否发生拷贝省略。
- [x] `C_u32::C_u32(UINT32 imm)` · F018:85–91 ↔ F049:36。为目标申请 `vtUINT32` 标识，登记立即值赋值并原样保存 `imm`；声明无 `explicit`，允许以普通整数常量作拷贝初始化。普通判据（未运行）：`0`、`127`、`0xFFFFFFFF` 的初值按原 32 位无符号值保留；本体没有零值特判或有符号转换。

图形回连仅取 F124 / P-shader：`pshader.cpp:461` 默认构造 `uSample`，最近邻路径先在 :526 写入 32 位 ARGB 样本，再于 :544–548 取通道；双线性路径使用另一值 `rSample`。`:1788–1796` 将 `127` 与 `3` 初始化为无符号标量，分别供指数偏置和尾数表索引使用。`:455–456` 是坐标的按值初始化用例，不证明独立调用拷贝构造。这里只回连局部图形边，不把 F124 方法算入本组，也不审采样、运算或其他调用。

<a id="j-u32-ne02"></a>
**J-U32-NE02（M06，NeedsEvidence）：** 三项仅为 `SourceLocated / Reviewed`。在 `WpfGfxShape/Code/WpfGfxShape` 定向搜索 `C_u32`、`vtUINT32`、`otUINT32ImmAssign` 无文本命中；[C2 邻近候选](../../plans/m06-effects/mapping.md) `Core/SoftwarePixelShaderProgram.cs:130–142` 清零并填充 `Vector4` 寄存器，不能把候选寄存器清零对照为默认构造的标量零值，也未建立默认目标、独立数值拷贝与立即值初始化的直接对应。三个本体均依赖当前程序且没有本地失败分支；当前程序/标识有效期、分配失败处理、实际配置及 ABI 未证。不据此判等价或缺实现。后续验收应沿普通采样或数值初始化的调用边，比对首次写入前的可读性、拷贝独立性和立即值保真，并核配置与外部失败合同；当前验收、运行及正式门均不动。见[现行账](index.md#j-u32-local)及[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u32-write-step"></a>
## 已有对象的值赋值与前置增减

- [x] `C_u32& C_u32::operator=(C_u32 const& src)` · F018:64–70 ↔ F049:31（形参名 `origin`）。按既有目标标识和源标识登记数值复制，不分配或改写目标标识；返回 `*this`。构造批只定位过此定义，未计数。
- [x] `C_u32& C_u32::operator++()` · F018:108–113 ↔ F049:38。登记前置加一，当前标识同时为目标和源；返回 `*this`。
- [x] `C_u32& C_u32::operator--()` · F018:130–135 ↔ F049:39。登记前置减一，当前标识同时为目标和源；返回 `*this`。

普通验收判据（未运行）：向已有目标赋值 `7`，再对该目标前置增、减，目标依次为 `7`、`8`、`7`，三次返回均引用同一目标；若赋值源是独立对象，不是回写目标。

<a id="j-u32-add-sub-mul"></a>
## 普通加减乘：按值结果与复合回写

**按值（7 个新定义键）：**

- [x] `C_u32 C_u32::operator+(C_u32 const& other) const` · F049:41。经值对象 `BinaryOperation` 登记相加，以临时值为目标。
- [x] `C_u32 C_u32::operator-(C_u32 const& other) const` · F049:42。经值对象 `BinaryOperation` 登记左值减右值，以临时值为目标。
- [x] `C_u32 C_u32::operator*(C_u32 const& other) const` · F049:43。经值对象 `BinaryOperation` 登记相乘，以临时值为目标。
- [x] `C_u32 C_u32::operator+(UINT32 src) const` · F049:50。经立即值 `BinaryOperation` 登记加法；右项为零时改为向临时目标复制左值。
- [x] `C_u32 C_u32::operator-(UINT32 src) const` · F049:51。经立即值 `BinaryOperation` 登记减法；右项为零时改为向临时目标复制左值。
- [x] `C_u32 C_u32::operator*(UINT32 src) const` · F018:193–224 ↔ F049:52。右项为 0 时写零，为 1 时复制左值，其余二的幂登记对应指数的左移，其他值登记立即值乘法；四路均以临时值为目标并按值返回。
- [x] `C_u32 C_u32::BinaryOperation(OpType ot, UINT32 src) const` · F018:166–182 ↔ F049:100。就本批加减而言，零右项登记复制；否则登记指定操作并保存右项。源为当前对象，目标为新临时值，返回 `tmp`。

**复合回写（7 个新定义键）：**

- [x] `C_u32& C_u32::operator+=(C_u32 const& other)` · F049:57。经值对象 `BinaryAssignment` 登记相加，回写左对象。
- [x] `C_u32& C_u32::operator-=(C_u32 const& other)` · F049:58。经值对象 `BinaryAssignment` 登记左减右，回写左对象。
- [x] `C_u32& C_u32::operator*=(C_u32 const& other)` · F049:59。经值对象 `BinaryAssignment` 登记相乘，回写左对象。
- [x] `C_u32& C_u32::operator+=(UINT32 src)` · F049:66。经立即值 `BinaryAssignment` 登记加法回写；零右项仍登记。
- [x] `C_u32& C_u32::operator-=(UINT32 src)` · F049:67。经立即值 `BinaryAssignment` 登记减法回写；零右项仍登记。
- [x] `C_u32& C_u32::operator*=(UINT32 src)` · F049:68。经立即值 `BinaryAssignment` 登记乘法回写，不走按值乘法的分支。
- [x] `C_u32& C_u32::BinaryAssignment(OpType ot, UINT32 src)` · F018:254–261 ↔ F049:102。就本批加减乘而言，当前标识同时为源和目标，原样保存立即值右项，无零值特判，返回 `*this`。

值对象辅助定义 [F018:147–154 ↔ F049:99、F018:236–242 ↔ F049:101](#j-u32-object-shift) 已在移位批勾证。本片只核对加减乘回连：前者以临时值为目标，后者以左对象为目标并返回其引用；两者均不重计。普通验收判据（未运行）：左值 `7`、右值 `3`，加、减、乘分别预期 `10`、`4`、`21`；按值式保留左值，复合式回写左值并返回其引用。按值乘法以 `7` 乘 `0`、`1`、`4`、`3` 分别预期 `0`、`7`、`28`、`21`；按值加减零与复合加减零的数值判据相同，但登记路径不同。

<a id="j-u32-ne03"></a>
**J-U32-NE03（M06，NeedsEvidence）：** 本批净增 17 个 `SourceLocated / Reviewed` 定义键（赋值及前置增减 3、按值 7、复合回写 7；F018 6、F049 11），累计 30 键（F018 15、F049 15）。F049 的 6 条配对声明不重计。数值、返回引用及写入判据未运行；C2 对应、实际配置/ABI 与外部失败合同未证。组分母不报，正式门不动。商余未纳入该批，见下方独立证据。

<a id="j-u32-div-rem"></a>
## 普通无符号商余：按值结果与复合回写

仅审 `C_u32 const&` 值对象右项、非零除数且左右为不同对象的正常路径。四条均为 F049 内联定义：

- [x] `C_u32 C_u32::operator/(C_u32 const& other) const` · F049:44。以 `otUINT32Div` 登记左除右的商，目标为临时值，按值返回。
- [x] `C_u32 C_u32::operator%(C_u32 const& other) const` · F049:45。以 `otUINT32Rem` 登记左除右的余数，目标为临时值，按值返回。
- [x] `C_u32& C_u32::operator/=(C_u32 const& other)` · F049:60。登记 `otUINT32Div`，左对象既是第一源也是回写目标，返回 `*this`。
- [x] `C_u32& C_u32::operator%=(C_u32 const& other)` · F049:61。登记 `otUINT32Rem`，左对象既是第一源也是回写目标，返回 `*this`。

直接辅助回连[既有定义](#j-u32-object-shift)，不重计。`BinaryOperation`（F018:147–154 ↔ F049:99）登记临时目标和左右源；`BinaryAssignment`（F018:236–242 ↔ F049:101）登记左对象为目标及第一源。两者均以右对象为第二源，独立右对象不是回写目标。这里证实的是操作登记、目标与返回路径，不是实际执行结果。

正常数值判据（未运行，每式从原始输入独立开始）：左值 `0x80000000`、右值 `3`，按无符号解释，商应为 `0x2AAAAAAA`，余数应为 `2`。`/`、`%` 按值返回且左右原值不变；`/=`、`%=` 将对应值写回左对象并返回同一对象的引用，右值不变。

<a id="j-u32-ne04"></a>
**J-U32-NE04（M06，NeedsEvidence）：** 净增 4 条 `SourceLocated / Reviewed` 定义键（F049 4、F018 0），累计 34 键（F018 15、F049 19）。C2 对应、实际配置/ABI、执行结果和写回未验证；零除数、同对象别名、引用右项和机器码实现均不在本片范围。验收待证，Confirmed / NotImplemented 无新增；正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u32-bitwise"></a>
## 普通位逻辑：同型值与立即值的按值结果和复合回写

核读 F049:41–80、98–104 和 F018:147–182、236–261。范围仅 `C_u32` 的 `&`、`|`、`^` 及相应复合赋值，右项为独立同型值对象或 `UINT32`。新增项均为 F049 内联定义，不另计声明；所审窗口没有局部条件编译分支，不表示实际配置已绑定。`R_u32 const&` 右项不纳入本片。

**同型值对象右项：**

- [x] `C_u32 C_u32::operator&(C_u32 const& other) const` · F049:46。经 `BinaryOperation` 登记 `otUINT32And`，按值返回临时结果。
- [x] `C_u32 C_u32::operator|(C_u32 const& other) const` · F049:47。经 `BinaryOperation` 登记 `otUINT32Or`，按值返回临时结果。
- [x] `C_u32 C_u32::operator^(C_u32 const& other) const` · F049:48。经 `BinaryOperation` 登记 `otUINT32Xor`，按值返回临时结果。
- [x] `C_u32& C_u32::operator&=(C_u32 const& other)` · F049:62。经 `BinaryAssignment` 登记 `otUINT32And`，回写左对象并返回其引用。
- [x] `C_u32& C_u32::operator|=(C_u32 const& other)` · F049:63。经 `BinaryAssignment` 登记 `otUINT32Or`，回写左对象并返回其引用。
- [x] `C_u32& C_u32::operator^=(C_u32 const& other)` · F049:64。经 `BinaryAssignment` 登记 `otUINT32Xor`，回写左对象并返回其引用。

**`UINT32` 立即值右项：**

- [x] `C_u32 C_u32::operator&(UINT32 src) const` · F049:53。经 `BinaryOperation` 登记 `otUINT32ImmAnd`，按值返回临时结果。
- [x] `C_u32 C_u32::operator|(UINT32 src) const` · F049:54。经 `BinaryOperation` 登记 `otUINT32ImmOr`，按值返回临时结果。
- [x] `C_u32 C_u32::operator^(UINT32 src) const` · F049:55。经 `BinaryOperation` 登记 `otUINT32ImmXor`，按值返回临时结果。
- [x] `C_u32& C_u32::operator&=(UINT32 src)` · F049:69。经 `BinaryAssignment` 登记 `otUINT32ImmAnd`，回写左对象并返回其引用。
- [x] `C_u32& C_u32::operator|=(UINT32 src)` · F049:70。经 `BinaryAssignment` 登记 `otUINT32ImmOr`，回写左对象并返回其引用。
- [x] `C_u32& C_u32::operator^=(UINT32 src)` · F049:71。经 `BinaryAssignment` 登记 `otUINT32ImmXor`，回写左对象并返回其引用。

四条既有辅助只回连，不重计：[同型值重载](#j-u32-object-shift) F018:147–154、236–242 分别登记临时目标、左对象目标，右对象均仅为第二源；[立即值重载](#j-u32-add-sub-mul) F018:166–182、254–261 同样分别登记临时目标、左对象目标，并把 `src` 原样保存到 `m_immediateData`。按值辅助的零值复制仅适用立即值加减；六条立即值位逻辑即使右项为零也登记对应位操作。所审路径依赖当前程序，未见本地失败返回；不推断外部失败处理。

普通数值判据（未运行，每式从原始输入独立开始）：左值 `0x800000F0`、右值 `0x000000CC`，与、或、异或依次预期 `0x000000C0`、`0x800000FC`、`0x8000003C`；同型值和立即值两套适用。右项为零时分别预期零、原左值、原左值。按值式保留左值，复合式回写左值且返回同一对象的引用；独立的同型右对象不变。这些是验收判据，不是已观察到的执行结果。

图形边只回连 F124 / P-shader `pshader.cpp:544–548`：最近邻分支以 `uSample & 0xff` 取通道，例证为按值立即数掩码，不覆盖复合式或异或。于 `WpfGfxShape/Code/WpfGfxShape` 定向搜索 `C_u32`、`vtUINT32` 和上述六个操作标识，无文本命中；[C2 邻近候选](../../plans/m06-effects/mapping.md) `Core/SoftwarePixelShaderProgram.cs:130–151` 的打包与掩码属于输出或丢弃分量处理，不能据此建立该最近邻取通道及四种重载形态的直接对应，不据此判缺实现。

<a id="j-u32-ne05"></a>
**J-U32-NE05（M06，NeedsEvidence）：** 净增 12 条 `SourceLocated / Reviewed` 定义键（F049 12、F018 0），四条既有辅助及配对声明不重计。C2 映射、实际配置/ABI、数值与回写、同对象别名及外部失败合同仍待证。后续验收沿最近邻取通道寻找候选等价边，并在获准后核对独立输入、零右项、返回引用与失败合同；本片不涉及机器码实现、漏洞或利用。Confirmed / NotImplemented 无新增；正式门不动，四格 NotRun，Stage3GlobalLocked。见[模块现行账](index.md#j-u32-local)及[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u32-reference"></a>
## 引用右项：按值结果与直接委派

核读 F049:73–80、103 与 F018:263–277，无局部条件编译分支。以下八条为 F049 内联定义，仅有按值入口；不借用同型值右项的复合回写合同。

- [x] `C_u32 C_u32::operator+(R_u32 const& ref) const` · F049:73。向 `BinaryReference` 传入加法和引用右项。
- [x] `C_u32 C_u32::operator-(R_u32 const& ref) const` · F049:74。向 `BinaryReference` 传入减法和引用右项。
- [x] `C_u32 C_u32::operator*(R_u32 const& ref) const` · F049:75。向 `BinaryReference` 传入乘法和引用右项。
- [x] `C_u32 C_u32::operator/(R_u32 const& ref) const` · F049:76。向 `BinaryReference` 传入无符号除法和引用右项。
- [x] `C_u32 C_u32::operator%(R_u32 const& ref) const` · F049:77。向 `BinaryReference` 传入无符号取余和引用右项。
- [x] `C_u32 C_u32::operator&(R_u32 const& ref) const` · F049:78。向 `BinaryReference` 传入按位与和引用右项。
- [x] `C_u32 C_u32::operator|(R_u32 const& ref) const` · F049:79。向 `BinaryReference` 传入按位或和引用右项。
- [x] `C_u32 C_u32::operator^(R_u32 const& ref) const` · F049:80。向 `BinaryReference` 传入按位异或和引用右项。
- [x] `C_u32 C_u32::BinaryReference(OpType ot, R_u32 const& ref) const` · F018:273–277 ↔ F049:103。直接返回 `ref.BinaryOperation(*this, ot)` 的按值结果；右项是委派接收者，当前对象作为左项传入。`C_u32` 本片未直接读取右值、回写任一操作数或处理失败；不据此推断被委派方法的行为。

普通数值判据（未运行，各式独立）：左值 `13`、引用指向独立且有效的右值 `3`，加、减、乘、商、余预期 `16`、`10`、`39`、`4`、`1`；与、或、异或预期 `1`、`15`、`14`。按值结果应保留左值和被引用右值。这是验收判据，不是已验证的操作数顺序、读取或执行结果。

<a id="j-u32-ne06"></a>**J-U32-NE06（M06，NeedsEvidence）：** 在 `WpfGfxShape/Code/WpfGfxShape` 搜索 `R_u32`、`BinaryReference` 无同名文本命中；[C2 候选](../../plans/m06-effects/mapping.md)仍未绑定本职责的图形调用边，不判缺实现。后续获准后再核调用边、候选对应、配置/ABI、引用读取及普通数值与失败合同。零除数、引用有效性与别名结果未确认；不审 `R_u32` 本体。Confirmed / NotImplemented 无新增；正式门不动，四格 NotRun，Stage3GlobalLocked。见[续接索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u32-tail"></a>
## 类末四键：有符号视图、存储登记与分量复制

- [x] `C_s32 const& C_u32::Signed() const` · F049:33。将 `this` 转作 `const C_s32*` 并解引用返回；保留只读限定，不创建新值、不登记操作。
- [x] `C_s32& C_u32::Signed()` · F049:34。同一地址返回非 const 引用；本体不写回、不登记操作。两式均非数值转换；普通判据（未运行）：在有效视图合同下，位样式 `0xFFFFFFFF` 仍保持原位，按有符号 32 位读作 `-1`。不从强转推出对象类型、别名合法性、布局或 ABI，也不展开 `C_s32` 本体。
- [x] `void C_u32::StoreNonTemporal(P_u32 const& pUINT32, INT32 nIndex)` · F018:414–421 ↔ F049:94（声明默认索引 `0`）。向当前程序登记 32 位非临时存储，以当前值和目的基址为源，设置基址引用及 `nIndex * sizeof(UINT32)` 位移；无值结果，本体不直接写内存。普通判据（未运行）：在有效缓冲区内，从同样初态分别用默认索引和索引 `1`，对应元素应得到原 32 位值，邻项及源值应不变。不推断异常索引、失败、排序或实际存储行为。
- [x] `C_u32x4 C_u32::Replicate() const` · F018:438–444 ↔ F049:96。构造本地四分量值，从当前标量赋值后按值返回 `Shuffle(0)` 的结果，本体不回写源。普通判据（未运行）：输入 `0x80000001`，四分量均应保留该位样式；不展开向量辅助或推断向量 ABI。F124 `pshader.cpp:372–373` 的纹理宽、高广播是原图形调用边。

<a id="j-u32-ne07"></a>
**J-U32-NE07（M06，NeedsEvidence）：** 四个本体未见局部条件编译分叉；实际配置/ABI、视图合法性、存储与广播执行及外部失败合同仍待证。F124 所在 `PixelShader` 范围未见另外两项的同名调用；在 `WpfGfxShape/Code/WpfGfxShape` 搜索 `C_u32`、`StoreNonTemporal`、`.Replicate(`、`.Signed(` 无文本命中，C2 等价边未绑定，不判缺实现。获准后沿纹理宽高广播核对候选边，并补视图、有效存储目标和广播的判据。

<a id="j-u32-closeout"></a>
### 类末有限静态对账

净增 4 条 `SourceLocated / Reviewed`（F018 2、F049 2）；累计 **59/59** 个本地物理定义键（F018 18、F049 41），F049 的 18 条配对声明不重计；本地剩余 0，`C_u32` 完整 1 类、局部 0 类。只闭本类静态定义账；NE01–NE07、C2 和正式验收仍待证，Confirmed / NotImplemented 无新增，组门与子门均未勾，四格 NotRun，Stage3GlobalLocked。后继只见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
