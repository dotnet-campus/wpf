# A03-P37 径向渐变与位图 placement

<a id="a03-p37-evidence"></a>

Owner `M10-S2-A03` · [签名账](checklist-001.md#a03-p37-signatures) · [累计](index.md#a03-p37-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p37-next)。以已核 `A03b:171–173,271–275` 私有调用点与 `MemUtils.h:226–227` 配对；四体无局部条件，不把支持分支另计。

- `A03b:173` `void * __cdecl CMILBrushRadialGradient::operator new(size_t cb, void *pv)`：`:226` 返回来址，`cb;` 不执行，不分配检查或构造。
- `A03b:173` `void __cdecl CMILBrushRadialGradient::operator delete(void *pv, void *)`：`:227` 只将首指针交 `WPFFree(ProcessHeap, pv)`，忽略第二地址，不是空操作。
- `A03b:275` `void * __cdecl CMILBrushBitmap::operator new(size_t cb, void *pv)`：`:226` 同样返回来址，不读取有效容量或对齐，不初始化位图成员。
- `A03b:275` `void __cdecl CMILBrushBitmap::operator delete(void *pv, void *)`：`:227` 同样只把首址交本进程堆释放；不析构或释放位图源引用。

二类均不能由宏体推定编译器实际选择的失败释放路径；首址须满足实际堆合同。限 [P05](a03-p05-placement.md#a03-p05-evidence) 的 K3 owner／借用边及 [P06](a03-p06-bitmap-lifetime.md) 的位图创建线索，不显示两类 placement 消费及其失败配对；不判缺实现。存储来源、实际表达式／配置与 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。+0 定位／+4 有限静态 Reviewed；正式门不动。

<a id="a03-p38-scope"></a>

仅登记 [P38](../../reviews/m01-av/index.md#m10-a03-p38-next)：`A03b:275` 位图普通分配释放四键；不含 placement。
