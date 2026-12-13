# M06-S2-J-P_u16x8 · F035/F071 · 有限静态证据账

[组清单](checklist-002.md#j-p-u16x8-task) · [模块现行账](index.md#j-p-u16x8-local) · [队列](../../plans/m06-effects/queue-001.md#L54) · [F035](../../inventory/m06-effects/files-001.md#L46) / [F071](../../inventory/m06-effects/files-002.md#L43)

<a id="j-p-u16x8-contract"></a>
## 普通图形接口、声明布局及正常状态

F071:28–70 的 `R_u16x8` 无基类，是下标表达式的引用代理。它声明静态 `UINT32 IndexShift = 4`，未声明 `IndexScale`；按顺序声明四个私有常量字段：`RefType const m_refType`、`UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`，友元为 `C_u16x8` 和 `P_u16x8`。这些字段描述目标而不存放图形分量；描述不变不等于目标数据只读。F071:81–86 的 `P_u16x8` 无自有实例字段，公有派生自 `TIndexer<P_u16x8, R_u16x8>`，后者公有派生自 `C_pVoid`（F064:238–239）。F048:26–29 的 `u16x8` 声明 `UINT16 words[8]`，逻辑有效载荷 128 位；`IndexShift` 与 16 字节逻辑元素相符，不证明实际索引、对象大小、字段偏移、对齐或 ABI。

以物理文件、位置、完整限定签名和本地条件去重。F035/F071 无本地条件编译分支（`#pragma once` 不是分支）；`SIMDJit.h:36,60` 在本头所列 `WPFGFX_FXJIT_X86` 条件块外引入 F048、F071。下表仅勾 `SourceLocated / Reviewed` 的普通包装职责，`mapping=NeedsEvidence`。十四个代理运算均先把左代理转为 `C_u16x8`、再按值返回 `C_u16x8`；包装不请求写回或转移所有权，不证明实际取值。

| 显式定义键 | F071 | 普通职责与共享原键 |
|---|---:|---|
| [x] `C_u16x8 R_u16x8::operator+(C_u16x8 const&) const` | 43 | 普通加，值右项：[F048:53](methods-j-u16x8.md#j-u16x8-first)。 |
| [x] `C_u16x8 R_u16x8::operator-(C_u16x8 const&) const` | 44 | 普通减，保留左减右：[F048:54](methods-j-u16x8.md#j-u16x8-first)。 |
| [x] `C_u16x8 R_u16x8::operator&(C_u16x8 const&) const` | 45 | 按位与，值右项：[F048:57](methods-j-u16x8.md#j-u16x8-bitwise)。 |
| [x] `C_u16x8 R_u16x8::operator\|(C_u16x8 const&) const` | 46 | 按位或，值右项：[F048:58](methods-j-u16x8.md#j-u16x8-bitwise)。 |
| [x] `C_u16x8 R_u16x8::operator^(C_u16x8 const&) const` | 47 | 按位异或，值右项：[F048:59](methods-j-u16x8.md#j-u16x8-bitwise)。 |
| [x] `C_u16x8 R_u16x8::AddSaturate(C_u16x8 const&) const` | 49 | 无符号饱和加，值右项：[F048:61](methods-j-u16x8.md#j-u16x8-saturating)。 |
| [x] `C_u16x8 R_u16x8::SubSaturate(C_u16x8 const&) const` | 50 | 无符号饱和减，保留左减右：[F048:62](methods-j-u16x8.md#j-u16x8-saturating)。 |
| [x] `C_u16x8 R_u16x8::operator+(R_u16x8 const&) const` | 52 | 普通加，右项仍为代理：[F048:100](methods-j-u16x8.md#j-u16x8-reference)。 |
| [x] `C_u16x8 R_u16x8::operator-(R_u16x8 const&) const` | 53 | 普通减，右项仍为代理，保留左减右：[F048:101](methods-j-u16x8.md#j-u16x8-reference)。 |
| [x] `C_u16x8 R_u16x8::operator&(R_u16x8 const&) const` | 54 | 按位与，右项仍为代理：[F048:102](methods-j-u16x8.md#j-u16x8-reference)。 |
| [x] `C_u16x8 R_u16x8::operator\|(R_u16x8 const&) const` | 55 | 按位或，右项仍为代理：[F048:103](methods-j-u16x8.md#j-u16x8-reference)。 |
| [x] `C_u16x8 R_u16x8::operator^(R_u16x8 const&) const` | 56 | 按位异或，右项仍为代理：[F048:104](methods-j-u16x8.md#j-u16x8-reference)。 |
| [x] `C_u16x8 R_u16x8::AddSaturate(R_u16x8 const&) const` | 58 | 无代理右项饱和加重载；右项经 F071:40 隐式转值，匹配[值键 F048:61](methods-j-u16x8.md#j-u16x8-saturating)。 |
| [x] `C_u16x8 R_u16x8::SubSaturate(R_u16x8 const&) const` | 59 | 无代理右项饱和减重载；右项经 F071:40 隐式转值，匹配[值键 F048:62](methods-j-u16x8.md#j-u16x8-saturating)，保留左减右。 |
| [x] `P_u16x8::P_u16x8()` | 84 | 空体，默认初始化 F064:242 的直接基类；不承诺空状态或已绑定有效图形数据。 |
| [x] `P_u16x8::P_u16x8(void*)` | 85 | 原样转交 `pOrigin` 给 F064:243 的直接基类；派生层不访问或复制数据，不声明所有权或独立寿命。 |

**同形共享：** [J-P_u16x4](methods-j-p-u16x4.md#j-p-u16x4-contract) 只复用核对规则，不借用其四分量、x86 条件或 `IndexScale`。F048 的逐键回链及 F017:184–194 ↔ F048:124 的 [`C_u16x8::BinaryReference`](methods-j-u16x8.md#j-u16x8-replicate) 保留原有限 Reviewed，不是 F071 的代理转换或写回定义。F064:38 `C_pVoid::operator P_u16x8&()`、F064:50 `P_u16x8 const& C_pVoid::AsP_u16x8() const`、F064:62 `P_u16x8& C_pVoid::AsP_u16x8()` 分别是隐式可变、显式只读和显式可变视图，只回连 [J-PVOID 原视图账](methods-j-pvoid.md#j-pvoid-view)。F064 的构造及继承键（242、243、246、257、267、278、288、294、302、308、316、333、347、352、357）只回连[原未审账](methods-j-pvoid.md#j-pvoid-ne03)，不重复计实例，不与 F035 的派生类定义配对。

**正常判据（未运行）：** 输入已绑定有效图形数据时，同一右值以值或代理传入，应保留八个索引的顺序并逐分量给出相同结果。十六进制例：同索引 `FFFF + 0001` 普通为 `0000`、饱和为 `FFFF`；`0000 - 0001` 普通为 `FFFF`、饱和为 `0000`；`00F0` 与 `0F33` 的与、或、异或分别为 `0030`、`0FF3`、`0FC3`。改变单个分量不应改变其他结果分量。按值结果不登记输入为写回目标；不外推未绑定、失效状态或实际运行结果。

<a id="j-p-u16x8-unreviewed"></a>

以下为前批状态；[整组对账](j-p-u16x8-group-reconciliation.md#j-p-u16x8-physical)已补审 F035 七个本地文本，F071 三声明的实际绑定仍待证。
## 未审定义及外置声明

以下均 `SourceLocated / NotReviewed`，`mapping=NeedsEvidence`。外置声明另记不计定义；同签名只记文本对应，不等于编译绑定。

| 未勾键 | 物理位置 | 声明或归属边界 |
|---|---|---|
| [ ] `P_u16x8& P_u16x8::operator+=(int)` | F035:32–42 | F071 类体无该成员声明；F064:257 是不同归属的模板键。 |
| [ ] `P_u16x8& P_u16x8::operator++()` | F035:60–64 | F071 类体无该成员声明；F064:288 不配对。 |
| [ ] `P_u16x8 P_u16x8::operator++(int)` | F035:82–88 | F071 类体无该成员声明；F064:294 不配对。 |
| [ ] `R_u16x8::R_u16x8(RefType, UINT32, UINT_PTR)` | F035:106–115 | 三参文本，不能与 F071 四参声明配对。 |
| [ ] `R_u16x8 P_u16x8::operator[](int) const` | F035:142–146 | F071 类体无该成员声明；F064:347 不配对。 |
| [ ] `R_u16x8::operator C_u16x8() const` | F035:163–174 | ↔ F071:40 同签名文本；实际绑定未证。 |
| [ ] `C_u16x8 const& R_u16x8::operator=(C_u16x8 const&)` | F035:190–198 | ↔ F071:41 同签名文本；实际绑定未证。 |
| [ ] `R_u16x8::R_u16x8(RefType, UINT32, UINT32, UINT_PTR)` | F071:33–38 | 声明引用种类、两个标识及位移；本组未定位同签名定义。 |
| [ ] `R_u16x8::operator C_u16x8() const` | F071:40 | 声明按值转换；不确认实际读取。 |
| [ ] `C_u16x8 const& R_u16x8::operator=(C_u16x8 const&)` | F071:41 | 非 `const` 写回形态，返回 `const&`；仅凭签名不确认写入结果或引用身份。 |

- [ ] <a id="j-p-u16x8-ne01"></a>**NE01 · 编译归属、布局及寿命。** F035:14 引入 `precomp.h`；在 `src` 按 `P_u16x8.cpp` 搜索内容引用无命中，不证明从未编入。F035 可见 `m_uVarID` 拼写，F071 则声明基址与索引两个标识；连同构造签名差异，均只记文本差异，不定性为构建错误。活动翻译单元、声明绑定、初始化、对象 ABI、对齐及寿命仍待静态证据。
- [ ] <a id="j-p-u16x8-ne02"></a>**NE02 · C2 正常图形映射。** 在 `WpfGfxShape/Code` 有界搜索 `P_u16x8`、`R_u16x8`、`C_u16x8` 无同名命中；仍需以正常图形消费者绑定八分量和值／代理状态合同，不认定缺实现或等价。
- [ ] <a id="j-p-u16x8-ne03"></a>**NE03 · 范围外。** F035 七键、F071 外置声明的实际行为及 F064 继承行为保持未审；不展开实际访问、后端机器码、漏洞或利用，不列作后继。

**本地对账：** 23 个显式物理定义文本 = F071 16 个有限 Reviewed（代理运算 14＋指针构造 2）＋ F035 7 个 NotReviewed；另 F071 3 条未审外置声明（2 条同签名文本对应、1 条未见配对），不计定义。字段、常量、友元、隐式成员和共享键均不计。23 不是活动编译分母；正式闭包 0 类，Confirmed / NotImplemented 净增 0，模块分母仍 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3GlobalLocked。
