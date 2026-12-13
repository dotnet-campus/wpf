# M06 C-Program：普通记录收集与快照

<a id="c-program-collection"></a>

[原组](checklist-003.md#c-program-contract) · [普通生命周期](checklist-003.md#c-program-keys) · [变量初始化状态](support-j-public.md#j-access)。只核 F110:198–400 的普通记录责任，以及头内直接快照/内存转接。阶段执行不计；既有键不重数。下列函数的定义没有本地条件，除按行注明的 x86 重载。

| F110 定义起点 | CProgram 签名 | 静态行为与失败状态 |
|---|---|---|
| 199–203 | `UINT8* AllocFlushMemory(UINT32 cbSize)` | 把请求和返回原样转给上下文内存，不附加所有权转移。 |
| 205–248 | `SOperator* AddOperator(__in OpType ot, __in UINT32 vResult, __in UINT32 vOperand1, __in UINT32 vOperand2, __in UINT32 vOperand3)` | 未溢出时检查非零输入的标记、置结果标记；该更新早于分配。分配并构造后在必要时扩表，发布顺序号及指针，并为控制类加 span 数。无对象时返回占位；若已构造但扩表失败，仍可返回未发布对象，不承诺失败回滚或一定返回占位。默认参数在 F111:210–216。 |
| 250–293 | `UINT_PTR SnapData(uu32x1 const& src)`、`UINT_PTR SnapData(uu32x2 const& src)`、`UINT_PTR SnapData(uu32x4 const& src)` | 各申请同一大小的暂存，按各自表示宽度复制源；分配失败返回源地址而非独立快照。未断言返址的进一步寿命、对齐或失败后仍可消费。 |
| 295–323 | `__checkReturn HRESULT GrowOperators(UINT32 uDelta)` | 由容量加增量求目标并作字节数约束检查；成功复制已登记的指针再发布新表及容量，失败不发布。不是对象深拷贝；不把断言当容量算术完整证明。 |
| 325–346 | `UINT32 AllocVar(VariableType vt)` | 必要时扩表；成功写类型、清初始化/来源，再返回并递增索引，失败沿本地初始返回值零。只记其发布状态，不推断实际值。 |
| 348–387 | `__checkReturn HRESULT GrowVars()` | 分别为描述和来源申请新表，各自检查字节数，复制后才同时发布两表及容量。第二项申请失败不更新两成员表；首项临时分配沿上下文内存寿命，未见本函数显式回收。 |
| 391–400 | `void AddReturnOperator()` | 标志为假才经 `AddOperator` 添加结束记录，写当前参数大小并置标志；没有独立失败状态，不保证标志等于记录已入表。 |

**F111 转接定义。** 220–226 的 `UINT_PTR SnapData(T const& src)` 七个实际 `T` 依次为 `u64x2`、`u32x4`、`s32x4`、`u16x8`、`u8x16`、`s16x8`、`f32x4`，转交四字表示；228–231 的 `u64x1`、`u32x2`、`u16x4`、`u8x8` 仅在 `WPFGFX_FXJIT_X86` 下存在，转交双字表示；233–234 的 `float` 和 `UINT32` 转交单字表示。各依目标表示解释后委托，不做数值转换，不增加头声明对应的源定义计数。310–318 段的 `UINT8* AllocMem(UINT32 cbSize)` 与 `BOOL WasOverflow() const` 分别委托普通内存分配、读取其溢出标志，不改委托结果。

**计数与差集。** F110 九个、F111 十五个，共 **24 个本地定义**；普通收集和快照定义已审。原较早的 13 个定义与 2 个句柄定义不重计。未完成 F111 暂存去重、记录查阅和其他未展开定义，F110 后续化简及阶段主体不据此勾选；ABI、上下文寿命、失败绑定及 C4 仍待证，四格 NotRun，Stage3GlobalLocked。
