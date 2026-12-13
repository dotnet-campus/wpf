# M06 C-Mapper：基础记录与访问

<a id="c-mapper-state"></a>

[原组与既有五键](checklist-003.md#c-mapper-task)。本批只审普通状态、配置文本分支和访问，不核映射阶段、发射或运行。断言不作发布态校验。

- [x] F102:25–135 ↔ F103:62 `CMapper::CMapper(CProgram *pProgram)`：以有效程序上下文为前置，记录上下文、变量及操作计数、操作和指令表指针；偏移表、循环位集、映射上下文置空，帧大小及对齐记录置零，位集字数按变量数推得。架构文本分支各自初始化静态组表：x86 GPR 6 或 7、MMX 8、XMM 8；另一支 GPR 14 或 15、XMM 16，GPR 差一项由 `IsEBP_Allowed` 决定。组持有表指针并从零轮转；不据此认定全部字段已写、实际选支或 ABI。
- [x] F103:85–92 `CMapper::RegisterGroup* CMapper::GetRegisterGroup(RegisterType rt)`：GPR 直接选 GPR；仅 x86 文本有 MMX 分支；其余回落 XMM，没有未知值拒绝分支。两支同一物理定义，不重计。
- [x] F102:908–917 ↔ F103:67 `UINT32 CMapper::GetVarOffset(UINT32 uVarID) const`（声明名 `uVarIndex`）：有效索引、偏移表已备且所得偏移小于帧大小为前置；返回记录值，无计算或分配，也无失败返回。
- [x] F102:919–934 ↔ F103:111 `void CMapper::SetAllocException(CRegID regID)`：未定义或重复 ID 不更新；否则按当前长度追加并加一。固定容量有断言，不是发布态容量保证。
- [x] F102:936–947 ↔ F103:112 `bool CMapper::IsAllocException(CRegID regID) const`：仅扫描记录前缀，首个相等即真，无匹配返回假，不改记录。

本批 +5，本地累计 10；F103 六个显式定义均已结转（既有五键 + 本批一个），F102 仍有未审定义，不填整组分母。实际配置、边界有效性、消费者与 C4 仍待证。
