# M06 P-trans：F125/F126 本地静态交付及总差集

<a id="p-trans-review"></a>

[原组](checklist-004.md#p-trans-task) · [原队列](../../plans/m06-effects/queue-002.md#L38) · [物理清册](../../inventory/m06-effects/files-003.md#L48-L49) · [C3](../../plans/m06-effects/mapping.md#L14)。以下键限 M06；按源文件定义顺序首次登记，不把头声明、宏调用、隐式特殊成员或相邻文件定义计入。F125/F126 的显式定义账为 34／38；实读支持、局部可判合同与独立定义，未将单一大型入口的分段观察冒充整方法 Reviewed。

## 支持与数据边界

- [P-build/P-pch](checklist-004.md#p-pch-task)：F121 在 `FXJITPixelShader` 直接列 F125，F126 未单列；F125:23 包含 `precomp.h`，F123:43 包含 F126。共享证据只回链。F126:30–44 是三个 `#ifndef` 后备；后两项与 [F119](checklist-004.md#p-macros-task) 一致。57–82 的 `WARP_SM30` 只分流容量声明；弱分支文本给临时、输入、浮点常量、纹理和颜色输出 12／2／32／8／4，另有谓词后备。不能据此推断有效配置、实际结构尺寸或 shader 版本支持。
- F126:90–169 的常量、紧凑分量选择和解析后记录定义；185–228、292–332 的寄存器种类、谓词和三种常量记录；指令枚举及 415–930 的公共头/参数记录均属本组声明性合同。`PSTRINST_BASE_PARAMS` 含操作码/对齐用匿名联合体、长度及输入/输出编号；不据文本推出 ABI，或把记录枚举当完整的可达操作码表。F126:1084–1097 的选项为保留调试信息、插入标记、诊断标志及传统近似；不能由宏名断言每项均在有效路径消费。
- 宏另账，不计函数键。F125:25–45 是计数、状态转出、防未使用及属性记录常量等辅助；127–131 是记录参数及寄存器操作转接。F126:129/132/135/138 的四个函数式宏分别组合四分量选择、取低位选择、取指定分量及广播选择。外组 P-reg 的寄存器数组和掩码函数、P-rdtrans 的三个虚接口实现、L-platform 的普通堆接口均不重计。

## F126：38 个内联定义的签名与合同

成员签名以下用类型标题限定；未单列本地条件的条目均无本地条件。

### PSTRRegister（11）

- M001 `void SetImpl(PSTR_REGISTER_TYPE RegType, UINT RegNum, BOOL bRelAddr, PSTR_REGISTER_TYPE RelAddrRegType, UINT RelAddrRegNum, BYTE RelAddrSelector)`（238–248）：保存前五项，不写选择器。
- M002 `PSTRRegister()`（250–257）：类型与编号设未初始化哨兵，关闭相对寻址，选择器设 R。
- M003 `void Set(PSTR_REGISTER_TYPE RegType, UINT RegNum)`（258–261）：转入非相对寻址；不重置选择器。
- M004 `void SetRelAddr(PSTR_REGISTER_TYPE RegType, UINT RegNum, PSTR_REGISTER_TYPE RelAddrRegType, UINT RelAddrRegNum, BYTE RelAddrSelector)`（262–272）：启用相对寻址并写入相对类型、编号；实参 `RelAddrSelector` 不影响本定义的字段写入，不外推调用结果。
- M005 `void UpdateRegNum(UINT RegNum)`（273–276）：仅更新普通编号。
- M006–M011（278–283）：`inline PSTR_REGISTER_TYPE GetRegType() const`、`inline UINT GetRegNum() const`、`inline BOOL GetIsRelAddr() const`、`inline PSTR_REGISTER_TYPE GetRelAddrRegType() const`、`inline UINT GetRelAddrRegNum() const`、`inline BYTE GetRelAddrSrcSelector() const`，依次按值读对应字段。

### 跟踪、输入声明及工作态（10）

- M012–M013 `CLabelTrack()`（969）、`BOOL LabelsAreStillNeeded() const`（973）：两表为空；查询只查待定义表头。
- M014–M016 `CLoopNestTrack()`（1001）、`UINT GetStackDepth() const`（1019）、`UINT GetNumNestedLoopsExcludingReps() const`（1020）：空栈与两计数为零，两个查询原样返回字段。
- M017–M018 `CIfNestTrack()`（1038）、`UINT GetStackDepth() const`（1053）：建空栈和零深度；查询不变更状态。
- M019–M020 `CInputRegDclInfo()`（1073）、`CInputRegDclInfo::INPUT_DCL_NODE* GetInputDclList()`（1077）：置空、返可写借用表头，不转移节点。
- M021 `CPSTrans::CWorkerData::CWorkerData()`（1174–1188）：清工作指针、计数与循环标志，比例设 1，范围设 ±XFLOAT_MAX；不把两个谓词记录视为完整初始化。

### CPSTrans 可见结果（17）

- M022 `D3DPixelShaderInstruction* GetPixelShaderInstructionArray()`（1229–1235）：直返可空借用。
- M023–M025（1237–1239）：`UINT GetD3DInstCount() const`、`UINT GetPSTRInstCount() const`、`size_t GetEndOffset() const`，依次读取输入计数、输出计数与末标记偏移。注释区分插入调试标记与否，不把注释当实际选支。
- M026–M031（1243–1248）：`UINT GetNumConstDefsF() const`、`ConstDef_F* GetConstDefsF()`、`UINT GetNumConstDefsI() const`、`ConstDef_I* GetConstDefsI()`、`UINT GetNumConstDefsB() const`、`ConstDef_B* GetConstDefsB()`；每对给计数和借用数组，不复制、不转移，不单独检查状态。
- M032–M033（1249–1250）：`CInputRegDclInfo* GetInputRegDclInfo()`、`D3DSAMPLER_TEXTURE_TYPE* GetSamplerRegDcl()`，返回成员地址和采样器数组首地址。
- M034–M036（1251–1253）：`DWORD GetColorOutPresentMask() const`、`UINT GetActiveTextureStageCount() const`、`BOOL HasTexKillInstructions() const` 只读对应状态；颜色掩码不表示所有路径或所有分量均写入。
- M037 `BYTE* GetOutputBuffer()`（1254–1260）：成功状态才经虚接口借用输出，否则返回空；M038 `HRESULT GetStatus() const`（1261）：直返结果状态。

## F125：34 个独立定义的签名与合同

### CPSTrans 支持及生命周期

- M001 `size_t GetInstructionSize(PSTR_INSTRUCTION_OPCODE_TYPE Inst)`（54–119）：按内部参数记录型 `sizeof` 查表，未匹配返回零；不是外部输入的长度验证。
- M002–M005（133–148）：`size_t _GetParamOffset(void* pParam) const`、`size_t _GetOffset() const`、`size_t _GetNextInstOffset() const`、`UINT _GetNextPSTRInstID() const`。前三项为相对输出缓冲的参数、当前及下一个位置；最后一项读当前记录计数，不先递增。
- M006 `void _NewPSInstImpl(PSTR_INSTRUCTION_OPCODE_TYPE Inst)`（149–166）：向派生层申请输出容量，重取缓冲引用并维护基础记录元数据；本地失败传播合同未闭，不将记录序列等同机器码。
- M007–M009（167–196）：`void _EnterQuadPixelLoop()`、`void _LeaveQuadPixelLoop()`、`void _NewPSInst(PSTR_INSTRUCTION_OPCODE_TYPE Inst)`。进入先置待办，下一次普通追加前落实开始记录；退出仅在活动时追加结束，且总清待办。
- M010–M011（197–210）：`void _NoteInstructionEvent()`、`void _NoteInstructionEventNOBREAK()`；都记输入指令引用及编号，后者以无断点偏移哨兵替代原偏移。
- M012 `void _EmitDstMod(const PSTRRegister& DstReg, BYTE WriteMask)`（211–225）：仅非单位比例／非默认范围追加目的修饰记录，携掩码与谓词。
- M013 `void _EmitProj(const PSTRRegister& DstReg, const PSTRRegister& SrcReg, BYTE ProjComponentMask, FLOAT fRangeMax, BOOL bLegacyRCP)`（226–275）：传统与普通倒数路径后接乘法；投影分量选择决定写掩码，传统路径独用范围参数。仅输入输出图形语义，不推断下游结果精度。
- M014 `void Initialize(const DWORD* pCode, const DWORD ByteCodeSize, const DWORD Flags)`（291–3849）：本地静态 **Reviewed**；[主分派覆盖表](p-trans-initialize-dispatch.md#initialize-dispatch)与下节分段合证，正式门不变。
- M015 `CPSTrans()`（3856–3875）：失败初态、指针置空、计数归零、清采样声明及标志。
- M016 `~CPSTrans()`（3882–3909）：释放并清空本体五个拥有指针；不释放派生缓冲，不将析构认作复位接口。

### 控制流跟踪

- M017 `CLabelTrack::~CLabelTrack()`（3916）：释放两个链表；M018 `CLabelTrack::DEFINED_LABEL_NODE* CLabelTrack::FindDefinedLabel(UINT LabelID)`（3937）：顺序查找匹配项，缺项为空。
- M019 `void CLabelTrack::ResolveNeededLabel(size_t OffsetToOutputLabelOffsetWhenDefined, size_t OffsetToOutputLabelPSTRInstIDWhenDefined, const DEFINED_LABEL_NODE* pDefinedLabel, BYTE* pPSTRInstBuffer)`（3956）：向调用者缓冲补标签位置与记录编号。M020 `void CLabelTrack::ResolveAndDeleteNeededLabel(NEEDED_LABEL_NODE* pNeededLabel, const DEFINED_LABEL_NODE* pDefinedLabel, BYTE* pPSTRInstBuffer)`（3970）：先补数据，再从双链摘除并释放待项。
- M021 `HRESULT CLabelTrack::AddLabel(UINT LabelID, size_t LabelOffset, PSTR_INST_ID LabelPSTRInstID, BYTE* pPSTRInstBuffer)`（3995）：新定义入表，消化同 ID 待项；重复进入 `NO_DEFAULT`，分配失败返回 OOM。M022 `HRESULT CLabelTrack::NeedLabel(UINT LabelID, size_t OffsetToOutputLabelOffsetWhenDefined, size_t OffsetToOutputLabelPSTRInstIDWhenDefined, BYTE* pPSTRInstBuffer)`（4042）：已知则立即补，未知排待表，分配失败不插项。
- M023 `CLoopNestTrack::~CLoopNestTrack()`（4078）：释放循环栈及各 break 子表。M024 `HRESULT CLoopNestTrack::LoopStart(BOOL bIsLoop, size_t OffsetToOutputLoopEndOffsetWhenDefined, size_t OffsetToOutputLoopEndPSTRInstIDWhenDefined, size_t LoopStartOffset, PSTR_INST_ID LoopStartPSTRInstID)`（4099）：成功分配后压栈、加深度，另累计 loop 而非 rep。M025 `HRESULT CLoopNestTrack::Break(size_t OffsetToOutputLoopEndOffsetWhenDefined, size_t OffsetToOutputLoopEndPSTRInstIDWhenDefined)`（4131）：向当前层登记待补项；分配失败不挂入。
- M026 `HRESULT CLoopNestTrack::LoopEnd(BOOL bIsLoop, size_t OffsetToOutputLoopStartOffset, size_t OffsetToOutputLoopStartPSTRInstID, size_t LoopEndOffset, PSTR_INST_ID LoopEndPSTRInstID, BYTE* pPSTRInstBuffer)`（4157）：先检查栈/类型合同，回填两端及待 break、出栈。文本只减少总深度；正常出栈和析构释放 break 节点的写法不同，实际分配器绑定与计数消费者待证，不立缺陷结论。
- M027 `CIfNestTrack::~CIfNestTrack()`（4199）：释放条件栈。M028 `HRESULT CIfNestTrack::If(size_t OffsetToOutputElseOrEndifOffsetWhenDefined, size_t OffsetToOutputElseOrEndifPSTRInstIDWhenDefined)`（4214）：成功才加深度并压入未见 else 的记录。
- M029 `HRESULT CIfNestTrack::Else(size_t OffsetToOutputEndifOffsetWhenDefined, size_t OffsetToOutputEndifPSTRInstIDWhenDefined, size_t ElseOffset, PSTR_INST_ID ElsePSTRInstID, BYTE* pPSTRInstBuffer)`（4238）：更新栈顶标志，补写 else，保留 endif 待补。M030 `HRESULT CIfNestTrack::Endif(size_t EndifOffset, PSTR_INST_ID EndifPSTRInstID, BYTE* pPSTRInstBuffer)`（4260）：补写 endif、减深度并弹出；其断言文本与随后访问的栈顶条件须结合有效断言及调用证据，不能作运行结论。

### 输入声明与源分量

- M031 `CInputRegDclInfo::~CInputRegDclInfo()`（4281）：逐节点释放后清头。M032 `HRESULT CInputRegDclInfo::AddNewDcl(D3DDECLUSAGE Usage, UINT Index, PSTR_REGISTER_TYPE PSTRRegType, UINT RegNum, BYTE WriteMask, BOOL bSampleAtCentroidWhenMultisampling)`（4298）：复制元数据并前插，分配失败保留旧表；头声明末参默认 `FALSE` 不重计。
- M033 `BOOL CInputRegDclInfo::IsRegDeclared(PSTR_REGISTER_TYPE PSTRRegType, UINT RegNum, BYTE WriteMask)`（4322）：合并类型/编号匹配项的分量掩码，测试查询掩码是否为子集；零掩码自然满足。
- M034 `void CalculateSourceReadMasks(const D3DPixelShaderInstruction* pInst, BYTE* pSourceReadMasks, BOOL bAfterSwizzle, const D3DSAMPLER_TEXTURE_TYPE* pSamplerDcl, DWORD dwVersion)`（4354–4535）：按源参数数生成对应掩码。纹理分支视版本、维数、修饰及参数角色选择分量；点积、矩阵、控制流和旧 SINCOS 有专门需求；普通分量运算从目的写掩码取需求。`bAfterSwizzle` 返回需求本身，另一侧按选择器反推实际读分量。函数只计算掩码，不是输入验证。

## 入口分段证据与剩余集合

- **输入及第一遍（291–496）。** 入参为借用字节码、字节数及 flags；低 16 位的 2.0 条件是入口过滤，不等于后续所有版本分支可达。第一遍建指令/常量计数及采样/输入声明，随后建立原数据副本、指令表和常量数组。可见断言、计数检查与状态转出不能替代前置输入有效性证明。
- **第二遍（498–975）。** 从副本建立解析后指令表、常量元数据、纹理级信息、并发发出/写入边界；收尾记录 END，必要时补充纹理坐标声明。新增的[第二遍解析记录证据](p-trans-initialize-pass2.md#initialize-pass2)已全文回读并结转，只补原方法的一段职责。
- **第三遍（979–3816）。** 栈上工作态借给成员；插值输入及操作分派之前区分源读取、分量重排、源修饰、目的饱和/比例和谓词；实读 1430–1503、1515–1580 确认按实际读分量跳过无效重排、中间记录写暂存，以及进入主分派。[插值与操作数准备](p-trans-initialize-operands.md#initialize-operands)补齐分派前的剩余本地证据。[主分派覆盖表](p-trans-initialize-dispatch.md#initialize-dispatch)实读 1581–3709，按纹理、算术和控制流归类并与旧证据接合；本地静态合同已闭。3710–3816 样本/收尾确认 SINCOS 按版本分路、排队写回、深度输出、终止记录和清工作指针。
- **收尾（3818–3849）。** `#if 0` 的 catch 不是现行异常处理。非调试保留分支释放输入副本/解析表；剩余控制流状态检查后设置成功；错误标签显式调析构。派生缓冲、失败寿命及有效宏仍需独立证据，不把旧注释当保证。
- **C3 首个直接交点。** `Core/SoftwarePixelShaderProgram.cs:22` 的 `internal static int Compile(ReadOnlySpan<byte> bytes, out SoftwarePixelShaderProgram? program)` 产出解释器程序而非相同 PSTR 数据接口；可见入口的空输入替换、版本判断、声明/常量表示和原生 M014 不可直接等同。只确认入口形状与静态差异，逐指令、采样/常量消费、状态与生命周期仍留 C3。
- **总差集。** 72 个显式定义登记＝F125 34＋F126 38；本地合同 Reviewed 72＝F125 34＋F126 38（不等于有效配置、调用或运行验收）。第三遍主分派已全文回读并结转原 M014，已知分母不增；本地定义未展开差集为 0。F126 的纯虚三项（1159–1161）仅声明，跨组回挂 F127，不重计；`GetOppositeComparison`（1273）在物理组内仅声明，无本组定义，不判仓库缺实现。实际项目导入、ABI、输入有效性、失败寿命、逐指令语义及 C3 直接映射仍待证。正式门、四格 NotRun、Stage3GlobalLocked 不变。
