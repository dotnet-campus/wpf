# J-C_u64 · F021/F052 · 有限静态证据账

[组任务](checklist-002.md#j-u64-task) · [模块现行账](index.md#j-u64-local) · [F021](../../inventory/m06-effects/files-001.md#L32) / [F052](../../inventory/m06-effects/files-002.md#L24)。按物理定义位置与完整限定签名去重，配对声明不重计。

<a id="j-u64-init"></a>

## B01 · 布局、构造／赋值与位宽转换

F052:26–63 的 `C_u64` 公开派生 `C_Variable`，无自有实例字段或显式对齐声明。F084 `Variable.h:47–70` 的基类持有 `UINT32 m_ID`，基类默认值 0 表示未定义；标识宽度与原型值的 64 位语义不同，不据此断定对象 ABI 或对齐。F081 `SIMDJit.h:9–12,22–30` 在 `WPFGFX_FXJIT_X86` 假分支包含本头；F021:15–17,208 在 PCH 之后以 `#if _AMD64_` 包围全部定义。F009 `Collector.vcxproj:70` 列出此源文件。这些条件不等价，不能从非 x86 或项目列表推断本体一定参与实际编译。

- [x] `C_u64::C_u64()` · F021:28–32 ↔ F052:29。通过当前程序申请 `vtUINT64` 标识；不登记数值写入，不承诺初值为零。
- [x] `C_u64::C_u64(C_u64 const& src)` · F021:45–50 ↔ F052:30。申请新标识，登记 `otUINT64Assign` 从源标识向新目标复制，不复制包装对象标识。
- [x] `C_u64& C_u64::operator=(C_u64 const& src)` · F021:63–69 ↔ F052:31。向已有目标登记同宽复制，返回自身引用；不重新申请标识，自赋值没有本地短路。
- [x] `C_u64::C_u64(C_u32 const& src)` · F021:82–87 ↔ F052:32。申请 `vtUINT64`，按 `otUINT64Assign32` 登记由 32 位源到 64 位目标；本体不直接计算高位。
- [x] `C_u64::operator C_u32() const` · F021:95–101 ↔ F052:35。以新 `C_u32` 为目标登记 `otUINT32Assign64`，返回该值包装；本体不直接计算截窄结果。
- [x] `C_u64::C_u64(INT64 imm)` · F021:116–122 ↔ F052:37。申请 `vtUINT64` 并登记 `otUINT64ImmAssign`；以 `(UINT_PTR)imm` 写入立即值字段。F083 `Types.h:16,24,30–40` 的回退别名在 `_WIN64` 下给出 64 位无符号 `UINT_PTR`，此宽度下 `-1` 转换为全 64 位为 1；不据回退声明推断实际头或最终数值结果。

普通前提：存在有效当前程序，源和目标标识属于该程序。本片未见独立错误返回或本地失败分支；当前程序与标识分配合同只回连 [J-access](support-j-public.md#j-access) 和 [J-variable](support-j-public.md#j-variable)，不领取相邻定义。

<a id="j-u64-binary"></a>

## B02 · 按值二元运算及直接助手

六个内联入口都以 `const&` 接收右项，将 `other` 原样交给同一个 `const` 助手，按值返回结果包装。下列运算名表示本层登记的数值意图，不表示本体直接算出了结果。

- [x] `C_u64 C_u64::operator+(C_u64 const& other) const` · F052:40。登记 `otUINT64Add`（加）。
- [x] `C_u64 C_u64::operator-(C_u64 const& other) const` · F052:41。登记 `otUINT64Sub`（左减右）。
- [x] `C_u64 C_u64::operator*(C_u64 const& other) const` · F052:42。登记 `otUINT64Mul`（乘）。
- [x] `C_u64 C_u64::operator&(C_u64 const& other) const` · F052:43。登记 `otUINT64And`（按位与）。
- [x] `C_u64 C_u64::operator|(C_u64 const& other) const` · F052:44。登记 `otUINT64Or`（按位或）。
- [x] `C_u64 C_u64::operator^(C_u64 const& other) const` · F052:45。登记 `otUINT64Xor`（按位异或）。
- [x] `C_u64 C_u64::BinaryOperation(OpType ot, C_u64 const& other) const` · F021:134–141 ↔ F052:61。默认构造 `tmp` 取得新 `vtUINT64` 标识（见 B01），向当前程序登记 `ot`，参数依次为目标 `tmp`、左项 `this`、右项 `other` 的标识；返回 `tmp`。本体不把结果登记到任一输入标识，未见本地失败分支。

<a id="j-u64-ne02"></a>

**J-U64-NE02（M06，验收待证）**：沿用 B01 的当前程序和标识归属前提。普通数值判据（未运行）：以左项 12、右项 10 为例，加、减、乘、与、或、异或预期分别为 22、2、120、8、14、6；另核结果写入独立目标、两输入值不变。这里只确认包装层的登记与参数顺序，不确认后续数值行为、实际配置纳入或托管映射；C2 保持 NeedsEvidence。

<a id="j-u64-compound"></a>

## B03 · 复合赋值入口

六个非 `const` 内联入口把右项以 `const&` 原样传给私有 `BinaryAssignment`，并直接返回助手给出的 `C_u64&`。入口不自建临时目标，也不直接登记写入；助手仅见 F052:62 的声明，不能据此认定目标标识、写入、副作用或返回引用身份。

### B03a · 算术

- [x] `C_u64& C_u64::operator+=(C_u64 const& other)` · F052:47。传 `otUINT64Add`（加）。
- [x] `C_u64& C_u64::operator-=(C_u64 const& other)` · F052:48。传 `otUINT64Sub`（左减右）。
- [x] `C_u64& C_u64::operator*=(C_u64 const& other)` · F052:49。传 `otUINT64Mul`（乘）。

### B03b · 按位

- [x] `C_u64& C_u64::operator&=(C_u64 const& other)` · F052:50。传 `otUINT64And`（按位与）。
- [x] `C_u64& C_u64::operator|=(C_u64 const& other)` · F052:51。传 `otUINT64Or`（按位或）。
- [x] `C_u64& C_u64::operator^=(C_u64 const& other)` · F052:52。传 `otUINT64Xor`（按位异或）。

<a id="j-u64-ne03"></a>

**J-U64-NE03（M06，验收待证）**：先按 NE01 核 `BinaryAssignment` 的实际绑定。未运行的普通数值／状态判据：各用独立左值 12、右值 10，六项分别预期左值变为 22、2、120、8、14、6；另核右值不变、目标标识保留及返回引用指向左值。入口没有本地同对象检查或失败分支；同对象右项和失败行为不得从入口推断。

<a id="j-u64-shift"></a>

## B04 · 按值逻辑移位

两条 `const` 定义均在 `_AMD64_` 条件内：先默认构造新 `C_u64 tmp`，从当前程序取得登记上下文，以 `tmp` 为目标、`this` 为源，最后按值返回 `tmp`。零移位登记 `otUINT64Assign` 复制到新目标，并非直接返回源。移位赋值入口不在本片的定义内。

- [x] `C_u64 C_u64::operator>>(UINT32 shift) const` · F021:156–173 ↔ F052:54。非零登记 `otUINT64ImmShiftRight`，把 `shift` 赋给该记录的 `m_shift`；零走复制分支。
- [x] `C_u64 C_u64::operator<<(UINT32 shift) const` · F021:188–206 ↔ F052:57。非零登记 `otUINT64ImmShiftLeft`，把 `shift` 赋给该记录的 `m_shift`；零走复制分支。

<a id="j-u64-ne04"></a>

**J-U64-NE04（M06，验收待证）**：沿用 B01 的当前程序和标识归属前提。未运行的普通数值／状态判据：以 `0x8000000000000001` 为源，左／右移 0 均预期同值但目标标识独立；左／右移 1 分别预期 `0x0000000000000002`、`0x4000000000000000`，源不变；左／右移 63 分别预期 `0x8000000000000000`、`0x0000000000000001`。两条本体只判断零／非零，没有位宽范围检查、掩码或本地失败分支；不从本层推断 `shift >= 64` 的结果。

<a id="j-u64-inventory"></a>

## 组内显式定义对账与局部结转

F021 完整正文含 9 条定义，均在 `_AMD64_` 条件内；F052 有 12 条内联定义、9 条配对声明及下列 5 条未绑定声明。B01–B02 基线 **13/21**，B03–B04 净增 **8 条 SourceLocated / Reviewed**（F052 6、F021 2）。本地定义累计 **21/21**（F021 9/9、F052 12/12），未审本地定义 **0**；配对声明不重计。显式本体完整 **0 类**、局部 **1 类**：本地定义已审完不代表未绑定声明已处置。

<a id="j-u64-binding"></a>

### 五条声明的有界归属定位

| 声明签名 | 声明物理位置 | 定义归属 |
|---|---|---|
| `C_u64& C_u64::operator=(C_u32 const&)` | F052:33 | 未定位，待证 |
| `C_u64::C_u64(UINT32)` | F052:38 | 未定位，待证 |
| `C_u64& C_u64::operator>>=(UINT32)` | F052:55 | 未定位，待证 |
| `C_u64& C_u64::operator<<=(UINT32)` | F052:58 | 未定位，待证 |
| `C_u64& C_u64::BinaryAssignment(OpType, C_u64 const&)` | F052:62 | 未定位，待证 |

证据窗：保留 F021/F052 既有全文对账，本轮核对 F052 类体与 F021 尾窗；限定 WpfGfx 源树，按 `C_u64` 整词及五个限定签名检索。整词仅见 F021/F052、项目列项和包含／前置声明（F009:70、F081:29、F084:80），五个限定签名无文本命中。定义归属登记 **0/5**，Reviewed 净增 **0**；不改变本地 **21/21**。本轮到此停止，不重复同一证据窗；实际预处理、外部或生成定义未覆盖，留 NE01 待新证据，不判 `NotImplemented`。

<a id="j-u64-ne01"></a>

**J-U64-NE01（M06，验收待证）**：分别核 `WPFGFX_FXJIT_X86`、`_AMD64_`、`_WIN64` 的有效取值、实际包含与翻译单元纳入，确认标识布局及五条声明的定义绑定；不把假分支注释当作宏等价。数值判据：同宽构造使用新标识、赋值保留目标标识；32 位全 1 扩宽应为 `0x00000000FFFFFFFF`，高低位不同的 64 位值截窄应只保留低 32 位，64 位立即值可区别 `1`、最高位为 1 的值及全 1。这里只定位原端收集层，未核下游行为或托管对应，C2 保持 NeedsEvidence；判据未运行，Confirmed / NotImplemented 无新增。正式门不动，四格 NotRun，Stage3GlobalLocked。

后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
