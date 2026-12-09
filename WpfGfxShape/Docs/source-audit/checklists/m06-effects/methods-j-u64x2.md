# J-C_u64x2 · F023/F054 · 有限静态证据账

[组任务](checklist-002.md#j-u64x2-task) · [模块现行账](index.md#j-u64x2-local) · [F023](../../inventory/m06-effects/files-001.md#L34) / [F054](../../inventory/m06-effects/files-002.md#L26)。本页即本批 review；下列勾选只表示本地静态审查交付。按完整限定签名和物理定义位置去重；本范围未见已分配 methodId，不另造编号。

## 布局、包含与状态前提

F054:26–29 的 `u64x2` 只有 `UINT64 qwords[2]`，是两个 64 位分量的内存值，零显式方法。F054:42–97 的 `C_u64x2` 公开派生 `C_XmmValue`，无自有实例字段或显式对齐；值的 128 位不是包装对象的大小、对齐或 ABI 保证。[基类既有证据](support-j-public.md#j-xmmvalue)登记 `vtXmm` 标识，不填充值。

F023:15 包含 `precomp.h`；F009 `Collector.vcxproj:72` 列出该源。F081 `SIMDJit.h:8–12,22–34` 显示宏未预定义时可由 `_X86_` 或 `_ARM_` 设置；`C_u64x1.h` 只在真分支纳入，本头在分支外纳入。只有窄值构造和赋值受宏守卫（F054:53–56／F023:95–129）；不据宏名和条目推定实际构建配置。所有入口共用 [C2 候选证据](#j-u64x2-ne02)；除标明的两条外，无本地平台分支。

## 构造与赋值（7 键）

- [x] `C_u64x2::C_u64x2()` · F054:45。空派生构造，只走基类标识登记，不写数值，不能视为零初始化。
- [x] `C_u64x2::C_u64x2(C_u64x2 const& src)` · F023:28–32 ↔ F054:47。向新标识登记 `otXmmAssign`，复制的是值而非源标识。
- [x] `C_u64x2& C_u64x2::operator=(C_u64x2 const& src)` · F023:45–51 ↔ F054:48。同宽复制到已有标识，返回 `*this`；无本地自赋值短路。
- [x] `C_u64x2::C_u64x2(u64x2 const& src)` · F023:65–71 ↔ F054:50。向新标识登记 `otXmmIntLoad`，引用类型为 `RefType_Static`，位移取自 `SnapData(src)`。
- [x] `C_u64x2& C_u64x2::operator=(u64x2 const& src)` · F023:85–93 ↔ F054:51。同样登记静态值载入，目的改为已有标识，返回 `*this`。
- [x] `C_u64x2::C_u64x2(C_u64x1 const& src)` · F023:106–110 ↔ F054:54。宏真分支，向新标识登记 `otMmQWordToXmm`；源注释合同为低分量承接源、高分量补零，未验证求值。
- [x] `C_u64x2& C_u64x2::operator=(C_u64x1 const& src)` · F023:122–128 ↔ F054:55。宏真分支，同一转换登记到已有标识，返回 `*this`。

<a id="j-u64x2-contracts"></a>

## 共享合同与直接助手（5 键）

| 合同 | 右项 / 目标 / 返回 | 直接证据与例外 |
|---|---|---|
| A 同型按值 | 左右项标识；新 `tmp`；按值返回 | 不登记输入写回；交错另外转换返回类型 |
| B 静态按值 | 左项标识与静态右项；新 `tmp`；按值返回 | `RefType_Static`，`SnapData(src)` 提供位移，不在本体求值 |
| C 同型复合 | 左右项标识；目标复用左项；`*this` | 左项既是目的也是首输入，不申请新结果标识，无同一标识特判 |
| D 静态复合 | 左项标识与静态右项；目标复用左项；`*this` | 与 B 同一静态值登记方式，与 C 同一目标和返回合同 |
| E 引用按值 | 左项标识与 `ref.m_uBaseVarID`；新 `tmp`；按值返回 | 传递 `ref.m_refType`、`ref.m_uDisplacement`；不快照、不直接读取所指值、不登记输入写回 |

- [x] `C_u64x2 C_u64x2::BinaryOperation(OpType ot, C_u64x2 const& other) const` · F023:141–148 ↔ F054:92 · A。
- [x] `C_u64x2 C_u64x2::BinaryOperation(OpType ot, u64x2 const& src) const` · F023:160–169 ↔ F054:93 · B。
- [x] `C_u64x2& C_u64x2::BinaryAssignment(OpType ot, C_u64x2 const& other)` · F023:181–187 ↔ F054:94 · C。
- [x] `C_u64x2& C_u64x2::BinaryAssignment(OpType ot, u64x2 const& src)` · F023:199–207 ↔ F054:95 · D。
- [x] `C_u64x2 C_u64x2::BinaryReference(OpType ot, R_u64x2 const& ref) const` · F023:219–230 ↔ F054:96 · E。

正常前提是当前程序有效、参与标识属该程序，右项值在所需时点可用。本体未见本地失败分支或独立错误返回；不据此断言上下文、快照或引用的失败与寿命合同，见 [NE01](#j-u64x2-ne01)。

## 内联重载（27 键）

| 键 | 运算登记 | 正常值判据（未运行；分量顺序为低、高） |
|---|---|---|
| 加 | `otXmmQWordsAdd` | 独立分量模 2⁶⁴；`(UINT64_MAX, 7)+(1, 2) → (0, 9)`，低位进位不传到高分量 |
| 减 | `otXmmQWordsSub` | 左减右，独立分量模 2⁶⁴；`(0, 7)-(1, 2) → (UINT64_MAX, 5)`，低位借位不传到高分量 |
| 与 | `otXmmIntAnd` | 按位与；`(12, 5)` 与 `(10, 3)` 得 `(8, 1)` |
| 或 | `otXmmIntOr` | 按位或；同一输入得 `(14, 7)` |
| 异或 | `otXmmIntXor` | 按位异或；同一输入得 `(6, 6)` |
| 低／高交错 | `otXmmQWordsInterleaveLow`／`otXmmQWordsInterleaveHigh` | 左右 `(a0,a1)`／`(b0,b1)` 分别预期 `(a0,b0)`／`(a1,b1)`；只有同型右项，返回 `C_u128x1` |

**A · 同型右项**

- [x] `C_u64x2 C_u64x2::operator+(C_u64x2 const& other) const` · F054:58 · 加。
- [x] `C_u64x2 C_u64x2::operator-(C_u64x2 const& other) const` · F054:59 · 减。
- [x] `C_u64x2 C_u64x2::operator&(C_u64x2 const& other) const` · F054:60 · 与。
- [x] `C_u64x2 C_u64x2::operator|(C_u64x2 const& other) const` · F054:61 · 或。
- [x] `C_u64x2 C_u64x2::operator^(C_u64x2 const& other) const` · F054:62 · 异或。
- [x] `C_u128x1 C_u64x2::InterleaveLow(C_u64x2 const& other) const` · F054:64 · 低交错；助手先返回 `C_u64x2`，再经 F086 `XmmValue.h:34` 的继承引用转换和 F046:32／F015:28–32 的 `C_u128x1` 拷贝构造形成返回值。
- [x] `C_u128x1 C_u64x2::InterleaveHigh(C_u64x2 const& other) const` · F054:65 · 高交错；同一跨组返回转换，区别是选高分量。

**B · 静态值右项**

- [x] `C_u64x2 C_u64x2::operator+(u64x2 const& src) const` · F054:67 · 加。
- [x] `C_u64x2 C_u64x2::operator-(u64x2 const& src) const` · F054:68 · 减。
- [x] `C_u64x2 C_u64x2::operator&(u64x2 const& src) const` · F054:69 · 与。
- [x] `C_u64x2 C_u64x2::operator|(u64x2 const& src) const` · F054:70 · 或。
- [x] `C_u64x2 C_u64x2::operator^(u64x2 const& src) const` · F054:71 · 异或。

**C · 同型复合赋值**

- [x] `C_u64x2& C_u64x2::operator+=(C_u64x2 const& other)` · F054:73 · 加。
- [x] `C_u64x2& C_u64x2::operator-=(C_u64x2 const& other)` · F054:74 · 减。
- [x] `C_u64x2& C_u64x2::operator&=(C_u64x2 const& other)` · F054:75 · 与。
- [x] `C_u64x2& C_u64x2::operator|=(C_u64x2 const& other)` · F054:76 · 或。
- [x] `C_u64x2& C_u64x2::operator^=(C_u64x2 const& other)` · F054:77 · 异或。

**D · 静态值复合赋值**

- [x] `C_u64x2& C_u64x2::operator+=(u64x2 const& src)` · F054:79 · 加。
- [x] `C_u64x2& C_u64x2::operator-=(u64x2 const& src)` · F054:80 · 减。
- [x] `C_u64x2& C_u64x2::operator&=(u64x2 const& src)` · F054:81 · 与。
- [x] `C_u64x2& C_u64x2::operator|=(u64x2 const& src)` · F054:82 · 或。
- [x] `C_u64x2& C_u64x2::operator^=(u64x2 const& src)` · F054:83 · 异或。

**E · 引用右项**

- [x] `C_u64x2 C_u64x2::operator+(R_u64x2 const& ref) const` · F054:85 · 加。
- [x] `C_u64x2 C_u64x2::operator-(R_u64x2 const& ref) const` · F054:86 · 减。
- [x] `C_u64x2 C_u64x2::operator&(R_u64x2 const& ref) const` · F054:87 · 与。
- [x] `C_u64x2 C_u64x2::operator|(R_u64x2 const& ref) const` · F054:88 · 或。
- [x] `C_u64x2 C_u64x2::operator^(R_u64x2 const& ref) const` · F054:89 · 异或。

按值判据还要求两输入不变；复合赋值要求左项目标标识不变、自身引用返回、独立右项不写回。同标识自减预期两分量为零，未验证后续求值。队列的「宽移位」仅为线索：F023/F054 未见移位入口或定义，也未见引用右项复合赋值；不推断跨组实现缺失。

<a id="j-u64x2-closeout"></a>

## 类末有限对账

| 物理范围 | 本地定义及已审 | 未审本地定义 | 配对声明 |
|---|---:|---:|---:|
| F023:1–231 | 11/11（构造／赋值 6，助手 5） | 0 | 0 |
| F054:1–100 | 28/28（默认构造 1，内联运算 27） | 0 | 11（47–55 六条、92–96 五条） |
| 合计 | 39/39 | 0 | 11（均已配对，不重计） |

本组无未绑定声明；未见自由函数、宏生成或模板实例本体、显式析构。布局记录不是方法；继承转换、返回类型构造与引用生产留原组，不重计。显式本体完整 1 类、局部 0 类；仅为有限交付，不是正式组完成。正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。

<a id="j-u64x2-ne01"></a>

**J-U64X2-NE01 · 布局、平台及值来源（owner：本组）。** 现有证据只证明源条件、输入与目标登记。实际平台宏、快照存储、引用值绑定/读取时机、交错视图 ABI 与实际分量结果尚未验收。后续绑定实际配置，再沿 [J-access](support-j-public.md#j-access)、[J-XmmValue](support-j-public.md#j-xmmvalue)、[J-C_u128x1](methods-j-u128x1.md#j-u128x1-closeout) 和 J-P_u64x2/F076 的原归属，核普通图形调用点及上述未运行判据；本轮未展开这些组。

<a id="j-u64x2-ne02"></a>

**J-U64X2-NE02 · C2 映射（owner：本组，适用于全部签名）。** 复用 [C2 搜索窗及反证边界](../../plans/m06-effects/mapping.md#实际搜索边界)，不重搜。邻近候选 `Core/SoftwarePixelShaderProgram.cs:8–15,22–44` 只核到指令/`Vector4` 定义存储，以及 `internal static int Compile(ReadOnlySpan<byte> bytes, out SoftwarePixelShaderProgram? program)` 的解析入口。该窗口未建立任一签名到候选的直接调用边，也不支持两个 64 位分量的布局、状态、静态值/引用来源或交错映射。后续仅凭新证据定位消费这些合同的真实候选调用点，再比较单独分量与写回；状态为 NeedsEvidence，不判 Equivalent、Confirmed 或 NotImplemented。
