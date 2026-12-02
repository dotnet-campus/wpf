# M03/S/Q51 · 像素着色器、隐式输入与两种效果

[归属及后继](q51-generated-member-map.md)。F097:3120–3562。`Table` 代指 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`；命令为带 `__in_ecount(1)` 的 const 指针。共享合同为先撤旧、失败再撤、均发送变更通知，不恢复原字段。

- [x] F097:M079 `HRESULT CMilPixelShaderDuce::ProcessUpdate(Table, const MILCMD_PIXELSHADER* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（3120–3189）：先写 render mode、compile flag，再按非零 bytecode 大小校验剩余载荷和 INT 整倍数、分配复制并推进；允许零块，本体不要求尾长归零、不校验枚举或编译 shader。失败释放字节块但不复原标量。
- [x] F097:M080 `HRESULT CMilPixelShaderDuce::RegisterNotifiers(Table)`（3191–3198）：固定 S_OK，无订阅。
- [x] F097:M081 `void CMilPixelShaderDuce::UnRegisterNotifiers()`（3200–3210）：释放自有字节块、清空指针和大小，不在此清实际 shader 缓存。手写 F130/F131 留 Q68。
- [x] F097:M082 `HRESULT CMilImplicitInputBrushDuce::ProcessUpdate(Table, const MILCMD_IMPLICITINPUTBRUSH* pCmd)`（3212–3306）：先写 opacity、按 Double 取可空动画，再取绝对与相对 Transform；非零无匹配报 MALFORMEDPACKET。与 Q47 的固定色回落、实际 effect 输入分开。
- [x] F097:M083 `HRESULT CMilImplicitInputBrushDuce::RegisterNotifiers(Table)`（3308–3319）：先绝对/相对变换，再 opacity 动画，与解析次序不同，首错停止。
- [x] F097:M084 `void CMilImplicitInputBrushDuce::UnRegisterNotifiers()`（3321–3326）：同登记次序撤三槽；与 [Q47 手写](q47-implicit-input-brush.md)回接。
- [x] F097:M085 `HRESULT CMilBlurEffectDuce::ProcessUpdate(Table, const MILCMD_BLUREFFECT* pCmd)`（3328–3384）：先写 radius 并查可空 Double，再写 kernel、bias；动画拒绝时后两字段不写。无本地 enum/半径范围校验。
- [x] F097:M086 `HRESULT CMilBlurEffectDuce::RegisterNotifiers(Table)`（3386–3395）：只注册 radius 动画，传错。
- [x] F097:M087 `void CMilBlurEffectDuce::UnRegisterNotifiers()`（3397–3400）：只撤 radius 动画；回接 [Q07 本地物理覆盖](q07-blur-coverage.md#q07-reconciliation)，不重计其方法。
- [x] F097:M088 `HRESULT CMilDropShadowEffectDuce::ProcessUpdate(Table, const MILCMD_DROPSHADOWEFFECT* pCmd)`（3402–3537）：依 depth(Double)、color(Color)、direction/opacity/radius(Double) 顺序逐写并查可空动画，最后写 bias；首个非法非零中断，不在此钳半径/透明度。
- [x] F097:M089 `HRESULT CMilDropShadowEffectDuce::RegisterNotifiers(Table)`（3539–3552）：依上述五动画顺序，首错停。
- [x] F097:M090 `void CMilDropShadowEffectDuce::UnRegisterNotifiers()`（3554–3561）：同序撤五槽；回接 [Q29 手写](q29-drop-shadow-effect.md)。

候选 `GeneratedEffectResources.cs:49–142`：PixelShader 在保存前验 render mode、要求字节码恰耗尽尾部并替换 generation；Blur 验 kernel/bias；ImplicitInputBrush、Blur、DropShadow 均先解依赖再提交状态，不等同原生先拆后部分写。实际生成绑定、通知余额、编译与效果消费者仍待证。12 生成定义、0 支持片；Q07/Q29/Q47 转显式本体完成，Q68 部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
