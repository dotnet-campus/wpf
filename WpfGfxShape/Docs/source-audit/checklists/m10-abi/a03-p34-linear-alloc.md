# A03-P34 线性渐变普通分配释放

<a id="a03-p34-evidence"></a>

Owner `M10-S2-A03` · [签名账](checklist-001.md#a03-p34-signatures) · [权威累计](index.md#a03-p34-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p34-next)。实际核读 `core/api/api_brush.h:116–118` 私有调用点及 `shared/util/UtilLib/MemUtils.h:221–225`，无局部条件；共享 `PERFMETER`／`DBG` 路径回链 [P04](a03-p04-ordinary-allocation.md#a03-p04-evidence)，不拆定义。

| A03b:118 独立签名 | 实际合同 |
|---|---|
| `void * __cdecl CMILBrushLinearGradient::operator new(size_t cb)` | `:222`，向 `WPFAlloc(ProcessHeap, Mt(CMILBrushLinearGradient), cb)` 传字节数；返回原始存储或空，不清零。普通 Create 的 OOM 处理只回链 [P15](a03-p15-linear-lifetime.md#a03-p15-evidence)。 |
| `void * __cdecl CMILBrushLinearGradient::operator new[](size_t cb)` | `:223`，同样传总字节数；不构造元素或计算数组额外开销。 |
| `void __cdecl CMILBrushLinearGradient::operator delete(void *pv)` | `:224`，传 `WPFFree(ProcessHeap, pv)`；有效堆下空值早返，不负责析构或报告释放状态。 |
| `void __cdecl CMILBrushLinearGradient::operator delete[](void *pv)` | `:225`，同样归还存储，不遍历元素、不解析数组 cookie。 |

候选限 P04 所读 K3 solid owner／视图及其分配释放边，不证明线性类的字节数合同、数组入口或同堆配对；不推缺实现。实际生产配对、有效诊断配置与 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，日后沿实际调用证明。+0 定位／+4 有限静态 Reviewed，正式门不动。

<a id="a03-p35-scope"></a>

仅登记 [P35](../../reviews/m01-av/index.md#m10-a03-p35-next)：`A03b:118` 余下两个 placement 重载；不重计普通分配和共享宏。
