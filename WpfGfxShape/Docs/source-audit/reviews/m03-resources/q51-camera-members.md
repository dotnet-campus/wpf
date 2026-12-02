# M03/S/Q51 · 相机生成成员

[归属与后继](q51-generated-member-map.md) · [组任务](../../checklists/m03-resources/checklist-003.md#q51-expansion)。核 F097:383–931；共用[旋转片](q51-rotation-members.md)的先撤旧、按类型查可空句柄、失败再撤且仍通知合同。以下只计 F097 本体；相机手写实现与基类另归原组。

## Q67 · PerspectiveCamera（F129:44–50 及同步声明）

- [x] F097:M011 `HRESULT CMilPerspectiveCameraDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_PERSPECTIVECAMERA* pCmd)`（383–557）：先查 Transform3D，再依次写 near/far（Double）、position（Point3D）、look/up（Vector3D）及 fieldOfView（Double）基值和可空动画。任一非零无匹配即 MALFORMEDPACKET、未到字段不会写入；失败解绑不恢复旧基值，无 FOV 或裁剪面数值判定。
- [x] F097:M012 `HRESULT CMilPerspectiveCameraDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（559–574）：依上述顺序登记七槽，首错停止；形参表不再读取。
- [x] F097:M013 `void CMilPerspectiveCameraDuce::UnRegisterNotifiers()`（576–585）：同序撤七槽，包括变换。
- [x] F097:M014 `HRESULT CMilPerspectiveCameraDuce::SynchronizeAnimatedFields()`（588–619）：依次同步六个非空动画至同名字段，排除变换；途中失败不撤销先前赋值。

## Q63 · OrthographicCamera（F121:44–50,76）

- [x] F097:M015 `HRESULT CMilOrthographicCameraDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_ORTHOGRAPHICCAMERA* pCmd)`（621–795）：查 Transform3D 后写 near/far/position/look/up，与透视类型及顺序相同；最后是 width/Double 动画而非 FOV。非法句柄走共同清理；本体不钳 width，不验证投影结果。
- [x] F097:M016 `HRESULT CMilOrthographicCameraDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（797–812）：变换→near→far→position→look→up→width，IFC 首错停止。
- [x] F097:M017 `void CMilOrthographicCameraDuce::UnRegisterNotifiers()`（814–823）：同序撤七槽，最后为 width。
- [x] F097:M018 `HRESULT CMilOrthographicCameraDuce::SynchronizeAnimatedFields()`（826–857）：按上述动画序同步六个字段，最后读 width；变换不参与。非空才写，首错返回、无回滚。

## Q55 · MatrixCamera（F105 的更新/通知声明）

- [x] F097:M019 `HRESULT CMilMatrixCameraDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_MATRIXCAMERA* pCmd)`（859–915）：只查可空 Transform3D，非法非零在两矩阵写入前退出；成功按值复制 view、projection，再注册变换，注册失败仍保留新矩阵且通知。不求逆或修改裁剪参数。
- [x] F097:M020 `HRESULT CMilMatrixCameraDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（917–926）：只登记变换并转发失败。
- [x] F097:M021 `void CMilMatrixCameraDuce::UnRegisterNotifiers()`（928–931）：只撤变换；F105 的 `SynchronizeAnimations` 为手写空操作，不是 F097 动画定义。

候选沿 [M02/Q15](../m02-composition/q15-dispatch-volume-2.md) 相机路由与 `Generated3DResources.cs:260` 矩阵相机入口；待核目标对无变换、拒绝资源、通知余额、部分字段以及投影消费者。三类生成段各自完成，原组显式手写本体未审，类均部分。新增 11 定义、0 支持片；正式门未勾，四格 NotRun，Stage3GlobalLocked。
