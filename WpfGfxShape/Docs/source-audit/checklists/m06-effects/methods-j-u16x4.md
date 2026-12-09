# J-C_u16x4 · F016/F047 · 有限静态证据账

[组任务](checklist-002.md#j-u16x4-task) · [现行汇总](index.md#j-u16x4-local) · [原队列](../../plans/m06-effects/queue-001.md#L37) · [F016](../../inventory/m06-effects/files-001.md#L27) / [F047](../../inventory/m06-effects/files-002.md#L19)。M06 未见既有 methodId，按物理定义位置去重，不新编。下列未特别限定的签名均属 `C_u16x4`。

<a id="j-u16x4-value"></a>
## 布局、构造与赋值

核读 F047:15–52、F016:15–95；其余行仅用于签名盘点。F047:26–29 的 `u16x4` 含 `UINT16 data[4]`，是按数组索引排列的四个 16 位无符号分量，逻辑有效载荷为 64 位；无显式方法。F047:42–117 的 `C_u16x4` 公开派生自 `C_MmValue`，没有本类数据成员或显式对齐声明。值的宽度不能当作包装对象的 `sizeof` 或 ABI 对齐保证。[MmValue 既有证据](support-j-public.md#j-mmvalue)仅支持基类登记 `vtMm` 标识，不证明值已初始化。

F016:17–343 的定义受 `WPFGFX_FXJIT_X86` 守卫；F047 本地只有 `#pragma once`，经 `SIMDJit.h`:22–30 在该宏分支包含，非该分支不从此入口包含；`Collector.vcxproj`:65 列 F016。这是文本关系，不是实际配置绑定证明。

- [x] `C_u16x4()` · F047:45。空体，无本地 lane 初始化；默认构造不能当作四 lane 全零。
- [x] `C_u16x4(C_u16x4 const& src)` · F016:30–34 ↔ F047:47。登记源标识到新对象标识的值复制，非复制包装标识本身。
- [x] `C_u16x4& operator=(C_u16x4 const& src)` · F016:47–53 ↔ F047:48。向现有目标标识登记复制，返回 `*this`；无单独自赋值分支。
- [x] `C_u16x4(u16x4 const& src)` · F016:67–73 ↔ F047:50。登记静态值装载，并用 `SnapData(src)` 的结果标示数据位置；本体不作逐 lane 转换。
- [x] `C_u16x4& operator=(u16x4 const& src)` · F016:87–95 ↔ F047:51。相同静态值装载路径，目的为现有标识并返回 `*this`。

**普通验收判据（未运行）：** 用索引顺序 `[0x0001, 0x8000, 0xFFFF, 0x0000]` 区分各 lane；从有效 `u16x4` 构造、赋值以及从已赋值的 `C_u16x4` 复制、赋值，预期保留四个位置和全位宽，不作符号扩展或重排。两种赋值均应返回左对象引用；自赋值预期值不变。不以默认构造的值为零作为前提。

<a id="j-u16x4-ne01"></a>
**J-U16X4-NE01（M06，验收待证）：** 登记体使用当前程序，依赖有效上下文和输入；本地无显式失败分支或错误返回。`SnapData` 边界之外的字节序、对齐、值快照与寿命、资源失败行为均未取证。以 `C_u16x4`、`u16x4`、`MmValue`、`Vector64<ushort>` 在 `WpfGfxShape/` 做有界文本检索，只见审计回链，未定位候选消费边；不排除异名，不能认定缺实现。后续需先核实际头/项目绑定与 `SnapData` 值边界，再定位候选读取和封装调用边，按上述合同判据取证。已勾项为 `SourceLocated / Reviewed`；映射和验收均为 `NeedsEvidence`，不是等价或通过。

<a id="j-u16x4-binary"></a>
## 值右项加减与比较

核读 F047:53–55、112 与 F016:107–114；沿用首片的 `WPFGFX_FXJIT_X86` 条件入口。方法只在当前程序登记运算，不在包装层读取或计算 lane。

- [x] `C_u16x4 operator+(C_u16x4 const& other) const` · F047:53，登记 `otMmWordsAdd`。
- [x] `C_u16x4 operator-(C_u16x4 const& other) const` · F047:54，登记 `otMmWordsSub`，左、右顺序不交换。
- [x] `C_u16x4 operator==(C_u16x4 const& other) const` · F047:55，登记 `otMmWordsEqual`，返回向量，非标量 `bool`。
- [x] `C_u16x4 BinaryOperation(OpType ot, C_u16x4 const& other) const` · F016:107–114 ↔ F047:112。新临时量为目的，`this` 和 `other` 依次为两源；返回临时量，不把任一源登记为目的。

**验收判据（未运行）：** 以 lane 索引顺序取 A=`[FFFF,0000,8000,1234]`、B=`[0001,0001,8000,1234]`（十六进制）。预期 A+B=`[0000,0001,0000,2468]`、A−B=`[FFFE,FFFF,0000,0000]`，不跨 lane 进借位；A==B=`[0000,0000,FFFF,FFFF]`，真 lane 全位为 1、假 lane 全位为 0，不将结果折叠成布尔值。两源值应不变。

<a id="j-u16x4-numeric"></a>
## 同组普通数值余项

核读 F047:56–65、69–80、84–94、102–115 的下列项及其配对定义；仍限本类，不展开引用、打包或后端实现。

- [x] `C_u16x4 operator&(C_u16x4 const& other) const` · F047:56，`otMmQWordAnd`。
- [x] `C_u16x4 operator|(C_u16x4 const& other) const` · F047:57，`otMmQWordOr`。
- [x] `C_u16x4 operator^(C_u16x4 const& other) const` · F047:58，`otMmQWordXor`。
- [x] `C_u16x4 AddSaturate(C_u16x4 const& other) const` · F047:60，`otMmWordsAddSat`。
- [x] `C_u16x4 SubSaturate(C_u16x4 const& other) const` · F047:61，`otMmWordsSubSat`。
- [x] `C_u32x2 MulAdd(C_u16x4 const& other) const` · F047:63，`otMmWordsMulAdd`。
- [x] `C_u32x2 InterleaveLow(C_u16x4 const& other) const` · F047:64，`otMmWordsInterleaveLow`。
- [x] `C_u32x2 InterleaveHigh(C_u16x4 const& other) const` · F047:65，`otMmWordsInterleaveHigh`。
- [x] `C_u16x4 operator+(u16x4 const& src) const` · F047:69，`otMmWordsAdd`。
- [x] `C_u16x4 operator-(u16x4 const& src) const` · F047:70，`otMmWordsSub`。
- [x] `C_u16x4 operator&(u16x4 const& src) const` · F047:71，`otMmQWordAnd`。
- [x] `C_u16x4 operator|(u16x4 const& src) const` · F047:72，`otMmQWordOr`。
- [x] `C_u16x4 operator^(u16x4 const& src) const` · F047:73，`otMmQWordXor`。
- [x] `C_u16x4 AddSaturate(u16x4 const& src) const` · F047:75，`otMmWordsAddSat`。
- [x] `C_u16x4 SubSaturate(u16x4 const& src) const` · F047:76，`otMmWordsSubSat`。
- [x] `C_u32x2 MulAdd(u16x4 const& src) const` · F047:78，`otMmWordsMulAdd`。
- [x] `C_u32x2 InterleaveLow(u16x4 const& src) const` · F047:79，`otMmWordsInterleaveLow`。
- [x] `C_u32x2 InterleaveHigh(u16x4 const& src) const` · F047:80，`otMmWordsInterleaveHigh`。
- [x] `C_u16x4 BinaryOperation(OpType ot, u16x4 const& src) const` · F016:126–135 ↔ F047:113。新临时量为目的，左为值标识，右标为 `RefType_Static`，位置由 `SnapData(src)` 提供。
- [x] `C_u16x4& operator+=(C_u16x4 const& other)` · F047:84，`otMmWordsAdd`。
- [x] `C_u16x4& operator-=(C_u16x4 const& other)` · F047:85，`otMmWordsSub`。
- [x] `C_u16x4& operator&=(C_u16x4 const& other)` · F047:86，`otMmQWordAnd`。
- [x] `C_u16x4& operator|=(C_u16x4 const& other)` · F047:87，`otMmQWordOr`。
- [x] `C_u16x4& operator^=(C_u16x4 const& other)` · F047:88，`otMmQWordXor`。
- [x] `C_u16x4& operator+=(u16x4 const& src)` · F047:90，`otMmWordsAdd`。
- [x] `C_u16x4& operator-=(u16x4 const& src)` · F047:91，`otMmWordsSub`。
- [x] `C_u16x4& operator&=(u16x4 const& src)` · F047:92，`otMmQWordAnd`。
- [x] `C_u16x4& operator|=(u16x4 const& src)` · F047:93，`otMmQWordOr`。
- [x] `C_u16x4& operator^=(u16x4 const& src)` · F047:94，`otMmQWordXor`。
- [x] `C_u16x4& BinaryAssignment(OpType ot, C_u16x4 const& other)` · F016:147–153 ↔ F047:114。左标识同时为目的和第一源，右为第二源，无同标识特判，返回 `*this`。
- [x] `C_u16x4& BinaryAssignment(OpType ot, u16x4 const& src)` · F016:165–173 ↔ F047:115。左标识同时为目的和第一源，静态右项位置仍由 `SnapData(src)` 提供，返回 `*this`。
- [x] `C_u16x4 operator*(C_u16x4 const& src) const` · F016:221–228 ↔ F047:102。`otMmWordsMul` 登记到新临时量。
- [x] `C_u16x4& operator*=(C_u16x4 const& src)` · F016:249–255 ↔ F047:103。相同操作登记回左标识，返回 `*this`。
- [x] `C_u16x4 operator<<(int shift) const` · F016:270–286 ↔ F047:105。零计数登记到新临时量的复制；非零登记左移并传入计数。
- [x] `C_u16x4 operator>>(int shift) const` · F016:301–316 ↔ F047:108。零计数同样复制；非零登记逻辑右移并传入计数。
- [x] `C_u16x4& operator>>=(int shift)` · F016:331–341 ↔ F047:109。零计数不登记；非零登记逻辑右移到原标识，两支均返回 `*this`。

**验收判据（未运行）：** 同一右项分别走包装值、静态值，预期共有操作逐位一致；复合赋值预期与对应非原地运算等值并返回左引用，自别名可用 `a-=a` / `a^=a` 检查。上例饱和加、减分别预期 `[FFFF,0001,FFFF,2468]`、`[FFFE,0000,0000,0000]`；按位结果以原始位型比较。乘法预期每 lane 仅保留低 16 位，按布局的四 lane 取值，不采用 F016 乘法注释的八次循环。`MulAdd` 用 `FFFF×1` 和 `8000×1` 区分符号解释并核相邻配对；交错用八个互异标签核低/高半区与左右顺序。三类方法的返回类型是 `C_u32x2`，本地只证明选择不同操作并经同一助手返回，不能确认结果分组/顺序。移位先核 0、1、15，逻辑右移 `8000 >> 1` 预期为 `4000`；本地无负计数或超宽计数校验，不据此保证结果或错误形态。

<a id="j-u16x4-ne02"></a>
**J-U16X4-NE02（M06，验收待证）：** 上述结果是验收判据而非运行结论。除零计数 `>>=` 外，本轮定义沿用首片的有效当前程序前提，无本地错误返回；静态右项沿用 [NE01](#j-u16x4-ne01) 的快照与寿命边界。对 `WpfGfxShape/Code` 有界检索 `C_u16x4`、`u16x4`、`MmWords(Add|Sub|Equal|Mul|Interleave|Shift)`、`Vector64<ushort>` 未见候选命中，不排除异名。后续先核实际配置及候选消费边，再按判据核 lane、掩码、饱和和计数边界；未确认映射，也不认定缺实现。

<a id="j-u16x4-reference"></a>
## 引用右项

五条内联均向本类的 `BinaryReference` 转交原右项并按值返回，沿用本组条件入口。以下只核包装层登记，不展开引用类型或后端。

- [x] `C_u16x4 operator+(R_u16x4 const& ref) const` · F047:96，`otMmWordsAdd`。
- [x] `C_u16x4 operator-(R_u16x4 const& ref) const` · F047:97，`otMmWordsSub`，左、右顺序不交换。
- [x] `C_u16x4 operator&(R_u16x4 const& ref) const` · F047:98，`otMmQWordAnd`。
- [x] `C_u16x4 operator|(R_u16x4 const& ref) const` · F047:99，`otMmQWordOr`。
- [x] `C_u16x4 operator^(R_u16x4 const& ref) const` · F047:100，`otMmQWordXor`。
- [x] `C_u16x4 BinaryReference(OpType ot, R_u16x4 const& ref) const` · F016:185–196 ↔ F047:116。向当前程序登记：新临时量为目的、当前值为左源、`ref.m_uBaseVarID` 为右源；原样转交 `m_refType` 和 `m_uDisplacement`，返回临时量。无本地解引用、快照、写回、参数校验或显式失败返回。

**验收判据（未运行）：** 复用[值右项的 A、B](#j-u16x4-binary)，让有效引用选中 B 并与不同的相邻值区分。五项结果应与同值的值右项逐位一致；加减不跨 lane 进借位，减法保持 A−B，两侧值不变。

<a id="j-u16x4-ne03"></a>
**J-U16X4-NE03（M06，验收待证）：** 本地只证明登记与转交；实际配置、有效引用的读取位置与寿命、五项数值行为及候选消费边仍待证。对 `WpfGfxShape/Code` 检索 `R_u16x4` 未命中，不排除异名，不认定缺实现。后续需先核引用来源及读取合同，再按上述判据取证；C2 仍为 NeedsEvidence。

## 物理文件内的另一限定类型

- [x] `C_u16x4 C_u32x2::PackSignedSaturate(C_u32x2 const& other) const` · F047:119 ↔ F050:69。
- [x] `C_u16x4 C_u32x2::PackSignedSaturate(u32x2 const& src) const` · F047:120 ↔ F050:80。

两条定义由 [`C_u32x2` 类批](methods-j-u32x2.md#j-u32x2-pack)有限 Reviewed，物理键只计 F047，F050 仅配对；不计入 `C_u16x4` 定义数。

<a id="j-u16x4-external"></a>

## 外置声明与待绑定（不计本地定义）

- [ ] `C_u8x8 PackSignedSaturate(C_u16x4 const& other) const` · F047:66 → F056:100。
- [ ] `C_u8x8 PackUnsignedSaturate(C_u16x4 const& other) const` · F047:67 → F056:101。
- [ ] `C_u8x8 PackSignedSaturate(u16x4 const& src) const` · F047:81 → F056:102。
- [ ] `C_u8x8 PackUnsignedSaturate(u16x4 const& src) const` · F047:82 → F056:103。
- [ ] `C_u16x4& operator<<=(int shift)` · F047:106；F016 无对应体，在 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 按空白容忍的类限定签名检索未命中。定义绑定留待核实际包含与调用，不认定缺实现。

F056:100–103 已由 [J-C_u8x8 的物理证据账](methods-j-u8x8.md#j-u16x4-pack-physical)逐签名有限审查，限定类型仍为 `C_u16x4`。上面四个未勾框仅为 F047 的配对声明，不重复计数或复审；`operator<<=` 定义绑定待证不变。

<a id="j-u16x4-closeout"></a>
## 同组局部对账

| 物理文件 | 本地显式定义 | 既有 Reviewed | `C_u32x2` 新增 | 累计 Reviewed | 未审定义 |
|---|---:|---:|---:|---:|---:|
| F016 | 14 | 14 | 0 | 14 | 0 |
| F047 | 39 | 37 | 2 | 39 | 0 |
| 合计 | 53 | 51 | 2 | 53 | 0 |

`C_u16x4` 的 51 条本地显式定义均已有限 Reviewed；含外置及待绑定声明的类账仍为完整 0 类、局部 1 类。余下两条物理定义已由 `C_u32x2` 类批审查，不转计 F050。F047 的 14 条本地配对声明不重计；4 条外置及 1 条待绑定声明均不进本地分母。`u16x4` 仅为布局支持，无显式方法；本组无本地自由函数、模板、可执行宏定义或显式析构，不计隐式与继承成员。验收及正式状态见[现行汇总](index.md#j-u16x4-local)，调度仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
