# M02-S2-Q15 / B09：矩阵及三维值资源

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b09)。唯一 owner M02/E/Q15；独立方法增量 0。F027:465–579 共享 B08 的定长合同：仅 DEBUG 检查精确包长，命令 Handle 类型查找失败返回 malformed，按原结构调用 `ProcessUpdate`，IFC 传播失败；不拆负载或在分派层持有额外引用。

| F027 | 原版查找 / 处理器 | 候选定长模板 / 类型 |
| --- | --- | --- |
| 465–492 MatrixResource | `TYPE_MATRIXRESOURCE` / `CMilSlaveMatrix::ProcessUpdate` | `MilMatrixResourceCommand` / MatrixResource |
| 494–521 Point3DResource | `TYPE_POINT3DRESOURCE` / `CMilSlavePoint3D::ProcessUpdate` | `MilPoint3DResourceCommand` / Point3DResource |
| 523–550 Vector3DResource | `TYPE_VECTOR3DRESOURCE` / `CMilSlaveVector3D::ProcessUpdate` | `MilVector3DResourceCommand` / Vector3DResource |
| 552–579 QuaternionResource | `TYPE_QUATERNIONRESOURCE` / `CMilSlaveQuaternion::ProcessUpdate` | `MilQuaternionResourceCommand` / QuaternionResource |

候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:443–446,507–521,859–865` 在委托绑定后检查各自长度，交 handle 和偏移 8 后字段，当前通道表缺失返回 HandleLookupFailed；`GeneratedValueResources.cs:205–208` 保持四个不同类型键。未从分派推断矩阵/坐标布局、四元数语义或字段更新失败行为。待证：生产绑定、各布局、实际 DEBUG 与 ABI。MediaPlayer 从 581 起另批，不按值模板处理。正式门未勾、四格 NotRun、Stage3GlobalLocked。
