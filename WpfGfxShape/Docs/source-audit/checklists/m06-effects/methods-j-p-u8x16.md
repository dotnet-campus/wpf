# M06-S2-J-P_u8x16 · F078 · 有限静态证据账

[组清单](checklist-003.md#j-p-u8x16-task) · [模块现行账](index.md#j-p-u8x16-local) · [原队列](../../plans/m06-effects/queue-001.md#L61) · [F078](../../inventory/m06-effects/files-002.md#L50)

<a id="j-p-u8x16-contract"></a>

## 一个批次：普通图形接口、声明布局及正常状态

以 `R_u8x16` 为唯一主类，`P_u8x16` 的两个薄构造只作为同头配套接口纳入，不另领类批。F078 `core/fxjit/Public/P_u8x16.h:1–81` 有 `#pragma once`，无本地条件分支。F081 `SIMDJit.h:37、44、61` 在架构条件块外依次引入 `C_u8x16.h`、`PVoid.h`、`P_u8x16.h`；8–12 只是宏默认规则，不证明活动配置。按完整限定签名和物理位置去重，未见既有 methodId，不另造键。

`R_u8x16`（28–64）无基类，是 `C_u8x16` 的下标引用代理。公开 `static const UINT32 IndexShift = 4` 声明逻辑元素尺度为 16 字节，未声明 `IndexScale`。私有实例字段依声明顺序为 `RefType const m_refType`、`UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`（60–63）；友元为 `C_u8x16`、`P_u8x16`（56–57）。`P_u8x16`（75–80）公开派生 `TIndexer<P_u8x16, R_u8x16>`，无自有实例字段；模板派生 `C_pVoid` 沿用 F064:238–239 原账。这里的引用描述、指针包装与 [F055:26–29、43–99 的 `UINT8 data[16]` 载荷和值包装](methods-j-u8x16.md#j-u8x16-layout)是不同声明，不用元素尺度推断对象大小、对齐、字段偏移或 ABI。

十个运算均先请求 F078:40 的左项按值转换，保持右项的类型及操作数顺序，按值返回。包装体不显式赋值、写回、加锁、注册回调或返回失败码，也没有本地失败分支；这不证明依赖本体的执行行为。表中 F055 右项重载均沿用 [J-C_u8x16 原有限证据](methods-j-u8x16.md)，不计入 F078。

| 本地显式定义键 | 物理行 | 有限职责及共享键 |
|---|---:|---|
| [x] `C_u8x16 R_u8x16::operator+(C_u8x16 const&) const` | F078:43 | 字节加，值右项；F055:54。 |
| [x] `C_u8x16 R_u8x16::operator-(C_u8x16 const&) const` | F078:44 | 字节减，左减右，值右项；F055:55。 |
| [x] `C_u8x16 R_u8x16::operator&(C_u8x16 const&) const` | F078:45 | 按位与，值右项；F055:57。 |
| [x] `C_u8x16 R_u8x16::operator\|(C_u8x16 const&) const` | F078:46 | 按位或，值右项；F055:58。 |
| [x] `C_u8x16 R_u8x16::operator^(C_u8x16 const&) const` | F078:47 | 按位异或，值右项；F055:59。 |
| [x] `C_u8x16 R_u8x16::operator+(R_u8x16 const&) const` | F078:49 | 字节加，右项保持代理；F055:85。 |
| [x] `C_u8x16 R_u8x16::operator-(R_u8x16 const&) const` | F078:50 | 字节减，左减右，右项保持代理；F055:86。 |
| [x] `C_u8x16 R_u8x16::operator&(R_u8x16 const&) const` | F078:51 | 按位与，右项保持代理；F055:87。 |
| [x] `C_u8x16 R_u8x16::operator\|(R_u8x16 const&) const` | F078:52 | 按位或，右项保持代理；F055:88。 |
| [x] `C_u8x16 R_u8x16::operator^(R_u8x16 const&) const` | F078:53 | 按位异或，右项保持代理；F055:89。 |
| [x] `P_u8x16::P_u8x16()` | F078:78 | 空体，默认初始化直接基类；[F064:242 原未审键](methods-j-pvoid.md#j-pvoid-ne03)，不承诺为空或已绑定。 |
| [x] `P_u8x16::P_u8x16(void*)` | F078:79 | 空体，将 `pOrigin` 原样转交直接基类；[F064:243 原未审键](methods-j-pvoid.md#j-pvoid-ne03)，派生层不承诺绑定、所有权或寿命。 |

### 共享证据：逐键回连，不重计、不改原状态

- 五个值右项复用 F055:94 ↔ F024:63–70 `C_u8x16::BinaryOperation(OpType, C_u8x16 const&) const`；五个代理右项复用 F055:98 ↔ F024:141–152 `C_u8x16::BinaryReference(OpType, R_u8x16 const&) const`。[原有限按值合同](methods-j-u8x16.md)区分对象标识、引用描述与静态值快照；不把代理右项当作 F078:40 的第二次左项转换。
- [F064:37 `C_pVoid::operator P_u8x16&()`](methods-j-pvoid.md#j-pvoid-view)：隐式可变视图，原有限 Reviewed。
- [F064:49 `P_u8x16 const& C_pVoid::AsP_u8x16() const`](methods-j-pvoid.md#j-pvoid-view)：显式只读视图，原有限 Reviewed。
- [F064:61 `P_u8x16& C_pVoid::AsP_u8x16()`](methods-j-pvoid.md#j-pvoid-view)：显式可变视图，原有限 Reviewed。三键均不证明实际绑定或布局。
- 除表中两条基类构造，F064:246、257、267、278、288、294、302、308、316、333、347、352、357 各保留 [J-PVOID 原逐签名未审状态](methods-j-pvoid.md#j-pvoid-ne03)，不把继承接口当作已证调用或新模板实例。`R_u8x16` 无 `R_void` 基类。

**正常状态判据（未运行）：** 在当前图形程序有效、两个来源正常绑定且独立的前提下，分别以值右项和同值代理覆盖十个运算。取两个相邻分量的左 `(255, 0)`、右 `(1, 1)`，加、减、与、或、异或预期分别为 `(0, 1)`、`(254, 255)`、`(1, 0)`、`(255, 1)`、`(254, 1)`；其余分量各自按同一合同处理，不应跨分量进位或借位。预期源值不变，结果独立；构造仅核默认初始化直接基类或原样转交来源。不把判据写成执行结果。

<a id="j-p-u8x16-unreviewed"></a>

## 仅登记：三条待绑定声明

| 未勾键 | 声明行 | 未审边界 |
|---|---:|---|
| [ ] `R_u8x16::R_u8x16(RefType, UINT32, UINT32, UINT_PTR)` | F078:33–38 | 声明引用类别、基址标识、索引标识及位移；本体与实际初始化未审。 |
| [ ] `R_u8x16::operator C_u8x16() const` | F078:40 | 声明按值转换，是十个包装的左项依赖；本体与取值时机未审。 |
| [ ] `C_u8x16 const& R_u8x16::operator=(C_u8x16 const&)` | F078:41 | 非 `const` 成员，声明返回只读引用；本体、写回及返回对象身份未审。 |

## 待证与本地对账

- [ ] <a id="j-p-u8x16-ne01"></a>**NE01 · 实际配置、绑定、布局及寿命。** 本批只核 F078 本地窗口、F081 包含和共享声明；三条本体不在本地窗，未确认活动编译单元、实际绑定、布局、所有权或来源寿命。后续取证并验收正常状态判据，不断言定义缺失。
- [ ] <a id="j-p-u8x16-ne02"></a>**NE02 · 正常图形 C2 映射。** 复用 [J-C_u8x16 的候选证据](methods-j-u8x16.md#j-u8x16-ne03)、[J-PVOID 原账](methods-j-pvoid.md)及 [C2 搜索边界](../../plans/m06-effects/mapping.md#实际搜索边界)。邻近候选未建立本组真实调用边；正常图形调用者、实参绑定及逐分量可观察结果仍待证，不能据此判 `Confirmed` 或 `NotImplemented`。
- [ ] <a id="j-p-u8x16-ne03"></a>**NE03 · 范围外，未审、未领取。** 三声明本体、继承索引、实际访存、代码生成及下游执行不审，不分析漏洞或利用。

**本地对账：** F078 **12/12 本地显式定义有限 Reviewed**（主类运算 10、配套构造 2），未审本地显式定义 0；另有 **3 条 `SourceLocated / NotReviewed` 待绑定声明**，不计定义。无本地显式析构、自由函数、可执行宏、模板定义或匿名可执行体；字段、常量、友元、隐式成员、模板实例及共享键不计。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。[唯一后继](../../reviews/m01-av/index.md#stage2-evidence-blocker)只登记。
