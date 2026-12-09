# J-C_u16x8 · F017/F048 · 有限静态证据账

[组任务](checklist-002.md#j-u16x8-task) · [模块现行账](index.md#j-u16x8-local) · [原队列](../../plans/m06-effects/queue-001.md#L38) · [F017](../../inventory/m06-effects/files-001.md#L28) / [F048](../../inventory/m06-effects/files-002.md#L20)。未见既有 methodId，按物理文件、限定类型、完整签名及条件去重，不另造编号。除另标限定类型外，签名均属 `C_u16x8`。

<a id="j-u16x8-first"></a>
## 声明、布局与首个有界内联片

F048:26–29 的 `u16x8` 只有 `UINT16 words[8]`，按索引表示八个 16 位无符号分量，逻辑值宽 128 位，零显式方法。F048:42–125 的 `C_u16x8` 公开派生 `C_XmmValue`，本类没有实例字段或显式对齐声明；值宽不是包装对象的 `sizeof`、对齐或 ABI 保证。[J-XmmValue 既有账](support-j-public.md#j-xmmvalue)仅提供基类前置证据，不重审基类。F048 本地为 `#pragma once`；`SIMDJit.h`:22–37 在短向量条件块之后共同包含 Xmm 头，F017:15 包含 `precomp.h`，`Collector.vcxproj`:66 文本列有 F017。两文件的方法定义未见本地条件编译分叉，不据此认定实际配置绑定或跨架构等价。

- [x] `C_u16x8()` · F048:45。空内联体，基类仍按 C++ 规则构造；本类不写入八个分量，不可把默认构造当作零向量。
- [x] `C_u16x8 operator+(C_u16x8 const& other) const` · F048:53。转交 `otXmmWordsAdd` 和同型右项，按值返回；不同于饱和加法。
- [x] `C_u16x8 operator-(C_u16x8 const& other) const` · F048:54。转交 `otXmmWordsSub`，保留左、右角色，按值返回。
- [x] `C_u16x8 operator*(C_u16x8 const& other) const` · F048:55。转交 `otXmmWordsMul`，按值返回；判据关注每分量低 16 位，不是加宽乘积。
- [x] `C_u16x8 operator==(C_u16x8 const& other) const` · F048:56。转交 `otXmmWordsEqual`，返回向量而非 `bool`，不做全向量归约。

**普通验收判据（未运行）：** 对已赋值向量，按索引比较各分量，其他分量不得因某一分量进位、借位或截断而变化。单分量边界例如 `0xFFFF + 1 → 0`、`0 − 1 → 0xFFFF`、`0x8001 × 2 → 0x0002`；相等和不等的分量分别预期 `0xFFFF` 和 `0x0000`。这些是普通图形向量判据，不是下游实测结果；本片只核实包装转发，未领取帮助方法、构析续片或消费者。四个转发体无本地访存、错误返回或恢复分支，不推定外部状态、资源寿命及失败合同。

<a id="j-u16x8-ne01"></a>
**J-U16X8-NE01（验收待证）：** 已勾项 `SourceLocated / Reviewed`；C2 映射与 finding 为 `NeedsEvidence`。仅定位原端声明和首片转发，未搜索托管候选或绑定实际配置、ABI、消费边与分量行为。后续需在单独授权范围内定位图形调用边，验证上述分量合同及相应失败边界；不能据此判缺实现、等价或通过。四格 NotRun，Stage3GlobalLocked。

<a id="j-u16x8-bitwise"></a>
## 同型值右项按位片

- [x] `C_u16x8 operator&(C_u16x8 const& other) const` · F048:57 · 转发 `otXmmIntAnd`。
- [x] `C_u16x8 operator|(C_u16x8 const& other) const` · F048:58 · 转发 `otXmmIntOr`。
- [x] `C_u16x8 operator^(C_u16x8 const& other) const` · F048:59 · 转发 `otXmmIntXor`。

三者均以 `const` 成员接收 `const C_u16x8&`，转交同型 `BinaryOperation`（F048:120，仅核对声明），按值返回 `C_u16x8`；三个包装体无本地写回、分支或错误返回。普通分量判据（未运行）：同一分量的 `0x00F0` 与 `0x0F33`，按 `&`、`|`、`^` 顺序预期为 `0x0030`、`0x0FF3`、`0x0FC3`；只改变该分量的输入，其余分量的结果应不变。净增 **3 条 SourceLocated / Reviewed**，仅确认包装转发，不确认帮助方法本体、下游行为或配置；[NE01](#j-u16x8-ne01) 与 C2 仍待证。

<a id="j-u16x8-saturating"></a>

## 饱和、无符号最值与普通逐分量操作

**同型值右项饱和（按值返回）**

- [x] `C_u16x8 AddSaturate(C_u16x8 const& other) const` · F048:61 · 饱和加。
- [x] `C_u16x8 SubSaturate(C_u16x8 const& other) const` · F048:62 · 饱和减，左项减右项。

**数组值右项（按值返回）**

- [x] `C_u16x8 operator+(u16x8 const& src) const` · F048:70 · 普通加。
- [x] `C_u16x8 operator-(u16x8 const& src) const` · F048:71 · 普通减，左项减右项。
- [x] `C_u16x8 operator*(u16x8 const& src) const` · F048:72 · 低 16 位乘积。
- [x] `C_u16x8 operator&(u16x8 const& src) const` · F048:73 · 按位与。
- [x] `C_u16x8 operator|(u16x8 const& src) const` · F048:74 · 按位或。
- [x] `C_u16x8 operator^(u16x8 const& src) const` · F048:75 · 按位异或。
- [x] `C_u16x8 AddSaturate(u16x8 const& src) const` · F048:77 · 饱和加。
- [x] `C_u16x8 SubSaturate(u16x8 const& src) const` · F048:78 · 饱和减，左项减右项。

**普通复合赋值（向左项回写、返回引用的合同）**

- [x] `C_u16x8& operator+=(C_u16x8 const& other)` · F048:86 · 普通加。
- [x] `C_u16x8& operator-=(C_u16x8 const& other)` · F048:87 · 普通减。
- [x] `C_u16x8& operator*=(C_u16x8 const& other)` · F048:88 · 低 16 位乘积。
- [x] `C_u16x8& operator&=(C_u16x8 const& other)` · F048:89 · 按位与。
- [x] `C_u16x8& operator|=(C_u16x8 const& other)` · F048:90 · 按位或。
- [x] `C_u16x8& operator^=(C_u16x8 const& other)` · F048:91 · 按位异或。
- [x] `C_u16x8& operator+=(u16x8 const& src)` · F048:93 · 普通加。
- [x] `C_u16x8& operator-=(u16x8 const& src)` · F048:94 · 普通减。
- [x] `C_u16x8& operator*=(u16x8 const& src)` · F048:95 · 低 16 位乘积。
- [x] `C_u16x8& operator&=(u16x8 const& src)` · F048:96 · 按位与。
- [x] `C_u16x8& operator|=(u16x8 const& src)` · F048:97 · 按位或。
- [x] `C_u16x8& operator^=(u16x8 const& src)` · F048:98 · 按位异或。

**已核实的包装边界：** F048:61–62、70–78 的 `const` 成员按右项类型转发给 `BinaryOperation` 并按值返回，无本地回写。F048:86–98 的非 `const` 成员按右项类型转发给 `BinaryAssignment`，返回其 `C_u16x8&`，包装层不另做一次赋值；两组 `+=`／`-=` 均选普通而非饱和运算。右项均为 `const&`，两种右项不是同一签名。只核对 F048:120–123 的帮助方法声明；所勾内联无本地条件编译、错误返回或恢复分支，不据此承诺下游失败、资源或别名行为。

**图形数值与布局判据（未运行）：** 沿用 F048:26–29 的 `words[8]`，以同索引的无符号 16 位分量独立运算，不跨分量进位或借位，不改变八分量布局；不推断包装对象大小、对齐或 ABI。本类声明区没有独立 `Min`／`Max`；这里的最值是每分量饱和上下界 `0`／`65535`。饱和加取 `min(65535, 左 + 右)`，饱和减取 `max(0, 左 − 右)`，先按数学整数求和差再限幅。例：`65535 + 1` 饱和为 `65535`、普通为 `0`；`0 − 1` 饱和为 `0`、普通为 `65535`；`65534 + 1`、`1 − 1` 恰达边界；`21 + 6`、`21 − 6` 在范围内分别为 `27`、`15`。普通乘法保留低 16 位，`0x8001 × 2 → 0x0002`；按位判据沿用[同型值右项按位片](#j-u16x8-bitwise)。对两种复合赋值右项，预期左项最终各分量等于对应的普通按值结果、返回引用指向左项，独立右项不变；引用身份和实际回写仍待验收。

**处置：** 本片新增 **22 条 SourceLocated / Reviewed**（2 条同型饱和、8 条数组右项按值、12 条复合赋值），只确认包装的签名、操作选择与返回边界。未领取帮助方法本体、`R_u16x8` 右项、构析、加宽、打包、移位或重排，不重计已审条目。托管候选、实际消费边、分量行为及配置绑定未验证；沿用 [NE01](#j-u16x8-ne01) 与 C2 待证，后续验收仅在获准范围内核对上述判据。

<a id="j-u16x8-widening"></a>

## 双输入加宽结果：普通图形数值与返回布局

| 操作 | 同型值右项 `C_u16x8 const&` | 数组值右项 `u16x8 const&` | 包装的操作选择 |
|---|---|---|---|
| `MulAdd` | F048:64 | F048:80 | `otXmmWordsMulAdd` |
| `InterleaveLow` | F048:65 | F048:81 | `otXmmWordsInterleaveLow` |
| `InterleaveHigh` | F048:66 | F048:82 | `otXmmWordsInterleaveHigh` |

六个内联定义均为 `const` 成员，按右项类型转发给对应的 `BinaryOperation`（F048:120–121，仅核对声明），外层按值返回 `C_u32x4`，没有本地回写或错误返回。F051:26–38 的 `u32x4::data[4]` 和类型说明只佐证逻辑结果是四个 32 位分量，不推导包装对象大小、对齐、字节序或 ABI。

**普通验收判据（未运行）：** `MulAdd` 将输入字按有符号 16 位解释，分别对同索引分量相乘，再对相邻两项求和；四个结果依次来自索引对 `(0,1)`、`(2,3)`、`(4,5)`、`(6,7)`，以 32 位结果位模式观察，不做 16 位截断或饱和。`InterleaveLow` 从输入索引 `0–3` 取值，`InterleaveHigh` 从 `4–7` 取值；各结果分量的低 16 位来自左项，高 16 位来自同索引右项，不做符号扩展。例如左项 `[1,2,3,4,5,6,0xFFFF,8]`、右项 `[10,20,30,40,50,60,70,80]`：`MulAdd` 预期 `[50,250,610,570]`，低半交错首末分量为 `0x000A0001`／`0x00280004`，高半为 `0x00320005`／`0x00500008`。两种右项用同样的分量时预期结果一致；这是待验收判据，不是托管映射或运行结果。

**处置：** 净增 **6 条 SourceLocated / Reviewed**，仅确认源端包装的签名、操作选择与返回边界；不领取帮助方法、打包或单输入 `UnpackToDWords`，F051 只作布局旁证，不重计。[NE01](#j-u16x8-ne01) 与 C2 仍为 NeedsEvidence，正式门不动。

<a id="j-u16x8-reference"></a>

## 引用右项内联：普通逐分量运算与按值返回

- [x] `C_u16x8 operator+(R_u16x8 const& ref) const` · F048:100 · 转发 `otXmmWordsAdd`，普通非饱和加。
- [x] `C_u16x8 operator-(R_u16x8 const& ref) const` · F048:101 · 转发 `otXmmWordsSub`，左项减右项。
- [x] `C_u16x8 operator&(R_u16x8 const& ref) const` · F048:102 · 转发 `otXmmIntAnd`。
- [x] `C_u16x8 operator|(R_u16x8 const& ref) const` · F048:103 · 转发 `otXmmIntOr`。
- [x] `C_u16x8 operator^(R_u16x8 const& ref) const` · F048:104 · 转发 `otXmmIntXor`。

五个 `const` 包装均将 `ref` 原样转给 `BinaryReference`（F048:124，仅核直接声明），按值返回 `C_u16x8`，不是返回右项引用或复合赋值。包装体没有显式读取右项分量、写回左项、分支或错误返回；这不证明下游的取值时机、别名、寿命或失败行为。

**普通验收判据（未运行）：** 对有效且已赋值的左右项，同索引八个无符号 16 位分量独立运算；加减按模 65536，`65535 + 1 → 0`、`0 − 1 → 65535`，不跨分量进位或借位。以 `0x00F0` 和 `0x0F33` 为同索引左右项，`&`、`|`、`^` 分别预期 `0x0030`、`0x0FF3`、`0x0FC3`；只改变一个右项分量时，其他结果分量预期不变。此为数值与返回合同，不是运行或映射结论。

**处置：** 净增 **5 条 SourceLocated / Reviewed**（F048，`C_u16x8` 一类局部）。只核签名、转发与返回，不领取 `BinaryReference` 本体、右项类型本体、分量复制或打包。[NE01](#j-u16x8-ne01) 与 C2 仍为 NeedsEvidence。

<a id="j-u16x8-replicate"></a>

## 分量复制及 F017 普通接口直接边（15 条）

**审前库存：** F017 余 15 条 `C_u16x8` 定义（构造/赋值 4、二元助手 5、移位 3、通用重排 2、单输入加宽 1）；F048 余 4 条（`C_u16x8` 复制 2、`C_u32x4` 打包 2）。共 19 条本地未审定义。此片领取复制 2 条和 F017 的 13 条普通接口直接边；两个通用重排定义留待后续，不把复制入口的核对等同于重排本体审毕。

- [x] `C_u16x8 ReplicateLow(UINT8 uWordIndex) const` · F048:114。取索引低两位，重复为四个相同选择值，转给 `ShuffleLow`，按值返回。
- [x] `C_u16x8 ReplicateHigh(UINT8 uWordIndex) const` · F048:115。同样编码半区内索引，转给 `ShuffleHigh`，按值返回。

按被调接口的分量说明（F017:296–310、341–355），输入 `[10,20,30,40,50,60,70,80]` 时，`ReplicateLow(5)` 预期 `[20,20,20,20,50,60,70,80]`，`ReplicateHigh(5)` 预期 `[10,20,30,40,60,60,60,60]`；`5` 与 `1` 选择相同，另一半保持原位。只核复制入口和直接合同，未运行。

**构造、赋值及二元助手（按 F017 定义计，F048 声明不重计）**

- [x] `C_u16x8(C_u16x8 const& src)` · F017:28–32 ↔ F048:47。同型源作为复制输入，目的为正在构造的值。
- [x] `C_u16x8& operator=(C_u16x8 const& src)` · F017:46–51 ↔ F048:48。同型源复制到已有左项，返回左项引用；本地无同标识特判。
- [x] `C_u16x8(u16x8 const& src)` · F017:65–71 ↔ F048:50。数组值以静态输入交给加载边，目的为构造中的值。
- [x] `C_u16x8& operator=(u16x8 const& src)` · F017:86–93 ↔ F048:51。同样接收静态数组值，目的为已有左项，返回左项引用。
- [x] `C_u16x8 BinaryOperation(OpType ot, C_u16x8 const& other) const` · F017:106–112 ↔ F048:120。保留左、右项顺序，结果为新值；直接承接 F048:53–66 的同型右项转发。
- [x] `C_u16x8 BinaryOperation(OpType ot, u16x8 const& src) const` · F017:125–133 ↔ F048:121。左项仍为第一源，静态数组值为右项，结果为新值；承接 F048:70–82 的数组右项转发。
- [x] `C_u16x8& BinaryAssignment(OpType ot, C_u16x8 const& other)` · F017:146–151 ↔ F048:122。左项同时为目的和第一源，同型右项为第二源，返回左项引用；承接 F048:86–91。
- [x] `C_u16x8& BinaryAssignment(OpType ot, u16x8 const& src)` · F017:164–171 ↔ F048:123。目的和第一源均为左项，数组值为静态右项，返回左项引用；承接 F048:93–98。
- [x] `C_u16x8 BinaryReference(OpType ot, R_u16x8 const& ref) const` · F017:184–194 ↔ F048:124。左项为第一源，右项描述随直接调用转交，不在本层读取分量；结果为新值，承接 F048:100–104。

上述边只确认操作选择、操作数角色及结果归属。相同分量的右项走不同重载时，共有普通操作应逐分量等值；复合赋值还应返回左项引用。静态数组输入由 `SnapData` 接收，本片不推定其内部复制、寿命和失败行为，也不展开引用右项类型或下游实现。

**普通移位及单输入加宽**

- [x] `C_u16x8 operator<<(int shift) const` · F017:213–228 ↔ F048:106。零计数复制到新值，非零计数转交逐分量左移，按值返回。
- [x] `C_u16x8 operator>>(int shift) const` · F017:247–261 ↔ F048:109。零计数复制到新值，非零计数转交逐分量逻辑右移，按值返回。
- [x] `C_u16x8& operator>>=(int shift)` · F017:280–289 ↔ F048:110。零计数不登记移位；非零以左项为源和目的，两支均返回左项引用。
- [x] `C_u32x4 UnpackToDWords() const` · F017:391–405 ↔ F048:117。专用加宽边与 `InterleaveLow` 的零右项回退边均按值返回。结合[交错合同](#j-u16x8-widening)，普通判据为将输入低四个 16 位分量零扩展为四个 32 位分量；不采用 F017:387 与返回宽度不符的注释作为判据。

**普通验收判据（未运行）：** 核移位计数 0、1、15；例如 `0x8001` 左移一位预期 `0x0002`，逻辑右移一位预期 `0x4000`，不跨分量。负计数或超宽计数未见本地校验，不推定其结果。加宽的低四分量如为 `[0,1,0x8000,0xFFFF]`，两路径均预期 `[0,1,32768,65535]`，高四分量不影响结果。不审路径选择的实际配置、后端代码生成、运行行为或错误合同。[NE01](#j-u16x8-ne01) 与 C2 仍为 NeedsEvidence。

<a id="j-u16x8-shuffle"></a>

## 通用分量重排（2 条）

- [x] `C_u16x8 ShuffleLow(UINT8 uOrder) const` · F017:327–334 ↔ F048:112。登记低半区重排，以原值为源、新值为目的，原样传递 `uOrder`，按值返回。分量合同见 F017:296–310：对 `i = 0…3`，结果 `words[i]` 取输入 `words[(uOrder >> (2*i)) & 3]`；`words[4…7]` 保持原位。
- [x] `C_u16x8 ShuffleHigh(UINT8 uOrder) const` · F017:372–379 ↔ F048:113。登记高半区重排，同样以原值为源、新值为目的，原样传递 `uOrder`，按值返回。分量合同见 F017:341–355：对 `i = 0…3`，结果 `words[4+i]` 取输入 `words[4 + ((uOrder >> (2*i)) & 3)]`；`words[0…3]` 保持原位。

每个目的分量独立取一个两位选择值，允许重复选择，不跨半区，不改写输入。以布局声明及 `words` 分量公式为准；F017:316–319、361–364 示例中的 `dwords` 不作 32 位分量解释。

**普通验收判据（未运行）：** 输入 `[10,20,30,40,50,60,70,80]`，两入口用 `0xE4` 均预期保持原顺序；用 `0x1B` 时，低半区入口预期 `[40,30,20,10,50,60,70,80]`，高半区入口预期 `[10,20,30,40,80,70,60,50]`；用 `0x55` 时分别预期 `[20,20,20,20,50,60,70,80]` 与 `[10,20,30,40,60,60,60,60]`，与既有复制片的选择规则相符。本片仅确认这两条包装定义及普通图形分量合同；实际配置、图形消费边和运行等价性仍待证，不涉及后端机器码或安全分析。

<a id="j-u16x8-closeout"></a>

## 本类型收尾与组内物理定义对账

| 物理文件 | 本地定义 | 通用重排后 Reviewed | B05 净增 | 累计 Reviewed | 未审 |
|---|---:|---:|---:|---:|---:|
| F017 | 15 | 15 | 0 | 15 | 0 |
| F048 | 45 | 43 | 2 | 45 | 0 |
| 合计 | 60 | 58 | 2 | 60 | 0 |

`C_u16x8` 本地显式本体 **58/58**，本地本体完整 **1 类**；若含外置及待绑定声明，类账仍为完整 **0 类**、局部 **1 类**。`u16x8` 仍是零显式方法的布局支持。F048 的 15 条本地配对声明不重计；下列 4 条外置及 1 条待绑定声明不进本地分母。

**外置及未绑定（声明回连，不进本组定义分母）**

F055:102–105 四个外置本体已由 [F055 物理证据账](methods-j-u8x16.md#j-u16x8-pack-physical)有限审查；下列仍是 F048 的声明定位，不在本组重复设置已审定义键。

- [ ] `C_u8x16 PackSignedSaturate(C_u16x8 const& other) const` · F048:67 → F055:102
- [ ] `C_u8x16 PackUnsignedSaturate(C_u16x8 const& other) const` · F048:68 → F055:103
- [ ] `C_u8x16 PackSignedSaturate(u16x8 const& src) const` · F048:83 → F055:104
- [ ] `C_u8x16 PackUnsignedSaturate(u16x8 const& src) const` · F048:84 → F055:105
- [ ] `C_u16x8& operator<<=(int shift)` · F048:107；F017 签名窗及 `core/fxjit` 限定名文本检索未定位，定义绑定待证，不判缺实现。

<a id="j-u32x4-pack-physical"></a>

**F048 内另一限定类型（原物理定义键，由 `C_u32x4` 类批审查）**

- [x] `C_u16x8 C_u32x4::PackSignedSaturate(C_u32x4 const& other) const` · F048:127 ↔ F051:73
- [x] `C_u16x8 C_u32x4::PackSignedSaturate(u32x4 const& src) const` · F048:128 ↔ F051:85

两条定义均由 [`C_u32x4` B05](methods-j-u32x4.md#j-u32x4-pack) 有限审查为 `SourceLocated / Reviewed`。只计 F048 物理定义，F051 配对声明不重计，不并入 `C_u16x8` 类账或在本组新增局部类。外置仅回连，未绑定项保持 `NeedsEvidence`。本组未登记自由函数、模板、可执行宏或显式析构；隐式及继承成员不计。[NE01](#j-u16x8-ne01) 与 C2 映射仍为 `NeedsEvidence`，Confirmed / NotImplemented 净增 0。见[模块现行账](index.md#j-u16x8-local)；正式门仍未勾，四格 NotRun，Stage3GlobalLocked。调度仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
