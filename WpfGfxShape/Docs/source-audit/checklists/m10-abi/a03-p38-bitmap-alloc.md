# A03-P38 位图普通分配释放

<a id="a03-p38-evidence"></a>

Owner `M10-S2-A03` · [签名账](checklist-001.md#a03-p38-signatures) · [累计](index.md#a03-p38-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p38-next)。核对 `A03b:271–275` 私有调用点 `ProcessHeap, Mt(CMILBrushBitmap)` 与 `MemUtils.h:222–225`；四体无局部条件，诊断堆路径只回链 [P04](a03-p04-ordinary-allocation.md#a03-p04-evidence)。

- `A03b:275` `void * __cdecl CMILBrushBitmap::operator new(size_t cb)`：`:222` 向所选堆分配 `cb` 裸字节并转出地址或空，不清零；[P06](a03-p06-bitmap-lifetime.md) 的 Create 处理只回链。
- `A03b:275` `void * __cdecl CMILBrushBitmap::operator new[](size_t cb)`：`:223` 同样转发原字节数，不计算元素数或初始化数组。
- `A03b:275` `void __cdecl CMILBrushBitmap::operator delete(void *pv)`：`:224` 把地址交 `WPFFree(ProcessHeap, pv)`，本层不析构、释放位图源引用或返回结果。
- `A03b:275` `void __cdecl CMILBrushBitmap::operator delete[](void *pv)`：`:225` 同堆释放，无元素遍历或 cookie 解析；空值边同 P04。

候选限 P06 的 K3 位图创建／引用归属和 P04 的 owner 裸存储对照，不能绑定本类普通运算符入口、失败和数组路径；不推缺实现。待沿实际生产分配与归还边核证配置、兼容性和 ABI，归 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。+0 定位／+4 有限静态 Reviewed；正式门不动。

<a id="a03-p39-scope"></a>

仅登记 [P39](../../reviews/m01-av/index.md#m10-a03-p39-next)：`A03b:521` 着色器全部六个分配宏体中的**五个**（两个普通 new、两个普通 delete、placement new）；placement delete 不是本包目标。
