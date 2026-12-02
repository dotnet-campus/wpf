# M03/S/Q51 · 模型资源、网格与材质组

[映射及续接](q51-generated-member-map.md)。F097:1827–2252；共同合同见[旋转片](q51-rotation-members.md)。以下只计生成物理定义，不复计声明或原类组。

- [x] F097:M041 `HRESULT CMilGeometryModel3DDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_GEOMETRYMODEL3D* pCmd)`（1827–1941）：依次查可空 Transform3D、Geometry3D、正面 Material、背面 Material，非零未中拒绝；没有新标量或数组。更新失败再撤、仍发通知，不恢复旧依赖。
- [x] F097:M042 `HRESULT CMilGeometryModel3DDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（1943–1955）：按上述四槽登记，首错停；调用者统一撤销。
- [x] F097:M043 `void CMilGeometryModel3DDuce::UnRegisterNotifiers()`（1957–1963）：同序撤四槽；与[Q38](q38-geometry-model3d.md) F073 声明/本体闭合。
- [x] F097:M044 `HRESULT CMilMeshGeometry3DDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_MESHGEOMETRY3D* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（1965–2122）：先 ClearRealization、撤旧，按 positions、normals、UV、indices 顺序处理。每个非零块先验剩余长度及 `MilPoint3F`、`MilPoint3F`、`MilPoint2D`、`INT` 整倍数，再分配复制并推进游标；零块跳过。本体不要求余长为零，不检查索引值或跨数组一致性。失败释放已到块、通知，不保留旧网格。
- [x] F097:M045 `HRESULT CMilMeshGeometry3DDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（2124–2134）：空登记，固定 S_OK；没有句柄依赖。
- [x] F097:M046 `void CMilMeshGeometry3DDuce::UnRegisterNotifiers()`（2136–2170）：逐释放四个自有块，指针和字节数清零，覆盖部分分配路径；不在此再清实现。F108/F109 手写留 Q57。
- [x] F097:M047 `HRESULT CMilMaterialGroupDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_MATERIALGROUP* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（2172–2223）：无变换；撤旧后用 [M001/M002](q51-resource-array.md) 消费 ChildrenSize 对应 TYPE_MATERIAL 数组，拒零子句柄，不额外核尾长，随后登记；失败撤销且仍通知。
- [x] F097:M048 `HRESULT CMilMaterialGroupDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（2225–2234）：只登记子项数组，错误透传。
- [x] F097:M049 `void CMilMaterialGroupDuce::UnRegisterNotifiers()`（2236 起）：非空数组撤子项、归堆、指针清空；计数无条件归零。
- [x] F097:M050 `CMilSlaveResource* CMilMaterialGroupDuce::GetResource()`（2248–2251）：借出 this，不 AddRef；F100/F101 手写留 Q53。

候选 `Generated3DResources.cs:265,291–301`：GeometryModel3D 的 geometry 依赖只判 MeshGeometry3D，原生查 Geometry3D 基类；网格候选要求总长相等、UV 步长 8（MilPoint2F），原生据 MilPoint2D 检查，且直接先清已有实现。沿 `Generated3DResources.cs:204` writer 和 M02 路由继续核材质组实际读端、尾长、通知余额及消费，不外推候选失败行为。新增 10 定义、0 支持片；仅 Q38 转显式本体完成，其余两类部分，正式门未勾，四格 NotRun，Stage3GlobalLocked。
