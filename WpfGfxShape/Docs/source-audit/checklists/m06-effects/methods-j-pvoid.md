# M06-S2-J-PVOID：C_pVoid 类型视图

[组清单](checklist-002.md#j-pvoid-task) · [现行账](index.md#j-pvoid-local) · [队列](../../plans/m06-effects/queue-001.md#L47) · [F031](../../inventory/m06-effects/files-001.md#L42) / [F064](../../inventory/m06-effects/files-002.md#L36)

<a id="j-pvoid-view"></a>

## 本批：同一包装对象的类型视图

实核 F064:26–68：三个签名族共享同一职责，不因类型或重载拆批。每条仅对 `this` 作 `reinterpret_cast` 并返回引用；转换对象是包装器，不是它所描述的图形数据。没有复制、分配、所有权转移、参数校验或失败返回；`const` 重载保留只读限定，非 `const` 重载返回可变引用。引用没有独立寿命，不应从接口推定可超出原对象寿命。三族均无本地预处理条件。

布局证据：`C_pVoid` 公有派生自 `C_Variable`，未声明独有数据成员；`Public/Variable.h:47–70` 有 `UINT32 m_ID`。按目标头查得表中 11 个类型均声明为 `TIndexer` 的公有派生，F064:238–239 的 `TIndexer` 再继承 `C_pVoid`；实际核读 `P_u8.h:51–56` 和 `P_f32x1.h:62–68` 的类型体，其余目标头只核继承声明。继承声明及源表达式说明视图意图，不证明每个目标的实际对象类型、大小、对齐或引用在目标 ABI 下有效，见 [NE01](#j-pvoid-ne01)。

每个目标的头文件与继承声明行：`P_u8.h:51`、`P_u16.h:51`、`P_u32.h:69`、`P_u8x16.h:75`、`P_u16x8.h:81`、`P_u32x4.h:67`、`P_s32x4.h:56`、`P_u64x2.h:75`、`P_u128x1.h:57`、`P_f32x1.h:62`、`P_f32x4.h:111`（均在 `core/fxjit/Public`）。以下物理行加完整签名作为本地定位键，未找到可沿用的既有 methodId，不另造 ID。

### 隐式可变视图

- [x] `C_pVoid::operator P_u8&()` · F064:34
- [x] `C_pVoid::operator P_u16&()` · F064:35
- [x] `C_pVoid::operator P_u32&()` · F064:36
- [x] `C_pVoid::operator P_u8x16&()` · F064:37
- [x] `C_pVoid::operator P_u16x8&()` · F064:38
- [x] `C_pVoid::operator P_u32x4&()` · F064:39
- [x] `C_pVoid::operator P_s32x4&()` · F064:40
- [x] `C_pVoid::operator P_u64x2&()` · F064:41
- [x] `C_pVoid::operator P_u128x1&()` · F064:42
- [x] `C_pVoid::operator P_f32x1&()` · F064:43
- [x] `C_pVoid::operator P_f32x4&()` · F064:44

### 显式只读视图

- [x] `P_u8 const& C_pVoid::AsP_u8() const` · F064:46
- [x] `P_u16 const& C_pVoid::AsP_u16() const` · F064:47
- [x] `P_u32 const& C_pVoid::AsP_u32() const` · F064:48
- [x] `P_u8x16 const& C_pVoid::AsP_u8x16() const` · F064:49
- [x] `P_u16x8 const& C_pVoid::AsP_u16x8() const` · F064:50
- [x] `P_u32x4 const& C_pVoid::AsP_u32x4() const` · F064:51
- [x] `P_s32x4 const& C_pVoid::AsP_s32x4() const` · F064:52
- [x] `P_u64x2 const& C_pVoid::AsP_u64x2() const` · F064:53
- [x] `P_u128x1 const& C_pVoid::AsP_u128x1() const` · F064:54
- [x] `P_f32x1 const& C_pVoid::AsP_f32x1() const` · F064:55
- [x] `P_f32x4 const& C_pVoid::AsP_f32x4() const` · F064:56

### 显式可变视图

- [x] `P_u8& C_pVoid::AsP_u8()` · F064:58
- [x] `P_u16& C_pVoid::AsP_u16()` · F064:59
- [x] `P_u32& C_pVoid::AsP_u32()` · F064:60
- [x] `P_u8x16& C_pVoid::AsP_u8x16()` · F064:61
- [x] `P_u16x8& C_pVoid::AsP_u16x8()` · F064:62
- [x] `P_u32x4& C_pVoid::AsP_u32x4()` · F064:63
- [x] `P_s32x4& C_pVoid::AsP_s32x4()` · F064:64
- [x] `P_u64x2& C_pVoid::AsP_u64x2()` · F064:65
- [x] `P_u128x1& C_pVoid::AsP_u128x1()` · F064:66
- [x] `P_f32x1& C_pVoid::AsP_f32x1()` · F064:67
- [x] `P_f32x4& C_pVoid::AsP_f32x4()` · F064:68

<a id="j-pvoid-ne01"></a>

**NE01 · 布局和寿命（owner：J-PVOID）。** 待从适用架构的现有资料与正常图形调用证明目标基类关系、对齐、实际对象类型、视图身份与有效期；同址表达式不等于合法的目标对象引用。不从视图推断底层数据寻址、线程或设备寿命合同。无运行验证。

<a id="j-pvoid-ne02"></a>

**NE02 · C2 映射（owner：J-PVOID）。** 在原 `WpfGfx` 内按全部 `AsP_*` 名查到 `BlurEffect.cpp:1695–1722` 的源/目标颜色缓冲与权重视图，`pshader.cpp:478–481` 的纹理采样视图，`shaderreg.cpp:84` 的常量视图；只是调用文本定位，未绑定全部重载或隐式转换。按 `C_pVoid` 与 11 个 `AsP_*` 名在 `WpfGfxShape/Code` 搜索无命中；沿 [C2 搜索边界](../../plans/m06-effects/mapping.md#实际搜索边界)仅有相邻候选。下一步仅以正常图形消费者追踪候选实参、视图的只读性和寿命；同名缺失不作缺实现判断。

<a id="j-pvoid-ne03"></a>

## NE03：历史本地签名定位及下游待证（owner：J-PVOID）

下列为类型视图批次的历史状态；[整组对账](j-pvoid-group-reconciliation.md#j-pvoid-physical)补核全部 35 个本地定义，只保留下游、编译/ABI 与执行验证待证。

这里只登记物理签名及条件，不审采集器、参数绑定、索引算术或下游行为。F031 定义与 F064 的 15 条声明一对一配对；`GetpVoidArgument` 有 `_AMD64_` 条件文本（F031:117–123），仍是一条定义。下面两个模板按定义计，不将各消费者的实例重复计入。模板条件仅登记不验收；下列条目全部保持未勾。

- [ ] `C_pVoid::C_pVoid()` · F031:26 ↔ F064:29
- [ ] `C_pVoid::C_pVoid(C_pVoid const& origin)` · F031:43 ↔ F064:30
- [ ] `C_pVoid& C_pVoid::operator=(C_pVoid const& origin)` · F031:62 ↔ F064:31
- [ ] `C_pVoid::C_pVoid(void const* pOrigin)` · F031:78 ↔ F064:32
- [ ] `static C_pVoid C_pVoid::GetpVoidArgument(INT32 nDisplacement)` · F031:113 ↔ F064:70
- [ ] `static C_u32 C_pVoid::GetUINT32Argument(INT32 nDisplacement)` · F031:159 ↔ F064:71
- [ ] `C_pVoid C_pVoid::GetMemberPtr(INT32 nDisplacement) const` · F031:191 ↔ F064:73
- [ ] `C_pVoid C_pVoid::GetMemberPtrIndexed(INT32 nDisplacement, C_u32 const& index) const` · F031:223 ↔ F064:74
- [ ] `C_u32 C_pVoid::GetMemberUINT32(INT32 nDisplacement) const` · F031:254 ↔ F064:75
- [ ] `C_XmmValue C_pVoid::GetMemberXmm(INT32 nDisplacement) const` · F031:286 ↔ F064:76
- [ ] `C_f32x1 C_pVoid::GetMemberFloat1(INT32 nDisplacement) const` · F031:318 ↔ F064:77
- [ ] `static void C_pVoid::AddOperator(OpType ot, UINT32 vResult, UINT32 vOperand1, UINT32 vOperand2, UINT32 vOperand3, RefType refType, UINT_PTR uDisplacement)` · F031:355 ↔ F064:80–88
- [ ] `static UINT32 C_pVoid::ScaleIdx(UINT32 uIndexVarID, UINT32 uShift)` · F031:372 ↔ F064:90
- [ ] `void C_pVoid::ConstOffset(int nIndexDelta)` · F031:332（定义参数名 `nDelta`）↔ F064:92
- [ ] `void C_pVoid::ScaledOffset(C_u32 const& IndexDelta, RefType IndexScale)` · F031:344 ↔ F064:93

`R_void<TypedRef, TypedValue>`：四个操作各含有无索引路径及 `__if_exists` / `__if_not_exists` 模板分支。

- [ ] `R_void::R_void(UINT32 uBaseVarID, UINT32 uIndexVarID, UINT_PTR uDisplacement)` · F064:111
- [ ] `TypedValue R_void::Load(OpType ot) const` · F064:120
- [ ] `TypedValue const& R_void::Store(TypedValue const& origin, OpType ot) const` · F064:146
- [ ] `TypedValue R_void::BinaryOperation(TypedValue const& src, OpType ot) const` · F064:170
- [ ] `TypedValue R_void::UnaryOperation(OpType ot) const` · F064:196

`TIndexer<TypedPointer, TypedRef>`：两个变量偏移重载含 `__if_exists` / `__if_not_exists` 模板分支。

- [ ] `TIndexer::TIndexer()` · F064:242
- [ ] `TIndexer::TIndexer(void* pOrigin)` · F064:243
- [ ] `TypedPointer TIndexer::operator+(int nIndexDelta) const` · F064:246
- [ ] `TypedPointer& TIndexer::operator+=(int nIndexDelta)` · F064:257
- [ ] `TypedPointer TIndexer::operator-(int nIndexDelta) const` · F064:267
- [ ] `TypedPointer& TIndexer::operator-=(int nIndexDelta)` · F064:278
- [ ] `TypedPointer& TIndexer::operator++()` · F064:288
- [ ] `TypedPointer TIndexer::operator++(int)` · F064:294
- [ ] `TypedPointer& TIndexer::operator--()` · F064:302
- [ ] `TypedPointer TIndexer::operator--(int)` · F064:308
- [ ] `TypedPointer TIndexer::operator+(C_u32 const& IndexDelta) const` · F064:316
- [ ] `TypedPointer& TIndexer::operator+=(C_u32 const& IndexDelta)` · F064:333
- [ ] `TypedRef TIndexer::operator[](int nIndex) const` · F064:347
- [ ] `TypedRef TIndexer::operator[](C_u32 const& index) const` · F064:352
- [ ] `TypedRef TIndexer::operator*() const` · F064:357

低层合同未获验收，不由此次续接自动授权或补证。独立后继只可核自己的普通接口、类型与布局；涉及上述待证行为时保留依赖，不扩大批次。

<a id="j-pvoid-closeout"></a>

## 有限对账

物理定义与 Reviewed 见[模块现行账](index.md#j-pvoid-local)。`C_pVoid` 为局部一类；两个模板仅定位，不作已审类。F031 的 PCH 包含、F064 的包含保护、字段、继承成员及隐式成员不另计方法。正式父门未勾，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
