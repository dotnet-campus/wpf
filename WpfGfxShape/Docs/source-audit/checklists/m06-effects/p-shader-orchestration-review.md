# M06 P-shader：记录预取、分派与编译会话

<a id="p-shader-orchestration"></a>

[原组](checklist-004.md#p-shader-task) · [P-trans](p-trans-review.md#p-trans-review) · [图形数据](p-shader-data-review.md#p-shader-data) · [诊断](p-shader-dbg-review.md#p-shader-dbg) · [平台](l-platform-review.md#l-platform-review)。以下核 F124 本地源合同；不追生成机器码和目标执行。

- **F124:M014** `HRESULT CPixelShaderCompiler::PreloadConstant(__in INT32 i, __in PSTRINST_BASE_PARAMS* pBaseInstr, __inout CInstructionVariables* pInstructionVariables)`（1160–1420 附近的预取定义，F062 `PreloadConstant` 声明的返回类型为 `PS_HRESULT`）。按内部记录类型选择要预取的源，不写目的寄存器；普通分量类受 `IsMasked` 门控，标量族按记录选择器选通道，SWIZZLE 按传入通道，点积类按参与分量选择。DP3/DP4 两个查找在本地文本均传 `SrcReg0`，不擅改为另一源，也不据此判定渲染结果。没有 default 拒绝分支；未匹配记录直接返回现有状态，已进入的查找失败通过 `IFC` 返回，无回滚。实际读取副作用由 [GetRegister](checklist-004.md#p-reg-task) 归属。
- **F124:M016** `HRESULT CPixelShaderCompiler::Compile(__out GenerateColorsEffect** ppfn)`（2172–2414；F062:62–64 声明返回 `PS_HRESULT`）。借入翻译输出和记录数，进入会话成功后才登记退出责任。设置四通道常量、坐标及采样状态；预取遍与分派遍都按记录长度推进，中间取回起点。第二遍把采样、重排、点积及标量依赖族分到跨通道处理，其余分到逐通道处理。颜色结果按通道缩放、夹取，按标志合并丢弃掩码；输出尾部按剩余计数安排写入。方法本身不是记录验证器；会话成功产物才写出 `ppfn`，`DBG` 仅在成功路径诊断，有进入责任则统一退出。所有权交给 P-shader 对象；不据此宣称运行时记录边界、像素数前置、ABI 或其他平台行为已验收。

## 仍待逐分支的两个消费者

- **F124:M013** `HRESULT CPixelShaderCompiler::CompileInstruction(__in INT32 i, __in PSTRINST_BASE_PARAMS* pBaseInstr, __inout CInstructionVariables* pInstructionVariables)`（614 起；F062:78–82）。单通道借用输入记录、状态和寄存器；初段可见结束、标记和 quad 边界记录不做处理。不勾分派体。
- **F124:M015** `HRESULT CPixelShaderCompiler::CompileDependentInstruction(__in PSTRINST_BASE_PARAMS* pBaseInstr, __inout CInstructionVariables* pInstructionVariables)`（1428 起；F062:84–87）。持同一共享状态，使用跨通道寄存器和暂存；入口到采样分支已定位，不勾完整分派体。

结转 M014、M016 两个本地 Reviewed；M013、M015 两个已知签名不计 Reviewed。正式 C3 与运行门不变。
