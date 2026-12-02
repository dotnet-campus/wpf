# M05 Q11：矩形裁剪与 span 交接

[组门](checklist-001.md#L56) · [类进度](class-progress.md)。F021=`core/sw/swlib/swclip.cpp`，F022=`core/sw/swclip.h`。仅静态正常兼容性，四格 NotRun，Stage3GlobalLocked。

<a id="q11-closeout"></a>
## B01 · `CRectClipper` 与局部组末

- [x] `void CRectClipper::SetClip(__in_ecount(1) CMILSurfaceRect const &rc)` · F021:28–35 ↔ F022:32 · [B01](#q11-closeout)：断言矩形良序，按值保存，不保留输入引用。
- [x] `void CRectClipper::OutputSpan(INT y, INT xMin, INT xMax)` · F021:37–63 ↔ F022:36 · [B01](#q11-closeout)：正常非空 span 按 Y 左闭右开和 X 严格相交判定；相交时把两端夹到矩形后转发一次，无交集不回调；本体无 HRESULT，不由此推定退化输入行为。
- [x] `void CRectClipper::GetClipBounds(__in_ecount(1) CMILSurfaceRect *prc) const` · F021:65–70 ↔ F022:40 · [B01](#q11-closeout)：按值写出当前裁剪矩形。
- [x] `void CRectClipper::SetOutputSpan(__in_ecount(1) COutputSpan *pSpan)` · F021:73–76 ↔ F022:41 · [B01](#q11-closeout)：保存借用下游，不取得所有权；交接时要求其仍有效。

F022:28 分配宏同 [Q03 B02](methods-q03.md#q03-nearest-srgb)，[展开证据](#q11-closeout)：

- [x] `__allocator inline __bcount(cb) void * __cdecl CRectClipper::operator new(size_t cb)` · 展开 222：本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CRectClipper::operator new[](size_t cb)` · 展开 223：同堆数组分配。
- [x] `inline void __cdecl CRectClipper::operator delete(void *pv)` · 展开 224：同堆释放。
- [x] `inline void __cdecl CRectClipper::operator delete[](void *pv)` · 展开 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CRectClipper::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226：返回给定地址。
- [x] `inline void __cdecl CRectClipper::operator delete(void *pv, void *)` · 展开 227：对应 placement 释放重载。

**Q11-NE01（owner M05/Q11）**：候选 C3 `Direct3D9SoftwareRenderTargetSurface.cs:321–347` 校验传入 span 已在目标/锁定区域内，不在此夹取。须查上游裁剪后提交链；同一正常 span 横跨左右边、恰贴边、全裁和 Y 上下端时比较实际写入区间，不把入口校验冒充裁剪映射。无本地锁、设备操作或方法内预处理。

支持：F021:22–24 走 PCH/计量，`sw.vcxproj:68` 列源，`precomp.hpp:64` → `sw.h:60` → F022；计量条件回链 Q01 B06。F022 的矩形值与下游指针是类状态，不新增布局类型；共享宏定义和继承方法不重计。局部对账 **1 类、10 个定义（F021 四、F022 六）、2 个支持片**；实际候选绑定与正式验收待证，不阻塞 Q12。
