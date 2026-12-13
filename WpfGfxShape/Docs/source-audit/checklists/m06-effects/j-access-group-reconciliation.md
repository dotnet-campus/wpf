# M06 J-access · F026/F058 本地接口整责

<a id="j-access-physical"></a>

全文核读 `Collector/jitteraccess.cpp:1–364` 与 `Public/JitterAccess.h:1–60`。F026 含以下 15 个物理定义：14 个 `CJitterAccess` 静态成员、1 个 `C_Variable` 成员。F058 的 14 个配对声明及 7 个模式索引常量（0–6）不重复计数；F026:16 的锁为 extern，不是本地所有权定义。

| F026 定义 | 本地合同 |
|---|---|
| `Enter(UINT16)`，32–51 | 先取共享锁，再创建上下文；成功以 `BeginCompile` 交接并清空局部指针；清理支销毁尚未交接的非空指针并返回状态。失败支自身不解锁，不假定失败回滚已由本函数完成。 |
| `Leave()`，66–79 | 先快照当前上下文再 `EndCompile`；仅销毁非空对象，随后释放锁。空上下文的分支不等价于可无配对地调用。 |
| `AllocFlushMemory(UINT32)`，96–102 | 当前上下文经断言后原样转发大小和返回指针；无本地分配、所有权变更或失败转换。 |
| `Compile(UINT8**)`、`GetCodeSize()`、`CodeFree(void*)`，114–151 | 前两者读取当前上下文并分别转发输出参数/取得大小；本体无输出初始化或大小缓存。释放是转接 `CJitterSupport`，此层不查询当前程序。仅核接口交接，不展开后端或生成产物。 |
| `SplitFlow()`、`SetFlow(UINT32)`、`ReverseFlow(UINT32)`、`MergeFlow()`，195–276 | 均读取并断言当前上下文后直接委派，带 ID 的两条不改值、不本地判界；分区与合流语义归下游，不以注释示例代替验证。 |
| `SetClientData(void*)`、`GetClientData()`、`C_Variable::IsInitialized() const`，287–309、358–363 | 复用[三定义](support-j-public.md#j-access)；F084 的 `IsInitialized` 声明不重复计。 |
| `SetDumpFile(WarpPlatform::FileHandle)`，321–327 | 复用[诊断句柄交接](dump-handle-review.md#dump-handle-review)，与 F058 同为 `DBG_DUMP` 条件项。 |
| `SetMode(UINT32, INT32)`，339–345 | 先断言当前上下文再转交索引和值，不本地解释常量或验证输入。 |

四个既有定义仅回链，**净增 11，F026/F058 本地 15/15**。J-ACCESS-NE01 保留实际配置、调用方的 Enter/Leave 配对及失败路径、跨层所有权和 ABI；不把断言当发布配置下的错误处理，不关闭下游边界或正式验收。四格 NotRun，Stage3GlobalLocked。
