# A03-P36 径向渐变普通分配释放

<a id="a03-p36-evidence"></a>

Owner `M10-S2-A03` · [签名账](checklist-001.md#a03-p36-signatures) · [累计](index.md#a03-p36-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p36-next)。核读 `A03b:171–173` 私有 `ProcessHeap, Mt(CMILBrushRadialGradient)` 调用点与既核 `MemUtils.h:222–225`。四体无局部条件。

- `void * __cdecl CMILBrushRadialGradient::operator new(size_t cb)`：`:222` 按原 `cb` 调 `WPFAlloc`，不清零；Create 空返回处理只回链 [P21](a03-p21-radial-lifetime.md#a03-p21-evidence)。
- `void * __cdecl CMILBrushRadialGradient::operator new[](size_t cb)`：`:223` 同路返回裸块或空，不乘元素数、不初始化数组。
- `void __cdecl CMILBrushRadialGradient::operator delete(void *pv)`：`:224` 只调用 `WPFFree(ProcessHeap, pv)`，无析构或状态返回。
- `void __cdecl CMILBrushRadialGradient::operator delete[](void *pv)`：`:225` 同堆释放，不遍历元素或解释 cookie；两释放的空指针和诊断支持回链 [P04](a03-p04-ordinary-allocation.md#a03-p04-evidence)。

候选限 P04 的 K3 solid owner／视图，不绑定径向类采用的堆、数组或释放路径；不推缺实现。生产配对、有效诊断配置与 ABI 保留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，沿真实分配与归还边核验。+0 定位／+4 有限静态 Reviewed；正式门不动。

<a id="a03-p37-scope"></a>

仅登记 [P37](../../reviews/m01-av/index.md#m10-a03-p37-next)：`A03b:173,275` 径向渐变及位图各两个 placement 体；不含普通重载。
