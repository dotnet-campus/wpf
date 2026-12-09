# M08 H71 普通纹理色源：坐标与采样

<a id="h71-textured-color-source-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h66)续接 [H71／B／C4](../../plans/m08-device/queue-001.md#L71)。[H71a／H71b](../../inventory/m08-device/files-002.md#L66-L67) 是纹理色源基类 `CHwTexturedColorSource`，不是画刷，也不是纹理实现化或池。一个有限包覆盖它自有的普通显式定义：坐标、采样、提交及本地可选遮罩交接；以下逐签名为 `SourceLocated / Reviewed`（仅原生有限静态），以原文件键和定义行定位，不另造正式 methodId。

## H71a · 逐签名证据

- [x] [`CHwTexturedColorSource(CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L27-L41) · h139。沿用 [H65 借用边](methods-h65-solid-color-texture-source.md#普通图形直接边--不计键)：只存设备指针，不加引用；滤波为 unknown、U/V 为零、遮罩关闭，复用状态重置，`DBG` 下 UV 尚未就绪。不创建纹理。
- [x] [`~CHwTexturedColorSource()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L52-L54) · h141。虚析构本层为空，不归还设备或解绑纹理；不代表派生类无清理。
- [x] [`CHwColorSource::TypeFlags GetSourceType() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L64-L69) · h34–35。固定返回 `Texture`，不读取采样状态或实现化状态。
- [x] [`static HRESULT MVFAttrToCoordIndex(MilVertexFormatAttribute, DWORD * const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L78-L114) · h117–120。UV1–4 映射 0–3，UV2–4 也接受与前一累计掩码的差位；其他值返回 `E_NOTIMPL`，不写输出。这是输入分支，不是缺实现认定。
- [x] [`HRESULT SendVertexMapping(CHwVertexBuffer::Builder *, MilVertexFormatAttribute)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L124-L159) · h37–40。断言位置非 `None`；空 builder 标记走硬件变换，不解码、不提交。非空则清该标记，先解码，成功后交设备点到 UV 矩阵和 `DWORD_MAX` 源索引哨兵。首错返回，不回滚先写的标记。
- [x] [`void SetFilterAndWrapModes(MilBitmapInterpolationMode::Enum, D3DTEXTUREADDRESS, D3DTEXTUREADDRESS)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L169-L178) · h143–147。依次选择滤波、保存 U/V；不发设备状态。
- [x] [`void SetFilterMode(MilBitmapInterpolationMode::Enum)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L190-L218) · h149–151。Nearest／TriLinear 取对应静态描述，Anisotropic 取设备缓存支持项；其余断言为 Linear 或 Cubic，并保存线性描述。此处不查询驱动或提交滤波。
- [x] [`void SetWrapModes(D3DTEXTUREADDRESS, D3DTEXTUREADDRESS)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L230-L240) · h122–125。按轴保存地址模式，无绑定或返回错误分支。
- [x] [`HRESULT CalcTextureTransform(const BitmapToXSpaceTransform *, UINT, UINT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L250-L292) · h156–160。宽高须为正；仿射两行分别乘纹理宽高，平移不缩放，再求逆写入 X-space→UV。不可逆返回 `WGXERR_NONINVERTIBLEMATRIX`，跳过句柄清理和 `DBG` 空间标记；不推断失败时矩阵保留旧值。成功仅清 shader 变换句柄，不清硬件变换标志。
- [x] [`HRESULT SendDeviceStates(DWORD, DWORD)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L301-L308) · h71–74。沿用 [H50](methods-h50-linear-color-source.md#h50-linear-color-source-review)／[H65](methods-h65-solid-color-texture-source.md#h65-solid-color-texture-source-review) 的基类发送边：以 stage 为默认坐标索引，转发原 HRESULT。
- [x] [`HRESULT SendDeviceStates(DWORD, DWORD, DWORD)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L310-L399) · h76–80。按 sampler 提交滤波、U、V，仅 U 为 `BORDER` 时发零边色；再按 stage 发指定坐标索引。shader 句柄有效则不提交固定功能变换；否则按硬件标志禁用变换，或将画刷到 UV 的六值写入单位 4×4 对应位置，提交 `D3DTS_TEXTURE0 + stage` 后设 `COUNT2`。首错短路，不回滚已发状态；实际纹理由派生类绑定。
- [x] [`HRESULT SendShaderData(CHwPipelineShader *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L408-L427) · h88–90。复用 [H55 的继承发送证据](methods-h55-radial-color-source.md#h55-radial-color-source-review)：无效句柄直接成功，有效时把画刷到 UV 的 3×2 矩阵交给 `SetMatrix3x2` 并传播首错。本层不分配句柄。
- [x] [`static void ConvertWrapModeToTextureAddressModes(MilBitmapWrapMode::Enum, D3DTEXTUREADDRESS *, D3DTEXTUREADDRESS *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L438-L480) · h127–131。Extend 两轴 clamp，Tile 两轴 wrap，FlipX/Y 仅指定轴 mirror、另一轴 wrap，FlipXY 两轴 mirror，Border 两轴 border。默认走 `RIPW`，代码无默认输出写入，不认定诊断后的运行行为。
- [x] [`HRESULT SetMaskClipWorldSpace(const CParallelogram *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L490-L525) · h109–111。空值只关遮罩；非空从顶点 0、1、3 得到原点和两条边，求逆供单位方形裁剪，输入指针不留存。未检查逆运算的返回值，仍返回 `S_OK`；不推断退化矩阵结果。
- [x] [`HRESULT GetMaskColorSource(CHwBoxColorSource ** const) const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L536-L562) · h113–115。先清输出；关闭遮罩时成功返回空。启用时请[共享目标临时盒色源](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L771-L802)设置上下文并给一个引用，成功移交给调用方；失败传播 HRESULT 并归还尚未移交的非空局部引用。共享缓存仍持自己的引用，复用期限不由本方法保证。

## H71b · 逐签名证据

- [x] [`const MILMatrix3x2 &GetXSpaceToTextureUV() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L42-L49) 借用成员矩阵，不复制；`DBG` 断言数据已设。
- [x] [`const MILMatrix3x2 &GetDevicePointToTextureUV() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L51-L59) `DBG` 要求 sample space 或空间无关，仍借用同一矩阵。
- [x] [`const MILMatrix3x2 &GetBrushCoordToTextureUV() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L61-L69) `DBG` 要求 world space 或空间无关，仍借用同一矩阵。
- [x] [`void ResetForPipelineReuse()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L82-L86) 复用 [H59 已审重置边](methods-h59-texture-source.md#引用归属与失败出口旁证不计)：清 shader 句柄和硬件变换标志，不清矩阵、采样或遮罩。
- [x] [`void SetTextureTransformHandle(MILSPHandle)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L92-L98) 同一 H59 交接边：断言旧句柄无效，再保存新值，不改变硬件标志或立即上传。
- [x] [`void ForceBorder()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L102-L105) 同时令 U/V 为 border，发边色由随后设备状态提交处理。
- [x] [`D3DTEXTUREADDRESS GetTAU() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L153) 按值返回 U，不读设备。
- [x] [`D3DTEXTUREADDRESS GetTAV() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L154) 按值返回 V，不读设备。
- [x] [`void ResetShaderTextureTransformHandle()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L166-L169) 复用 H50 的上下文重置边：只清 shader 句柄，不等同整个管线复用重置。
- [x] [`bool UsingTrilinearFiltering() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L171-L174) 以指针身份判定静态三线性描述，不比较各滤波字段。

## 回链、候选与停止点

- **既审衔接**：H50 的上下文与状态提交、H55 的常量上传、H59 的组装与句柄写回、H65 的纹理绑定和 [H66 的池复用](methods-h66-solid-color-texture-source-pool.md#h66-solid-color-texture-source-pool-review)都留原账。早先仅作旁证的 H71 定义在本组按物理位置各结转一次；不把调用点、共享目标盒色源或设备状态层重计。
- **候选有界定位**：[C4 登记](../../plans/m08-device/mapping.md#L15)是位图方向；在候选 Core 目录定位到[位图矩阵](../../../Code/WpfGfxShape/Core/Direct3D9BitmapColorSourceDeviceState.cs#L76-L131)、[UV 与句柄](../../../Code/WpfGfxShape/Core/Direct3D9BitmapColorSourceDeviceState.cs#L285-L338)及[设备与 shader 发送](../../../Code/WpfGfxShape/Core/Direct3D9BitmapColorSourceDeviceState.cs#L409-L493)。候选位图矩阵另含预滤波与布局参数，发送末尾还绑定纹理；不能把整类直接等同于原基类。`Direct3D9BitmapBrush`／`Direct3D9BitmapColorSource` 的遮罩调用仅定位到委托边，未核定遮罩工厂和引用合同。下一取证按生产管线追实际委托与类型绑定，分别对照不可逆矩阵、显式坐标索引、固定功能与 shader 分流、遮罩引用归还；不据本次窗口判定等价或缺实现。
- **范围**：读完 cpp 1–564、头文件 1–235；自有普通显式定义局部差集归零。头文件 178–195 的两个 `DBG` 专用定义保留为条件支持：`DbgGetDevice() const` 借设备指针，`DbgMarkXSpaceToTextureUVAsSet(XSpaceDefinition)` 写有效位和空间标签，均不入普通定义账。配对声明、分配／计量宏、继承及隐式成员不计。有效配置、生产绑定、候选映射、设备及遮罩寿命／退化行为与验收仍 `NeedsEvidence`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h71-textured-color-source-local)。
