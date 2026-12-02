# M03/S/Q51 · 模型组与两类光源

[归属与后继](q51-generated-member-map.md)。核 F097:933–1271。共用[旋转片](q51-rotation-members.md)的更新清理与通知合同：撤旧、按类型解析、登记、失败再撤且仍 NotifyOnChanged，不回滚旧状态。各类物理键独立。

## Q59 · Model3DGroup（F113 更新/通知声明）

- [x] F097:M022 `HRESULT CMilModel3DGroupDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_MODEL3DGROUP* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（933–1004）：撤旧后查可空 Transform3D；子表交 [M001/M002](q51-resource-array.md) 按 ChildrenSize 读取 TYPE_MODEL3D，禁止空子句柄。解包后本体无额外尾长相等判断；错误沿共同清理，不恢复旧数组。
- [x] F097:M023 `HRESULT CMilModel3DGroupDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（1006–1016）：变换先于数组，首错传出；此入口不自行释放数组。
- [x] F097:M024 `void CMilModel3DGroupDuce::UnRegisterNotifiers()`（1018–1029）：撤变换，有数组才撤各项并释放指针表，置空、计数归零。手写遍历待 Q59，整类部分。

## Q02 · AmbientLight（F004:50–56,63）

- [x] F097:M025 `HRESULT CMilAmbientLightDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_AMBIENTLIGHT* pCmd)`（1031–1105）：先可空 Transform3D，后写 color 并解析可空 ColorResource；非零无匹配返回 MALFORMEDPACKET，变换拒绝发生于写 color 前。不在此转色域或清实现。
- [x] F097:M026 `HRESULT CMilAmbientLightDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（1107–1117）：先变换后颜色，首错停止。
- [x] F097:M027 `void CMilAmbientLightDuce::UnRegisterNotifiers()`（1119–1123）：同序解绑两槽。
- [x] F097:M028 `HRESULT CMilAmbientLightDuce::SynchronizeAnimatedFields()`（1126–1137）：仅非空颜色动画覆写 color，传错，变换不参与。[Q02 手写账](../../checklists/m03-resources/methods-q02.md)已对账。

## Q23 · DirectionalLight（F044:50–56,63）

- [x] F097:M029 `HRESULT CMilDirectionalLightDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_DIRECTIONALLIGHT* pCmd)`（1139–1233）：变换和颜色沿 Ambient 共同次序，另写 direction 并查可空 Vector3D；最后一槽拒绝时基值可能已写。不归一化 direction，不做矩阵变换。
- [x] F097:M030 `HRESULT CMilDirectionalLightDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（1235–1246）：变换、颜色、方向依次登记，首错返回。
- [x] F097:M031 `void CMilDirectionalLightDuce::UnRegisterNotifiers()`（1248–1253）：同序解绑三槽。
- [x] F097:M032 `HRESULT CMilDirectionalLightDuce::SynchronizeAnimatedFields()`（1256–1271）：颜色先于方向，非空才写；颜色失败不读方向、方向失败不恢复颜色。[Q23 手写账](q23-directional-light.md)已对账。

候选复用 Q02/Q23 的 `Generated3DResources.cs:261–262` 及 M02/Q15 模型组路由定位；待核变长尾部、注册中途失败、资源寿命和动画到光照/遍历实际消费者。11 定义、0 支持片；仅原已审手写本体的 Q02/Q23 转完成，正式门未勾，四格 NotRun，Stage3GlobalLocked。
