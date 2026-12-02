# M03/S/Q51 · 漫反射、高光、发光材质

[归属及后继](q51-generated-member-map.md)。核 F097:2253–2473。三类共用：[撤旧、可空 Brush 类型检查、注册、失败再撤、各出口通知](q51-rotation-members.md)；非零错误报 MALFORMEDPACKET，基值不回滚。没有动画同步定义。

- [x] F097:M051 `HRESULT CMilDiffuseMaterialDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_DIFFUSEMATERIAL* pCmd)`（2253–2309）：依次写 color、ambientColor，再处理 `hbrush`；句柄失败时两个颜色已写。
- [x] F097:M052 `HRESULT CMilDiffuseMaterialDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（2311–2320）：只注册 `m_pBrush`，传错误。
- [x] F097:M053 `void CMilDiffuseMaterialDuce::UnRegisterNotifiers()`（2322–2325）：只撤 `m_pBrush`。F042 声明及显式本体见 [Q22](q22-diffuse-material.md)。
- [x] F097:M054 `HRESULT CMilSpecularMaterialDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_SPECULARMATERIAL* pCmd)`（2327–2383）：写 color，再验证 brush，随后才写 specularPower；非法 brush 时 power 没有写入，注册失败则 power 已写。未钳 power。
- [x] F097:M055 `HRESULT CMilSpecularMaterialDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（2385–2394）：只注册 `m_pBrush`，传错误。
- [x] F097:M056 `void CMilSpecularMaterialDuce::UnRegisterNotifiers()`（2396–2399）：只撤 `m_pBrush`，F168/F169 手写留 Q89。
- [x] F097:M057 `HRESULT CMilEmissiveMaterialDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_EMISSIVEMATERIAL* pCmd)`（2401–2456）：只写 color，随后处理 brush，无 ambientColor 或 power，非法 brush 时新颜色仍已写。
- [x] F097:M058 `HRESULT CMilEmissiveMaterialDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`（2458–2467）：只注册 `m_pBrush`，传错误。
- [x] F097:M059 `void CMilEmissiveMaterialDuce::UnRegisterNotifiers()`（2469–2472）：只撤 `m_pBrush`；F061 声明及显式本体见 [Q32](q32-emissive-material.md)。

候选 `Generated3DResources.cs:266–268` 的载荷分别为 36/28/20 字节，brush 位于 32/24/16；共同入口 229–233 在准备和提交前先解析依赖，不等同原生先拆并部分写入。实际材质消费、通知余额、失败后颜色/高光状态待证。9 定义、0 支持片；Q22/Q32 转显式本体完成，Q89 保持部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
