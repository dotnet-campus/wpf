# M03/S/Q51 · 点光与聚光生成成员

[归属与后继](q51-generated-member-map.md)。核 F097:1273–1826，原类型归 Q69/F133、Q90/F171。共用[更新/撤销合同](q51-rotation-members.md)：撤旧后才写新值和查句柄；空句柄置空、非零未命中报 MALFORMEDPACKET；失败再撤并通知，非事务回滚。

- [x] F097:M033 `HRESULT CMilPointLightDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_POINTLIGHT* pCmd)`（1273–1447）：依次解析变换（Transform3D），写 color（Color）、position（Point3D）、range、constant/linear/quadratic attenuation（四个 Double）及可空动画；不校验数值、早错不写未到字段。
- [x] F097:M034 `HRESULT CMilPointLightDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（1449–1464）：依上述七槽登记，首错停，入口负责清理。
- [x] F097:M035 `void CMilPointLightDuce::UnRegisterNotifiers()`（1466–1475）：同序撤七槽。
- [x] F097:M036 `HRESULT CMilPointLightDuce::SynchronizeAnimatedFields()`（1478–1509）：只读非空六动画，顺序同更新，变换不读；前项赋值在后项失败后保留。
- [x] F097:M037 `HRESULT CMilSpotLightDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_SPOTLIGHT* pCmd)`（1511–1745）：本体独立处理点光同形七槽，再按 direction（Vector3D）、outer、inner（Double）顺序写值和解析。不委派点光更新，不规范化方向或校验内外角关系。
- [x] F097:M038 `HRESULT CMilSpotLightDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（1747–1765）：十槽依上序，外角先内角，首错停止。
- [x] F097:M039 `void CMilSpotLightDuce::UnRegisterNotifiers()`（1767–1779）：按同序撤十槽，不调用点光解绑。
- [x] F097:M040 `HRESULT CMilSpotLightDuce::SynchronizeAnimatedFields()`（1782–1825）：九路非空动画按上述顺序覆写，方向/外角/内角各自可空；首错返回，早期写入不回滚。

候选 `Generated3DResources.cs:263–264` 采用固定载荷及依赖描述；共同入口 229–233 在准备状态、提交前先解析所有依赖，与原生先解绑且可部分写入不同。实际失败通知/引用余额及光照消费者待证。两类手写本体未审，均部分；8 定义、0 支持片。四格 NotRun，Stage3GlobalLocked。
