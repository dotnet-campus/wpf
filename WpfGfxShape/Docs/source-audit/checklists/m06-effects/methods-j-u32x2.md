# J-C_u32x2 · F019/F050 · 有限静态证据账

[组任务](checklist-002.md#j-u32x2-task) · [模块现行账](index.md#j-u32x2-local) · [F019](../../inventory/m06-effects/files-001.md#L30) / [F050](../../inventory/m06-effects/files-002.md#L22)。沿用物理定义位置和完整限定签名，不另造 methodId；配对声明不重计。

<a id="j-u32x2-object-init"></a>
## 布局与对象来源初始化／赋值

先回连 [J-MmValue](support-j-public.md#j-mmvalue)：F028:28–32 在有效当前程序中取得 `vtMm` 标识并置入 `m_ID`；F060:51 的 `AsC_u32x4()` 实际返回 `C_u32x2&`，是同一对象的视图，不是复制、数值转换或四分量扩宽。既有证据不重计。

F050:26–29 的 `u32x2` 只有 `UINT32 data[2]`，两分量按数组下标排列，有效载荷 64 位，零显式方法；F050:42–45 的 `C_u32x2` 公开派生 `C_MmValue`，该类无自有实例字段或显式对齐声明。有效载荷宽度不是包装对象的 `sizeof`、对齐、字节序或 ABI 证明。F081:22–27 在 `WPFGFX_FXJIT_X86` 分支先包含 `MmValue.h` 再包含 F050；F019:17 同守卫，F009:68 列 F019。仅为源码与项目文本，不代表实际配置已绑定。

- [x] `C_u32x2::C_u32x2()` · F050:45。空本体走基类默认构造，只见建立目标标识；无本地分量写入，不保证 `[0, 0]`。
- [x] `C_u32x2::C_u32x2(C_u32x2 const& src)` · F019:30–34 ↔ F050:47。用新对象的标识作目标、源标识作输入，记录同宽值复制；不把源标识赋给新对象。
- [x] `C_u32x2& C_u32x2::operator=(C_u32x2 const& src)` · F019:47–53 ↔ F050:48。记录同宽复制到已有目标标识，返回 `*this`；未见自赋值短路或重建标识。
- [x] `C_u32x2::C_u32x2(C_u32 const& src)` · F019:66–70 ↔ F050:50。用新目标标识记录单个 32 位值的装入；不是同宽复制，本体不逐分量写值。
- [x] `C_u32x2& C_u32x2::operator=(C_u32 const& src)` · F019:83–89 ↔ F050:51。记录单个 32 位值装入已有目标，返回 `*this`，不替换标识；本体未显式写高分量。

**静态对照（未运行）：** 同宽复制用 `[0x01234567, 0x89ABCDEF]` 区分分量顺序，期望保留两分量的位值且不改变源；赋值应保留目标标识并返回目标引用。标量以 `0x80000001` 区分低位保真、零填充、广播与符号扩展；普通低分量装入的验收期望是 `[0x80000001, 0]`，赋值前高分量置非零以区分清零与保留。本体只证明选择单字装入，不证明后续消费者给出的分量结果。四个 F019 本体依赖有效当前程序，未见本地失败返回或恢复分支。

<a id="j-u32x2-ne01"></a>
**J-U32X2-NE01（M06，验收待证）：** [C2](../../plans/m06-effects/mapping.md) 只有软件像素着色解释程序的邻近入口。对 `WpfGfxShape/Code/WpfGfxShape` 搜索 `C_u32x2`、词边界 `u32x2` 及 `Vector64<uint/UInt32>` 两种泛型拼写（含空白变体），未命中；此检索不排除异名实现，不判缺实现。后续需从实际消费者绑定同宽复制、标量低/高分量、目标身份及上下文寿命，并核分支选择和 ABI；没有验证通过或漏洞结论。

<a id="j-u32x2-memory-init"></a>
## 内存来源初始化／赋值

- [x] `C_u32x2::C_u32x2(u32x2 const& src)` · F019:103–109 ↔ F050:53。在当前程序中为新目标标识登记 `otMmLoad`；以 `RefType_Static` 和 `SnapData(src)` 返回的位置记录双分量值来源。
- [x] `C_u32x2& C_u32x2::operator=(u32x2 const& src)` · F019:123–131 ↔ F050:54。登记同样的双分量来源，但使用已有目标标识，不替换标识；返回 `*this`。
- [x] `C_u32x2::C_u32x2(UINT32 const& src)` · F019:145–151 ↔ F050:56。为新目标标识登记 `otMmLoadDWord`，以同样的静态来源方式记录单个无符号 32 位值；本体未显式写高分量。
- [x] `C_u32x2& C_u32x2::operator=(UINT32 const& src)` · F019:165–173 ↔ F050:57。为已有目标标识登记单分量来源，不替换标识；返回 `*this`，本体未显式写高分量。

四条均在构造或赋值调用中执行 `SnapData(src)`，将返回值而非调用方引用直接写入 `m_uDisplacement`。直接类型入口 F111:229、234 分别转交双字、单字快照重载，仅作来源宽度佐证，不重计。`RefType_Static` 是登记类别，并不要求调用方对象声明为 `static`。本片不展开快照内部或后续消费者，不据此断定实际复制、保留时长、对齐或字节序；四个本体依赖有效当前程序，未见本地错误返回或恢复分支。

**静态对照（未运行，续记 [NE01](#j-u32x2-ne01)）：** 双分量用 `[0x01234567, 0x89ABCDEF]` 检查 `data[0]`、`data[1]` 的位值和顺序；登记后改写源再取值，以区分调用时快照与后续取源。标量取 `0x80000001`，验收期望为 `[0x80000001, 0]`，赋值前将目标高分量置非零，以区分清零、保留、广播和符号扩展。赋值还应保留目标标识并返回该目标的引用；高分量实际结果与快照独立性仍待证。

<a id="j-u32x2-object-binary"></a>
## 普通二元运算与相邻比较、取反

沿用本页 x86 条件与有效当前程序前提。核读 F050:59–65、71–76、108–116，F019:185–213、425–432；仅勾本类定义，配对声明不重计。`MmValue.h:35` 只作比较返回路径佐证，不另计。

**同宽对象右项**

- [x] `C_u32x2 C_u32x2::operator+(C_u32x2 const& other) const` · F050:59，选择 `otMmDWordsAdd`。
- [x] `C_u32x2 C_u32x2::operator-(C_u32x2 const& other) const` · F050:60，选择 `otMmDWordsSub`，保留左减右的输入顺序。
- [x] `C_u32x2 C_u32x2::operator==(C_u32x2 const& other) const` · F050:61，选择 `otMmDWordsEqual`，返回向量包装值而非 `bool`。
- [x] `C_u32x2 C_u32x2::operator>(C_u32x2 const& other) const` · F050:62，选择 `otMmDWordsGreater`，本体没有显式有符号／无符号转换。
- [x] `C_u32x2 C_u32x2::operator&(C_u32x2 const& other) const` · F050:63，选择 `otMmQWordAnd`。
- [x] `C_u32x2 C_u32x2::operator|(C_u32x2 const& other) const` · F050:64，选择 `otMmQWordOr`。
- [x] `C_u32x2 C_u32x2::operator^(C_u32x2 const& other) const` · F050:65，选择 `otMmQWordXor`。
- [x] `C_u32x2 C_u32x2::BinaryOperation(OpType ot, C_u32x2 const& other) const` · F019:185–192 ↔ F050:115。以临时对象标识为结果，依次登记左、右标识，返回临时值；未将任何输入标识作登记目标。

**双分量值右项**

- [x] `C_u32x2 C_u32x2::operator+(u32x2 const& src) const` · F050:71，选择 `otMmDWordsAdd`。
- [x] `C_u32x2 C_u32x2::operator-(u32x2 const& src) const` · F050:72，选择 `otMmDWordsSub`，`src` 为右项。
- [x] `C_u32x2 C_u32x2::operator&(u32x2 const& src) const` · F050:73，选择 `otMmQWordAnd`。
- [x] `C_u32x2 C_u32x2::operator|(u32x2 const& src) const` · F050:74，选择 `otMmQWordOr`。
- [x] `C_u32x2 C_u32x2::operator^(u32x2 const& src) const` · F050:75，选择 `otMmQWordXor`。
- [x] `C_u32x2 C_u32x2::operator>(u32x2 const& src) const` · F050:76，选择 `otMmDWordsGreater`，仍返回向量包装值；此签名窗无直接 `u32x2` 等号重载。
- [x] `C_u32x2 C_u32x2::BinaryOperation(OpType ot, u32x2 const& src) const` · F019:204–213 ↔ F050:116。以临时对象标识为结果、当前对象标识为左项；右项为 `RefType_Static`，记录调用时 `SnapData(src)` 的返回位置，不以右项引用返回。

**派生比较与取反**

- [x] `C_u32x2 C_u32x2::operator<(C_u32x2 const& other) const` · F050:110，通过 `other > *this` 交换输入顺序。
- [x] `C_u32x2 C_u32x2::operator<=(C_u32x2 const& other) const` · F050:111，对 `*this > other` 的结果按位取反。
- [x] `C_u32x2 C_u32x2::operator>=(C_u32x2 const& other) const` · F050:112，对 `other > *this` 的结果按位取反。
- [x] `C_MmValue C_u32x2::operator~() const` · F019:425–430 ↔ F050:108。以两分量全一的 `u32x2` 为右项，复用值源重载并选择 `otMmQWordNot`，按签名返回基类值。两条取反比较再借基类的 `C_u32x2&` 转换返回派生值，不返回该引用。

**静态对照（未运行，续记 [NE01](#j-u32x2-ne01)）：** 用左 `[0xFFFFFFFF, 0]`、右 `[1, 1]` 区分双分量独立加减（加期望 `[0, 1]`，减期望 `[0xFFFFFFFE, 0xFFFFFFFF]`）、跨分量进位及反序减；用互补位图分别区分与、或、异或、取反。比较用 `[0x80000000, 7]` 对 `[1, 7]`：等号可检查每分量全零/全一掩码而非单个布尔值；大于首分量可区分有/无符号合同，次分量相等可区分严格比较和包含等号，并核对派生比较的交换／取反关系。对象右项与值右项可用相同分量对照，值右项再以登记后改源区分快照与延迟读取。本体只确证选择、输入次序和登记状态，不单凭类型名断定比较符号规则、实际掩码、快照寿命、ABI 或架构执行结果；未见本地错误返回或恢复分支。

本片在 `WpfGfxShape/Code/WpfGfxShape` 补查 `C_u32x2`、整词 `u32x2`、`Vector64` 的 32 位有/无符号泛型写法及 `otMmDWordsEqual` / `otMmDWordsGreater`，未命中。仍仅有 [C2](../../plans/m06-effects/mapping.md) 邻近入口；后续从实际消费者绑定上述数值、掩码及快照结果，不据检索判缺实现。

<a id="j-u32x2-binary-assignment"></a>
## 普通复合赋值

沿用本页 x86 条件与有效当前程序前提。下列入口直接返回对应 `BinaryAssignment` 重载的结果；两个辅助本体各计一次，F050:117–118 仅为配对声明，不重计。

**同宽对象右项 → F019:225–231**

- [x] `C_u32x2& C_u32x2::operator+=(C_u32x2 const& other)` · F050:82 → `BinaryAssignment(otMmDWordsAdd, other)`。
- [x] `C_u32x2& C_u32x2::operator-=(C_u32x2 const& other)` · F050:83 → `BinaryAssignment(otMmDWordsSub, other)`。
- [x] `C_u32x2& C_u32x2::operator&=(C_u32x2 const& other)` · F050:84 → `BinaryAssignment(otMmQWordAnd, other)`。
- [x] `C_u32x2& C_u32x2::operator|=(C_u32x2 const& other)` · F050:85 → `BinaryAssignment(otMmQWordOr, other)`。
- [x] `C_u32x2& C_u32x2::operator^=(C_u32x2 const& other)` · F050:86 → `BinaryAssignment(otMmQWordXor, other)`。
- [x] `C_u32x2& C_u32x2::BinaryAssignment(OpType ot, C_u32x2 const& other)` · F019:225–231 ↔ F050:117。取得当前程序后直接调用 `AddOperator(ot, GetID(), GetID(), other.GetID())`，目标与左项为同一标识，右项为 `other` 的标识；未见自别名短路，返回 `*this`。

**双分量值右项 → F019:243–251**

- [x] `C_u32x2& C_u32x2::operator+=(u32x2 const& src)` · F050:88 → `BinaryAssignment(otMmDWordsAdd, src)`。
- [x] `C_u32x2& C_u32x2::operator-=(u32x2 const& src)` · F050:89 → `BinaryAssignment(otMmDWordsSub, src)`。
- [x] `C_u32x2& C_u32x2::operator&=(u32x2 const& src)` · F050:90 → `BinaryAssignment(otMmQWordAnd, src)`。
- [x] `C_u32x2& C_u32x2::operator|=(u32x2 const& src)` · F050:91 → `BinaryAssignment(otMmQWordOr, src)`。
- [x] `C_u32x2& C_u32x2::operator^=(u32x2 const& src)` · F050:92 → `BinaryAssignment(otMmQWordXor, src)`。
- [x] `C_u32x2& C_u32x2::BinaryAssignment(OpType ot, u32x2 const& src)` · F019:243–251 ↔ F050:118。取得当前程序后直接调用 `AddOperator(ot, GetID(), GetID())`，目标与左项为同一标识；将右项类别设为 `RefType_Static`，将 `SnapData(src)` 的返回位置记入 `m_uDisplacement`，返回 `*this`。

**静态对照（未运行，续记 [NE01](#j-u32x2-ne01)）：** 两路均保留左项标识并返回左项引用，不创建结果临时对象，未见本地错误返回或恢复分支。用左 `[0xFFFFFFFF, 0]`、右 `[1, 1]` 区分分量独立加减（加期望 `[0, 1]`，减期望 `[0xFFFFFFFE, 0xFFFFFFFF]`）、跨分量进位和减法反序；用左 `[0xFF00FF00, 0x55555555]`、右 `[0x0F0F0F0F, 0xAAAAAAAA]` 区分三种按位运算。对象自减／自异或和登记后改写值右项可分别对照同标识读写和快照独立性。这些是验收判据，本片只证明直接登记与返回合同，不证明后续分量执行结果或快照寿命。

本片净增 **12 条 SourceLocated / Reviewed**（F019 2、F050 10）；该片未领取交错、打包、引用右项、移位、访存及 F047 跨组定义。

<a id="j-u32x2-interleave"></a>
## 普通交错

- [x] `C_u64x1 C_u32x2::InterleaveLow(C_u32x2 const& other) const` · F050:67，选择 `otMmDWordsInterleaveLow`，走对象右项重载。
- [x] `C_u64x1 C_u32x2::InterleaveHigh(C_u32x2 const& other) const` · F050:68，选择 `otMmDWordsInterleaveHigh`，走对象右项重载。
- [x] `C_u64x1 C_u32x2::InterleaveLow(u32x2 const& src) const` · F050:78，选择 `otMmDWordsInterleaveLow`，走双分量值右项重载。
- [x] `C_u64x1 C_u32x2::InterleaveHigh(u32x2 const& src) const` · F050:79，选择 `otMmDWordsInterleaveHigh`，走双分量值右项重载。

沿用 x86 条件与有效当前程序前提。[两个已入账的 `BinaryOperation` 本体](#j-u32x2-object-binary)均登记新结果，左项为当前对象；对象右项以标识登记，值右项以 `RefType_Static` 和 `SnapData(src)` 的返回位置登记。四条签名按值返回 `C_u64x1`：辅助结果经继承的 F060:34 `operator C_u64x1&()` 提供视图，并以 F053:45／F022:30–34 的同宽复制构造返回值，不向调用方返回视图引用，也不是数值扩宽。这些支持定义不在本批重计。四个入口未见本地错误返回或恢复分支。

**静态对照（未运行，续记 [NE01](#j-u32x2-ne01)）：** 左 `[0x01234567, 0x89ABCDEF]`、右 `[0x13579BDF, 0x2468ACE0]`，按结果逻辑低、高两字记，Low 期望 `[0x01234567, 0x13579BDF]`，High 期望 `[0x89ABCDEF, 0x2468ACE0]`。两种右项来源应得到相同结果；四字互异可区分低／高选择、左右反序与取错分量。这是值布局判据，不是字节序或 ABI 证据。在 `WpfGfxShape/Code/WpfGfxShape` 搜索 `InterleaveLow`、`InterleaveHigh`、`otMmDWordsInterleave` 未命中，仍只回连 C2 邻近入口；实际消费者的分量顺序、值源快照独立性仍待证，不据此判断缺实现。

本片净增 **4 条 SourceLocated / Reviewed**（均为 F050），当时累计 **44 条**（F019 13、F050 31）；13 条已配对声明不重计。饱和打包、引用右项与移位不属普通交错，见下列收尾片。

<a id="j-u32x2-pack"></a>
## 跨文件有符号饱和打包

- [x] `C_u16x4 C_u32x2::PackSignedSaturate(C_u32x2 const& other) const` · F047:119 ↔ F050:69。选择 `otMmDWordsPackSS`，复用 F019:185–192 的对象重载，按左、右标识登记至新结果。
- [x] `C_u16x4 C_u32x2::PackSignedSaturate(u32x2 const& src) const` · F047:120 ↔ F050:80。选择同一操作，复用 F019:204–213 的值源重载，按 `RefType_Static` 和 `SnapData(src)` 返回位置登记右项。

F081:22–27 在 x86 分支先纳入 F050 再纳入 F047。两条本体均按值返回：辅助结果经 F060:36 取得 `C_u16x4&` 视图，再由 F047:47／F016:30–34 的同宽复制构造承接值，不返回视图引用；不回写输入，未见本地错误返回或恢复分支。两条物理定义只计 F047，F050 只计配对声明，支持及辅助定义不重计。

**静态对照（未运行）：** 将两路输入的 32 位位样式解释为有符号数，按左两项、右两项依序夹到 `[-32768, 32767]`，而非截断或无符号饱和。左 `[-32769, 32768]`、右 `[-32767, 32766]`（负数取对应 32 位位样式），期望四个 16 位结果为 `[-32768, 32767, -32767, 32766]`；再用 `[-32768, 32767]` 验证端点不变。两种右项来源应一致；值右项另核登记后改源不改变已登记值。以上是验收判据，实际夹限、分量顺序和快照独立性未证。

<a id="j-u32x2-reference"></a>
## 引用右项

- [x] `C_u32x2 C_u32x2::operator+(R_u32x2 const& ref) const` · F050:94，选择 `otMmDWordsAdd`。
- [x] `C_u32x2 C_u32x2::operator-(R_u32x2 const& ref) const` · F050:95，选择 `otMmDWordsSub`，当前对象为左项。
- [x] `C_u32x2 C_u32x2::operator&(R_u32x2 const& ref) const` · F050:96，选择 `otMmQWordAnd`。
- [x] `C_u32x2 C_u32x2::operator|(R_u32x2 const& ref) const` · F050:97，选择 `otMmQWordOr`。
- [x] `C_u32x2 C_u32x2::operator^(R_u32x2 const& ref) const` · F050:98，选择 `otMmQWordXor`。
- [x] `C_u32x2 C_u32x2::operator>(R_u32x2 const& ref) const` · F050:99，选择 `otMmDWordsGreater`，返回向量值而非布尔值。
- [x] `C_u32x2 C_u32x2::BinaryReference(OpType ot, R_u32x2 const& ref) const` · F019:263–274 ↔ F050:119。上述六条统一经此助手：以临时标识为目标，当前对象为左项，引用的基址标识为右项描述，并转交引用类别和位移。没有本地读取、快照或回写，也不返回输入引用。

**静态对照（未运行）：** 有效引用指向与对象右项相同的两分量时，六条结果应与[既有普通二元判据](#j-u32x2-object-binary)一致；另以两个不同的相邻值区分正确选取与误取邻项。右项实际读取位置、有效期、比较符号规则和掩码仍待证，不展开引用类型或独立访存方法。

<a id="j-u32x2-shift"></a>
## 移位

- [x] `C_u32x2 C_u32x2::operator<<(int shift) const` · F019:289–304 ↔ F050:102。非零登记 `otMmDWordsShiftLeft` 并记录计数；零登记同宽复制到新目标。
- [x] `C_u32x2 C_u32x2::operator<<(C_u32x2 const& src) const` · F019:320–327 ↔ F050:101。登记同一左移类别，但计数取输入对象标识；未见零值分支或选取计数分量的本地逻辑。
- [x] `C_u32x2& C_u32x2::operator<<=(int shift)` · F019:342–352 ↔ F050:103。非零用原标识作输入及目标并记录左移计数；零不登记，两路均返回 `*this`。
- [x] `C_u32x2 C_u32x2::operator>>(int shift) const` · F019:367–383 ↔ F050:105。非零登记逻辑右移类别 `otMmDWordsShiftRight` 并记录计数；零登记同宽复制到新目标。
- [x] `C_u32x2& C_u32x2::operator>>=(int shift)` · F019:398–408 ↔ F050:106。非零用原标识作输入及目标并记录右移计数；零不登记，两路均返回 `*this`。

**静态对照（未运行）：** 对 `[0x80000001, 3]`，立即数 0 应保值；左移 1 期望 `[2, 6]`，逻辑右移 1 期望 `[0x40000000, 1]`，可区分跨分量进位及符号填充；再核 31 位边界。对象计数分别用 `[1, 0]`、`[1, 1]`，以区分整宽共用计数与逐分量计数，不从包装类型推定其解释。非零立即数在本体没有范围校验；负值及大于等于 32 的结果、配置绑定和实际执行均待证，不据此推导错误或失败行为。

<a id="j-u32x2-closeout"></a>
## 类末有限静态对账

| 物理文件 | 既有 Reviewed | 本轮净增 | 累计 / 本类定义 | 余项 |
|---|---:|---:|---:|---:|
| F019 | 13 | 6 | 19 / 19 | 0 |
| F050 | 31 | 6 | 37 / 37 | 0 |
| F047（仅本类） | 0 | 2 | 2 / 2 | 0 |
| 合计 | 44 | 14 | 58 / 58 | 0 |

F050:42–120 的 21 条配对声明（19 条对 F019、2 条对 F047）不重计；F050 的本类内联 37 条。F019/F050 组内物理定义 **56/56**，F047 两条只计其原物理组，本表按限定类型汇总，不再叠加到模块计数。对 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 的 `C_u32x2::` 限定名检索仅定位上述定义文件；F051:148、168 只是注释，实际定义限定为 `C_u32x4`。不计隐式或继承成员；`u32x2` 仍是零显式方法的布局支持。有限显式本体完整 **1 类**、局部 **0 类**，未绑定声明 **0 条**。

沿用 x86 条件与有效当前程序前提；本轮本体未见本地错误恢复分支。续记 [NE01](#j-u32x2-ne01)：在 `WpfGfxShape/Code/WpfGfxShape` 检索打包名、`otMmDWordsPackSS`、`R_u32x2`、左右移位类别和左移运算符，未命中文本；C2 仍仅为邻近入口，不判缺实现。后续需从实际消费者核对夹限与顺序、引用来源和寿命、移位计数及配置/ABI。正式门不动，Confirmed / NotImplemented 无新增，四格 NotRun，Stage3GlobalLocked。下一类仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
