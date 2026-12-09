# M06-S2-J-P_u64x2 · F076 · 有限静态证据账

[组清单](checklist-003.md#j-p-u64x2-task) · [模块现行账](index.md#j-p-u64x2-local) · [原队列](../../plans/m06-effects/queue-001.md#L59) · [F076](../../inventory/m06-effects/files-002.md#L48)

<a id="j-p-u64x2-contract"></a>
## 一个批次：普通图形接口、声明布局及正常状态

F076 `core/fxjit/Public/P_u64x2.h:1–81` 无本地条件分支。`R_u64x2`（28–64）没有基类，是 `C_u64x2` 的下标引用代理，不是值对象。公开 `static const UINT32 IndexShift = 4` 表示逻辑元素尺度为 16 字节；本类未声明 `IndexScale`。四个私有实例字段按声明顺序为 `RefType const m_refType`、`UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`（60–63）；`C_u64x2`、`P_u64x2` 是友元（56–57）。`P_u64x2`（75–80）公开派生 `TIndexer<P_u64x2, R_u64x2>`，无自有实例字段；模板继承 `C_pVoid` 的关系沿用 F064:238–239 原账。区分 [F054:26–29、42–97](methods-j-u64x2.md) 的 `UINT64 qwords[2]`、值包装和这里的引用描述；不从元素尺度推断对象大小、字段偏移、对齐或 ABI。

F081 `SIMDJit.h:34、44、57` 在 `WPFGFX_FXJIT_X86` 条件块外依次纳入值头、PVOID 头与 F076；8–12 的宏默认规则不证明活动配置。以下按物理定义位置与完整限定签名去重，不另造 methodId。十个代理运算均在左项请求 F076:40 的按值转换，右项类型保持不变，结果按值返回；包装体没有显式赋值、写回或本地失败分支，不据此推断转换本体或下游行为。

| 本地定义键 | 物理行 | 普通职责及共享键 |
|---|---:|---|
| [x] `C_u64x2 R_u64x2::operator+(C_u64x2 const&) const` | F076:43 | 加；[F054:58](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator-(C_u64x2 const&) const` | F076:44 | 左减右；[F054:59](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator&(C_u64x2 const&) const` | F076:45 | 位与；[F054:60](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator\|(C_u64x2 const&) const` | F076:46 | 位或；[F054:61](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator^(C_u64x2 const&) const` | F076:47 | 位异或；[F054:62](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator+(R_u64x2 const&) const` | F076:49 | 加，右项保持代理；[F054:85](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator-(R_u64x2 const&) const` | F076:50 | 左减右，右项保持代理；[F054:86](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator&(R_u64x2 const&) const` | F076:51 | 位与，右项保持代理；[F054:87](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator\|(R_u64x2 const&) const` | F076:52 | 位或，右项保持代理；[F054:88](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `C_u64x2 R_u64x2::operator^(R_u64x2 const&) const` | F076:53 | 位异或，右项保持代理；[F054:89](methods-j-u64x2.md#j-u64x2-contracts)。 |
| [x] `P_u64x2::P_u64x2()` | F076:78 | 空体，默认初始化直接基类；[F064:242 原未审键](methods-j-pvoid.md#j-pvoid-ne03)。不承诺空或已绑定。 |
| [x] `P_u64x2::P_u64x2(void*)` | F076:79 | 空体，将 `pOrigin` 原样转交直接基类；[F064:243 原未审键](methods-j-pvoid.md#j-pvoid-ne03)。派生层不读写所指数据，不证明绑定、所有权或寿命。 |

## 共享证据逐键回连（不重计、不改原状态）

- 值右项五键复用 [F023:141–148 ↔ F054:92 `BinaryOperation(OpType, C_u64x2 const&) const`](methods-j-u64x2.md#j-u64x2-contracts)，不是静态 `u64x2` 重载；代理右项五键复用 [F023:219–230 ↔ F054:96 `BinaryReference(OpType, R_u64x2 const&) const`](methods-j-u64x2.md#j-u64x2-contracts)，与左项的 F076:40 不同键。两者沿用原有限按值合同，不重新审助手。
- [F064:41 `C_pVoid::operator P_u64x2&()`](methods-j-pvoid.md#j-pvoid-view)：隐式可变视图，原有限 Reviewed。
- [F064:53 `P_u64x2 const& C_pVoid::AsP_u64x2() const`](methods-j-pvoid.md#j-pvoid-view)：显式只读视图，原有限 Reviewed。
- [F064:65 `P_u64x2& C_pVoid::AsP_u64x2()`](methods-j-pvoid.md#j-pvoid-view)：显式可变视图，原有限 Reviewed。三键均不证明实际绑定或布局。
- 除已逐键回连的两条基类构造外，F064:246、257、267、278（常量偏移）、288、294、302、308（增减）、316、333（值偏移）、347、352（下标）、357（解引用）各保留 [J-PVOID 逐签名原未审账](methods-j-pvoid.md#j-pvoid-ne03)，不新增模板实例或定义数。`R_u64x2` 无 `R_void` 基类，不合并引用键。

**正常状态判据（未运行）：** 只在当前程序有效、输入已正常绑定且独立时，分别以值右项和同值代理覆盖十键。低、高分量的左 `(12, 5)` 与右 `(10, 3)` 对加、减、与、或、异或应分别得到 `(22, 8)`、`(2, 2)`、`(8, 1)`、`(14, 7)`、`(6, 6)`；加法的低分量回绕和减法的低分量借位均不传至高分量。预期两输入不变，结果独立；构造只核默认初始化直接基类与原样转交来源。这里不验证执行结果、实际读取或写回。

<a id="j-p-u64x2-unreviewed"></a>
## 仅登记：F076 三条待绑定声明

| 未勾键 | 声明行 | 未审边界 |
|---|---:|---|
| [ ] `R_u64x2::R_u64x2(RefType, UINT32, UINT32, UINT_PTR)` | F076:33–38 | 参数声明为引用类别、基址标识、索引标识及位移；本体与实际初始化未审。 |
| [ ] `R_u64x2::operator C_u64x2() const` | F076:40 | 声明按值转换，是十个包装的左项依赖；本体与实际读取未审。 |
| [ ] `C_u64x2 const& R_u64x2::operator=(C_u64x2 const&)` | F076:41 | 非 `const` 成员，声明返回只读引用；本体、写回与引用身份未审。 |

## 待证与本地对账

- [ ] <a id="j-p-u64x2-ne01"></a>**NE01 · 绑定、布局及寿命。** `src` 内按 `P_u64x2.h` 名定位该头；限定文本 `R_u64x2::` / `P_u64x2::` 仅命中 F076:24 注释。三声明未定位配对体，不断言定义缺失或构建失败；活动配置、绑定、实际布局与寿命待证。
- [ ] <a id="j-p-u64x2-ne02"></a>**NE02 · 正常图形 C2 映射。** 原 `WpfGfx/core` 的指针／代理同名检索只回到 fxjit 声明、值运算和聚合；原 `WpfGfx` 的 `AsP_u64x2` 仅命中 F064 两条声明内定义。`WpfGfxShape/Code` 有界整词检索 `P_u64x2`、`R_u64x2`、`C_u64x2`、`AsP_u64x2` 未命中；[C2 候选](../../plans/m06-effects/mapping.md#实际搜索边界)未绑定正常图形消费者，不据同名结果断言无调用、缺实现或等价。
- [ ] <a id="j-p-u64x2-ne03"></a>**NE03 · 范围外，未审、未领取。** 三声明本体、继承索引与底层访存、代码生成及下游执行均未审；不分析漏洞或利用。

**本地对账：** F076 **12/12 本地显式定义有限 Reviewed**（代理运算 10、指针构造 2），未审本地显式定义 0；另有 **3 条 `SourceLocated / NotReviewed` 待绑定声明**，不计定义。字段、常量、友元、隐式成员、共享键及模板实例不计。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。后继见[阶段二唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
