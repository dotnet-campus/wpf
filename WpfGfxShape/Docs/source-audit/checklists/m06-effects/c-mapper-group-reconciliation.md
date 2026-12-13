# M06 C-Mapper：剩余静态合同与整组对账

<a id="c-mapper-reconciliation"></a>

由 `EqualizeLoopRegState` 续接。[原组](checklist-003.md#c-mapper-task)与[既有 24 键](index.md#c-mapper-local)保持原归属。以下仅核记录字段、选择前置、记录链接及错误传播；不生成机器码，不核下游发射、真实寄存器或执行。行号为 F102 物理定义 ↔ F103 声明。`IFC` 失败提前返回，除非另明，本层不回滚已写元数据；断言不是发布态检查。

## 快照对齐（2 键）

- [x] 616–695 ↔ 119 `__checkReturn HRESULT CMapper::EqualizeLoopRegState(ExtRegState * const pDesiredRegState)`：未记槽跳过；改写槽只在仍占用且无内存标记时请求保存，随后跳过。其余读取目标快照：同 ID 时只补所需的内存标记；异 ID 时先按需保存并解除旧绑定，再为非零目标按已有位置请求移动或装载，并在对应请求成功后通知定位器。已有位置的目标若要求内存记录，还可能补保存。依赖有效槽和快照；目标内存标记在校验目标 ID 前读取，不能由空槽推定该字段已初始化。
- [x] 715–784 ↔ 120 `__checkReturn HRESULT CMapper::EqualizeBranchRegState(ExtRegState * const pAltRegState, const CBitArray *pVarsInUse)`：先清理当前已不使用的变量；同 ID 时按备用快照清理当前内存标记；异 ID 时按需保存并解除旧绑定，只为仍使用的非零备用 ID 请求移动或装载，再按快照清理当前内存标记。没有循环版的历史过滤；同样提前读取快照内存列，位集与快照有效性留证。两者失败均保留先前槽的已写状态。

## 槽位选择和状态转换（5 键）

- [x] 962–1010 ↔ 109 `CRegID CMapper::AllocRegister(RegisterGroup *prg)`：推进轮转索引，在有界组内排除例外；存在可用空槽时立即返回，否则择一已有绑定候选并返回 ID，不修改定位器槽。依赖有效非空组及至少一项非例外候选；距离比较保留先遇到的最大项，不核距离生产者。
- [x] 1022–1061 ↔ 113 `__checkReturn HRESULT CMapper::AcquireRegister(RegisterGroup *prg, CRegID &regID, UINT32 uVarToLoad)`：先写选中 ID；若占用，必要时由上下文选保存记录位置，成功才标记保存，再解除旧绑定；非零目标才请求装载并在成功后更新定位器。失败不撤销输出 ID 或此前写入。
- [x] 1564–1588 ↔ 102 `__checkReturn HRESULT CMapper::FreeRegister(CRegID regID)`：空槽不操作；有绑定时按需保存后解除，不写例外表；保存失败不解除该槽。
- [x] 1595–1647 ↔ 103 `__checkReturn HRESULT CMapper::PreAllocRegister(CRegID regID, UINT32 uVarID)`：同 ID 不调整绑定；异 ID 先按需保存、清理旧绑定，再为非零 ID 请求移动或装载并更新定位器；完成后将槽加入例外表，失败跳过该末步。
- [x] 1073–1099 ↔ 117 `__checkReturn HRESULT CMapper::FreeRegs()`：逐槽按需保存、标记，再解除非空绑定；首个失败停止，未处理槽不被此调用更新。

## 保存与附加记录（5 键）

- [x] 1112–1136 ↔ 118 `__checkReturn HRESULT CMapper::SaveRegs(const CBitArray *pVars)`：只对位集中已占槽且未记内存的变量请求保存并标记；不解除绑定。
- [x] 1650–1662 ↔ 104 `__checkReturn HRESULT CMapper::SaveReg(COperator *pOp, UINT32 uVarID, CRegID regSrc)`：向程序请求记录存储，以变量类型和源槽构造保存记录，再附加；空存储返回内存错误，不附加。
- [x] 1664–1676 ↔ 105 `__checkReturn HRESULT CMapper::LoadReg(COperator *pOp, CRegID regDst, UINT32 uVarID)`：同样取得存储，以变量类型和目标槽构造装载记录；空存储不附加。
- [x] 1678–1689 ↔ 106 `__checkReturn HRESULT CMapper::MoveReg(COperator *pOp, CRegID regDst, CRegID regSrc, VariableType vt)`：构造两槽记录，类型由调用者提供；空存储不附加。上述三定义不直接写定位器。
- [x] 1691–1697 ↔ 107 `void CMapper::HookShuffleRecord(COperator *pOp, CShuffleRecord *psr)`：沿链到首个空链接附加，不改其余链接；依赖有效、终止的链和有效新记录。外组构造及消费不重复计数。

## 操作与帧元数据（3 键）

- [x] 1487–1557 ↔ 101 `__checkReturn HRESULT CMapper::MapCall()`：两架构文本分支先清理各自选定槽集合，再从当前记录取非零首参数，按已有位置请求移动或装载到参数槽；本定义不追加定位器装载通知，不据此推定 ABI 或实际调用。
- [x] 1150–1486 ↔ 100 `__checkReturn HRESULT CMapper::MapOperator()`：1155–1196 按提供者链识别变量并减少消费者计数，衍生三个后续使用标记；依赖有效记录、连接布局及计数前置。1198–1256 取得位置组，清例外计数，非规则记录先派发专用准备，再取现有位置并登记例外。1258–1365 按操作数编号读取／准备位置：第一项有专用内存记录分支，前两项可在直接引用且支持时保留内存形式；第三项无此回退；相同变量的后续字段在相关分支复用位置。1367–1455 对非零结果先处理专用结果约束，再从已有、可复用或新选位置确定结果；非 x86 文本带直接引用额外前置，遇不可交换且结果占第二位置时改用第一位置并按需保存。1457–1486 先跟踪历史，再使不再使用的操作数记录失效，然后提交非零结果位置。`IFC` 失败跳过未到达的后续元数据操作；不以其成功代替代码输出证据。
- [x] 814–894 ↔ 115 `void CMapper::AllocateStackFrame()`：只计算偏移及对齐元数据，不创建真实帧。按类型组分三遍，仅为有历史内存标记者写偏移；首两组步长 16、8，末组实际为 `sizeof(UINT32*)`（不以注释中的词替代）。两架构分支类型分组不同；只在相应组非空时记录掩码，最终写累计大小。大小可表示及记录表可写为前置，不证明 ABI。

## 文件对账

F102:1–1699 的 33 个显式定义 = `CMapper` 25 + `CMapContext` 8；F103:1–158 共 6 个内联显式定义。既有 F102 18 + 本批 15 = 33/33，F103 6/6 不重计，共 39/39。两配置文本分支在同一物理定义内；F102:1178–1180 的条件宏 `offsetof` 仅作嵌入记录到宿主的布局表达式，已分列为支持，不计方法或证明实际偏移。F103 的前置／配对声明、条件成员及 F102 PCH、项目编译项均与原账去重；无未展开本地显式定义或直接支持。正式有效配置、ABI、边界有效性、消费者、生命周期与 C4 待证；四格 NotRun，Stage3GlobalLocked。
