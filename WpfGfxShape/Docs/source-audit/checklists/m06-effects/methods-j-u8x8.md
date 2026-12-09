# J-C_u8x8 · F025/F056 · 有限静态证据账

[组任务](checklist-002.md#j-u8x8-task) · [模块现行账](index.md#j-u8x8-local) · [F025](../../inventory/m06-effects/files-001.md#L36) / [F056](../../inventory/m06-effects/files-002.md#L28)。本页为一次整类静态交付；勾选仅指正常图形数值、布局及静态转交证据，不代表运行验证。以完整限定签名和物理定义去重；未见既有 methodId，不另造键。

## 布局、条件与支持

F056:26–29 的 `u8x8` 只有 `UINT8 data[8]`，提供顺序为 0–7 的八个无符号字节，无显式方法。F056:43–97 的 `C_u8x8` 派生自 `C_MmValue`，无自身实例字段或对齐声明。64 位是逻辑载荷宽度，不是对象大小、对齐或 ABI 的证明；[基类账](support-j-public.md#j-mmvalue)记录 `vtMm` 标识，不承诺分量初始化为零。

F025:15 经 `Collector/precomp.h:21` 纳入 `SIMDJit.h`，F009 `Collector.vcxproj:74` 文本列出本源。F025:17–156 的定义只在 `WPFGFX_FXJIT_X86` 为真时出现；F056 无本地架构条件，由 F081:22–30 的 x86 分支在 `MmValue.h`、`C_u16x4.h` 之后纳入；非 x86 分支不从此入口纳入本头，不推出等价替代。实际配置未验证。F081:49–54 的 `P_u8x8.h` 仅定位引用支持（F079），不审其方法。

## 构造、赋值及直接助手

- [x] `C_u8x8::C_u8x8()` · F056:46；空派生构造，通过基类取得标识，不清零分量。
- [x] `C_u8x8::C_u8x8(C_u8x8 const& src)` · F025:30–34 ↔ F056:48；从源 `GetID()` 登记复制到新标识。
- [x] `C_u8x8& C_u8x8::operator=(C_u8x8 const& src)` · F025:47–53 ↔ F056:49；从 `src.m_ID` 登记复制到既有左项，返回 `*this`，未特判自赋值。

| 合同 | 右项来源 | 目标／返回 |
|---|---|---|
| A · 对象按值 | 右项标识 | 新临时标识，按值返回，不写回输入 |
| B · 静态值按值 | `SnapData(src)` 登记静态值位置 | 同 A，不在入口逐分量求值 |
| C · 对象复合 | 右项标识，左项同时是首输入 | 左项为目标，返回 `*this`；不另写右项，无同标识特判 |
| D · 静态值复合 | 同 B | 同 C |
| E · 引用按值 | 保留 `ref` 的基址标识、引用类别与位移 | 同 A；不做值快照或在本体读取所指分量 |

- [x] `C_u8x8 C_u8x8::BinaryOperation(OpType ot, C_u8x8 const& other) const` · F025:65–72 ↔ F056:92 · A，右项取 `other.m_ID`。
- [x] `C_u8x8 C_u8x8::BinaryOperation(OpType ot, u8x8 const& src) const` · F025:84–93 ↔ F056:93 · B，静态来源与位置随运算登记。
- [x] `C_u8x8& C_u8x8::BinaryAssignment(OpType ot, C_u8x8 const& other)` · F025:105–111 ↔ F056:94 · C，右项取 `other.GetID()`。
- [x] `C_u8x8& C_u8x8::BinaryAssignment(OpType ot, u8x8 const& src)` · F025:123–131 ↔ F056:95 · D，静态来源与位置随复合运算登记。
- [x] `C_u8x8 C_u8x8::BinaryReference(OpType ot, R_u8x8 const& ref) const` · F025:143–154 ↔ F056:96 · E，保留引用来源，与 B 的静态值来源不同。

复制与助手依赖有效的当前程序；本地无运行时分支、状态码、失败回退、锁或回调，不在包装层接管调用方载荷或管理设备寿命。快照、有效引用和配置验收见 [NE02](#j-u8x8-ne02)；下列各签名同受 [C2 NE03](#j-u8x8-ne03) 约束。

## 字节加减与按位运算

加／减预期逐字节模 256，减法不交换左右项；非饱和。与／或／异或逐位作用于同一 64 位载荷，不跨分量产生进位。数值语义为静态验收合同，非运行结论。

- [x] `C_u8x8 C_u8x8::operator+(C_u8x8 const& other) const` · F056:54 · A，字节加。
- [x] `C_u8x8 C_u8x8::operator+(u8x8 const& src) const` · F056:64 · B，字节加。
- [x] `C_u8x8 C_u8x8::operator+(R_u8x8 const& ref) const` · F056:85 · E，字节加。
- [x] `C_u8x8 C_u8x8::operator-(C_u8x8 const& other) const` · F056:55 · A，字节减。
- [x] `C_u8x8 C_u8x8::operator-(u8x8 const& src) const` · F056:65 · B，字节减。
- [x] `C_u8x8 C_u8x8::operator-(R_u8x8 const& ref) const` · F056:86 · E，字节减。
- [x] `C_u8x8 C_u8x8::operator&(C_u8x8 const& other) const` · F056:57 · A，按位与。
- [x] `C_u8x8 C_u8x8::operator&(u8x8 const& src) const` · F056:66 · B，按位与。
- [x] `C_u8x8 C_u8x8::operator&(R_u8x8 const& ref) const` · F056:87 · E，按位与。
- [x] `C_u8x8 C_u8x8::operator|(C_u8x8 const& other) const` · F056:58 · A，按位或。
- [x] `C_u8x8 C_u8x8::operator|(u8x8 const& src) const` · F056:67 · B，按位或。
- [x] `C_u8x8 C_u8x8::operator|(R_u8x8 const& ref) const` · F056:88 · E，按位或。
- [x] `C_u8x8 C_u8x8::operator^(C_u8x8 const& other) const` · F056:59 · A，按位异或。
- [x] `C_u8x8 C_u8x8::operator^(u8x8 const& src) const` · F056:68 · B，按位异或。
- [x] `C_u8x8 C_u8x8::operator^(R_u8x8 const& ref) const` · F056:89 · E，按位异或。

## 掩码与交错

相等返回字节向量掩码，不返回 `bool`，本地仅有对象右项。交错预期将左、右字节交替排列：低半取分量 0–3，高半取 4–7；四对字节形成 `C_u16x4` 视图，非逐字节数值扩宽。F060:36 提供同宽视图，F047:47／F016:30–34 提供复制构造，接口按值返回，不把临时视图引用交给调用者。

- [x] `C_u8x8 C_u8x8::operator==(C_u8x8 const& other) const` · F056:56 · A，逐字节相等掩码。
- [x] `C_u16x4 C_u8x8::InterleaveLow(C_u8x8 const& other) const` · F056:61 · A，低半交错。
- [x] `C_u16x4 C_u8x8::InterleaveHigh(C_u8x8 const& other) const` · F056:62 · A，高半交错。
- [x] `C_u16x4 C_u8x8::InterleaveLow(u8x8 const& src) const` · F056:70 · B，低半交错。
- [x] `C_u16x4 C_u8x8::InterleaveHigh(u8x8 const& src) const` · F056:71 · B，高半交错。

## 复合赋值

同一数值合同写回左项；本地无 `R_u8x8` 复合赋值重载。

- [x] `C_u8x8& C_u8x8::operator+=(C_u8x8 const& other)` · F056:73 · C，字节加。
- [x] `C_u8x8& C_u8x8::operator+=(u8x8 const& src)` · F056:79 · D，字节加。
- [x] `C_u8x8& C_u8x8::operator-=(C_u8x8 const& other)` · F056:74 · C，字节减。
- [x] `C_u8x8& C_u8x8::operator-=(u8x8 const& src)` · F056:80 · D，字节减。
- [x] `C_u8x8& C_u8x8::operator&=(C_u8x8 const& other)` · F056:75 · C，按位与。
- [x] `C_u8x8& C_u8x8::operator&=(u8x8 const& src)` · F056:81 · D，按位与。
- [x] `C_u8x8& C_u8x8::operator|=(C_u8x8 const& other)` · F056:76 · C，按位或。
- [x] `C_u8x8& C_u8x8::operator|=(u8x8 const& src)` · F056:82 · D，按位或。
- [x] `C_u8x8& C_u8x8::operator^=(C_u8x8 const& other)` · F056:77 · C，按位异或。
- [x] `C_u8x8& C_u8x8::operator^=(u8x8 const& src)` · F056:83 · D，按位异或。

<a id="j-u16x4-pack-physical"></a>

## F056 中的 `C_u16x4` 饱和打包

四条物理定义留 F056，限定类型为 `C_u16x4`；[F047 配对声明](methods-j-u16x4.md#j-u16x4-external)只回链。F016:107–114 用对象右项标识，F016:126–135 用静态值位置；均登记新结果，经 F060:37 同宽视图及 F025:30–34 复制构造按值返回 `C_u8x8`。预期将 16 位源分量按有符号值解释，有符号目标夹到 `[-128,127]` 后保留字节位型，无符号目标夹到 `[0,255]`；结果 0–3 来自左项、4–7 来自右项，均保持分量顺序，不写回输入。

- [x] `inline C_u8x8 C_u16x4::PackSignedSaturate(C_u16x4 const& other) const` · F056:100 ↔ F047:66；对象右项，有符号目标。
- [x] `inline C_u8x8 C_u16x4::PackUnsignedSaturate(C_u16x4 const& other) const` · F056:101 ↔ F047:67；对象右项，无符号目标。
- [x] `inline C_u8x8 C_u16x4::PackSignedSaturate(u16x4 const& src) const` · F056:102 ↔ F047:81；静态右项，有符号目标。
- [x] `inline C_u8x8 C_u16x4::PackUnsignedSaturate(u16x4 const& src) const` · F056:103 ↔ F047:82；静态右项，无符号目标。

<a id="j-u8x8-closeout"></a>

## 有限对账与验收待证

| 物理范围 | 已审／显式定义 | 未审定义 | 声明处置 |
|---|---:|---:|---|
| F025:1–157 | 7/7（复制构造及赋值 2、助手 5） | 0 | 无 |
| F056:1–104 | 35/35（默认构造 1、内联运算 30、跨类型 4） | 0 | 7 条配对 F025；2 条未绑定见 NE01 |
| 合计 | 42/42 | 0 | F047 的 4 条跨组声明不计定义 |

`C_u8x8` 本地显式本体 38/38，显式本体完整 1 类；计入未绑定声明则类型闭包完整 0、局部 1 类。4 条 F056 跨类型定义不构成第二个类批。未见显式析构、自由函数、模板、可执行宏或嵌套／匿名可执行定义；布局声明、隐式及继承成员、外部支持与候选均不计本组定义。

<a id="j-u8x8-ne01"></a>

**J-U8X8-NE01 · 定义绑定（owner：本组）。** 核 F025/F056 全窗及 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 允许空白的类限定构造／赋值和包含文本，仅见已配对对象入口与 F081 包含。下列声明未定位定义；只在出现实际配置或普通调用点新证据时重开，不以静态值助手代替入口，不判缺实现。

- [ ] `C_u8x8::C_u8x8(u8x8 const& origin)` · F056:51；静态载荷构造入口绑定待证。
- [ ] `C_u8x8& C_u8x8::operator=(u8x8 const& origin)` · F056:52；静态载荷赋值及返回自身合同待证。

<a id="j-u8x8-ne02"></a>

**J-U8X8-NE02 · 数值、布局与配置（owner：本组）。** 未运行判据：`255+1→0`、`0−1→255`、等／不等掩码 `FF/00`；独立右项不改，按值不写回，复合只写左项且返回自身。用不同左右标记核交错的 3/4 分界及左右顺序；打包用左项 `[-129,-128,-1,0]`、右项 `[127,128,255,256]`，有符号目标预期 `80,80,FF,00,7F,7F,7F,7F`，无符号目标预期 `00,00,00,00,7F,80,FF,FF`（十六进制）。后续凭有效配置、基类布局、静态载荷保存期和有效引用读取时机的正常图形证据验收；不把文本包含、同宽视图或判据当通过。

<a id="j-u8x8-ne03"></a>

**J-U8X8-NE03 · C2 映射（owner：本组）。** 复用 [C2 搜索边界](../../plans/m06-effects/mapping.md#实际搜索边界)。本轮在 `WpfGfxShape/Code` 查 `C_u8x8`、`R_u8x8`、`u8x8`、字节加减/相等/交错及饱和打包操作名，无同名命中；在原 `WpfGfx/core/resources` 查两类型和饱和打包调用，仅见相邻 `BlurEffect.cpp:2118–2119` 的 `C_u16x8` 打包，不是 F056 消费边。已核原入口到助手／值视图的直接边；尚无可对照的实际图形候选消费边。后续定位真实原／候选消费者，并对照上述分量和写回合同；异名及其他入口仍可能存在，不判 `Confirmed` 或 `NotImplemented`。

正式父门与验收子门保持原状；M06 完整分母 Unknown / MethodInventoryIncomplete，x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。