# M10／A／A03-P33 着色器 COM 转发与两项 DBG 诊断

<a id="a03-p33-evidence"></a>

Owner `M10-S2-A03` · [签名账](checklist-001.md#a03-p33-signatures) · [权威账](index.md#a03-p33-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p33-next)。`A03b:525` 为着色器类公有调用点，按[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window)及 [P28 同宏链](a03-p28-bitmap-com-forwarders.md#a03-p28-evidence)核对展开，无局部条件：

- `CMILBrushShaderEffect::STDMETHOD_(ULONG, AddRef)(void)`：直接返回 `InternalAddRef()`；本层不另改计数。
- `CMILBrushShaderEffect::STDMETHOD_(ULONG, Release)(void)`：直接返回 `InternalRelease()`；本层无销毁判断。
- `CMILBrushShaderEffect::STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：原样传给 `InternalQueryInterface` 并返回结果；本层不写输出或加引用。宏内 `HrFindInterface` 声明及 [P32](a03-p32-shader-interface-pass.md#a03-p32-evidence) 不重计。

两项仅 `#if DBG` 有显式体，非 DBG 不造键：

- `A03b:231–239` `void BitmapToXSpaceTransform::DbgSetXSpace(CoordinateSpaceId::Enum eCoordSpace)`：先断言 Device 或 BaseSampling；若继续执行，BaseSampling 记为 `XSpaceIsWorldSpace`，其余记为 `XSpaceIsSampleSpace`；只写诊断标签，不变换矩阵。
- `A03a:458–486` `void CMILBrushBitmap::DBGAssertWorldToSampleSpaceHasNotChanged(__in_ecount_opt(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> *pmatWorldToSampleSpace) const`：采样空间且矩阵非空时断言与缓存按缓存对象大小逐字节相等，空时断言缓存为单位矩阵；非采样空间只断言为世界空间，不读未初始化的缓存。无写入或 HRESULT；调用前提只回链 [P09](a03-p09-bitmap-transform.md#a03-p09-evidence)。

限 P32 的 K0/K3 接线边界及 P09 的位图候选，不能绑定本类三个槽或原 `DBG` 合同；不新增候选搜索，不判缺实现。构建选择、诊断启用及对象 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，后续沿配置和实际生产槽核实。**+0 定位／+5 有限静态 Reviewed**；正式门不动。

<a id="a03-p34-scope"></a>

仅登记 [P34](../../reviews/m01-av/index.md#m10-a03-p34-next)：`A03b:118` 线性渐变四个普通标量／数组分配释放体；共享宏仅作支持，placement 排除。
