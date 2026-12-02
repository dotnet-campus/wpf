# M03/S/Q99 · ValueResource

[物理 F188/F189](../../inventory/m03-resources/files-003.md#L56) · [组任务](../../checklists/m03-resources/checklist-005.md#q99-expansion)。实现至 33、头至 145；只计一份 `TMilSlaveValue<TValue, TCommand, ResType>` 模板本体。

- [x] B01 F189:M007 `TMilSlaveValue(CComposition*)`（98–108）：不使用 composition，显式用 Zero 初始化值。
- [x] B01 F189:M008 `~TMilSlaveValue()`（36）：显式虚析构空本体。
- [x] B01 F189:M009 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（40–43）：仅匹配模板常量 ResType。
- [x] B01 F189:M010 `static TValue Zero()`（84）：以 `{0}` 初始化并返回值；不把四元数零值解释为单位旋转。
- [x] B02 F189:M011 `HRESULT GetValue(TValue* pValue) const`（49–53）：复制到目标并返回成功。
- [x] B02 F189:M012 `TValue* GetValue()`（55–58）：直接借出可变成员地址，无复制或通知。
- [x] B02 F189:M013 `HRESULT SetValue(TValue* pValue)`（78–82）：赋值并返回成功，不通知。
- [x] B03 F189:M014 `HRESULT ProcessUpdate(CMilSlaveHandleTable* pHandleTable, const TCommand* pCmd)`（115–129，独占）：不读句柄表；编译期检查值大小，按字节复制到字段后发送变更通知，再返回成功。大小检查不等于线格式、接收端布局或入口校验证据。

F189:32 一个 `DECLARE_METERHEAP_ALLOC` 调用，复用 `MemUtils.h:221–227`，区别于 CLEAR：

- [x] B04 F189:M001 `void* operator new(size_t cb)`：计量进程堆，未请求清零。
- [x] B04 F189:M002 `void* operator new[](size_t cb)`：同堆数组分配，未请求清零。
- [x] B04 F189:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B04 F189:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B05 F189:M005 `void* operator new(size_t cb, void* pv)`：原样返址，不清区间。
- [x] B05 F189:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放实际调用 WPFFree，不能套用 CLEAR 的空释放。

S01/F188：PCH、计量与 8 条显式实例化（Double、Color、Point、Rect、Size、Matrix、Point3D、Vector3D），不重复生成方法键；S02/F189：pragma、计量 extern、友元、模板声明/字段与 9 条别名。Quaternion 有别名但不在本实现显式实例化列表，不据此判断最终产物是否有本体。Point3D 与 Vector3D 均用 MilPoint3F，但命令及资源类型不同。无 Q51 本体回挂；动画消费者引用不把此模板再计。14 定义、2 支持片，1 个执行模板显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
