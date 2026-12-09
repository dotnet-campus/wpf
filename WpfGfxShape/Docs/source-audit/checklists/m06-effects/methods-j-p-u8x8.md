# M06-S2-J-P_u8x8 · F079 · 有限静态组账

[组清单](checklist-003.md#j-p-u8x8-task) · [模块现行账](index.md#j-p-u8x8-local) · [原队列](../../plans/m06-effects/queue-001.md#L62) · [F079](../../inventory/m06-effects/files-002.md#L51)

<a id="j-p-u8x8-contract"></a>

## 一个普通类批：接口、声明布局及正常状态

主类 `R_u8x8`；`P_u8x8` 的两个薄构造是同头配套接口，不另领类批。F079 `core/fxjit/Public/P_u8x8.h:1–82` 只有 `#pragma once`，无本地条件分支；F081 `SIMDJit.h:27、53` 在 `WPFGFX_FXJIT_X86` 为真时纳入值头和指针头，二者之间先纳入 F064（44）。F081:8–12 在该宏未预定义且定义了 `_X86_` 或 `_ARM_` 时将其置为 1；仅据此不能确认实际配置，也不推出宏为假时存在等价替代。

`R_u8x8`（28–65）无基类；公开常量 `IndexShift = 3`、`IndexScale = RefType_Index_8` 声明逻辑元素尺度为 8 字节。私有实例字段依序为 `RefType const m_refType`、`UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`（61–64），友元为 `C_u8x8`、`P_u8x8`（57–58）。`P_u8x8`（76–81）公开派生 `TIndexer<P_u8x8, R_u8x8>`，无自有实例字段；模板基类关系沿用 F064:238–239。代理描述、指针包装与 [F056:26–29 的 `UINT8 data[8]` 载荷](methods-j-u8x8.md#布局条件与支持)是不同声明；不由尺度或 `const` 推断对象大小、对齐、偏移、ABI 或目标数据只读。

十个运算均先请求左项按值转换，保持左右顺序及右项类型，按值返回；包装不显式写回、加锁、注册回调或返回错误码，无本地失败分支。下表按完整限定签名和物理位置去重，未见既有 methodId，不另造键。F056 的对应重载和 F025 的两个共享助手沿用 [原值合同](methods-j-u8x8.md#字节加减与按位运算)，F064 沿用 [原指针账](methods-j-pvoid.md#j-pvoid-ne03)，均不重计或改变原状态。

| 本地显式定义键 | 物理行 | 有限职责及共享键 |
|---|---:|---|
| [x] `C_u8x8 R_u8x8::operator+(C_u8x8 const&) const` | F079:44 | 字节加，值右项；F056:54。 |
| [x] `C_u8x8 R_u8x8::operator-(C_u8x8 const&) const` | F079:45 | 左减右，值右项；F056:55。 |
| [x] `C_u8x8 R_u8x8::operator&(C_u8x8 const&) const` | F079:46 | 按位与，值右项；F056:57。 |
| [x] `C_u8x8 R_u8x8::operator\|(C_u8x8 const&) const` | F079:47 | 按位或，值右项；F056:58。 |
| [x] `C_u8x8 R_u8x8::operator^(C_u8x8 const&) const` | F079:48 | 按位异或，值右项；F056:59。 |
| [x] `C_u8x8 R_u8x8::operator+(R_u8x8 const&) const` | F079:50 | 字节加，代理右项；F056:85。 |
| [x] `C_u8x8 R_u8x8::operator-(R_u8x8 const&) const` | F079:51 | 左减右，代理右项；F056:86。 |
| [x] `C_u8x8 R_u8x8::operator&(R_u8x8 const&) const` | F079:52 | 按位与，代理右项；F056:87。 |
| [x] `C_u8x8 R_u8x8::operator\|(R_u8x8 const&) const` | F079:53 | 按位或，代理右项；F056:88。 |
| [x] `C_u8x8 R_u8x8::operator^(R_u8x8 const&) const` | F079:54 | 按位异或，代理右项；F056:89。 |
| [x] `P_u8x8::P_u8x8()` | F079:79 | 空体、默认初始化直接基类；F064:242，不承诺为空或已绑定。 |
| [x] `P_u8x8::P_u8x8(void*)` | F079:80 | 空体、原样转交 `pOrigin`；F064:243，不承诺绑定、所有权或寿命。 |

**正常状态判据（未运行）：** 在当前程序有效且来源均正常绑定、相互独立时，对同一组输入分别用值右项和代理右项。取相邻字节左 `(255, 0)`、右 `(1, 1)`，加、减、与、或、异或应分别得 `(0, 1)`、`(254, 255)`、`(1, 0)`、`(255, 1)`、`(254, 1)`；其余分量独立计算，不跨字节进位或借位，不写回输入，结果按值返回。两构造仅核默认初始化直接基类或原样转交来源。

<a id="j-p-u8x8-unreviewed"></a>

## 仅登记：三条待绑定声明

- [ ] `R_u8x8::R_u8x8(RefType, UINT32, UINT32, UINT_PTR)` · F079:34–39；本体与实际初始化未审。
- [ ] `R_u8x8::operator C_u8x8() const` · F079:41；声明按值转换，本体与取值时机未审。
- [ ] `C_u8x8 const& R_u8x8::operator=(C_u8x8 const&)` · F079:42；非 `const` 成员，返回只读引用；本体、写回及返回对象身份未审。

- [ ] <a id="j-p-u8x8-ne01"></a>**NE01 · 配置、绑定、布局及寿命待证。** 未确认活动编译单元、三声明的绑定、实际布局或有效来源寿命；不判定义缺失。
- [ ] <a id="j-p-u8x8-ne02"></a>**NE02 · 正常图形 C2 映射待证。** [值合同的候选证据](methods-j-u8x8.md#j-u8x8-ne03)不证明 F079 的实际调用边；正常消费者、实参绑定与可观察结果待证。
- [ ] <a id="j-p-u8x8-ne03"></a>**NE03 · 范围外，未审、未领取。** 三声明本体、继承索引、实际访存及底层实现不展开。

**本地对账：** 12/12 本地显式定义有限 Reviewed（主类运算 10、配套构造 2）；另 3 条 `SourceLocated / NotReviewed` 声明不计定义。字段、常量、友元、隐式成员、继承和共享键不计。正式闭包 0 类，Confirmed / NotImplemented 无新增；完整分母仍 Unknown / MethodInventoryIncomplete，四格 NotRun，Stage3GlobalLocked，正式门未勾。
