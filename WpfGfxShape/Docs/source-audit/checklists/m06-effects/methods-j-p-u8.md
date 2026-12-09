# M06-S2-J-P_u8 · F077 · 有限静态证据账

[组清单](checklist-003.md#j-p-u8-task) · [模块现行账与计数](index.md#j-p-u8-local) · [原队列](../../plans/m06-effects/queue-001.md#L60) · [F077](../../inventory/m06-effects/files-002.md#L49)

<a id="j-p-u8-contract"></a>
## 一个批次：普通图形接口、声明布局及正常状态

核读 F077 `core/fxjit/Public/P_u8.h:1–58`。`#pragma once` 是包含保护；本地无条件分支。F081 `SIMDJit.h:19、44–45` 在 `WPFGFX_FXJIT_X86` 条件块外依次引入 `C_u32.h`、`PVoid.h`、`P_u8.h`；8–12 仅是宏默认规则，不证明活动配置。F077 没有自由函数、可执行宏或待配对外置方法声明。本地键为物理位置＋完整限定签名；原库存未找到本组 methodId，不另造编号。

`R_u8`（29–40）公开派生 `R_void<R_u8, C_u32>`，无自有实例字段；公开常量 `static const UINT32 IndexShift = 0` 和 `static const RefType IndexScale = RefType_Index_1` 表示逻辑元素尺度为一字节。F064:222–225 的基类公开实例字段依次是 `UINT32 const m_uBaseVarID`、`UINT32 const m_uIndexVarID`、`UINT_PTR const m_uDisplacement`。`P_u8`（51–56）公开派生 `TIndexer<P_u8, R_u8>`，无自有实例字段；该模板公开派生 `C_pVoid`（F064:238–239）。这些是声明证据，不证明实际大小、对齐、偏移、ABI 或与 `UINT8*` 的可互换性。F077:39 的赋值是注释中的 TODO，不是声明或定义；不计方法，也不据此推断所有赋值行为。

| 本地定义键 | 物理行 | 有限职责与证据边界 |
|---|---|---|
| [x] `R_u8::R_u8(UINT32, UINT32, UINT_PTR)` | F077:35–36 | 基址标识、索引标识和位移依序原样转交 [F064:111](methods-j-pvoid.md#j-pvoid-ne03)；本地空体，不证明实际绑定。 |
| [x] `R_u8::operator C_u32() const` | F077:38 | 向 [F064:120](methods-j-pvoid.md#j-pvoid-ne03) 传 `otUINT32LoadByte`，按值返回 `C_u32`；只证请求类型、调用边和返回类型，不证明实际取数、扩展或写回。 |
| [x] `P_u8::P_u8()` | F077:54 | 本地空体，默认初始化 [F064:242](methods-j-pvoid.md#j-pvoid-ne03) 的直接基类；不承诺为空或已绑定。 |
| [x] `P_u8::P_u8(void*)` | F077:55 | 本地空体，将 `pOrigin` 原样转交 [F064:243](methods-j-pvoid.md#j-pvoid-ne03)；派生层不访问所指数据，不证明绑定或接管所有权。 |

四键本地无显式失败分支、状态码、锁或回调；不据此保证底层无失败，也不承诺线程、设备或数据寿命。

### 共享证据：逐键回连，不重计、不改原状态

- [F064:34](methods-j-pvoid.md#j-pvoid-view) `C_pVoid::operator P_u8&()`：隐式可变视图，原有限 Reviewed。
- [F064:46](methods-j-pvoid.md#j-pvoid-view) `P_u8 const& C_pVoid::AsP_u8() const`：显式只读视图，原有限 Reviewed。
- [F064:58](methods-j-pvoid.md#j-pvoid-view) `P_u8& C_pVoid::AsP_u8()`：显式可变视图，原有限 Reviewed；三键均不证明实际绑定或布局。
- 表中 F064:111、120、242、243 保留原 NotReviewed。`R_void` 的 F064:146、170、196，以及 `TIndexer` 的 F064:246、257、267、278、288、294、302、308、316、333、347、352、357，各按 [J-PVOID 原逐签名账](methods-j-pvoid.md#j-pvoid-ne03) 保持未审，不把其余继承键认作 F077 调用，不新增实例计数。

**正常状态验收判据（未运行）：** 在有效程序及来源绑定、寿命都满足的前提下，分别使用已知的相邻无符号字节 `0x00`、`0x80`、`0xFF`；待验收的是逻辑步长为一字节，正常读取所得 `C_u32` 值依次为 `0`、`128`、`255`，源数据不变。构造在本批只核默认初始化直接基类与原样转交。此判据不是对读取、位扩展或执行结果的静态结论。

### 待证（owner：M06-S2-J-P_u8）

- [ ] <a id="j-p-u8-ne01"></a>**NE01 · 实际配置、绑定、布局及寿命。** 本批核 F077、F081 包含及 F064 声明/原键；未核活动编译单元或 ABI。后续须独立确认配置、有效绑定及寿命，并验收正常状态判据；不能把声明布局当运行布局。
- [ ] <a id="j-p-u8-ne02"></a>**NE02 · 正常图形 C2 映射。** 原 `WpfGfx` 整词检索 `P_u8`、`R_u8`、`AsP_u8`，定位 F124 `PixelShader/pshader.cpp:478–481、526、2222` 的采样/状态视图引用，以及 [F041:162–163 ↔ F011:677、702](methods-j-f32x4.md) 的 `Load64`、`Store64` 参数键；它们不是 F077:38 的已证调用者。`WpfGfxShape/Code` 整词检索上述三词及 `otUINT32LoadByte` 无命中；[C2 原搜索边界](../../plans/m06-effects/mapping.md#实际搜索边界)的 `Core/SoftwarePixelShaderProgram.cs:8` 只是邻近入口。下一步独立取得原/候选正常图形调用者与完整签名、绑定和可观察结果证据；不据同名命中或缺失判等价、无消费者或缺实现。
- [ ] <a id="j-p-u8-ne03"></a>**NE03 · 范围外，未审、未领取。** 继承索引、实际访存、底层实现、代码生成和下游执行不推断；漏洞与利用不审，不纳入普通续接。

仅上述本地签名框代表有限 Reviewed；常量、注释、隐式成员、模板实例及共享键不计入本地定义。正式门不变，四格 NotRun，Stage3GlobalLocked；[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)仅登记。
