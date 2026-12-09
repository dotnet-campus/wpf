# M06-S2-J-P_u16x4 · F070 · 有限静态证据账

[组清单](checklist-002.md#j-p-u16x4-task) · [模块现行账](index.md#j-p-u16x4-local) · [队列](../../plans/m06-effects/queue-001.md#L53) · [F070](../../inventory/m06-effects/files-002.md#L42)

<a id="j-p-u16x4-contract"></a>
## 普通图形类型、声明布局及状态职责

F070:28–71 的 `R_u16x4` 是下标引用代理，无基类；声明 `UINT32 IndexShift = 3`、`RefType IndexScale = RefType_Index_8`，以及按声明顺序排列的 `RefType const m_refType`、`UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement` 四个私有字段，`C_u16x4` 与 `P_u16x4` 为友元（F070:63–70）。代理保存目标描述，不内嵌四个分量；字段声明只约束描述本身，不证明所引用的图形数据不可变。F070:82–87 的 `P_u16x4` 无自有实例字段，公有派生 `TIndexer<P_u16x4, R_u16x4>`，其直接基类再公有派生 `C_pVoid`（F064:238–239）。F047:26–29 的 `u16x4` 声明四个 `UINT16` 分量，逻辑有效载荷为 64 位；F047:42–51 的 `C_u16x4` 是值接口。尺度常量与 8 字节逻辑元素相符，不是包装对象大小、偏移、对齐、ABI 或实际索引证明。

F070 本地只有 `#pragma once`，无本地条件分支；`Public/SIMDJit.h:22–30,49–54` 在 `WPFGFX_FXJIT_X86` 分支分别引入 F047、F070。这是包含入口证据，不证明实际编译配置。按物理行和限定签名去重。表中 `R`、`C`、`P` 分别指 `R_u16x4`、`C_u16x4`、`P_u16x4`。`[x]` 仅标记本地普通包装职责 `SourceLocated / Reviewed`，`mapping=NeedsEvidence`。14 个 `R` 运算均将左代理转为 `C`、按值返回 `C`；本层不请求写回或转移所有权，不承诺左代理的实际读取行为。

| 本地定义键 | 物理位置 | 普通接口合同与逐键回链（共享状态不变） |
|---|---|---|
| [x] `C R::operator+(C const&) const` | F070:44 | 值右项，加；[F047:53](methods-j-u16x4.md#j-u16x4-binary)。 |
| [x] `C R::operator-(C const&) const` | F070:45 | 值右项，减；保持左减右，[F047:54](methods-j-u16x4.md#j-u16x4-binary)。 |
| [x] `C R::operator&(C const&) const` | F070:46 | 值右项，位与；[F047:56](methods-j-u16x4.md#j-u16x4-numeric)。 |
| [x] `C R::operator\|(C const&) const` | F070:47 | 值右项，位或；[F047:57](methods-j-u16x4.md#j-u16x4-numeric)。 |
| [x] `C R::operator^(C const&) const` | F070:48 | 值右项，位异或；[F047:58](methods-j-u16x4.md#j-u16x4-numeric)。 |
| [x] `C R::AddSaturate(C const&) const` | F070:50 | 值右项，无符号饱和加接口；[F047:60](methods-j-u16x4.md#j-u16x4-numeric)。 |
| [x] `C R::SubSaturate(C const&) const` | F070:51 | 值右项，无符号饱和减接口；[F047:61](methods-j-u16x4.md#j-u16x4-numeric)。 |
| [x] `C R::operator+(R const&) const` | F070:53 | 右项仍为引用代理；[F047:96](methods-j-u16x4.md#j-u16x4-reference)。 |
| [x] `C R::operator-(R const&) const` | F070:54 | 右项仍为引用代理，保持左减右；[F047:97](methods-j-u16x4.md#j-u16x4-reference)。 |
| [x] `C R::operator&(R const&) const` | F070:55 | 右项仍为引用代理；[F047:98](methods-j-u16x4.md#j-u16x4-reference)。 |
| [x] `C R::operator\|(R const&) const` | F070:56 | 右项仍为引用代理；[F047:99](methods-j-u16x4.md#j-u16x4-reference)。 |
| [x] `C R::operator^(R const&) const` | F070:57 | 右项仍为引用代理；[F047:100](methods-j-u16x4.md#j-u16x4-reference)。 |
| [x] `C R::AddSaturate(R const&) const` | F070:59 | F047 未声明饱和加的引用右项重载；右代理须经 F070:41 的隐式转值，匹配[值重载 F047:60](methods-j-u16x4.md#j-u16x4-numeric)。 |
| [x] `C R::SubSaturate(R const&) const` | F070:60 | F047 未声明饱和减的引用右项重载；右代理须经 F070:41 的隐式转值，匹配[值重载 F047:61](methods-j-u16x4.md#j-u16x4-numeric)，保持左减右。 |
| [x] `P::P()` | F070:85 | 空体，默认初始化直接基类（F064:242）；不承诺空状态或已经绑定有效图形数据。 |
| [x] `P::P(void*)` | F070:86 | 原样转交 `pOrigin` 给 F064:243；派生层不访问或复制数据，不声明所有权或独立寿命。 |

**同形共享证据：** 表中的 F047 值键与引用键各留 [J-C_u16x4 原账](methods-j-u16x4.md)，原有限 Reviewed 不变。F016:185–196 ↔ F047:116 的 `C_u16x4::BinaryReference(OpType, R_u16x4 const&) const` 只回连[原账](methods-j-u16x4.md#j-u16x4-reference)，不是 F070 的转换或写回定义。F064 两个构造键只回连下表的未审原账。F064 的 `C_pVoid` 类型视图表无 `P_u16x4` 专属视图，不借用相邻类型的勾选；`R_u16x4` 不继承 `R_void`，其三条声明也不与 `R_void` 的同形方法配对。共享键一律不重计。

**普通验收判据（未运行）：** 在图形数据已有效绑定的前提下，以索引顺序取左值 `[FFFF,0000,8000,1234]`、右值 `[0001,0001,8000,1234]`（十六进制）。同一右值以值和代理传入，预期加为 `[0000,0001,0000,2468]`、减为 `[FFFE,FFFF,0000,0000]`，饱和加、减分别为 `[FFFF,0001,FFFF,2468]`、`[FFFE,0000,0000,0000]`；位运算按位比较。各结果按值返回，不把任一输入登记为写回目标。这里记录预期，不证明构造、读取、写回或执行结果。

<a id="j-p-u16x4-unreviewed"></a>
## F070 声明与共享未审键

| 未勾键 | 物理位置 | 已定位的声明或证据边界 |
|---|---|---|
| [ ] `R_u16x4::R_u16x4(RefType, UINT32, UINT32, UINT_PTR)` | F070:34–39 | 声明接收引用种类、基址及索引标识、位移；初始化行为未审，未定位配对体。 |
| [ ] `R_u16x4::operator C_u16x4() const` | F070:41 | 声明只读限定成员的按值转换；是本地运算的左项依赖及两个饱和重载的右项依赖，未定位配对体。 |
| [ ] `C_u16x4 const& R_u16x4::operator=(C_u16x4 const&)` | F070:42 | 声明写回形态：成员非 `const`，返回 `C_u16x4 const&`；不能从签名证明写入何物或返回引用身份，未定位配对体。 |
| [ ] `TIndexer::TIndexer()` | F064:242 | F070:85 直接基类构造，只回连 [J-PVOID 未审原账](methods-j-pvoid.md#j-pvoid-ne03)。 |
| [ ] `TIndexer::TIndexer(void*)` | F064:243 | F070:86 直接基类构造，只回连 [J-PVOID 未审原账](methods-j-pvoid.md#j-pvoid-ne03)。 |

继承的偏移、增减、下标、解引用各重载仍逐键留在 [F064 原账](methods-j-pvoid.md#j-pvoid-ne03)（F064:246、257、267、278、288、294、302、308、316、333、347、352、357）；它们不是 F070 定义，不新增模板实例计数。

## 未勾验收与组末对账

- [ ] <a id="j-p-u16x4-ne01"></a>**NE01 · 定义绑定、布局及寿命。** 在 `src` 按类限定 `R_u16x4` 定义及 `P_u16x4.cpp` 名称检索未命中；不能证明声明无定义或构建失败。实际活动配置、三键绑定、对象大小、对齐、ABI、初始化与寿命仍待证；这里只接受现有静态资料，不运行验证。
- [ ] <a id="j-p-u16x4-ne02"></a>**NE02 · C2 正常图形映射。** `WpfGfxShape/Code` 有界检索 `P_u16x4`、`R_u16x4`、`C_u16x4` 无同名命中；仍需按正常图形消费者绑定四分量类型与状态合同。不排除异名，不认定缺实现或等价。
- [ ] <a id="j-p-u16x4-ne03"></a>**NE03 · 范围外，未审、未领取。** F070 三条声明的实现、F064 继承行为、实际读写及下游执行均不补勾。不展开机器码、漏洞分析或利用。

**本地对账：** 16 个本地显式定义 = 14 个代理运算 + 2 个指针构造，均仅有限 Reviewed；未审本地显式定义 0，另有 3 个 `SourceLocated / NotReviewed` 待绑定声明，不计入定义数。常量、字段、友元、隐式成员及共享键不计。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete，正式父门不动，四格 NotRun，Stage3GlobalLocked。
