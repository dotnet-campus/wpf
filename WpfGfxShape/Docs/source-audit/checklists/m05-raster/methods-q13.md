# M05 Q13：字形 run 的 alpha 生命周期

[组门](checklist-001.md#L66) · [类进度](class-progress.md)。F025=`core/sw/swlib/swglyphrun.cpp`，F026=`core/sw/swglyphrun.h`。正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q13-closeout"></a>
## B01 · `CSWGlyphRun` 与局部组末

- [x] `CSWGlyphRun::CSWGlyphRun()` · F026:26 · [B01](#q13-closeout)：空体；不能把构造器当成员显式初始化，常规堆分配由清零宏支持。
- [x] `CSWGlyphRun::~CSWGlyphRun()` · F026:28–31 · [B01](#q13-closeout)：调用 DiscardAlphaArray，不自行 free alpha 指针。
- [x] `__xcount(size known only to caller) BYTE* CSWGlyphRun::GetAlphaArray() const` · F026:33 · [B01](#q13-closeout)：返回借用数组指针，不复制、不转移所有权；Q12 读取时依赖有效 run。
- [x] `HRESULT CSWGlyphRun::Validate(__inout_ecount(1) CSWGlyphRunPainter* pPainter)` · F025:50–72 ↔ F026:35–37 · [B01](#q13-closeout)：每次先 PrepareTransforms，失败透传；只有 alpha 无效才清标志并调 MakeAlphaMap、取数组和字节量，再置有效。不宣称每次重绘或由本类取得数组所有权。
- [x] `void CSWGlyphRun::DiscardAlphaArray()` · F025:34–39 ↔ F026:39 · [B01](#q13-closeout)：将 empty 与 alpha valid 置 false；不清缓冲字段，不能据名称推断释放。

F026:24 使用 `DECLARE_METERHEAP_CLEAR`，来源 `shared/util/UtilLib/MemUtils.h:229–235`；按本类调用点归属，[展开证据](#q13-closeout)：

- [x] `__allocator inline __bcount(cb) void * __cdecl CSWGlyphRun::operator new(size_t cb)` · 展开 230：以本类 tag 在 ProcessHeap 清零分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl CSWGlyphRun::operator new[](size_t cb)` · 展开 231：同堆清零数组分配。
- [x] `inline void __cdecl CSWGlyphRun::operator delete(void *pv)` · 展开 232：同堆释放。
- [x] `inline void __cdecl CSWGlyphRun::operator delete[](void *pv)` · 展开 233：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl CSWGlyphRun::operator new(size_t cb, __bcount(cb) void *pv)` · 展开 234：清传入区间后返回该地址，不另分配。
- [x] `inline void __cdecl CSWGlyphRun::operator delete(void *pv, void *)` · 展开 235：对应 placement 释放重载仍走同堆。

候选 `GeneratedGlyphAlpha.cs:111–146` 在 Create 借用字形数据、额外持有 face 并新建 DirectWrite 分析，`:28–41` 保存 alpha 数组及边界后按需消费；不推断相同缓存复用。**Q13-NE01** 对照同一有效 run 的首次与重复使用、变换变化、空轮廓与采样可用范围，并追原基类存储与候选生成入口，不以分配次数代替兼容性判断。无方法内预处理、独立锁或设备操作。

F025:19–22 为 PCH/计量，`sw.vcxproj:74` 列源；`precomp.hpp:64` → `sw.h:51` → F026。F026:19/24 连接 tag 和清零分配；共享宏以及 Q12/M07 的实现不重计。局部 **11 条（F025 2、F026 9）、1 类、2 物理支持片**，无新增布局或自由函数；正式验收待证，不阻塞 Q14。
