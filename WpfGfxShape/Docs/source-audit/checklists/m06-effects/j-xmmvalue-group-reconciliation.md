# M06 J-XmmValue · F038/F086 值包装整责

<a id="j-xmmvalue-physical"></a>

全文核读 `Collector/XmmValue.cpp:1–210` 与 `Public/XmmValue.h:1–76`。一个无独有字段的派生包装类；F086 九个配对声明不重复计数，MM 值转换声明及定义均受 `WPFGFX_FXJIT_X86` 控制。复用[既有配置列项和包含边](support-j-public.md#j-xmmvalue)。

| 定义 | 本地合同 |
|---|---|
| F086 隐式转型、const 命名视图、可变命名视图（34–59） | 每族 7 项：`C_u128x1`、`C_u64x2`、`C_u32x4`、`C_u16x8`、`C_u8x16`、`C_s32x4`、`C_s16x8`；返回原对象的相应引用，不提交记录或重新分配标识，不证明对象别名合法性。 |
| F038 构造、`operator=(C_XmmValue&)`（26–47） | 取得 `vtXmm` 标识；赋值以现有目标标识提交记录并返回自己，源参数是非常量引用，未替换目标 ID。 |
| F038 `operator C_MmValue() const`、`GetLowDWord()`（49–93） | 各新建相应类型的结果包装，提交源到结果的转换/提取记录；前者回链 [J-MmValue 构造](j-mmvalue-group-reconciliation.md#j-mmvalue-physical)，不是对原对象取引用。 |
| F038 `Load64(const P_u8&)`、`Store64(const P_u8&) const`、`SetZero()`（111–159） | 前两条分别以地址为源、以地址和值为输入提交低半读/写描述；零填充和低半范围是描述合同，不是此层实测。置零只提交当前 ID 的记录并返回自身。 |
| F038 `StoreNonTemporal(const P_u128x1&, INT32) const`、`StoreNonTemporalMasked(const P_u8&, const C_XmmValue&) const`（180–209） | 前者默认索引 0，保留基址引用及 `nIndex * 16` 位移；后者将值、掩码和地址分别交给记录，不本地解读掩码位。两者均不在本体访问目标内存或检查范围、对齐。 |

**本地 30/30**（F038 9、F086 21）；既有构造和两条 `AsC_u8x16` 只回链，**净增 27**。J-XMMVALUE-NE01 保留实际配置、视图消费与 ABI、读写范围和实际 lane/掩码验证。正式门不勾，四格 NotRun，Stage3GlobalLocked。
