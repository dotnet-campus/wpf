# M10／A／A03-P32 着色器接口查找与 PreparePass

<a id="a03-p32-evidence"></a>

Owner `M10-S2-A03`。[登记](a03-p31-shader-transform.md#a03-p32-scope) · [定位](a03-remainder-tenth-window.md#a03-remainder-tenth-window) · [签名账](checklist-001.md#a03-p32-shader-interface-pass) · [权威账](index.md#a03-p32-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p32-next)。核读 `core/api/api_brush.cpp`（A03a）下列完整体，配对 `core/api/api_brush.h`（A03b）`:525,536–539`；两定义无局部预处理条件。

- `A03a:1043–1061` `HRESULT CMILBrushShaderEffect::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`：`hr` 初始 `S_OK`，输出槽为空时 `MIL_THR(E_INVALIDARG)` 置失败，不转发也不写槽；非空时把 IID 和输出槽交 `CMILObject::HrFindInterface`，返回其结果，本层没有单独 IID 分支、输出预清或加引用。[P03 HRESULT 宏](a03-p03-com-identity-ref.md#宏分支与支持边界)及 [A01 身份](a01-interface-identity.md#a01-identity-evidence)只回链。
- `A03a:1069–1077` `HRESULT CMILBrushShaderEffect::PreparePass(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::DeviceHPC> *pRealizationSamplingToDevice, __inout CPixelShaderState *pPixelShaderState, __deref_out CPixelShaderCompiler **ppPixelShaderCompiler)`：经 `m_pShaderEffectWeakRef` 向 `PrepareSoftwarePass` 原样转发三参，以 `RRETURN` 返回其 HRESULT；本层不检查弱引用、不增持有、不改矩阵或初始化输出。弱引用构析仅回链 [P30](a03-p30-shader-lifetime.md#a03-p30-evidence)；不把被调层合同推成本层已证。

候选只回链 P03 的 K0 查询转发片与 K3 solid 视图片，两者均不绑定本着色器对象或该 pass 的参数、产物及错误传播；未扩候选或 effect 被调体，不判缺实现、等价或失败。两键有限静态 Reviewed，映射、弱引用生产寿命、有效配置及双架构 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，后续沿实际生产对象及调用边核实。**+0 定位／+2 Reviewed**。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p33-scope"></a>

仅登记 [P33](../../reviews/m01-av/index.md#m10-a03-p33-next)：着色器 `A03b:525` 三个 COM 转发体，以及两个独立 `DBG` 诊断 `A03b:231–239`、`A03a:458–486`；共享宏和直接诊断支持只回链。不启动、不计入本包。
