# M06-S2-J-P_u64x1 · F075 · 有限静态证据账

[组清单](checklist-003.md#j-p-u64x1-task) · [模块现行账](index.md#j-p-u64x1-local) · [原队列](../../plans/m06-effects/queue-001.md#L58) · [F075](../../inventory/m06-effects/files-002.md#L47)

<a id="j-p-u64x1-contract"></a>
## 一个批次：普通图形接口、声明布局及正常状态

`core/fxjit/Public/P_u64x1.h`（F075:1–82）：`R_u64x1`（28–65）是 `C_u64x1` 的下标引用代理，无基类。`UINT32 IndexShift = 3`、`RefType IndexScale = RefType_Index_8` 表达八字节逻辑元素尺度；私有实例字段依次为 `RefType const m_refType`、`UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`（61–64），是引用描述，不是单分量值；`C_u64x1` 与 `P_u64x1` 为友元（57–58）。`P_u64x1`（75–80）公有派生 `TIndexer<P_u64x1, R_u64x1>`，无自有实例字段；该模板公有派生 `C_pVoid`（F064:238–239）。[F053:26–29、40–43](methods-j-u64x1.md#j-u64x1-init) 区分单分量 `UINT64 data[1]` 与值包装；不以该尺度或 `UINT_PTR` 声明推定对象大小、偏移、对齐或 ABI。

F075 无本地条件分支；F081 `SIMDJit.h:49–54` 在 `WPFGFX_FXJIT_X86` 真分支包含 F075，F053 同样在真分支（22–30），F064 在分支外（44）。F081:8–12 在该宏未定义时可由 `_X86_` 或 `_ARM_` 设置，不能据此认定实际平台配置。以下以物理行与完整限定签名定位，不新造 methodId。十个运算都在左侧请求 F075:41 的按值转换，随后按值返回 `C_u64x1`，包装体不调用赋值、不请求写回。

| 本地定义键 | 物理位置 | 普通职责及原证据键 |
|---|---:|---|
| [x] `C_u64x1 R_u64x1::operator+(C_u64x1 const&) const` | F075:44 | 加；值右项原样传入 [F053:51](methods-j-u64x1.md#j-u64x1-binary)。 |
| [x] `C_u64x1 R_u64x1::operator-(C_u64x1 const&) const` | F075:45 | 左减右；[F053:52](methods-j-u64x1.md#j-u64x1-binary)。 |
| [x] `C_u64x1 R_u64x1::operator&(C_u64x1 const&) const` | F075:46 | 位与；[F053:53](methods-j-u64x1.md#j-u64x1-binary)。 |
| [x] `C_u64x1 R_u64x1::operator\|(C_u64x1 const&) const` | F075:47 | 位或；[F053:54](methods-j-u64x1.md#j-u64x1-binary)。 |
| [x] `C_u64x1 R_u64x1::operator^(C_u64x1 const&) const` | F075:48 | 位异或；[F053:55](methods-j-u64x1.md#j-u64x1-binary)。 |
| [x] `C_u64x1 R_u64x1::operator+(R_u64x1 const&) const` | F075:50 | 加；右项仍为代理，走 [F053:75](methods-j-u64x1.md#j-u64x1-reference)。 |
| [x] `C_u64x1 R_u64x1::operator-(R_u64x1 const&) const` | F075:51 | 左减右；右项仍为代理，走 [F053:76](methods-j-u64x1.md#j-u64x1-reference)。 |
| [x] `C_u64x1 R_u64x1::operator&(R_u64x1 const&) const` | F075:52 | 位与；右项仍为代理，走 [F053:77](methods-j-u64x1.md#j-u64x1-reference)。 |
| [x] `C_u64x1 R_u64x1::operator\|(R_u64x1 const&) const` | F075:53 | 位或；右项仍为代理，走 [F053:78](methods-j-u64x1.md#j-u64x1-reference)。 |
| [x] `C_u64x1 R_u64x1::operator^(R_u64x1 const&) const` | F075:54 | 位异或；右项仍为代理，走 [F053:79](methods-j-u64x1.md#j-u64x1-reference)。 |
| [x] `P_u64x1::P_u64x1()` | F075:78 | 空体，默认初始化直接基类；[F064:242 原未审键](methods-j-pvoid.md#j-pvoid-ne03)，不承诺为空或已绑定。 |
| [x] `P_u64x1::P_u64x1(void*)` | F075:79 | 空体，原样转交 `pOrigin` 给直接基类；[F064:243 原未审键](methods-j-pvoid.md#j-pvoid-ne03)，不确认绑定或寿命。 |

值右项复用 [F022:107–114 ↔ F053:82 `BinaryOperation(OpType, C_u64x1 const&) const`](methods-j-u64x1.md#j-u64x1-binary)，不是 `u64x1 const&` 重载；代理右项复用 [F022:185–196 ↔ F053:86 `BinaryReference(OpType, R_u64x1 const&) const`](methods-j-u64x1.md#j-u64x1-reference)，不是 F075:41 左项转换。共享键保留原状态、不重计；[F064 类型视图原账](methods-j-pvoid.md#j-pvoid-view)无 `P_u64x1` 专属项，不借邻类视图。

**正常状态判据（未运行）：** 沿用原值合同，只在输入已有效绑定、提供独立普通值时，以左 12、右 10 分别覆盖值右项和同值代理：加、减、与、或、异或应分别得 22、2、8、14、6，输入不变、结果独立。此判据只描述包装预期，不证明绑定、读写或执行结果。两个指针构造的本地判据仅是默认调用与原样转交来源。

<a id="j-p-u64x1-unreviewed"></a>
## 仅登记：F075 未审声明及继承边界

| 未勾键 | 声明行 | 未审边界 |
|---|---:|---|
| [ ] `R_u64x1::R_u64x1(RefType, UINT32, UINT32, UINT_PTR)` | F075:34–39 | 声明接收类别、基址标识、索引标识和位移；本体及初始化未审。 |
| [ ] `R_u64x1::operator C_u64x1() const` | F075:41 | 声明按值返回，是十个包装的左项依赖；本体及实际读取未审。 |
| [ ] `C_u64x1 const& R_u64x1::operator=(C_u64x1 const&)` | F075:42 | 非 `const` 成员，声明返回只读引用；本体、写回及引用身份未审。 |

继承自 F064 的两个构造（242、243）与偏移、增减、下标、解引用各重载（246、257、267、278、288、294、302、308、316、333、347、352、357）逐键留在 [J-PVOID 原未审账](methods-j-pvoid.md#j-pvoid-ne03)。不新增模板实例或定义计数。

## 未勾待证与本地对账

- [ ] <a id="j-p-u64x1-ne01"></a>**NE01 · 绑定、布局及寿命。** 在原 `WpfGfx` 搜索 `R_u64x1` / `P_u64x1` 的 `::` 限定文本只命中 F075:24 的注释。三条声明未定位配对本体，不断言无定义或构建失败。活动配置、实际大小、对齐、字段偏移、ABI、初始化及寿命待证。
- [ ] <a id="j-p-u64x1-ne02"></a>**NE02 · C2 正常图形映射。** 在 `WpfGfxShape/Code` 有界整词搜索 `P_u64x1`、`R_u64x1`、`C_u64x1` 无命中；[C2 原证据](methods-j-u64x1.md#j-u64x1-ne02)是相邻程序记录及解析入口，尚无与 F075 包装、已绑定普通值及独立结果的直接映射。保留 `NeedsEvidence`，不判缺实现或等价。
- [ ] <a id="j-p-u64x1-ne03"></a>**NE03 · 范围外，未审、未领取。** 三条外置本体、F064 继承实现、实际访存及执行、机器码生成均未审；不分析漏洞或利用。

**本地对账：** F075 **12/12 本地显式定义 `SourceLocated / Reviewed`**（代理普通运算 10、指针构造 2），未审本地显式定义 0；另有 **3 条 `SourceLocated / NotReviewed` 待绑定声明**，不计定义。隐式成员、字段、常量、友元和共享键均不计。正式闭包 0 类，Confirmed / NotImplemented 净增 0；模块完整分母 Unknown / MethodInventoryIncomplete。正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
