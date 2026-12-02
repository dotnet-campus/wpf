# M03/V/Q104 · Visual3D

[物理 F198/F199](../../inventory/m03-resources/files-003.md#L66) · [任务](../../checklists/m03-resources/checklist-005.md#q104-expansion)。实现至 466、头至 140，均属 `CMilVisual3D`。`Table` 为 `const CMilSlaveHandleTable*`。

- [x] B01 F198:M001 `~CMilVisual3D()`（32–38）：先断开并释放子项，再撤内容及变换通知。
- [x] B01 F198:M002 `bool IsParent3D() const`（46–59）：无父也返回真；非三维父应是 viewport，仅断言。
- [x] B01 F198:M003 `CMilVisual* GetParent2D()`（67–73）：断言父为 viewport，借出二维父。
- [x] B01 F198:M004 `CMilVisual3D* GetParent3D()`（81–87）：借出可空三维父。
- [x] B01 F198:M005 `static HRESULT ValidateNode(const CMilVisual3D* pNode)`（98–111）：仅验证非空和类型；不证明父链或无环。
- [x] B02 F198:M006 `static void PropagateFlags(CMilVisual3D* pNode, BOOL fNeedsBoundingBoxUpdate, BOOL fDirtyForRender, BOOL fAdditionalDirtyRegion)`（120–152，独占）：沿 3D 父链上溯，无父则不向上转发，遇 2D viewport 就转发三类标志并标内容变化；不在 3D 节点保存 dirty，也不调用遍历访问计数。
- [x] B03 F198:M007 `BOOL OnChanged(CMilSlaveResource* pSender, NotificationEventArgs::Flags e)`（158–168）：不区分来源，传播边界和渲染 dirty 后返回 FALSE。
- [x] B03 F198:M008 `void SetParent(CMilSlaveResource* pParentNode)`（174–192）：存借用父引用；先断后接及父类型限制是断言。
- [x] B03 F198:M009 `HRESULT InsertChildAt(CMilVisual3D* pNewChild, UINT iPosition)`（198–213）：数组插入成功后才持有子项并连父；失败直接传播。
- [x] B03 F198:M010 `HRESULT RemoveChild(CMilVisual3D* pChild)`（219–236）：找不到返回 E_INVALIDARG；成功断父再释放。
- [x] B03 F198:M011 `VOID RemoveAllChildren()`（242–256）：逐项断父并释放，跳过空槽，最后清表。
- [x] B04 F198:M012 `IGraphNode* GetChildAt(UINT index)`（263–273）：越界空，否则借出对应子项。
- [x] B04 F198:M013 `bool EnterNode()`（297–300）：转调用 EnterResource，false 也须配对 Leave。
- [x] B04 F198:M014 `void LeaveNode()`（302–305）：对访问计数减一。
- [x] B04 F198:M015 `bool CanEnterNode() const`（307–310）：仅查询计数是否为零。
- [x] B05 F198:M016 `HRESULT ProcessSetTransform(Table, const MILCMD_VISUAL3D_SETTRANSFORM*)`（318–355，独占）：空句柄清变换；非空解析失败返回 malformed。变化时先登记新通知，成功才撤旧、替换及传播两个 dirty。
- [x] B06 F198:M017 `HRESULT ProcessSetContent(Table, const MILCMD_VISUAL3D_SETCONTENT*)`（357–395，独占）：同一替换顺序用于 Model3D，拒绝非空无效句柄；同一值不重新登记。
- [x] B07 F198:M018 `HRESULT ProcessRemoveAllChildren(Table, const MILCMD_VISUAL3D_REMOVEALLCHILDREN*)`（397–407）：清子项并无条件传播两类 dirty。
- [x] B08 F198:M019 `HRESULT ProcessRemoveChild(Table, const MILCMD_VISUAL3D_REMOVECHILD*)`（409–437，独占）：类型验证再移除，成功才传播父链两类 dirty；索引集合不含该对象由 RemoveChild 拒绝。
- [x] B09 F198:M020 `HRESULT ProcessInsertChildAt(Table, const MILCMD_VISUAL3D_INSERTCHILDAT*)`（439–463，独占）：验证并插入后，分别从父传播边界更新、从子传播渲染 dirty；失败不进入传播。
- [x] B04 F199:M007 `CMilVisual3D(CComposition* pComposition)`（46）：空构造，不读取参数。
- [x] B04 F199:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（52–55）：只认 TYPE_VISUAL3D。
- [x] B07 F199:M009 `UINT GetChildrenCount() const`（97）：返回数组计数转 UINT。

F199:44 CLEAR 单实例沿 [Q40](q40-glyph-run-geometry-sink.md)：

- [x] B10 F199:M001 `void* operator new(size_t cb)`：计量进程堆单体清零。
- [x] B10 F199:M002 `void* operator new[](size_t cb)`：同堆数组清零。
- [x] B10 F199:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B10 F199:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B11 F199:M005 `void* operator new(size_t cb, void* pv)`：清区间返原址。
- [x] B11 F199:M006 `void operator delete(void* pv, void*)`：匹配定位失败，不接管内存。

S01/F198：PCH、计量及消费者边界；S02/F199：extern、友元、前置、配对声明和字段。20 外置、3 内联、6 宏定义键，合计 29 定义、2 支持片，无 Q51 回挂。整类显式本体与局部物理账闭合。父链无环、命令路由和 dirty/引用消费仍待正式证明；Q102、基类与 M02 不扩审。正式门未勾，四格 NotRun，Stage3GlobalLocked。
