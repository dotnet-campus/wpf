# M06 J-MmValue · F028/F060 值包装整责

<a id="j-mmvalue-physical"></a>

全文核读 `Collector/MmValue.cpp:1–79` 和 `Public/MmValue.h:1–61`。一个派生包装类，无独有字段；复用[包含边及项目列项](support-j-public.md#j-mmvalue)。F028 三定义都在 `WPFGFX_FXJIT_X86` 下，F060 的三个配对声明不重计。

- **F028 构造、赋值、存储（3）：** 28–32 构造在有效当前上下文分配 `vtMm` 标识；43–49 `operator=(const C_MmValue&)` 提交源到现有目标标识的赋值记录，返回自身引用，不复制标识字段；69–75 `StoreNonTemporal(const C_pVoid&, INT32)`（头默认索引 0）提交地址/值记录并保存按 `sizeof(u8x8)` 缩放的索引，不在此层读写目标内存或检查范围/对齐。
- **F060 隐式转型（6，34–40）：** `C_u64x1`、`C_u32x2`、`C_u16x4`、`C_u8x8`、`C_s32x2`、`C_s16x4` 的可变引用视图，均经 `reinterpret_cast` 视作原对象；不创建新标识。
- **F060 命名 const 视图（6，42–48）：** 同六种返回类型；`AsC_u16x8() const` 实际是 `const C_u16x4&`，其余名称对应返回类型。
- **F060 命名可变视图（6，50–56）：** 同六种可变引用；其中 `AsC_u32x4()` 返回 `C_u32x2&`、`AsC_u16x8()` 返回 `C_u16x4&`。视图自身不复制、重排或写入分量；转换写法不是 C++ 对象布局或别名合法性的证明。

**本地 21/21**（F028 3，F060 18）；复用既有构造与两条命名视图，**净增 18**。J-MMVALUE-NE01 保留实际分支、视图消费者与对象 ABI、存储对齐/边界及候选等价，不验证执行。正式门不勾，四格 NotRun，Stage3GlobalLocked。
