# M06-S2-J-P_u32x4 · F037/F074 · 有限静态证据账

[组清单](checklist-003.md#j-p-u32x4-task) · [模块现行账](index.md#j-p-u32x4-local) · [原队列](../../plans/m06-effects/queue-001.md#L57) · [F037](../../inventory/m06-effects/files-001.md#L48) / [F074](../../inventory/m06-effects/files-002.md#L46)

<a id="j-p-u32x4-contract"></a>
## 一个批次：普通图形接口、声明布局及正常状态

`core/fxjit/Public/P_u32x4.h`（F074:1–73）：`R_u32x4`（27–55）公有派生 `R_void<R_u32x4, C_u32x4>`；仅有静态尺度 `UINT32 IndexShift = 4`，没有本地 `IndexScale` 或自有实例字段。F064:222–225 的基类公开实例字段按声明顺序为 `UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`：是引用描述，不存放像素分量，字段 `const` 不限制目标写回。`P_u32x4`（F074:67–72）公有派生 `TIndexer<P_u32x4, R_u32x4>`、无自有实例字段；`TIndexer` 公有派生 `C_pVoid`（F064:238–239）。[F051:26–29、42](methods-j-u32x4.md#j-u32x4-init) 区分原值 `u32x4` 的 `UINT32 data[4]`（四分量、128 位逻辑载荷）与包装 `C_u32x4`；16 字节逻辑元素尺度不证明对象大小、对齐、字段偏移、ABI 或实际寻址。

F074 无本地条件分支（`#pragma once` 不是条件）；F081 `Public/SIMDJit.h:35,44,58` 引入 F051、F064、F074，均在 `WPFGFX_FXJIT_X86` 局部分支之外，不证明活动配置。以下按物理行和完整限定签名定位，不另造 methodId；勾选仅为普通接口层 `SourceLocated / Reviewed`，`mapping=NeedsEvidence`。十六个按值包装先将左代理转成 `C_u32x4`，不请求写回；右项如何交接见逐键表。

| 本地定义键 | 物理位置 | 普通职责及原证据键 |
|---|---:|---|
| [x] `R_u32x4::R_u32x4(UINT32, UINT32, UINT_PTR)` | F074:32–33 | 将基址标识、索引标识、位移依序转交 [F064:111](methods-j-pvoid.md#j-pvoid-ne03)；不证明实际绑定。 |
| [x] `R_u32x4::operator C_u32x4() const` | F074:35 | 向 [F064:120](methods-j-pvoid.md#j-pvoid-ne03) 请求读取，按值返回；只审调用边。 |
| [x] `C_u32x4 const& R_u32x4::operator=(C_u32x4 const&) const` | F074:36 | 向 [F064:146](methods-j-pvoid.md#j-pvoid-ne03) 转交原右值并请求写回，原样返回助手的只读引用；不确认实际写入或引用身份。 |
| [x] `C_u32x4 R_u32x4::operator+(C_u32x4 const&) const` | F074:38 | 加；[F051:59](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::operator-(C_u32x4 const&) const` | F074:39 | 左减右；[F051:60](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::operator&(C_u32x4 const&) const` | F074:40 | 位与；[F051:62](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::operator\|(C_u32x4 const&) const` | F074:41 | 位或；[F051:63](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::operator^(C_u32x4 const&) const` | F074:42 | 位异或；[F051:64](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::operator*(C_u32x4 const&) const` | F074:43 | 乘积低 32 位；[F051:65](methods-j-u32x4.md#j-u32x4-object-binary)，沿用 SSE4.1 前提。 |
| [x] `C_u32x4 R_u32x4::Min(C_u32x4 const&) const` | F074:44 | 无符号最小；[F020:757–771 ↔ F051:67](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::Max(C_u32x4 const&) const` | F074:45 | 无符号最大；[F020:732–746 ↔ F051:66](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::operator+(R_u32x4 const&) const` | F074:47 | 加，保留代理右项；[F051:101](methods-j-u32x4.md#j-u32x4-reference)。 |
| [x] `C_u32x4 R_u32x4::operator-(R_u32x4 const&) const` | F074:48 | 左减右，保留代理右项；[F051:102](methods-j-u32x4.md#j-u32x4-reference)。 |
| [x] `C_u32x4 R_u32x4::operator&(R_u32x4 const&) const` | F074:49 | 位与，保留代理右项；[F051:104](methods-j-u32x4.md#j-u32x4-reference)。 |
| [x] `C_u32x4 R_u32x4::operator\|(R_u32x4 const&) const` | F074:50 | 位或，保留代理右项；[F051:105](methods-j-u32x4.md#j-u32x4-reference)。 |
| [x] `C_u32x4 R_u32x4::operator^(R_u32x4 const&) const` | F074:51 | 位异或，保留代理右项；[F051:106](methods-j-u32x4.md#j-u32x4-reference)。 |
| [x] `C_u32x4 R_u32x4::operator*(R_u32x4 const&) const` | F074:52 | 乘积低 32 位，保留代理右项；[F051:107](methods-j-u32x4.md#j-u32x4-reference)，沿用 SSE4.1 前提。 |
| [x] `C_u32x4 R_u32x4::Min(R_u32x4 const&) const` | F074:53 | 无专属值类代理右项重载；右项经 F074:35 转值，再走 [F020:757–771 ↔ F051:67](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `C_u32x4 R_u32x4::Max(R_u32x4 const&) const` | F074:54 | 同样经 F074:35 转值，再走 [F020:732–746 ↔ F051:66](methods-j-u32x4.md#j-u32x4-object-binary)。 |
| [x] `P_u32x4::P_u32x4()` | F074:70 | 空体，默认初始化 [F064:242](methods-j-pvoid.md#j-pvoid-ne03) 的直接基类；不承诺为空或已经绑定。 |
| [x] `P_u32x4::P_u32x4(void*)` | F074:71 | 空体，原样转交 `pOrigin` 到 [F064:243](methods-j-pvoid.md#j-pvoid-ne03)；派生层不访问、复制数据或接管所有权。 |

<a id="j-p-u32x4-shared"></a>
### 共享证据：保留原键、原状态，不重计

| 原证据键 | 此处用途与边界 |
|---|---|
| [F020:183–190 ↔ F051:137](methods-j-u32x4.md#j-u32x4-object-binary) | `C_u32x4::BinaryOperation(OpType, C_u32x4 const&) const`，值右项的原 Reviewed 助手，不误配原数组右项。 |
| [F020:261–265 ↔ F051:141](methods-j-u32x4.md#j-u32x4-reference) | `C_u32x4::BinaryReference(OpType, R_u32x4 const&) const`，六个代理右项运算的原 Reviewed 助手，不用于两个极值、不接受为底层结果证据。 |
| [F064:39](methods-j-pvoid.md#j-pvoid-view) | `C_pVoid::operator P_u32x4&()`，隐式可变视图；原有限 Reviewed。 |
| [F064:51](methods-j-pvoid.md#j-pvoid-view) | `P_u32x4 const& C_pVoid::AsP_u32x4() const`，显式只读视图；原有限 Reviewed。 |
| [F064:63](methods-j-pvoid.md#j-pvoid-view) | `P_u32x4& C_pVoid::AsP_u32x4()`，显式可变视图；原有限 Reviewed。 |
| [F064:170](methods-j-pvoid.md#j-pvoid-ne03) | `R_void::BinaryOperation`，只有引用右项调用边，模板体原 NotReviewed。 |
| [F064:196](methods-j-pvoid.md#j-pvoid-ne03) | `R_void::UnaryOperation`，继承边界，原 NotReviewed，无本批调用结论。 |

表中逐键回连的 F051/F020 保留原有限 Reviewed；F064:111、120、146、242、243 保留原 NotReviewed。其余继承键按 [J-PVOID 原逐签名账](methods-j-pvoid.md#j-pvoid-ne03)保留原状态，不重列模板实例，不与 F037 派生类签名合并。原值乘法的配置前提不等于运行时能力验证。

**正常状态判据（未运行）：** 在有效绑定、独立分量、满足各调用配置前提的普通图形状态下，左 `[FFFFFFFF,00000000,80000000,00000003]`、右 `[00000001,00000001,7FFFFFFF,00000003]`（十六进制），同样的右值通过值或代理传入，预期如下；按值结果不应改写任一输入。

| 运算 | 预期四分量（十六进制） |
|---|---|
| 加 | `00000000,00000001,FFFFFFFF,00000006` |
| 减 | `FFFFFFFE,FFFFFFFF,00000001,00000000` |
| 与 | `00000001,00000000,00000000,00000003` |
| 或 | `FFFFFFFF,00000001,FFFFFFFF,00000003` |
| 异或 | `FFFFFFFE,00000001,FFFFFFFF,00000000` |
| 乘（满足 SSE4.1 前提） | `FFFFFFFF,00000000,80000000,00000009` |
| Min（无符号） | `00000001,00000000,7FFFFFFF,00000003` |
| Max（无符号） | `FFFFFFFF,00000001,80000000,00000003` |

对独立且有效的目标，读接口按值提供四个分量；显式赋值才请求写回该目标，其他元素应不变。构造只以参数原样转交或默认基类调用为本地判据，不据此认定零初始化、实际绑定或返回引用身份。

<a id="j-p-u32x4-unreviewed"></a>
## F037：仅登记七个定义签名，底层未审

`core/fxjit/Collector/P_u32x4.cpp`（F037:14 引入 `precomp.h`）仅登记定义入口及文本归属。七键均 `SourceLocated / NotReviewed`、`mapping=NeedsEvidence`；同签名不等于编译绑定。

| 未勾定义键 | 物理签名起始 | 文本归属 |
|---|---:|---|
| [ ] `P_u32x4& P_u32x4::operator+=(int)` | F037:32–33 | F074 无本地成员声明；[F064:257](methods-j-pvoid.md#j-pvoid-ne03) 属继承模板。 |
| [ ] `P_u32x4& P_u32x4::operator++()` | F037:60–61 | F074 无本地成员声明；[F064:288](methods-j-pvoid.md#j-pvoid-ne03) 不配对。 |
| [ ] `P_u32x4 P_u32x4::operator++(int)` | F037:82–83 | F074 无本地成员声明；[F064:294](methods-j-pvoid.md#j-pvoid-ne03) 不配对。 |
| [ ] `R_u32x4::R_u32x4(RefType, UINT32, UINT_PTR)` | F037:106–110 | 参数类型序列不同于 F074:32 的 `(UINT32, UINT32, UINT_PTR)`。 |
| [ ] `R_u32x4 P_u32x4::operator[](int) const` | F037:142–143 | F074 无本地成员声明；[F064:347](methods-j-pvoid.md#j-pvoid-ne03) 不配对。 |
| [ ] `R_u32x4::operator C_u32x4() const` | F037:163 | 与 F074:35 同签名，但两处都是定义文本；各保留物理键，不合并、不推断活动归属。 |
| [ ] `C_u32x4 const& R_u32x4::operator=(C_u32x4 const&)` | F037:190–191 | 无尾部 `const`，不与 F074:36 配对。 |

- [ ] <a id="j-p-u32x4-ne01"></a>**NE01 · 编译绑定、对齐及寿命。** 在 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 内按文件名查内容引用未见 `P_u32x4.cpp`，不证明其从未编入。活动翻译单元、重复签名的配置归属、实际 ABI、对齐及引用有效期仍待证；签名差异不定性为构建错误。
- [ ] <a id="j-p-u32x4-ne02"></a>**NE02 · C2 普通图形映射。** `core/resources/BlurEffect.cpp:1709–1714` 是箱式模糊行缓冲视图的普通消费者线索，只定位调用文本。在 `WpfGfxShape/Code` 有界查 `P_u32x4`、`R_u32x4`、`C_u32x4` 无同名命中；[C2](../../plans/m06-effects/mapping.md) 仍待正常消费者合同绑定，不据此判缺实现或等价。
- [ ] <a id="j-p-u32x4-ne03"></a>**NE03 · 范围外。** F037 全部定义体、F064 继承行为、实际索引/访存及后端实现保持未审；不开展代码生成实现、漏洞分析或利用，不列作后继。

**本地对账：** 28 个本地显式定义文本 = F074 **21 个有限 Reviewed**（代理构造/转换/赋值入口 3、普通运算 16、指针构造 2）＋ F037 **7 个 NotReviewed**。F074 无待配对外置方法声明；字段、静态常量、隐式成员和共享键不计。28 不是活动编译分母；正式闭包 0 类，Confirmed / NotImplemented 净增 0；模块分母仍 Unknown / MethodInventoryIncomplete。正式门不动；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。
