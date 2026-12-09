# J-C_u8x16 · F024/F055 · 有限静态证据账

[组任务](checklist-002.md#j-u8x16-task) · [模块现行账](index.md#j-u8x16-local) · [F024](../../inventory/m06-effects/files-001.md#L35) / [F055](../../inventory/m06-effects/files-002.md#L27)。本页即本批 review；勾选仅指约定范围的静态审查。按完整限定签名和物理定义位置去重；未见既有 methodId，不另造键。只核正常图形数值与布局，不审机器码实现。

<a id="j-u8x16-layout"></a>

## 布局与包含

F055:26–29 的 `u8x16` 只有 `UINT8 data[16]`，无显式方法；逻辑载荷为 16 个无符号字节，数组下标为分量顺序。F055:43–99 的 `C_u8x16` 公开派生 `C_XmmValue`，没有自有实例字段或显式对齐。载荷宽度不是包装对象大小、对齐或跨平台 ABI 的保证；[基类账](support-j-public.md#j-xmmvalue)登记 `vtXmm` 标识而非初始化分量。

F024:15 包含 `precomp.h`，`Collector.vcxproj:73` 列出本源；F081 `SIMDJit.h:22–37` 在平台宏条件结束后纳入 `XmmValue.h`、`C_u16x8.h` 与本头。实际构建绑定未验证。本组没有本地平台预处理分支；唯一显式运行时分支见 F024:168–176。所有定义及待绑定项共享 [C2 候选证据](#j-u8x16-ne03)。

## 构造、普通赋值及直接助手

- [x] `C_u8x16::C_u8x16()` · F055:46。空派生构造，仅经基类取得标识，不承诺分量为零。
- [x] `C_u8x16::C_u8x16(C_u8x16 const& src)` · F024:28–32 ↔ F055:48。复制值到新标识；源用 `GetID()`，不复用源标识。
- [x] `C_u8x16& C_u8x16::operator=(C_u8x16 const& src)` · F024:45–51 ↔ F055:49。复制到既有左项标识；右项用 `src.m_ID`，返回 `*this`，无本地自赋值分支。

| 合同 | 右项来源 | 目标及返回 |
|---|---|---|
| A · 对象按值 | 左右项标识 | 新临时标识，按值返回；不登记输入写回 |
| B · 静态按值 | 左项标识；右项经 `SnapData(src)`，以 `RefType_Static` 记录位置 | 同 A；不在本体逐字节求值 |
| C · 对象复合 | 左右项标识；左项也是第一输入 | 复用左项目标，返回 `*this`；无右项写回或同标识特判 |
| D · 静态复合 | 同 B 的静态右项来源 | 同 C 的目标及返回 |
| E · 引用按值 | 左项标识；从 `ref` 传递 `m_uBaseVarID`、`m_refType`、`m_uDisplacement` | 同 A；不快照、不在入口读取所指值或写回输入 |

- [x] `C_u8x16 C_u8x16::BinaryOperation(OpType ot, C_u8x16 const& other) const` · F024:63–70 ↔ F055:94 · A，右项取 `other.m_ID`。
- [x] `C_u8x16 C_u8x16::BinaryOperation(OpType ot, u8x16 const& src) const` · F024:82–91 ↔ F055:95 · B，静态位置写入本次运算记录。
- [x] `C_u8x16& C_u8x16::BinaryAssignment(OpType ot, C_u8x16 const& other)` · F024:103–109 ↔ F055:96 · C，右项取 `other.GetID()`。
- [x] `C_u8x16& C_u8x16::BinaryAssignment(OpType ot, u8x16 const& src)` · F024:121–129 ↔ F055:97 · D，静态位置写入本次复合运算记录。
- [x] `C_u8x16 C_u8x16::BinaryReference(OpType ot, R_u8x16 const& ref) const` · F024:141–152 ↔ F055:98 · E，保留引用描述，不等同于 B 的值快照。

上述复制与助手依赖有效的当前程序；本体不持有调用方内存的独立所有权，不引入锁、回调或设备生命周期管理，也没有本地状态码、失败回退或上下文恢复分支。静态快照的保存期、引用绑定及读取时机由 [NE02](#j-u8x16-ne02) 保留待证。

## 普通按值运算和交错

加减为逐字节模 256，而非饱和；减法左项为被减数。相等返回向量掩码（预期相等字节 `0xFF`、否则 `0x00`），不是 `bool`。交错按逻辑下标左右交替：低半取 0–7，高半取 8–15，产生八对字节，由 `C_u16x8` 按值返回。两类交错复用助手的临时结果，再经 F086:37 的同宽视图和 F048:47／F017:28–32 的复制构造取得返回值，不返回临时引用，也不把视图转换当作数值扩展。

- [x] `C_u8x16 C_u8x16::operator+(C_u8x16 const& other) const` · F055:54 · A，字节加。
- [x] `C_u8x16 C_u8x16::operator-(C_u8x16 const& other) const` · F055:55 · A，字节减。
- [x] `C_u8x16 C_u8x16::operator==(C_u8x16 const& other) const` · F055:56 · A，逐字节相等掩码；本地仅有对象右项。
- [x] `C_u8x16 C_u8x16::operator&(C_u8x16 const& other) const` · F055:57 · A，按位与。
- [x] `C_u8x16 C_u8x16::operator|(C_u8x16 const& other) const` · F055:58 · A，按位或。
- [x] `C_u8x16 C_u8x16::operator^(C_u8x16 const& other) const` · F055:59 · A，按位异或。
- [x] `C_u16x8 C_u8x16::InterleaveLow(C_u8x16 const& other) const` · F055:61 · A，低半交错。
- [x] `C_u16x8 C_u8x16::InterleaveHigh(C_u8x16 const& other) const` · F055:62 · A，高半交错。
- [x] `C_u8x16 C_u8x16::operator+(u8x16 const& src) const` · F055:64 · B，字节加。
- [x] `C_u8x16 C_u8x16::operator-(u8x16 const& src) const` · F055:65 · B，字节减。
- [x] `C_u8x16 C_u8x16::operator&(u8x16 const& src) const` · F055:66 · B，按位与。
- [x] `C_u8x16 C_u8x16::operator|(u8x16 const& src) const` · F055:67 · B，按位或。
- [x] `C_u8x16 C_u8x16::operator^(u8x16 const& src) const` · F055:68 · B，按位异或。
- [x] `C_u16x8 C_u8x16::InterleaveLow(u8x16 const& src) const` · F055:70 · B，低半交错，是零扩展回退的直接调用边。
- [x] `C_u16x8 C_u8x16::InterleaveHigh(u8x16 const& src) const` · F055:71 · B，高半交错。

## 复合赋值及引用右项

- [x] `C_u8x16& C_u8x16::operator+=(C_u8x16 const& other)` · F055:73 · C，字节加。
- [x] `C_u8x16& C_u8x16::operator-=(C_u8x16 const& other)` · F055:74 · C，字节减。
- [x] `C_u8x16& C_u8x16::operator&=(C_u8x16 const& other)` · F055:75 · C，按位与。
- [x] `C_u8x16& C_u8x16::operator|=(C_u8x16 const& other)` · F055:76 · C，按位或。
- [x] `C_u8x16& C_u8x16::operator^=(C_u8x16 const& other)` · F055:77 · C，按位异或。
- [x] `C_u8x16& C_u8x16::operator+=(u8x16 const& src)` · F055:79 · D，字节加。
- [x] `C_u8x16& C_u8x16::operator-=(u8x16 const& src)` · F055:80 · D，字节减。
- [x] `C_u8x16& C_u8x16::operator&=(u8x16 const& src)` · F055:81 · D，按位与。
- [x] `C_u8x16& C_u8x16::operator|=(u8x16 const& src)` · F055:82 · D，按位或。
- [x] `C_u8x16& C_u8x16::operator^=(u8x16 const& src)` · F055:83 · D，按位异或。
- [x] `C_u8x16 C_u8x16::operator+(R_u8x16 const& ref) const` · F055:85 · E，字节加。
- [x] `C_u8x16 C_u8x16::operator-(R_u8x16 const& ref) const` · F055:86 · E，字节减，引用为右项。
- [x] `C_u8x16 C_u8x16::operator&(R_u8x16 const& ref) const` · F055:87 · E，按位与。
- [x] `C_u8x16 C_u8x16::operator|(R_u8x16 const& ref) const` · F055:88 · E，按位或。
- [x] `C_u8x16 C_u8x16::operator^(R_u8x16 const& ref) const` · F055:89 · E，按位异或。

## 低半零扩展

- [x] `C_u16x8 C_u8x16::UnpackToWords() const` · F024:163–178 ↔ F055:91。`m_fUseSSE41` 为真时登记专用扩展并返回 `tmp`；否则与静态全零 `u8x16` 调用 F055:70 并直接返回该结果，入口先声明的 `tmp` 不是回退分支的结果。两条路径的普通数值合同都是低八个字节按原下标零扩展成八个 16 位分量，不读高半作为结果，不是符号扩展；实际分支等值待验收。

<a id="j-u16x8-pack-physical"></a>

## F055 中的 `C_u16x8` 饱和打包（跨类型物理归属）

四个定义属于 `C_u16x8`，留 F055；[F048 的四条配对声明](methods-j-u16x8.md#j-u16x8-closeout)只回连。F017:105–112 使用对象右项标识；F017:124–133 使用静态值位置。两种助手皆写新临时标识，经 F086:38 的同宽视图与 F024:28–32 的复制构造按值返回 `C_u8x16`；两组输入不写回。正常数值合同：每个 16 位源分量按有符号解释；有符号目标夹到 `[-128,127]` 后保留字节位型，无符号目标夹到 `[0,255]`，不是直接截断或把负源按无符号大数处理。结果 0–7 来自左项，8–15 来自右项，各自保持顺序。

- [x] `inline C_u8x16 C_u16x8::PackSignedSaturate(C_u16x8 const& other) const` · F055:102 ↔ F048:67；对象右项，有符号目标。
- [x] `inline C_u8x16 C_u16x8::PackUnsignedSaturate(C_u16x8 const& other) const` · F055:103 ↔ F048:68；对象右项，无符号目标。原图形消费边：`core/resources/BlurEffect.cpp:2114–2119` 的 `CMilBlurEffectDuce::PackResult` 两次调用该重载，最后提取低 DWORD 作为 ARGB；仅回链，不扩审资源组。
- [x] `inline C_u8x16 C_u16x8::PackSignedSaturate(u16x8 const& src) const` · F055:104 ↔ F048:83；静态右项，有符号目标。
- [x] `inline C_u8x16 C_u16x8::PackUnsignedSaturate(u16x8 const& src) const` · F055:105 ↔ F048:84；静态右项，无符号目标；上列 ARGB 调用不证明本重载有同一消费边。

<a id="j-u8x16-closeout"></a>

## 有限对账与验收待证

| 物理范围 | 已审／显式定义 | 文件内待审定义 | 声明处置 |
|---|---:|---:|---|
| F024:1–180 | 8/8（复制构造／赋值 2、助手 5、扩展 1） | 0 | 无 |
| F055:1–106 | 35/35（默认构造 1、内联运算 30、跨类型定义 4） | 0 | 8 条回连 F024；2 条未绑定见 NE01 |
| 合计 | 43/43 | 0 | F048 的 4 条另作跨组回连，不重复计定义 |

`C_u8x16` 本地显式本体 39/39，显式本体完整 1 类；若把声明也纳入类型闭包，完整 0 类、局部 1 类。F055 的 4 个 `C_u16x8` 键不算第二个类批。布局与零常量不是方法；未见显式析构、自由函数、可执行宏、模板或匿名可执行体；继承支持不重计，候选不进原键分母。

<a id="j-u8x16-ne01"></a>

**J-U8X16-NE01 · 声明定义绑定（owner：本组）。** 核 F024/F055 全窗和 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 中 `C_u8x16::` 限定名文本命中，只见 F024 已配对本体，以下两条未定位定义。下一步核实际包含／配置绑定及普通图形构造、赋值调用点；不把检索未见等同于缺失实现，也不以静态右项助手代替这两个入口。

- [ ] `C_u8x16::C_u8x16(u8x16 const& origin)` · F055:51；静态内存值构造的取值合同待证。
- [ ] `C_u8x16& C_u8x16::operator=(u8x16 const& origin)` · F055:52；静态内存值写回及返回自身合同待证。

<a id="j-u8x16-ne02"></a>

**J-U8X16-NE02 · 分量结果、布局与有效配置（owner：本组）。** 未运行判据：`255+1→0`、`0−1→255`，等/不等分量分别取 `FF/00`；按值不写回，复合复用左项且返回自身，独立右项不改。交错用左右不同字节及 7/8 边界核左右顺序；零扩展用低半含 `0x80`、`0xFF` 且高半非零的向量，两路径分别预期 `0x0080`、`0x00FF`。打包用 `-129,-128,-1,0,127,128,255,256` 和右项不同标记：有符号目标左半位型为 `80,80,FF,00,7F,7F,7F,7F`（十六进制），无符号为 `00,00,00,00,7F,80,FF,FF`。后续沿 [基类布局](support-j-public.md#j-xmmvalue)、[程序上下文](support-j-public.md#j-access)及引用生产者 `P_u8x16.h` 原归属验证 ABI、快照和引用值时机，再核真实分支与 ARGB 消费结果；本轮不扩审。

<a id="j-u8x16-ne03"></a>

**J-U8X16-NE03 · C2 映射（owner：本组）。** 复用 [C2 搜索窗与反证边界](../../plans/m06-effects/mapping.md#实际搜索边界)，并核 `Core/SoftwarePixelShaderProgram.cs:8–15,22–44` 的指令/`Vector4` 定义存储及 `Compile` 解析入口。该窗未建立到本组签名或原 ARGB 调用的候选调用边，不足以证明字节掩码、静态/引用取值、交错、零扩展或饱和等价。下一步找真实候选图形消费边并比较逐分量结果与写回；不从同名、缺名或邻近入口判定 `Confirmed`／`NotImplemented`。

正式门不动；M06 完整分母仍为 Unknown / MethodInventoryIncomplete，x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。后继只见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
