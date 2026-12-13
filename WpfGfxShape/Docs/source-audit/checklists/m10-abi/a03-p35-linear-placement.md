# A03-P35 线性渐变 placement

<a id="a03-p35-evidence"></a>

Owner `M10-S2-A03` · [签名账](checklist-001.md#a03-p35-signatures) · [权威累计](index.md#a03-p35-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p35-next)。只用已核 `A03b:116–118` 私有调用点与 `MemUtils.h:226–227`；两定义无局部条件。

- `A03b:118` `void * __cdecl CMILBrushLinearGradient::operator new(size_t cb, void *pv)`：`:226` 原样返回 `pv`，`return` 后的 `cb;` 不执行；不分配、不检查空值、容量或对齐，不在运算符内构造。
- `A03b:118` `void __cdecl CMILBrushLinearGradient::operator delete(void *pv, void *)`：`:227` 忽略第二地址，向 `WPFFree(ProcessHeap, pv)` 转发首址；不是空操作，是否选为失败回滚取决于实际表达式与编译合同。不能把任意借用地址视为此堆分配块。

限 [P05](a03-p05-placement.md#a03-p05-evidence) 既核的 K3 owner／借用片，不显示线性类 placement 的存储来源或失败边；不判缺实现。有效配置、大小／对齐、实际释放配对与 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。+0 定位／+2 有限静态 Reviewed；正式门不动。

<a id="a03-p36-scope"></a>

仅登记 [P36](../../reviews/m01-av/index.md#m10-a03-p36-next)：`A03b:173` 径向渐变四个普通分配释放体，排除 placement 和支持定义。
