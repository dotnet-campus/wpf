# M03/S/Q51 · 二维变换生成成员

[归属及后继](q51-generated-member-map.md)。核 F097:4108–4757。`Table` 表示 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`，命令为带 `__in_ecount(1)` 的 const 指针。共享合同：撤旧，逐写对应基值后取可空动画，非法非零报 MALFORMEDPACKET，失败再撤，成功失败皆通知；同步只读非空项，首错停止，不回滚已写字段。各键由标题限定类型。

## Q97 · CMilTranslateTransformDuce（F184/F185）
- [x] F097:M101 `HRESULT ProcessUpdate(Table, const MILCMD_TRANSLATETRANSFORM* pCmd)`（4108 起）：X→Y，均 Double，非法 X 时不写 Y。
- [x] F097:M102 `HRESULT RegisterNotifiers(Table)`（4184 起）：X→Y，首错停止。
- [x] F097:M103 `void UnRegisterNotifiers()`（4196 起）：X→Y。
- [x] F097:M104 `HRESULT SynchronizeAnimatedFields()`（4203 起）：读非空 X→Y，不计算矩阵。

## Q84 · CMilScaleTransformDuce（F158/F159）
- [x] F097:M105 `HRESULT ProcessUpdate(Table, const MILCMD_SCALETRANSFORM* pCmd)`（4220 起）：ScaleX/Y→CenterX/Y，均 Double，无本地数值约束。
- [x] F097:M106 `HRESULT RegisterNotifiers(Table)`（4336 起）：ScaleX/Y→CenterX/Y，首错停止。
- [x] F097:M107 `void UnRegisterNotifiers()`（4350 起）：同序撤四槽。
- [x] F097:M108 `HRESULT SynchronizeAnimatedFields()`（4359 起）：同序同步四槽，不计算围绕中心的矩阵。

## Q87 · CMilSkewTransformDuce（F164/F165）
- [x] F097:M109 `HRESULT ProcessUpdate(Table, const MILCMD_SKEWTRANSFORM* pCmd)`（4384 起）：AngleX/Y→CenterX/Y，均 Double；不算正切或规范化角度。
- [x] F097:M110 `HRESULT RegisterNotifiers(Table)`（4500 起）：AngleX/Y→CenterX/Y，首错停止。
- [x] F097:M111 `void UnRegisterNotifiers()`（4514 起）：同序撤四槽。
- [x] F097:M112 `HRESULT SynchronizeAnimatedFields()`（4523 起）：同序同步四槽，错误保留前项。

## Q81 · CMilRotateTransformDuce（F152/F153）
- [x] F097:M113 `HRESULT ProcessUpdate(Table, const MILCMD_ROTATETRANSFORM* pCmd)`（4548 起）：Angle→CenterX/Y，均 Double；与三维版本不同，无 Rotation3D 依赖。
- [x] F097:M114 `HRESULT RegisterNotifiers(Table)`（4644 起）：Angle→CenterX/Y，首错停止。
- [x] F097:M115 `void UnRegisterNotifiers()`（4657 起）：同序撤三槽。
- [x] F097:M116 `HRESULT SynchronizeAnimatedFields()`（4665 起）：同序同步三槽，不归一化角或组成矩阵。

## Q54 · CMilMatrixTransformDuce（F102/F103）
- [x] F097:M117 `HRESULT ProcessUpdate(Table, const MILCMD_MATRIXTRANSFORM* pCmd)`（4686 起）：先复制 Matrix，再查可空 MatrixResource；错误不卡回已写矩阵。不同于 MatrixTransform3D 的空依赖。
- [x] F097:M118 `HRESULT RegisterNotifiers(Table)`（4742 起）：只登记 Matrix 动画，传错。
- [x] F097:M119 `void UnRegisterNotifiers()`（4753–4756）：只撤 Matrix 动画；本段无生成同步方法。

候选沿 `GeneratedImageTransform`/几何消费者另核实际更新路由、失败旧状态、中心补偿和矩阵采样，不由原生同形认定等价。19 个定义、0 支持片；五类手写留原组，均部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
