# M06 P-shader：采样与条件乘法辅助

<a id="p-shader-helpers"></a>

[原组](checklist-004.md#p-shader-task) · [图形数据生产](p-shader-data-review.md#p-shader-data) · [寄存器接口](checklist-004.md#p-reg-task)。两者为 F124 自由函数，F062 无配对声明，无本地预处理条件。

- **F124:M011** `HRESULT SampleTexture(__in CInstructionVariables* pInstructionVars, __in CTextureVariables* pTextureVars, __in const PSTRRegister* pRegUV, __inout const PSTRRegister* pRegOutput, __in BYTE writeMask, __in bool useBilinear)`（346–581）。从两个通道取得借用的 U/V，按宽高缩放并限制低端；最近邻转换后限制上端，按一个样本拆色；双线性分别限制相邻坐标、取四样本，并按两轴权重混合。两路汇合后按颜色通道转置四个像素，再除以 255。`writeMask` 未在该函数体使用，不推断调用侧选择；寄存器查找失败经 `IFC` 到统一返回，未见对已写输出的回滚。本地契约不保证正尺寸、存储覆盖、浮点舍入和候选像素一致性。
- **F124:M012** `void ConditionalMultiply(__inout C_f32x4** ppRegSource, __in INT32 fMultiply, __inout C_f32x4* pTempRegister, __in const C_f32x4& multiplicand)`（591–606）。条件非零时把乘积写到调用者暂存，并将源指针槽改指该暂存；否则不改二者。借用与有效期不转移；不是对底层算子或目标代码的验收。

本次结转 2 个本地定义，累计 13/17。F124:M013–M016 仍未结转；C3、正式门及运行状态不变。
