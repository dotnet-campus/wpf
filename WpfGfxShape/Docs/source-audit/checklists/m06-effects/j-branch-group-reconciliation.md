# M06 J-Branch · F008/F039 分支记录整责

<a id="j-branch-physical"></a>

全文核读 `Collector/Branch.cpp:1–293` 与 `Public/Branch.h:1–112`。四类只观察本地记录与引用关系，不把 IR 记录审查延伸到编码、调用约定实现或机器执行。F039 只有前置声明、四类字段和 14 个配对声明；F008 使用 Collector PCH，包含及项目列项复用[既有证据](support-j-public.md#j-branch)。

| 类和显式定义 | 本地合同 |
|---|---|
| `C_Loop()`；`CountDownAndRepeatIfNonZero(C_u32&)`；`RepeatIfNonZero(const C_u32&)`（29–99） | 构造保留开始记录。两尾部方法分别提交递减并测试、只测试的描述，再追加重复记录并互连首尾。类别和未关联检查为断言；要求同一有效上下文，不承诺重复闭合。 |
| `C_Branch()`；`BranchOnZero(C_u32&)`；`BranchOnZeroMask(const C_u32x4&)`；`BranchHere()`（109–192） | 构造初始为空。标量提交测试后保留起始记录；向量分支根据模式记录全宽测试或提取符号位后提交标量测试；两者等价的源码前提是每个分量全零或全一，不推广到任意位图。`BranchHere` 新建合流记录并双向关联；需先有正确起始记录，未清空实例字段。 |
| `C_Control::Call(void*, C_pVoid)`（208–216） | 调用点只建描述记录，保存目标指针和参数标识，返回结果包装值；不存在本地调用或对目标的运行校验。 |
| `C_Subroutine()`；`Call(C_pVoid&)`；`Begin()`；`Return(C_pVoid&)`；`End()`；`~C_Subroutine()`（220–291） | 构造三个字段为空；`Call` 已有开始则直连，否则把调用记录压入临时链；`Begin` 请求前段结束记录、保留新起点并把待决链逐节点改连至起点。`Return` 要求已开始且无既有返回，记录并关联起点；`End` 只断言已开始，析构只断言已开始且待决链空，二者均不释放记录或证明已设置返回。 |

F008 **14/14**（3＋4＋1＋6），四类显式本体完整；两个既有构造只回链，**净增 12**。本地源码差集为零；J-BRANCH-NE01 仍要求配置和消费约束、记录生命周期、布局与实际 ABI/候选证据。四格 NotRun，正式门和 Stage3GlobalLocked 不变。
