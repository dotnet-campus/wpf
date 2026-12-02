# M03/T/Q97 · TranslateTransform

[物理 F184/F185](../../inventory/m03-resources/files-003.md#L52) · [组任务](../../checklists/m03-resources/checklist-005.md#q97-expansion)。实现至 88、头至 72；均归 `CMilTranslateTransformDuce`。

- [x] B01 F184:M001 `~CMilTranslateTransformDuce()`（25–28）：委派生成解绑。
- [x] B01 F185:M007 `CMilTranslateTransformDuce(CComposition* pComposition)`（30–34）：转基类并置 dirty。
- [x] B01 F185:M008 `CMilTranslateTransformDuce(MilPoint2F* pTransformBy)`（38–44）：显式清 X/Y 动画指针、复制点的两轴并置 dirty。
- [x] B01 F185:M009 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（53–56）：本类型或二维基类识别。
- [x] B02 F184:M002 `static HRESULT Create(MilPoint2F* pTranslateBy, CMilTranslateTransformDuce** ppTranslateTransform)`（35–54，独占）：按点构造、AddRef 后交出一份引用，分配失败返回且不写输出。
- [x] B03 F184:M003 `HRESULT GetMatrixCore(CMILMatrix* pmat)`（64–87，独占）：先同步，失败不写矩阵；成功将 X/Y 分别窄化为浮点并生成 Z 偏移为 0 的平移矩阵。

F185:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例：

- [x] B04 F185:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] B04 F185:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] B04 F185:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B04 F185:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B05 F185:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] B05 F185:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F184：PCH、dxlayer、计量；S02/F185：extern、友元、声明及生成字段。四条外置声明回连 [Q51/F097:M101–M104](q51-transform2d-members.md)，不重审重计；布局归 Q20。12 定义、2 支持片，显式本体完成。候选的创建失败、动画优先级、类型窄化与矩阵消费待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。
