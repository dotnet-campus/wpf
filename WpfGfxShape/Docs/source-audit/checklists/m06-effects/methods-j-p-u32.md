# M06-S2-J-P_u32 · F036/F072 · 有限静态证据账

[组清单](checklist-002.md#j-p-u32-task) · [模块现行账](index.md#j-p-u32-local) · [原队列](../../plans/m06-effects/queue-001.md#L55) · [F036](../../inventory/m06-effects/files-001.md#L47) / [F072](../../inventory/m06-effects/files-002.md#L44)

<a id="j-p-u32-contract"></a>
## 本批：R_u32 普通图形接口、声明布局及正常状态

F072:29–58 中 `R_u32` 是标量图形数据的下标引用代理，公有继承 `R_void<R_u32, C_u32>`，无自有实例字段。基类按声明顺序持有两个 `UINT32 const` 标识和一个 `UINT_PTR const` 位移（F064:222–225），不是标量值本体，也不证明目标只读。`IndexShift = 2` 与 `IndexScale = RefType_Index_4` 表达四字节逻辑元素尺度，不证明实际寻址、对象大小、字段偏移、对齐或 ABI。F072:69–74 的 `P_u32` 无自有实例字段，公有继承 `TIndexer<P_u32, R_u32>`；`TIndexer` 公有继承 `C_pVoid`（F064:238–239）。此处只定位 `P_u32` 类型关系；两条本地构造另见[普通构造对账](#j-p-u32-ptr-constructors)。

F072 未见本地条件编译（`#pragma once` 不是条件）；`SIMDJit.h:44–54` 在所列 x86 条件块外引入 F072。下表按物理定义位置和完整签名去重，本次未见既有 methodId，不另造编号。勾表示 `SourceLocated / Reviewed` 的普通接口职责；不证明底层读写、候选等价或运行结果。二元操作先将左代理转换为 `C_u32`，按值返回，不在包装层请求写回；右项按声明匹配 F049 的值或代理重载。

| 逐签名交付 | F072 | 普通职责与归属 |
|---|---:|---|
| [x] `R_u32::R_u32(UINT32, UINT32, UINT_PTR)` | 35–36 | 同序转交基址标识、索引标识、位移给 F064:111–118；本体为空，不接管图形数据。 |
| [x] `R_u32::operator C_u32() const` | 38 | 向基类请求读取，按值返回；不证明读取已发生。 |
| [x] `C_u32 const& R_u32::operator=(C_u32 const&) const` | 39 | 向基类请求写回；F064:146、167 明示返回右项引用而非目标别名。成员 `const` 限定代理，不取消写回请求。 |
| [x] `C_u32 R_u32::operator+(C_u32 const&) const` | 41 | 加，值右项 F049:41。 |
| [x] `C_u32 R_u32::operator-(C_u32 const&) const` | 42 | 左减右，值右项 F049:42。 |
| [x] `C_u32 R_u32::operator*(C_u32 const&) const` | 43 | 乘，值右项 F049:43。 |
| [x] `C_u32 R_u32::operator/(C_u32 const&) const` | 44 | 无符号除，值右项 F049:44；正常判据仅适用非零右项。 |
| [x] `C_u32 R_u32::operator%(C_u32 const&) const` | 45 | 无符号余，值右项 F049:45；正常判据仅适用非零右项。 |
| [x] `C_u32 R_u32::operator&(C_u32 const&) const` | 46 | 按位与，值右项 F049:46。 |
| [x] `C_u32 R_u32::operator\|(C_u32 const&) const` | 47 | 按位或，值右项 F049:47。 |
| [x] `C_u32 R_u32::operator^(C_u32 const&) const` | 48 | 按位异或，值右项 F049:48。 |
| [x] `C_u32 R_u32::operator+(R_u32 const&) const` | 50 | 加，代理右项 F049:73。 |
| [x] `C_u32 R_u32::operator-(R_u32 const&) const` | 51 | 左减右，代理右项 F049:74。 |
| [x] `C_u32 R_u32::operator*(R_u32 const&) const` | 52 | 乘，代理右项 F049:75。 |
| [x] `C_u32 R_u32::operator/(R_u32 const&) const` | 53 | 无符号除，代理右项 F049:76；正常判据仅适用非零右项。 |
| [x] `C_u32 R_u32::operator%(R_u32 const&) const` | 54 | 无符号余，代理右项 F049:77；正常判据仅适用非零右项。 |
| [x] `C_u32 R_u32::operator&(R_u32 const&) const` | 55 | 按位与，代理右项 F049:78。 |
| [x] `C_u32 R_u32::operator\|(R_u32 const&) const` | 56 | 按位或，代理右项 F049:79。 |
| [x] `C_u32 R_u32::operator^(R_u32 const&) const` | 57 | 按位异或，代理右项 F049:80。 |

F049 值右项回连[加减乘](methods-j-u32.md#j-u32-add-sub-mul)、[除余](methods-j-u32.md#j-u32-div-rem)、[位运算](methods-j-u32.md#j-u32-bitwise)；代理右项及其 `BinaryReference` 回连[原引用账](methods-j-u32.md#j-u32-reference)。F064:36、48、60 仅回连[原类型视图账](methods-j-pvoid.md#j-pvoid-view)，继承模板和读写留在 [F064 原未审账](methods-j-pvoid.md#j-pvoid-ne03)。共享方法不重计、不变更原状态。

**正常验收判据（未运行）：** 对已绑定的独立有效数据，左值 `13`、右值 `3`，值右项和同值代理右项应分别得到加、减、乘、商、余 `16/10/39/4/1`，与、或、异或 `1/15/14`。二元表达式不应改变输入；代理写回应只更新目标并返回右项引用。未绑定、失效、别名、零除数及失败传播不据本批断言；线程、锁、设备及数据寿命也未证。

<a id="j-p-u32-ptr-constructors"></a>
## P_u32 普通构造：有限静态对账

- [x] `P_u32::P_u32()` · F072:72。默认初始化直接基类 `TIndexer<P_u32, R_u32>`（F064:242），本体为空，不显式提供来源，也不保证基类处于空状态。
- [x] `P_u32::P_u32(void*)` · F072:73。将 `pOrigin` 原样传给直接基类的对应构造（F064:243），本体为空；包装层不解引用、不验证参数，也未声明接管该地址所指对象。

两键仅在本地构造接口范围内为 `SourceLocated / Reviewed`。静态判据是无参走默认基类构造，有参不改变所转交的地址；空指针、无效地址、初始化后状态及失败行为均不据此断言。F064 构造只定位委托，不重计或改变[原底层待证状态](methods-j-pvoid.md#j-pvoid-ne03)。F072 的 21 个本地显式定义均已有限对账；不构成正式组验收。

<a id="j-p-u32-unreviewed"></a>

以下为前批状态；[本地整组](j-p-u32-group-reconciliation.md#j-p-u32-physical)已展开 F036 十定义，活动编译与下游仍待证。
## F036 仅登记签名，不审行为

| 未勾键 | 签名行 | 跨文件边界 |
|---|---:|---|
| [ ] `P_u32 P_u32::operator+(C_u32 const&) const` | F036:35 | F072 未声明该自有成员；不与 F064 模板键合并。 |
| [ ] `P_u32& P_u32::operator+=(C_u32 const&)` | F036:48 | 同上。 |
| [ ] `P_u32& P_u32::operator+=(int)` | F036:75 | 同上。 |
| [ ] `P_u32& P_u32::operator++()` | F036:102 | 同上。 |
| [ ] `P_u32 P_u32::operator++(int)` | F036:124 | 同上。 |
| [ ] `R_u32 P_u32::operator[](C_u32 const&) const` | F036:141 | 同上。 |
| [ ] `R_u32::R_u32(RefType, UINT32, UINT32, UINT_PTR)` | F036:162–167 | 四参，不与 F072 三参构造配对。 |
| [ ] `R_u32 P_u32::operator[](int) const` | F036:201 | F072 未声明该自有成员；不与 F064 模板键合并。 |
| [ ] `R_u32::operator C_u32() const` | F036:221 | 与 F072:38 同签名文本，分别记物理位置，不判活动定义或重复编译。 |
| [ ] `C_u32 const& R_u32::operator=(C_u32 const&)` | F036:257 | 非 `const` 成员，不与 F072:39 的 `const` 成员配对。 |

- [ ] <a id="j-p-u32-ne01"></a> **NE01 · 编译归属、布局与寿命。** F036:15 引入 `precomp.h`；在 `src` 搜索 `P_u32.cpp` 内容引用无命中。现有文本不能定性为构建缺陷或判文件从未编入；后续如获准，应查静态项目/包含归属、活动定义、ABI 与对象寿命。
- [ ] <a id="j-p-u32-ne02"></a> **NE02 · C2 正常图形映射。** 在 `WpfGfxShape/Code` 有界搜索 `P_u32`、`R_u32`、`C_u32` 无同名命中；后续如获准，按普通图形消费者追输入、输出及写回合同，再核[候选映射](../../plans/m06-effects/mapping.md)。`mapping/finding = NeedsEvidence`，不判缺实现或等价。
- [ ] <a id="j-p-u32-ne03"></a> **NE03 · 范围外。** F036 行为、继承索引和实际读写未审，不列为续接；不分析漏洞、利用、底层执行或机器码实现。

本地物理文本含 F072 内联和 F036 外置定义，不作活动编译分母。隐式成员、继承和共享键不计。本批计数及父门见[模块现行账](index.md#j-p-u32-local)。
