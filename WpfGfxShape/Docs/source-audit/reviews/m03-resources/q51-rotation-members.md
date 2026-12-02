# M03/S/Q51 · 旋转生成成员

[物理归属及后继](q51-generated-member-map.md) · [组任务](../../checklists/m03-resources/checklist-003.md#q51-expansion)。F097:185–381 两个类型，键按物理定义顺序续 F097:M002。共同合同：先移除旧通知，再写基值、查带类型句柄并注册；错误再解绑，成功与失败都 NotifyOnChanged，HRESULT 透传，不恢复旧值/订阅。注册先失败即停，解绑委派资源基类；依赖自身寿命和生成绑定待证，不把冷启动或失败出口当作等价验证。

## Q03 · AxisAngleRotation3D

F006:44–50,54 声明回接 [Q03 已审本体](../../checklists/m03-resources/methods-q03.md)。原 WpfGfx 限域限定名仅见已审手写外置及以下四条；本类可转显式本体完成，Q03 正式门不动。

- [x] F097:M003 `HRESULT CMilAxisAngleRotation3DDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_AXISANGLEROTATION3D* pCmd)`（185–259）：分别写 axis、angle；各动画可空，依次查 Vector3D、Double，非零未命中为 MALFORMEDPACKET。失败若发生在查轴时角基值尚未写；若发生在角或注册则轴可能已变；走共同清理。
- [x] F097:M004 `HRESULT CMilAxisAngleRotation3DDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（261–271）：先轴后角，第二路失败时本体不自行撤第一路；更新入口清理。形参表不另读。
- [x] F097:M005 `void CMilAxisAngleRotation3DDuce::UnRegisterNotifiers()`（273–277）：顺次解绑轴和角，两槽各自处理。
- [x] F097:M006 `HRESULT CMilAxisAngleRotation3DDuce::SynchronizeAnimatedFields()`（280–295）：分别从非空动画覆写轴/角；轴失败不读角，角失败不恢复已写轴。沿 Q03 现有候选与矩阵消费核验，不重复登记矩阵本体。

## Q73 · QuaternionRotation3D

F141:44–50,54 声明回接 [原 Q73](../../plans/m03-resources/queue-002.md#L44)。生成四条已审；F140/F141 手写本体未在本批审，类只记部分。

- [x] F097:M007 `HRESULT CMilQuaternionRotation3DDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_QUATERNIONROTATION3D* pCmd)`（297–351）：先写 quaternion，只查一条可空 QuaternionResource 动画。非零未命中为 MALFORMEDPACKET，失败解绑并通知；本体不归一化四元数。
- [x] F097:M008 `HRESULT CMilQuaternionRotation3DDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（353–362）：一条 quaternion 动画，传播注册错误，形参表不另读。
- [x] F097:M009 `void CMilQuaternionRotation3DDuce::UnRegisterNotifiers()`（364–367）：仅解绑一槽。
- [x] F097:M010 `HRESULT CMilQuaternionRotation3DDuce::SynchronizeAnimatedFields()`（370–381）：非空时读现值覆盖 quaternion，空时保持；不在本体求矩阵，GetValue 失败透传。

候选沿 [Q03](q03-axis-angle.md) 的 AxisAngle 入口及 [M02/Q15](../m02-composition/q15-dispatch-volume-2.md) 的 Quaternion 更新路由；待核两类型更新失败状态、通知顺序及动画到矩阵消费者。8 定义、0 支持片；正式门未勾，四格 NotRun，Stage3GlobalLocked。
