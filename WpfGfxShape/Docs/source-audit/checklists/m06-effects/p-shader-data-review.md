# M06 P-shader：纹理变量、坐标求值与常量装载整责

<a id="p-shader-data"></a>

[原组](checklist-004.md#p-shader-task) · [对象职责与签名定位](p-shader-lifetime-review.md#p-shader-lifetime) · [P-trans 结果接口](p-trans-review.md#p-trans-review) · [P-reg](checklist-004.md#p-reg-task)。三个定义均在 F124，F062 声明只配对，不重计；没有定义级条件分支。仅核静态图形数据、所有权、输入与输出，不据此推断布局或机器代码形态。

- **F124:M008** `HRESULT CPixelShaderCompiler::LoadTextureVariables(__in P_u8* pPixelShaderState)`（234–266；F062:65 声明返回 `PS_HRESULT`）：先释放旧数组并清指针；活跃级数为零则保空，非零则按级数分配。二维项从借入状态绑定宽、高、双线性标志和纹理源；未知类型跳过，其余类型走 `E_FAIL`。没有成功后才替换旧数组的保证；新数组仍由对象持有，函数不释放输入状态或纹理源。
- **F124:M009** `HRESULT CPixelShaderCompiler::ComputeEval(__in const P_u8* pPixelShaderState, __in const C_u32* puX, __in const C_u32* puY, __out C_f32x4* pEvalRight, __out C_f32x4* pEvalDeltaRight, __out C_f32x4* pEvalDown, __out C_f32x4* pEvalDeltaDown)`（276–312；F062:68–76 声明返回 `PS_HRESULT`）：横向四通道对应 X 加 0、1、2、3，共用 Y；分别利用 U/V 的基准偏移与 X/Y 增量写出值，横向步幅输出再乘 4。四个输出由调用者拥有；无局部失败分支，不推断浮点舍入或目标平台行为。
- **F124:M010** `HRESULT CPixelShaderCompiler::LoadShaderConstants(__in INT32 nChannel, __inout CPixelShaderRegisters* pShaderRegisters)`（322–336；F062:66 声明 `PS_HRESULT`／`int`）：遍历译码对象的浮点常量定义并按值交给指定通道的寄存器对象。未读整型或布尔常量；不转移常量表，不使用 `SetConstant` 返回值，本函数状态保持 `S_OK`。不由此证明所有寄存器写入成功。

**生产/消费边。** F124:2197–2203 设置四个通道各自的索引并调用 M010；2220–2248 从同一状态对象组织 M009 四输出并随后调用 M008。译码计数、采样声明和浮点常量借用已在 P-trans 定义，本页不重计。F062 的数组所有权及释放回 [对象职责](p-shader-lifetime-review.md#p-shader-lifetime)；未读取后续指令消费作为这些函数的验收证据。

**本地差集。** 3/3 本地定义合同可审；P-shader 累计 10/17（F062 1、F124 9）。仍有 F124:M001、M011–M016 七处未结转。实际状态布局/目标绑定、失败传播、采样与常量的候选直接对照仍留 C3；不改变正式门、四格 NotRun 或 Stage3GlobalLocked。
