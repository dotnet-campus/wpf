# J-C_u32x4 · F020/F051 · 有限静态证据账

[组任务](checklist-002.md#j-u32x4-task) · [模块现行账](index.md#j-u32x4-local) · [F020](../../inventory/m06-effects/files-001.md#L31) / [F051](../../inventory/m06-effects/files-002.md#L23)。按物理文件、定义位置及完整限定签名记键；配对声明不重计。

<a id="j-u32x4-init"></a>

## 布局与初始化／赋值

先回连 [J-XmmValue](support-j-public.md#j-xmmvalue)：F038:26–30 在有效当前程序中取得 `vtXmm` 标识并置入 `m_ID`，不填充分量。F086:36、45、54 只作为 `C_u32x4` 引用视图的接口线索，不是构造、复制或数值转换；不领取这些视图定义或重计基类键。

F051:26–29 的 `u32x4` 只声明 `UINT32 data[4]`，按数组下标排列四个 32 位无符号分量（有效载荷 128 位），零显式方法。`C_u32x4` 在 F051:42–45 公开派生 `C_XmmValue`，整段类声明（42–142）无自有实例字段或显式对齐声明。值宽不证明包装对象的大小、对齐、字节序或 ABI。F020:15 包含 `precomp.h`，F081:32、35 先后包含 `XmmValue.h`、`C_u32x4.h`，F009:69 列出 `C_u32x4.cpp`；仅为源码与项目文本，不证明实际配置已绑定。

**B01 · 默认与对象来源（5 键）**

- [x] `C_u32x4::C_u32x4()` · F051:45。空本体走基类默认构造；只建立标识，不保证四分量为零。
- [x] `C_u32x4::C_u32x4(C_u32x4 const& src)` · F020:28–32 ↔ F051:47。登记整值复制，以新对象标识为目标、源标识为输入，不复制标识本身。
- [x] `C_u32x4 const& C_u32x4::operator=(C_u32x4 const& src)` · F020:45–51 ↔ F051:48。登记整值复制到已有目标，返回目标的 const 引用；不重建标识，无本地自赋值短路。
- [x] `C_u32x4::C_u32x4(C_u32 const& src)` · F020:64–68 ↔ F051:50。以源标识登记单个 32 位值装入新目标；本体不逐分量写值。
- [x] `C_u32x4& C_u32x4::operator=(C_u32 const& src)` · F020:81–87 ↔ F051:51。登记单个 32 位值装入已有目标，保留标识，返回可变目标引用。

**B02 · 内存值来源（4 键）**

- [x] `C_u32x4::C_u32x4(u32x4 const& src)` · F020:101–107 ↔ F051:53。为新目标登记整组四分量装入，来源为 `RefType_Static` 与 `SnapData(src)` 返回的位置。
- [x] `C_u32x4& C_u32x4::operator=(u32x4 const& src)` · F020:121–129 ↔ F051:54。同样登记四分量来源，目的为已有标识，返回可变目标引用。
- [x] `C_u32x4::C_u32x4(UINT32 const& src)` · F020:143–149 ↔ F051:56。以同样的静态来源方式登记单个无符号 32 位值装入新目标。
- [x] `C_u32x4& C_u32x4::operator=(UINT32 const& src)` · F020:163–171 ↔ F051:57。登记单个无符号 32 位值装入已有目标，保留标识，返回可变目标引用。

四条内存来源本体在调用时将 `SnapData(src)` 返回的位置写入来源描述，不直接保存调用方引用；`RefType_Static` 是登记类别，不要求源对象声明为 `static`。只核包装层，实际快照独立性和寿命未证。八条 F020 本体均依赖有效当前程序，未见本地失败返回或恢复分支。

<a id="j-u32x4-ne01"></a>

**J-U32X4-NE01（M06，验收待证；以下判据均未运行）：** 四分量整值取 `[0x01234567, 0x80000001, 0xFFFFFFFF, 7]` 核下标顺序及位值；同型复制应保留源，构造与赋值分别使用新目标和已有目标标识，赋值返回目标引用。两种标量来源用 `0x80000001`；普通低分量装入的验收期望为 `[0x80000001, 0, 0, 0]`，赋值前令其余分量非零以区分清零、保留、广播和符号扩展。包装本体只证明登记单字装入，不证明高分量结果。内存来源登记后改写原值，以核最终取值是否独立；实际配置、调用者合同、布局／ABI、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 均待证。

<a id="j-u32x4-reconcile"></a>

## 本片对账边界

只纳入 F051:26–57 与 F020:28–171 的布局／初始化签名窗。B01 为 F051 1、F020 4，B02 为 F020 4；8 条 F051 配对声明不重计。后续数值定义未领取，完整方法分母仍为 Unknown / MethodInventoryIncomplete。F051:73、85 只回连 [F048:127–128 原物理定义账](methods-j-u16x8.md#j-u16x8-closeout)，两条原定义不并入本片，后续审查见 [B05](#j-u32x4-pack)。

本片净增 **9 条 SourceLocated / Reviewed**（F020 8、F051 1），仅签名窗 **9/9**；显式本体完整 **0 类**、局部 **1 类**。Confirmed / NotImplemented 净增 0。正式门未勾；x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。调度仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u32x4-object-binary"></a>

## B03 · 普通同型右项按值运算及直接助手（10 键）

本片只收 `C_u32x4 const&` 右项且返回 `C_u32x4` 的普通二元运算。以下为包装层登记行为，依赖有效当前程序，不是运行结果。

- [x] `C_u32x4 C_u32x4::operator+(C_u32x4 const& other) const` · F051:59，选择 `otXmmDWordsAdd`。
- [x] `C_u32x4 C_u32x4::operator-(C_u32x4 const& other) const` · F051:60，选择 `otXmmDWordsSub`，左、右输入顺序不交换。
- [x] `C_u32x4 C_u32x4::operator==(C_u32x4 const& other) const` · F051:61，选择 `otXmmDWordsEqual`，返回向量包装值而非 `bool`。
- [x] `C_u32x4 C_u32x4::operator&(C_u32x4 const& other) const` · F051:62，选择 `otXmmIntAnd`。
- [x] `C_u32x4 C_u32x4::operator|(C_u32x4 const& other) const` · F051:63，选择 `otXmmIntOr`。
- [x] `C_u32x4 C_u32x4::operator^(C_u32x4 const& other) const` · F051:64，选择 `otXmmIntXor`。
- [x] `C_u32x4 C_u32x4::operator*(C_u32x4 const& other) const` · F051:65，先调用 `AssertSSE41()`，再选择 `otXmmIntMul`；本体没有回退分支。
- [x] `C_u32x4 C_u32x4::BinaryOperation(OpType ot, C_u32x4 const& other) const` · F020:183–190 ↔ F051:137。用新临时对象标识作结果，按左项 `GetID()`、右项 `other.m_ID` 顺序登记，返回临时值；未把任一输入标识作目标，也不登记内存右项。
- [x] `C_u32x4 C_u32x4::Max(C_u32x4 const& other) const` · F020:732–746 ↔ F051:66。当前程序标志 `m_fUseSSE41` 为真时走同型助手登记 `otXmmDWordsUnsignedMax`；否则两边各加四分量 `0x80000000`，以有符号视图比较偏移后的右项大于左项，再交给 `Blend(other, mask)`。
- [x] `C_u32x4 C_u32x4::Min(C_u32x4 const& other) const` · F020:757–771 ↔ F051:67。标志为真时登记 `otXmmDWordsUnsignedMin`；否则同样偏移并使用有符号视图，比较顺序反转为左项大于右项，再交给 `Blend(other, mask)`。

`AssertSSE41()` 只作[支持回连](support-j-public.md#j-variable)：F020:675–683 的 `DBG` 分支断言当前程序及其标志，F084:65–69 的非 `DBG` 本体为空；不计入本片，不等同于运行时能力探测。B03 对 Max/Min 的静态右项加法、有符号视图、比较及 Blend 只核调用边；`Blend` 本体在 [B09](#j-u32x4-remaining) 计一次。

<a id="j-u32x4-ne02"></a>

**J-U32X4-NE02（M06，验收待证；未运行）：** 取左 `[0xFFFFFFFF, 0, 0x80000000, 7]`、右 `[2, 1, 0x7FFFFFFF, 7]`。逐分量判据：加 `[1, 1, 0xFFFFFFFF, 14]`，减 `[0xFFFFFFFD, 0xFFFFFFFF, 1, 0]`，等号 `[0, 0, 0, 0xFFFFFFFF]`，与 `[2, 0, 0, 7]`，或 `[0xFFFFFFFF, 1, 0xFFFFFFFF, 7]`，异或 `[0xFFFFFFFD, 1, 0xFFFFFFFF, 0]`，乘积低 32 位 `[0xFFFFFFFE, 0, 0x80000000, 49]`。验收还应区分新结果与未被覆盖的输入，并在满足程序配置前提时核对乘法。Max/Min 两标志分支应分别同得 `[0xFFFFFFFF, 1, 0x80000000, 7]` 和 `[2, 0, 0x7FFFFFFF, 7]`；此处仅给普通数值预期，实际配置、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 待证。

**B03 对账：** 净增 **10 条 SourceLocated / Reviewed**（F051 7、F020 3），F051:66–67、137 三条配对声明不重计。J-C_u32x4 已核两片累计 **19 条**（F051 8、F020 11），仅已领取签名窗 **19/19**；完整方法分母仍为 Unknown / MethodInventoryIncomplete，完整 **0 类**、局部 **1 类**。不纳入扩宽乘法、交错、打包、静态／引用右项、复合赋值或移位；F048 两条打包原定义不计入 B03，后续审查见 [B05](#j-u32x4-pack)。Confirmed / NotImplemented 净增 0；正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u32x4-wide-interleave"></a>

## B04 · 扩宽乘法、交错与相邻四字值右项（14 键）

- [x] `C_u64x2 C_u32x4::UnsignedMul(C_u32x4 const& other) const` · F051:159–163 ↔ :69；登记 `otXmmDWordsUnsignedMul`。注释合同为无符号 32×32→64，只用分量 0、2，分别形成低、高 64 位结果；本体无 `AssertSSE41()`。
- [x] `C_u64x2 C_u32x4::SignedMul(C_u32x4 const& other) const` · F051:211–216 ↔ :70；先 `AssertSSE41()`，再登记 `otXmmDWordsSignedMul`。同样只用分量 0、2，按有符号解释输入；返回的 `C_u64x2` 承载结果位型。沿用 B03 的断言条件；注释中的替代算法不是本体回退。
- [x] `C_u64x2 C_u32x4::InterleaveLow(C_u32x4 const& other) const` · F051:71；对象右项，登记 `otXmmDWordsInterleaveLow`。
- [x] `C_u64x2 C_u32x4::InterleaveHigh(C_u32x4 const& other) const` · F051:72；对象右项，登记 `otXmmDWordsInterleaveHigh`。
- [x] `C_u32x4 C_u32x4::operator+(u32x4 const& src) const` · F051:75；登记 `otXmmDWordsAdd`。
- [x] `C_u32x4 C_u32x4::operator-(u32x4 const& src) const` · F051:76；登记 `otXmmDWordsSub`，当前对象在左。
- [x] `C_u32x4 C_u32x4::operator==(u32x4 const& src) const` · F051:77；登记 `otXmmDWordsEqual`，返回向量而非 `bool`。
- [x] `C_u32x4 C_u32x4::operator&(u32x4 const& src) const` · F051:78；登记 `otXmmIntAnd`。
- [x] `C_u32x4 C_u32x4::operator|(u32x4 const& src) const` · F051:79；登记 `otXmmIntOr`。
- [x] `C_u32x4 C_u32x4::operator^(u32x4 const& src) const` · F051:80；登记 `otXmmIntXor`。
- [x] `C_u32x4 C_u32x4::operator*(u32x4 const& src) const` · F051:81；先 `AssertSSE41()` 再登记 `otXmmIntMul`，与 B03 同为逐分量乘积低 32 位合同，不是扩宽。
- [x] `C_u64x2 C_u32x4::InterleaveLow(u32x4 const& src) const` · F051:83；值右项，登记 `otXmmDWordsInterleaveLow`。
- [x] `C_u64x2 C_u32x4::InterleaveHigh(u32x4 const& src) const` · F051:84；值右项，登记 `otXmmDWordsInterleaveHigh`。
- [x] `C_u32x4 C_u32x4::BinaryOperation(OpType ot, u32x4 const& src) const` · F020:202–211 ↔ F051:138；登记新临时目标与左项标识，右项以 `RefType_Static` 和 `SnapData(src)` 返回的位置登记，随后返回临时值。不是把调用方引用写入登记；快照独立性与寿命未证。

对象右项复用 B03 的 F020:183–190，不重计；两助手均依赖有效当前程序，不把输入标识用作输出目标，入口未见本地失败返回或恢复分支。六个 `C_u64x2` 入口从 `C_u32x4` 助手结果经 F086:35 的继承引用转换取得同宽视图，再由 F054:47／F023:28–32 同型复制构造按值返回（复制登记 `otXmmAssign`）；不返回视图引用，也不靠转换逐分量扩宽。F054:26–29 的 `qwords[2]` 只佐证双 64 位值布局，不证明包装对象 ABI、内存字节序或对齐；跨组支持不计。

<a id="j-u32x4-ne03"></a>

**J-U32X4-NE03（M06，验收待证；未运行）：** 取左 `[0xFFFFFFFF, 0x11, 0x80000000, 0x33]`、右 `[2, 0x55, 0xFFFFFFFF, 0x77]`。扩宽乘法按低、高 64 位记：无符号 `[0x00000001FFFFFFFE, 0x7FFFFFFF80000000]`，有符号 `[0xFFFFFFFFFFFFFFFE, 0x0000000080000000]`；仅替换两输入的分量 1、3 时，两种乘积各自应不变。交错按逻辑 32 位分量由低到高记：Low 为 `[0xFFFFFFFF, 2, 0x11, 0x55]`，High 为 `[0x80000000, 0xFFFFFFFF, 0x33, 0x77]`；每相邻两字构成一个 64 位结果，先左后右，两个右项来源应一致。F051:75–81 用 [NE02](#j-u32x4-ne02) 的相同输入核两类右项结果一致；登记后改写值源以区分快照与取用原值。实际配置、快照独立性、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 仍待证。

**B04 对账：** 净增 **14 条 SourceLocated / Reviewed**（F051 13、F020 1），F051:69–70、138 三条配对声明不重计；累计 **33/33** 仅限已领取签名窗（F051 21、F020 12）。完整 **0 类**、局部 **1 类**；完整方法分母仍为 Unknown / MethodInventoryIncomplete。F051:73、85 对应 F048:127–128 的打包不计入 B04，后续审查见 [B05](#j-u32x4-pack)；引用右项、复合赋值、移位等不纳入。Confirmed / NotImplemented 净增 0，正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u32x4-pack"></a>

## B05 · 有符号分量饱和打包（2 键）

两条独立定义键及勾选状态仅见 [F048 原物理账](methods-j-u16x8.md#j-u32x4-pack-physical)；限定类型均为 `C_u32x4`，F051:73、85 仅为配对声明。

- F048:127（对象右项）选择 `otXmmDWordsPackSS`，复用 B03 的 F020:183–190，以新临时标识为目标，先登记当前对象标识、再登记 `other` 标识。
- F048:128（四字内存值右项）选择同一操作，复用 B04 的 F020:202–211，左项仍为当前对象标识，右项以 `RefType_Static` 和 `SnapData(src)` 的位置登记，而非保存调用方引用；快照独立性和寿命待证。

普通分量合同：把每个输入的四个 32 位分量按有符号二补码解释，独立夹到 `[-32768, 32767]`，写为 16 位结果位型；不是无符号夹紧，也不是取低 16 位。逻辑下标 0–3 取左项的 0–3，4–7 取右项的 0–3，各自保持顺序。F051:26–29 的 `UINT32 data[4]` 和 F048:26–29 的 `UINT16 words[8]` 只佐证输入／输出的逻辑分量布局，均承载 128 位有效载荷，不证明包装对象的 ABI、对齐或物理字节序。

两个入口都是 `const`，按值返回 `C_u16x8`。`C_u32x4` 助手结果经 F086:37 的继承引用转换提供同宽视图，再由 F048:47／F017:28–32 的同型复制构造取得返回值（登记 `otXmmAssign`）；不向调用方返回引用，视图转换也不负责饱和。包装本体仅登记操作，不逐分量计算，不以任一输入标识为结果目标；依赖有效当前程序，无本地失败返回或回退。已审助手和跨组支持不重计。

<a id="j-u32x4-ne04"></a>

**J-U32X4-NE04（M06，验收待证；未运行）：** 左 `[0xFFFF7FFF, 0xFFFF8000, 0xFFFFFFFF, 0]`、右 `[1, 0x00007FFF, 0x00008000, 0x7FFFFFFF]`。两种右项均预期按逻辑下标返回 `[0x8000, 0x8000, 0xFFFF, 0x0000, 0x0001, 0x7FFF, 0x7FFF, 0x7FFF]`，且不覆盖输入。实际配置、快照独立性、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 仍待证。

**B05 对账：** 净增 **2 条 SourceLocated / Reviewed**（均属 F048）；限定类型累计 **35/35**，仅限已领取签名窗（F020 12、F051 21、F048 2），其中本组物理文件仍为 33 条。F048 两条亦呈现在原物理组对账中，汇总只计一次。B05 不含复合赋值、引用右项和移位；完整 **0 类**、局部 **1 类**，完整方法分母仍为 Unknown / MethodInventoryIncomplete。Confirmed / NotImplemented 净增 0，正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u32x4-compound"></a>

## B06 · 普通复合赋值与直接助手（14 键）

- [x] `C_u32x4& C_u32x4::operator+=(C_u32x4 const& other)` · F051:87，登记 `otXmmDWordsAdd`。
- [x] `C_u32x4& C_u32x4::operator-=(C_u32x4 const& other)` · F051:88，登记 `otXmmDWordsSub`，当前对象为被减数。
- [x] `C_u32x4& C_u32x4::operator&=(C_u32x4 const& other)` · F051:89，登记 `otXmmIntAnd`。
- [x] `C_u32x4& C_u32x4::operator|=(C_u32x4 const& other)` · F051:90，登记 `otXmmIntOr`。
- [x] `C_u32x4& C_u32x4::operator^=(C_u32x4 const& other)` · F051:91，登记 `otXmmIntXor`。
- [x] `C_u32x4& C_u32x4::operator*=(C_u32x4 const& other)` · F051:92，先 `AssertSSE41()`，再登记 `otXmmIntMul`。
- [x] `C_u32x4& C_u32x4::operator+=(u32x4 const& src)` · F051:94，登记 `otXmmDWordsAdd`。
- [x] `C_u32x4& C_u32x4::operator-=(u32x4 const& src)` · F051:95，登记 `otXmmDWordsSub`，当前对象为被减数。
- [x] `C_u32x4& C_u32x4::operator&=(u32x4 const& src)` · F051:96，登记 `otXmmIntAnd`。
- [x] `C_u32x4& C_u32x4::operator|=(u32x4 const& src)` · F051:97，登记 `otXmmIntOr`。
- [x] `C_u32x4& C_u32x4::operator^=(u32x4 const& src)` · F051:98，登记 `otXmmIntXor`。
- [x] `C_u32x4& C_u32x4::operator*=(u32x4 const& src)` · F051:99，先 `AssertSSE41()`，再登记 `otXmmIntMul`。
- [x] `C_u32x4& C_u32x4::BinaryAssignment(OpType ot, C_u32x4 const& other)` · F020:223–229 ↔ F051:139。目标和左输入使用同一 `GetID()`，右输入为 `other.GetID()`；右项与左项是同一对象时，也按原顺序登记，不另设短路。
- [x] `C_u32x4& C_u32x4::BinaryAssignment(OpType ot, u32x4 const& src)` · F020:241–249 ↔ F051:140。同一 `GetID()` 作目标和左输入；右项登记为 `RefType_Static`，位置来自 `SnapData(src)`，不直接登记调用方引用。快照独立性与寿命待证。

两助手依赖有效当前程序；都返回可变 `*this` 引用，保留对象标识，不像 B03–B04 的按值运算那样建立临时结果。包装层只登记向原目标写回，不当场修改四个数值分量，也不以不同对象的右项作目标。本地无失败返回或恢复分支；两条乘法的断言沿用 [B03](#j-u32x4-object-binary) 的配置边界，不计支持键，不代表运行时能力探测或回退。

<a id="j-u32x4-ne05"></a>

**J-U32X4-NE05（M06，验收待证；未运行）：** 每项从 [NE02](#j-u32x4-ne02) 的同一对输入重置左右值，分别核两类右项的加、减、与、或、异或及乘积低 32 位。加减按分量模 `2^32` 写回；两类右项结果应与 NE02 对应按值结果一致，但此处须写回原左目标、返回左对象引用，且不同对象的右项不被覆盖。对象自别名另核 `a -= a`、`a ^= a` 应写回四个零；值右项另核登记后改写源数据是否影响最终取值。实际配置、快照独立性、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 待证。

**B06 对账：** 净增 **14 条 SourceLocated / Reviewed**（F051 12、F020 2），F051:139–140 配对声明不重计。限定类型累计 **49/49**，仅限已领取签名窗（F020 14、F051 33、F048 2），本组物理定义 **47 条**，F048 原物理键不重复汇总。引用右项与移位不纳入。完整 **0 类**、局部 **1 类**，完整方法分母仍为 Unknown / MethodInventoryIncomplete。Confirmed / NotImplemented 净增 0，正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u32x4-reference"></a>

## B07 · 普通引用右项按值运算及直接助手（8 键）

- [x] `C_u32x4 C_u32x4::operator+(R_u32x4 const& ref) const` · F051:101，转交 `otXmmDWordsAdd`。
- [x] `C_u32x4 C_u32x4::operator-(R_u32x4 const& ref) const` · F051:102，转交 `otXmmDWordsSub`，当前对象为左项，引用值为右项。
- [x] `C_u32x4 C_u32x4::operator==(R_u32x4 const& ref) const` · F051:103，转交 `otXmmDWordsEqual`，返回向量包装值而非 `bool`。
- [x] `C_u32x4 C_u32x4::operator&(R_u32x4 const& ref) const` · F051:104，转交 `otXmmIntAnd`。
- [x] `C_u32x4 C_u32x4::operator|(R_u32x4 const& ref) const` · F051:105，转交 `otXmmIntOr`。
- [x] `C_u32x4 C_u32x4::operator^(R_u32x4 const& ref) const` · F051:106，转交 `otXmmIntXor`。
- [x] `C_u32x4 C_u32x4::operator*(R_u32x4 const& ref) const` · F051:107，先调用 `AssertSSE41()`，再转交 `otXmmIntMul`；配置边界沿用 [B03](#j-u32x4-object-binary)，无本地回退。
- [x] `C_u32x4 C_u32x4::BinaryReference(OpType ot, R_u32x4 const& ref) const` · F020:261–265 ↔ F051:141。直接返回 `ref.BinaryOperation(*this, ot)` 的按值结果；不反转减法两项，不先把右引用转换为向量值，不在本地读取、快照或回写，也无本地错误返回。

仅追到调用边确认返回与左右项：F074:27–30 连接 `R_void<R_u32x4, C_u32x4>`；F064:170–194 的模板入口用新结果标识作目标、`src.GetID()` 作左输入、引用描述作右输入，并返回结果。F074/F064 是跨组佐证，不领取、不勾、不计；不展开地址生成、独立访存或下游实现。

<a id="j-u32x4-ne06"></a>

**J-U32X4-NE06（M06，验收待证；未运行）：** 用有效引用指向 [NE02](#j-u32x4-ne02) 的右向量，普通加、减、等号、与、或、异或及满足配置前提时的乘积低 32 位，应逐项与该同型右项的预期一致。首分量左减右应为 `0xFFFFFFFD`，可区分左右反转；等号应返回四分量掩码 `[0, 0, 0, 0xFFFFFFFF]`。可用内容不同的相邻向量对照选中右项，并核对结果为新值、左右输入不被回写。实际取值、引用有效期、配置、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 待证。

**B07 对账：** 净增 **8 条 SourceLocated / Reviewed**（F051 7、F020 1）；F051:141 配对声明不重计。限定类型累计 **57/57**，仅限已领取签名窗（F020 15、F051 40、F048 2）；本组物理定义 **55 条**，F048 两条仍只计原物理账。完整 **0 类**、局部 **1 类**，完整方法分母仍为 Unknown / MethodInventoryIncomplete。Confirmed / NotImplemented 净增 0；正式门不动，四格 NotRun，Stage3GlobalLocked。

**B07 交接：** 移位已由 [B08](#j-u32x4-shift) 实际续接；其他同类职责已由 [B09](#j-u32x4-remaining) 续接。

<a id="j-u32x4-shift"></a>

## B08 · 普通移位、返回与回写（6 键）

仅领取 F051:109–116 对应的 F020 定义。回写指向收集器登记的当前对象标识，不是本体直接写入向量内存。

- [x] `C_u32x4 C_u32x4::operator<<(C_u32x4 const& src) const` · F020:326–333 ↔ F051:109。登记 `otXmmDWordsShiftLeft`，新标识作目标、当前对象与 `src` 标识依次作输入，返回新包装值；不设置 `m_shift`、不判零或回写输入。包装层只证明传入第二操作数，不证明计数从哪些分量取得。
- [x] `C_u32x4 C_u32x4::operator<<(int shift) const` · F020:292–307 ↔ F051:110。非零登记分量左移 `otXmmDWordsShiftLeft` 并写 `m_shift`；零登记 `otXmmAssign`。两支均以新标识作目标，返回新包装值，不回写源。
- [x] `C_u32x4& C_u32x4::operator<<=(int shift)` · F020:351–361 ↔ F051:111。非零登记 `otXmmDWordsShiftLeft` 并写 `m_shift`，源和目标均为当前标识；零不取得当前程序、不登记。两支均返回 `*this` 的可变引用。
- [x] `C_u32x4 C_u32x4::operator>>(int shift) const` · F020:379–395 ↔ F051:113。非零登记分量逻辑右移 `otXmmDWordsShiftRight` 并写 `m_shift`；零登记 `otXmmAssign`。两支均以新标识作目标，返回新包装值，不回写源。
- [x] `C_u32x4& C_u32x4::operator>>=(int shift)` · F020:413–423 ↔ F051:114。非零登记 `otXmmDWordsShiftRight` 并写 `m_shift`，源和目标均为当前标识；零不取得当前程序、不登记。两支均返回 `*this` 的可变引用。
- [x] `C_u32x4& C_u32x4::ShiftRight()` · F020:450–456 ↔ F051:116。以当前标识作源和目标登记 `otXmmDWordsShiftRight32`，返回 `*this` 的可变引用。按 F020:430–437 的注释，这是整个向量移动一个 32 位分量，预期 `[d1, d2, d3, 0]`，不是各分量右移 32 位。

登记操作依赖有效当前程序；四个 `int` 重载在本体中只区分零与非零，未对非零计数作范围校验或归一化。未向下游追踪计数解释或执行实现。

<a id="j-u32x4-ne07"></a>

**J-U32X4-NE07（M06，验收待证；未运行）：** 用 `[0x80000001, 2, 4, 8]` 区分右移一位 `[0x40000000, 1, 2, 4]` 与移一整个分量 `[2, 4, 8, 0]`。左右移均核零计数时按值路径登记复制、复合赋值路径不登记；非零分别核源不回写与当前标识回写，并核返回值／引用身份。向量计数来源、负数与超宽计数合同、实际配置、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 均待证。

**B08 对账：** 净增 **6 条 SourceLocated / Reviewed**（F020 6、F051 0）；六条 F051 配对声明不重计。限定类型累计 **63/63**，仅限已领取签名窗（F020 21、F051 40、F048 2）；本组已审物理定义 **61 条**，F048 两条仍只计原物理账。完整 **0 类**、局部 **1 类**；完整方法分母仍为 Unknown / MethodInventoryIncomplete。Confirmed / NotImplemented 净增 0；正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u32x4-remaining"></a>

## B09 · 普通取反、转换、分量及混合（9 键）

- [x] `C_XmmValue C_u32x4::operator~() const` · F020:495–500 ↔ F051:118。用四个 `0xFFFFFFFF` 作静态值右项，复用 [B04](#j-u32x4-wide-interleave) 的值右项助手登记 `otXmmIntNot`，预期逐位取反；按值返回 `C_XmmValue`，不回写源。助手不重计。
- [x] `C_f32x4 C_u32x4::ToFloat4() const` · F020:471–478 ↔ F051:120。用新浮点包装标识作目标，登记 `otXmmDWordsToFloat4`，按值返回。F020:463–465 的注释描述转成整数，与本体返回类型及登记类别方向不符；不能据此确定高位为 1 的输入采用何种数值解释，以及舍入行为。
- [x] `C_f32x4 C_u32x4::As_f32x4() const` · F020:267–274 ↔ F051:121。把当前标识作为输入，以新浮点包装标识为目标登记 `otXmmAssign`；是同宽位型转交，不是数值转换，也不返回对源的视图引用。
- [x] `C_u32x4 C_u32x4::Shuffle(UINT8 uOrder) const` · F020:531–539 ↔ F051:123。登记 `otXmmDWordsShuffle` 到新标识，原样保存 `uOrder`。按 F020:511–515 的合同，结果下标 `i` 取源下标 `(uOrder >> (2*i)) & 3`，由低到高每两位选择一项。
- [x] `C_u32x4 C_u32x4::ReplicateElement(UINT32 uIndex) const` · F051:124–129。先 `WarpAssert(uIndex < 4)`，再把 `uIndex * 0x55` 窄化为 `UINT8` 交给 `Shuffle`；合法下标 0–3 产生 `00/55/AA/FF` 四种选择值，把同一分量复制到四个位置。无本地失败返回，不把越界当成取模合同。
- [x] `C_u32 C_u32x4::GetElement(UINT32 uIndex) const` · F020:550–558 ↔ F051:131。新标量作目标，登记 `otXmmDWordsGetElement`，保存 `uIndex & 3`；本体不直接读内存，也不检查 `m_fUseSSE41`。
- [x] `C_u32 C_u32x4::ExtractElement(UINT32 uIndex) const` · F020:570–579 ↔ F051:132。断言当前程序的 `m_fUseSSE41`，向新标量登记 `otXmmDWordsExtractElement`，保存 `uIndex & 3`；无本地回退。
- [x] `C_u32x4 C_u32x4::InsertElement(C_u32 const& src, UINT32 uIndex) const` · F020:581–590 ↔ F051:133。断言同一程序标志，以当前向量、标量 `src` 为两输入登记 `otXmmDWordsInsertElement` 到新向量，保存 `uIndex & 3`；预期仅替换所选分量，无本地回退或输入回写。
- [x] `C_u32x4 C_u32x4::Blend(C_u32x4 const& src, C_u32x4 const& mask) const` · F020:703–721 ↔ F051:134。标志为真时依次传当前值、`src`、`mask` 登记 `otXmmBytesBlend`；否则分别登记 `src & mask` 和反掩码与当前值，再按位或写入新结果。按 F020:691–700，调用方须保证每个 32 位掩码分量全零或全一；两支只在该合同下比较，不外推任意掩码等价。本体不验证掩码，不回写输入。

上述操作依赖有效当前程序；下标掩码、断言和程序标志只说明本地登记行为，不代表调用者约束或实际运行配置已证。

<a id="j-u32x4-ne08"></a>

**J-U32X4-NE08（M06，验收待证；未运行）：** 取 `a = [0x3F800000, 2, 0x80000000, 0xFFFFFFFF]`。取反期望 `[0xC07FFFFF, 0xFFFFFFFD, 0x7FFFFFFF, 0]`；`As_f32x4` 应保留四个原位型（首项为浮点 `1.0`）。另以 `[0, 1, 2, 3]` 核 `ToFloat4` 的数值转换；高位输入与舍入另核，不用冲突注释作判据。`Shuffle(0x1B)` 应反序，`ReplicateElement(2)` 应返回四个 `0x80000000`。在各自配置前提下，`GetElement(5)` 与 `ExtractElement(5)` 均应为 `2`，`InsertElement(9, 5)` 应为 `[0x3F800000, 9, 0x80000000, 0xFFFFFFFF]`。以 `[10, 20, 30, 40]` 作混合来源、`[0, 0xFFFFFFFF, 0, 0xFFFFFFFF]` 作掩码，两标志分支均应为 `[0x3F800000, 20, 0x80000000, 40]`。各项还应核输入不回写；实际配置、消费者结果及 [C2 映射](../../plans/m06-effects/mapping.md) 仍待证。

<a id="j-u32x4-closeout"></a>

## 类末有限静态对账

| 物理文件 | 既有 Reviewed | B09 净增 | 累计 / 本类定义 | 余项 |
|---|---:|---:|---:|---:|
| F020 | 21 | 8 | 29 / 29 | 0 |
| F051 | 40 | 1 | 41 / 41 | 0 |
| F048（仅本类） | 2 | 0 | 2 / 2 | 0 |
| 合计 | 63 | 9 | 72 / 72 | 0 |

B09 净增 **9 条 SourceLocated / Reviewed**。F051:42–142 类内有 39 条定义、33 条配对声明（29 条归 F020、2 条归 F048、2 条对应 F051 类外乘法内联定义）；配对声明均不重计。WpfGfx 范围内限定定义检索只落上述三个物理文件。F020/F051 本组物理定义 **70/70**；F048 两条仅见[原物理账](methods-j-u16x8.md#j-u32x4-pack-physical)，在类账归并，不重复计入模块。未绑定声明 **0 条**。排除隐式／继承成员、零显式方法的 `u32x4` 布局、其他限定类型及支持定义；不展开 `IntValueUnpacker`、`IntValuePacker`。[第三批原件](module-method-key-reconciliation-003.md#m06-u32x4-key-delta)曾将这两类的五条 F020 定义列为组内未审余差，现已由[五个独立签名框](module-static-signature-review.md#f020-value-records)审毕；上表仅记 `C_u32x4` 限定类型。F020 的 `DBG` 诊断与 F084 非 `DBG` 空体保留原物理归属，共一个签名，不计入上表。

有限显式本体完整 **1 类**、局部 **0 类**，不等于组或模块正式完成；M06 完整分母仍为 Unknown / MethodInventoryIncomplete。Confirmed / NotImplemented 净增 0；正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
