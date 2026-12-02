# M03/V/Q102 · Viewport3DVisual

[物理 F194/F195](../../inventory/m03-resources/files-003.md#L62) · [组任务](../../checklists/m03-resources/checklist-005.md#q102-expansion)。实现至 239、头至 111；全部归 `CMilViewport3DVisual`。下列 `Table` 表示 `const CMilSlaveHandleTable*`，各命令为 const 指针。

- [x] B01 F194:M001 `~CMilViewport3DVisual()`（32–41）：撤相机通知，有子项则断开父指针再 Release。
- [x] B01 F195:M007 `CMilViewport3DVisual(CComposition* pComposition)`（46）：仅转发基类构造，成员初始清零不来自本体。
- [x] B01 F195:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（52–55）：本类型或二维视觉基类判断。
- [x] B02 F194:M002 `HRESULT ProcessRemoveAllChildren(Table, const MILCMD_VISUAL_REMOVEALLCHILDREN*)`（49–57）：拒绝二维子项命令，不改状态。
- [x] B02 F194:M003 `HRESULT ProcessRemoveChild(Table, const MILCMD_VISUAL_REMOVECHILD*)`（59–67）：同样 E_UNEXPECTED；诊断文字沿用 REMOVEALLCHILDREN。
- [x] B02 F194:M004 `HRESULT ProcessInsertChildAt(Table, const MILCMD_VISUAL_INSERTCHILDAT*)`（69–77）：同样拒绝，不插入子项。
- [x] B03 F194:M005 `HRESULT ProcessSetCamera(Table, const MILCMD_VIEWPORT3DVISUAL_SETCAMERA*)`（79–117，独占）：空句柄清相机，非空须解析为相机；错误句柄返回 malformed。仅变更时先登记新通知，成功再撤旧及替换并传播边界/渲染 dirty；登记失败不替换旧相机。
- [x] B04 F194:M006 `HRESULT ProcessSetViewport(Table, const MILCMD_VIEWPORT3DVISUAL_SETVIEWPORT*)`（119–137）：四个分量按不等比较，变化才拷贝并传播两类 dirty；不在此方法校验尺寸。
- [x] B05 F194:M007 `HRESULT ProcessSet3DChild(Table, const MILCMD_VIEWPORT3DVISUAL_SET3DCHILD*)`（139–172，独占）：查找并验证新子项在前；验证成功后才断旧父链、释放旧引用，持有新引用并设置父指针，分别传播二维边界和三维渲染标志。非空断言不是独立运行时校验，具体拒绝条件由 Q104 契约决定。
- [x] B06 F194:M008 `HRESULT GetContentBounds(CContentBounder* pContentBounder, CMilRectF* prcBounds)`（182–203，独占）：先清输出，委派更新成员界限，仅成功才拷出；不承诺失败时成员未变。
- [x] B07 F194:M009 `HRESULT RenderContent(CDrawingContext* pDrawingContext)`（213–237，独占）：先画二维，成功后才用子项、相机、视口及本地空间界限调用 Render3D；传播失败，不回滚已绘二维。

F195:44 的 CLEAR 单实例沿 [Q40](q40-glyph-run-geometry-sink.md)：

- [x] B08 F195:M001 `void* operator new(size_t cb)`：计量进程堆、单体清零。
- [x] B08 F195:M002 `void* operator new[](size_t cb)`：同堆数组清零。
- [x] B08 F195:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B08 F195:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B09 F195:M005 `void* operator new(size_t cb, void* pv)`：清区间返原址。
- [x] B09 F195:M006 `void operator delete(void* pv, void*)`：匹配定位失败，不接管内存。

S01/F194：PCH、计量和命令/渲染依赖边界；S02/F195：pragma、extern、友元、声明和状态字段。17 定义、2 支持片；无 Q51 回挂，基类、Q104 和绘图上下文不重计。显式本体完成；候选的相机登记失败、父子验证、边界空间与绘制顺序待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。
