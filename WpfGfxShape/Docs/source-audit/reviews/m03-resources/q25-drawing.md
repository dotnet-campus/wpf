# M03/V/Q25 · Drawing 类组账

[物理 F047](../../inventory/m03-resources/files-001.md#L58) ↔ [原队列](../../plans/m03-resources/queue-001.md#L35) ↔ [任务](../../checklists/m03-resources/checklist-002.md#q25-expansion)。`core/resources/Drawing.h:1–45` 全读，键前缀 M03。

## `CMilDrawingDuce`（手写；整类已完成静态对账）

- [x] F047:M001 `CMilDrawingDuce(__in_ecount(1) CComposition*)`（30–32，protected）：空体，不读取或存储参数，默认构造基础资源；本体无引用、失败返回、锁或设备动作。
- [x] F047:M002 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（36–39）：只接受 `TYPE_DRAWING`，其他值返回 false，不调用父类，也不变动引用。派生类如 `DrawingGroup.h:53`、`GeometryDrawing.h:44` 另加自身类型后回调此定义。

## 非方法支持与待证

- S01/F047：`resources.h:169` 包含；类在 24 行、工厂友元在 26 行，41 行 `virtual HRESULT Draw(__in_ecount(1) CDrawingContext *pDrawingContext) = 0` 是纯虚声明。原 WpfGfx 类限定名搜索只有派生调用，未找到额外外置本体；`drawingbrush.cpp:183`、`drawingimage.cpp:67`、`node.cpp:1206–1211` 是调用/分派而非本类定义，派生实现及生成解包保持原物理归属。无自由函数、模板、类宏或生成方法待回挂。
- 候选 `GeneratedDrawingResources.cs:106`、`GeneratedBrushResources.cs:109` 的 `IsDrawing` 为枚举范围判断，不能证明相同虚分派/类型合同。实际派生资源绑定以及 null/错类型、遍历和 HRESULT 传播待证；本类没有 `Draw` 身体，不把疑点算缺实现。
- **局部闭环**：2 个独立内联、1 支持片；新增 known/Reviewed 各 2，纯虚声明不计。正式门未勾，四格 NotRun，Stage3GlobalLocked。
