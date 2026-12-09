# M06-S2-J-P_u32x2 · F073 · 有限静态证据账

[组清单](checklist-003.md#j-p-u32x2-task) · [模块现行账](index.md#j-p-u32x2-local) · [原队列](../../plans/m06-effects/queue-001.md#L56) · [F073](../../inventory/m06-effects/files-002.md#L45)

<a id="j-p-u32x2-contract"></a>
## 一个类批次：普通图形接口、声明布局及正常状态

F073 `core/fxjit/Public/P_u32x2.h:1–82`。`R_u32x2`（28–65）是 `P_u32x2` 下标引用代理，无基类。`IndexShift = 3`、`IndexScale = RefType_Index_8` 表达八字节逻辑元素尺度。私有实例字段按声明顺序为 `RefType const m_refType`、`UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`；`C_u32x2`、`P_u32x2` 为友元（57–64）。字段存的是目标描述，不内嵌图形分量；字段 `const` 不限制目标数据可否写入。`P_u32x2`（76–81）公有派生 `TIndexer<P_u32x2, R_u32x2>`，无自有实例字段；`TIndexer` 公有派生 `C_pVoid`（F064:238–239）。原值类型 F050:26–29 的 `u32x2` 声明 `UINT32 data[2]`，逻辑有效载荷 64 位；`C_u32x2` 是值包装（F050:42），不等同于该数组布局。上述证据不确定任何代理/包装对象的大小、对齐、字段偏移、ABI 或实际寻址。

F073 本地无条件分支，`#pragma once` 不是条件；`Public/SIMDJit.h:22–30,49–54` 在 `WPFGFX_FXJIT_X86` 分支分别引入 F050（25）及 F073（51），不是活动配置证明。按物理行与完整限定签名定位，不另造 methodId。下表勾选仅为本地普通职责 `SourceLocated / Reviewed`，`mapping=NeedsEvidence`。十个二元定义均先将左代理转换成 `C_u32x2`，右项类别按签名保留，结果按值返回，本层不请求写回。左项转换实现及实际读写不由包装表确认。

| 本地定义键 | 物理位置 | 普通职责及原证据键 |
|---|---:|---|
| [x] `C_u32x2 R_u32x2::operator+(C_u32x2 const&) const` | F073:44 | 加，包装值右项；[F050:59](methods-j-u32x2.md#j-u32x2-object-binary)。 |
| [x] `C_u32x2 R_u32x2::operator-(C_u32x2 const&) const` | F073:45 | 左减右，包装值右项；[F050:60](methods-j-u32x2.md#j-u32x2-object-binary)。 |
| [x] `C_u32x2 R_u32x2::operator&(C_u32x2 const&) const` | F073:46 | 位与，包装值右项；[F050:63](methods-j-u32x2.md#j-u32x2-object-binary)。 |
| [x] `C_u32x2 R_u32x2::operator\|(C_u32x2 const&) const` | F073:47 | 位或，包装值右项；[F050:64](methods-j-u32x2.md#j-u32x2-object-binary)。 |
| [x] `C_u32x2 R_u32x2::operator^(C_u32x2 const&) const` | F073:48 | 位异或，包装值右项；[F050:65](methods-j-u32x2.md#j-u32x2-object-binary)。 |
| [x] `C_u32x2 R_u32x2::operator+(R_u32x2 const&) const` | F073:50 | 加，代理右项；[F050:94](methods-j-u32x2.md#j-u32x2-reference)。 |
| [x] `C_u32x2 R_u32x2::operator-(R_u32x2 const&) const` | F073:51 | 左减右，代理右项；[F050:95](methods-j-u32x2.md#j-u32x2-reference)。 |
| [x] `C_u32x2 R_u32x2::operator&(R_u32x2 const&) const` | F073:52 | 位与，代理右项；[F050:96](methods-j-u32x2.md#j-u32x2-reference)。 |
| [x] `C_u32x2 R_u32x2::operator\|(R_u32x2 const&) const` | F073:53 | 位或，代理右项；[F050:97](methods-j-u32x2.md#j-u32x2-reference)。 |
| [x] `C_u32x2 R_u32x2::operator^(R_u32x2 const&) const` | F073:54 | 位异或，代理右项；[F050:98](methods-j-u32x2.md#j-u32x2-reference)。 |
| [x] `P_u32x2::P_u32x2()` | F073:79 | 空体，默认初始化直接基类；[F064:242 原未审键](methods-j-pvoid.md#j-pvoid-ne03)。不承诺为空或已绑定。 |
| [x] `P_u32x2::P_u32x2(void*)` | F073:80 | 空体，原样转交 `pOrigin` 给直接基类；[F064:243 原未审键](methods-j-pvoid.md#j-pvoid-ne03)。派生层不访问、复制数据或声明接管所有权。 |

**共享证据逐键保真：** F050:59、60、63–65 对应 `C_u32x2 const&`，不误配 `u32x2 const&` 的重载；其 [F019:185–192 ↔ F050:115](methods-j-u32x2.md#j-u32x2-object-binary) 是原 `BinaryOperation(OpType, C_u32x2 const&) const`。F050:94–98 对应 `R_u32x2 const&`，其 [F019:263–274 ↔ F050:119](methods-j-u32x2.md#j-u32x2-reference) 是原 `BinaryReference(OpType, R_u32x2 const&) const`，不是 F073 的转换、赋值或读写定义。上述原键保留原有限 Reviewed；F064 两条构造保留 NotReviewed。F064 的 [C_pVoid 类型视图原账](methods-j-pvoid.md#j-pvoid-view) 无 `P_u32x2` 专属项；不借邻类视图。`R_u32x2` 不继承 `R_void`，不与其同形键配对。共享键均不重计。

**正常状态判据（未运行）：** 仅对分量已有效绑定且彼此独立的普通图形数据，左 `[FFFFFFFF,00000000]`、右 `[00000001,00000001]`（十六进制），包装值和同值代理两路均预期加 `[00000000,00000001]`、减 `[FFFFFFFE,FFFFFFFF]`、与 `[00000001,00000000]`、或 `[FFFFFFFF,00000001]`、异或 `[FFFFFFFE,00000001]`。这区分独立分量回绕、反序减及位运算；按值结果不应更改任一输入。构造只以默认基类调用或原样转交来源为本地判据；不能由这组判据推断绑定已发生、写回目标或返回引用身份。

<a id="j-p-u32x2-unreviewed"></a>
## 仅登记：F073 未审声明及继承边界

| 未勾键 | 声明行 | 边界 |
|---|---:|---|
| [ ] `R_u32x2::R_u32x2(RefType, UINT32, UINT32, UINT_PTR)` | F073:34–39 | 接收类别、基址标识、索引标识、位移；初始化行为未审。 |
| [ ] `R_u32x2::operator C_u32x2() const` | F073:41 | 为十个包装运算的左项依赖，声明返回值；本体与实际读取未审。 |
| [ ] `C_u32x2 const& R_u32x2::operator=(C_u32x2 const&)` | F073:42 | 非 `const` 成员，返回 `const&`；写回行为与引用身份均未审。 |

F064:242、243 的直接基类构造及 F064:246、257、267、278、288、294、302、308、316、333、347、352、357 的继承偏移、增减、下标和解引用各重载，逐键保留 [J-PVOID 原未审账](methods-j-pvoid.md#j-pvoid-ne03)，不新增实例或定义数。

## 未勾待证与本地对账

- [ ] <a id="j-p-u32x2-ne01"></a>**NE01 · 绑定、布局及寿命。** 在原树 `src` 按 `P_u32x2` 文件名只定位该头；在 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 查 `R_u32x2::` / `P_u32x2::` 限定文本，只命中 F073:24 的注释。三条声明未定位配对体；不据此断言无定义或构建失败。活动配置、绑定、实际大小、对齐、偏移、ABI、初始化及寿命待证。
- [ ] <a id="j-p-u32x2-ne02"></a>**NE02 · 正常图形映射。** `WpfGfxShape/Code` 有界整词检索 `P_u32x2`、`R_u32x2`、`C_u32x2` 未命中；[C2](../../plans/m06-effects/mapping.md#实际搜索边界) 只有邻近入口，未绑定正常图形消费者及两分量数值/状态合同。不排除异名，也不判缺实现或等价。
- [ ] <a id="j-p-u32x2-ne03"></a>**NE03 · 范围外，未审、未领取。** 待绑定三键的本体、F064 继承行为、实际读写、下游执行及非正常状态未审。代码生成实现、漏洞与利用不审。

**本地对账：** F073 本地显式定义 **12/12 有限 Reviewed**（10 个代理运算、2 个指针构造），未审本地显式定义 0；另有 **3 条 `SourceLocated / NotReviewed` 待绑定声明**，不计定义。隐式成员、字段、常量、友元及共享键均不计。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3GlobalLocked。
