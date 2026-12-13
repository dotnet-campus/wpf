# M06 C-FlowControl：普通流记录状态

<a id="c-flow-control-state"></a>

[原组](checklist-003.md#c-flow-control-next) · [物理 F096](../../inventory/m06-effects/files-003.md#L19)。F096:1–237 盘点出七个显式定义，无本地条件分支；F111 仅配对声明，不加 C-Program 定义键。以下 M001–M007 按 F096 物理顺序编号，各职责分别结转。

| 键 | F096 定义与 F111 声明 | 归属 |
|---|---|---|
| F096:M001 | 26–32 ↔ 422 `CProgram::Flow::Flow()` | 状态 |
| F096:M002 | 73–80 ↔ 205 `void CProgram::SplitFlow()` | 暂存 |
| F096:M003 | 91–101 ↔ 206 `void CProgram::SetFlow(__in_range(0, (MAX_FLOWS-1)) UINT32 uFlowID)` | 暂存 |
| F096:M004 | 135–141 ↔ 207 `void CProgram::ReverseFlow(__in_range(0, (MAX_FLOWS-1)) UINT32 uFlowID)` | 状态 |
| F096:M005 | 152–181 ↔ 208 `void CProgram::MergeFlow()` | 合并 |
| F096:M006 | 193–203 ↔ 429 `void CProgram::SwapFlow(Flow &currentFlow, Flow &newFlow)` | 暂存 |
| F096:M007 | 214–235 ↔ 430 `void CProgram::AppendFlow(Flow &flow)` | 合并 |

- [x] **M001：** 记录的序列指针置空、计数和容量置零、反向标记置假，不分配或接管对象。程序活动组三字段与拆分状态分别声明于 F111:443–445、450–454；程序构造的状态初始化复用 F110:97–98，不重计。
- [x] **M004：** 对已拆分且下标有效的记录，只将对应反向标记置真；重复置真不反转回来，不立即移动记录。注解与断言不作为发布态校验保证。F111:22 的 `MAX_FLOWS` 为 5；F096 注释的旧数量示例不覆盖常量声明。

本批 +2 known/+2 本地 Reviewed，余 M002、M003、M005–M007。实际配置、ABI、所有权／有效期、消费者与 C4 待证；只审普通记录，未生成或执行，正式门未勾。
