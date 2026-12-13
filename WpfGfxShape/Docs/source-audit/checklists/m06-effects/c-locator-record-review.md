# M06 C-Locator：位置记录与初始化

<a id="c-locator-record"></a>

[原组与既有七键](checklist-003.md#c-locator-next)。全文核读 F099:1–548、F100:1–100：F099 有 27 个显式定义（`CVarState` 11、`CLocator` 16），F100 有 1 个构造定义；无本地条件定义。既有七键不重计；本页 12 键为变量记录和初始化。余九键的物理签名见同组后续状态转换与作用域交付。`CLocatorState` 无显式方法；尾随记录只在注释中声明假设。

| F099 物理定义 | 普通状态合同 |
|---|---|
| [x] 40 `CVarState::CVarState()` | 调用本类 `Flush` 设置初值。 |
| [x] 41–44 `void CVarState::Flush()` | 将低六位设为未定义位置编码；同时清当前及曾在内存标记。 |
| [x] 45–49 `void CVarState::Clear()` | 保留曾在内存标记，清当前标记并将位置置为未定义。 |
| [x] 50–54 `void CVarState::SetInRegister(CRegID reg)` | 在已定义位置前置下覆盖低六位，保留两种内存标记。 |
| [x] 55–58 `void CVarState::SetOutOfRegister()` | 将位置置未定义，不动内存标记。 |
| [x] 59–62 `void CVarState::SetInMemory()` | 同时置当前、历史标记。 |
| [x] 63–66 `void CVarState::SetOutOfMemory()` | 只清当前标记。 |
| [x] 68 `CRegID CVarState::GetRegister() const` | 返回掩出的低六位表示。 |
| [x] 69 `bool CVarState::IsInRegister() const` | 位置是否已定义；复用 F112:173，不计入本组。 |
| [x] 70 `bool CVarState::IsInMemory() const` | 检查当前标记。 |
| [x] 71 `bool CVarState::WasInMemory() const` | 检查历史标记。 |
| [x] 108–138 `__checkReturn HRESULT CLocator::Init(__in CProgram *pProgram)` ↔ F100:66 | 要求未初始化及有效上下文；保存上下文和变量数，再申请记录缓冲区。成功逐项构造并清零所有槽 ID；空分配按 `Types.h:88` 返回 `E_OUTOFMEMORY`，槽清零未到达，已写上下文和数量不回滚。不承诺再次初始化。 |

F099:76–78 的位分组为低六位、当前和历史两位。四个曾仅支撑旧访问器的 `CVarState` 定义，此处各结转一次。累计 19/28；余 F099:151–431 的九个状态更新定义。有效配置、分配边界、ABI、指针寿命及 C4 待证，不执行。
