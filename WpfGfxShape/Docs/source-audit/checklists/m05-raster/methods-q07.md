# M05 Q07：构建输入 → 操作拼接 → 提交／失败

[组门](checklist-001.md#L37) · [类进度](class-progress.md)。F013=`core/sw/swlib/renderingbuilder.cpp`，F014=`core/sw/renderingbuilder.h`。仅正常兼容性静态审查，四格 NotRun，Stage3GlobalLocked。

<a id="q07-builder-input"></a>
## B01 · `RenderingBuilder` 构建入口

- [x] `inline RenderingBuilder::RenderingBuilder(__in_ecount(1) CScanPipelineRendering *pSP, __inout_ecount(1) CSPIntermediateBuffers *pIntermediateBuffers, BuilderMode eBuilderMode)` · F014:25–29 · [B01](#q07-builder-input)：转交管线、临时缓冲及构建模式给基类，不在本体构建或复制缓冲。
- [x] `inline CScanPipelineRendering *RenderingBuilder::GetPipelineRendering()` · F014:64–68 · [B01](#q07-builder-input)：断言并从基类管线指针取具体渲染管线；不增加引用。
- [x] `HRESULT RenderingBuilder::Append_EffectList(__in_ecount(1) IMILEffectList *pIEffectList, __in_ecount(1) const CMatrix<CoordinateSpace::Effect,CoordinateSpace::Device> *pmatEffectToDevice, __in_ecount(1) const CContextState *pContextState, UINT uClipBoundsWidth, MilPixelFormat::Enum fmtBlendSource, __out_ecount(1) MilPixelFormat::Enum *pFmtBlendOutput)` · F013:37–151 ↔ F014:31–38 · [B01](#q07-builder-input)：按顺序读取 CLSID、参数及资源数；Scale 要求零资源，Mask 要求一个位图源并合成 mask-to-device 矩阵。每成功追加一项用输出格式接下一项；空表不写输出格式。未知项或结构不符返回 unsupported，其他失败透传；追加无本地事务回滚。Mask 临时接口在成功追加后释放，不把 Cleanup 描述成统一释放临时引用。无本地条件编译、锁或设备操作。

**Q07-NE01（owner M05/Q07）**：候选 `Direct3D9SoftwareImageRenderer.cs:344–349` 可见效果 span 的邻近消费者，不证明对应的 builder、格式串接或效果顺序。按同一有效 Scale 和 Mask 列表对照操作顺序、格式及预乘结果；先逐项核构建和候选入口，不预判等价。余项见 B02。

<a id="q07-closeout"></a>
## B02 · `RenderingBuilder` 拼接与局部组末

- [x] `HRESULT RenderingBuilder::Append_AlphaMask(__in_ecount(1) IWGXBitmapSource *pIMask, __in_ecount(1) const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatMaskToDevice, __in_ecount(1) const CContextState *pContextState, UINT uClipBoundsWidth, MilPixelFormat::Enum fmtBlendSource, __out_ecount(1) MilPixelFormat::Enum *pFmtBlendOutput)` · F013:163–243 ↔ F014:48–55 · [B02](#q07-closeout)：PBGRA/BGR 选对应字节遮罩操作，输出 PBGRA；浮点保持浮点，透传插值、预滤与裁剪宽度。向 blend source 追加一元操作后才移交状态所有权；失败删除未移交对象，不从本体推断外层回滚。
- [x] `HRESULT RenderingBuilder::AddOp_ScalePPAACoverage(MilPixelFormat::Enum fmtBlendSource, bool fComplementAlpha, __out_ecount(1) MilPixelFormat::Enum *pFmtBlendOutput)` · F013:256–283 ↔ F014:40–44 · [B02](#q07-closeout)：调用 Q02 分派，先以空 OSD 添加到 blend source，成功记末项索引供后续绑定 filler；唯一项约束由断言表达。
- [x] `HRESULT RenderingBuilder::Append_AlphaScale(FLOAT flAlpha, MilPixelFormat::Enum fmtBlendSource, __out_ecount(1) MilPixelFormat::Enum *pFmtBlendOutput)` · F013:296–360 ↔ F014:57–61 · [B02](#q07-closeout)：字节输入输出 PBGRA，按有无源 alpha 选操作；浮点保持浮点。初始化、追加后移交状态，失败删除未移交对象。格式不支持的 NO_DEFAULT 不伪造独立返回码。

无局部预处理、锁或设备操作。候选 `Direct3D9SoftwareImageRenderer.Float.cs:85–113` 可见掩码覆盖、alpha scale、effect、覆盖及合成顺序，但几何掩码不自动等于原 AlphaMask。NE01 先核相同效果列表与 state、选用格式及 PPAA 绑定，比较有无源 alpha 的预乘像素；实际架构及所有权闭合仍待证。

支持：F013:21 使用 PCH，`sw.vcxproj:76` 列该源，`precomp.hpp:64` → `sw.h:37` → F014。F014 两个内联定义归头文件；继承、外部扫描操作和拥有状态的类型不重计。本组 F013 四个、F014 两个，共 **6 个定义、1 类、2 物理支持片**。局部对账完成，不勾正式门，不阻塞 Q08。
