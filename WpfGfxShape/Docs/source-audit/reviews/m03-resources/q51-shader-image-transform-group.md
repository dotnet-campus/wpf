# M03/S/Q51 · ShaderEffect、DrawingImage 与二维变换组

[归属及续接](q51-generated-member-map.md)。核 F097:3563–4107。共同清理见[旋转片](q51-rotation-members.md)：先撤旧，有错再撤，均通知，不恢复旧状态。`Table` 为 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`；命令为带 `__in_ecount(1)` 的 const 指针。

- [x] F097:M091 `HRESULT CMilShaderEffectDuce::GeneratedProcessUpdate(Table, const MILCMD_SHADEREFFECT* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（3563–3865）：撤旧，解析可空 PixelShader（非零无匹配拒绝），写导数寄存器索引及四边 padding，再依次核/分配/复制八段：float 寄存器/值（SHORT/FLOAT）、int（SHORT/INT）、bool（SHORT/BOOL）、sampler 注册/值（INT/INT）。仅各非零段的剩余长度及整倍数检查，非事务；本体不要求耗尽尾部、不校验配对或解析 sampler 句柄。手写包装与实际消费留 Q86/F162–F163，不能把边界认作完整效果更新。
- [x] F097:M092 `HRESULT CMilShaderEffectDuce::RegisterNotifiers(Table)`（3867–3884）：仅登记 PixelShader，传错，不登记 sampler。
- [x] F097:M093 `void CMilShaderEffectDuce::UnRegisterNotifiers()`（3886–3953）：撤 PixelShader，逐个释放八段自有缓冲、清指针和大小；不恢复 padding。候选 `GeneratedEffectResources.cs:150–180` 还验总长、成对比例、寄存器和 sampler 规则；须与手写包装后的完整入口对照，不能直接判行为差异已确认。
- [x] F097:M094 `HRESULT CMilDrawingImageDuce::ProcessUpdate(Table, const MILCMD_DRAWINGIMAGE* pCmd)`（3955–4009）：只替换可空 Drawing 引用，查 TYPE_DRAWING，非零缺失报 MALFORMEDPACKET；不求边界或 Draw。
- [x] F097:M095 `HRESULT CMilDrawingImageDuce::RegisterNotifiers(Table)`（4011–4020）：只登记 Drawing、传错。
- [x] F097:M096 `void CMilDrawingImageDuce::UnRegisterNotifiers()`（4022–4025）：只撤 Drawing。[Q28](q28-drawing-image.md) 手写已核；候选 `GeneratedDrawingImageResource.cs:35–43` 先验长度和句柄、后提交，原生先撤旧，失败余额待证。
- [x] F097:M097 `HRESULT CMilTransformGroupDuce::ProcessUpdate(Table, const MILCMD_TRANSFORMGROUP* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（4027–4078）：同三维组但类型为 TYPE_TRANSFORM；按 ChildrenSize 调 M001/M002，禁止空子句柄，空表可成功，本体不另验尾长。
- [x] F097:M098 `HRESULT CMilTransformGroupDuce::RegisterNotifiers(Table)`（4080–4089）：只登记子表，传播失败。
- [x] F097:M099 `void CMilTransformGroupDuce::UnRegisterNotifiers()`（4091–4101）：有表才撤子项并释放表、清指针，计数归零。
- [x] F097:M100 `CMilSlaveResource* CMilTransformGroupDuce::GetResource()`（4103–4106）：借出 this，不 AddRef；手写留 Q96/F182–F183。候选二维组合实际尾长、失败余额和次序沿 Q96 核对。

10 生成定义、0 支持片。Q28 转显式本体完成；Q86/Q96 部分。四格 NotRun，Stage3GlobalLocked。
