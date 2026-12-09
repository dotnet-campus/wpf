# M08 H59 普通纹理色源与混合条目提交

<a id="h59-texture-source-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h59-texture-source-next)续接 [H59a／H59b（S／C6）](../../inventory/m08-device/files-002.md#L42-L43)。合同起于已设置的 builder 接收普通主纹理、纹理 Alpha 遮罩或漫反射混合色源，止于条目、色源引用、顶点属性和参数句柄的提交及首错交接。以下六个 H59a 定义为 `SourceLocated / Reviewed`（限此静态合同）；配对声明不计。[上一包五键](methods-h59-shader-builder.md#h59-shader-builder-review)的构造、析构、`Setup`、`FinalizeOperations`、`GetHwShader` 只回链，不重审、不重计。

## 色源与混合入口

- [x] [`HRESULT CHwShaderPipelineBuilder::Set_Texture(CHwTexturedColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L323-L362)（[h61–63](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L61-L63)）：初始颜色为单位值，故用乘纹理表示首个颜色操作，不在此转换预乘方式。输入无 UV1 用 `MultiplyTexture_NoTransformFromTexCoord`，有 UV1 用 `MultiplyTexture_TransformFromVertexUV`。内层成功才把末项记作最早可乘 Alpha 的条目；失败保留原标记并传回 HRESULT。
- [x] [`HRESULT CHwShaderPipelineBuilder::Mul_AlphaMask(CHwTexturedColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L656-L694)（[h73–75](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L73-L75)）：普通合同为 `HBO_Multiply`；`HBO_MultiplyAlphaOnly` 无独立实现分支，也不由断言生成 HRESULT。预生成顶点选 `MultiplyAlphaMask_TransformFromVertexUV`，否则选 `MultiplyAlphaMask_NoTransformFromTexCoord`；内层成功且色源 `IsAlphaScalable()` 才将末项记为最近可缩放 Alpha 项。失败跳过查询及标记，原 HRESULT 上返。
- [x] [`HRESULT CHwShaderPipelineBuilder::Mul_BlendColorsInternal(CHwColorComponentSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L891-L933)（[h125–127](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L125-L127)）：`HBO_Multiply` 选择 `MultiplyByInputDiffuse`；另一分支断言为 `HBO_MultiplyAlphaOnly` 并选择 `MultiplyByInputDiffuse_NonPremultipledInput`。用 `INVALID_PIPELINE_SAMPLER` 和 `MILVFAttrDiffuse` 追加，不预约采样器；成功后以顶点、像素参数均为 0 调用句柄辅助，无寄存器位置变化。提交失败原样上返。

## 公共提交与句柄

- [x] [`HRESULT CHwShaderPipelineBuilder::Mul_TextureInternal(CHwTexturedColorSource *, ShaderFunctions::Enum)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L708-L778)（[h115–118](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L115-L118)）：先预约采样器。输入有 UV1 时固定引用 UV1，否则按采样器映射坐标属性。条目提交成功后，两种 `NoTransformFromTexCoord` 操作均不申请参数；两种普通变换操作申请一个顶点 `Matrix3x2` 句柄、零像素句柄，将顶点句柄写回纹理色源。提交失败则不计算或写入变换句柄，已预约的采样器不回退。
- [x] [`HRESULT CHwShaderPipelineBuilder::AddShaderPipelineItem(CHwColorSource *, int, MilVertexFormatAttribute, ShaderFunctions::Enum)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L1261-L1299)（[h90–95](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L90-L95)）：先向管线取一个已追加的槽，再预约阶段并填阶段、色源、采样器、静态片段描述指针及来源顶点属性。非空色源由条目增持一次并执行 `ResetForPipelineReuse`；空色源也可提交，但不增持。来源属性与可生成掩码相交时标记为已生成并从可生成掩码移出，最后才调用缓存 `AddOperation`。槽追加失败不预约阶段、不增持、不改掩码、不触达缓存；缓存推进失败传回原 HRESULT，本方法不撤销已追加条目、阶段、引用、色源重置或属性标记。
- [x] [`void CHwShaderPipelineBuilder::GetShaderParameterHandles(ShaderFunctions::Enum, UINT, [DBG: const ShaderFunctionConstantData::Enum *], MILSPHandle *, UINT, [DBG: const ShaderFunctionConstantData::Enum *], MILSPHandle *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L1313-L1373)（[h97–105](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L97-L105)）：按片段描述分别处理顶点和像素参数。参数数目为断言合同，`DBG` 另外断言类型；每项先向非空输出数组写入当前寄存器位置，再按描述类型占用的寄存器数推进对应游标。空数组只省略写入，不省略非零数目的推进；零数目不写、不推进。无 HRESULT，不上传矩阵或绑定设备；这里只记录图形常量句柄状态。

## 引用归属与失败出口（旁证不计）

- [基类计数与末项标记](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L137-L201)分别推进采样器与阶段、记录末项索引；[输入 UV1 判据与生成掩码](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L241-L279)表明 `VerticesArePreGenerated()` 与纹理路径使用同一 UV1 位。[纹理色源重置及句柄写回](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L82-L98)先清旧句柄及硬件变换标志；写回只设句柄，不在此启用硬件变换。无变换路径保持重置后的句柄，缓存推进失败也不恢复旧值。
- [管线槽追加](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L345-L350)转发到[数组追加](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarrayimpl.cpp#L399-L421)：扩容成功才写槽、增加计数。[既审 H60](methods-h60-cache-key.md#h60-cache-key-review)说明缓存键不持有色源、推进失败保留原游标，与管线仍持有已追加条目并不矛盾。该条目引用由[管线资源清理](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L150-L173)逐项归还并清计数，或由[管线析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L58-L67)逐项归还；不是由 builder 析构或缓存回收。这里记录清理入口，不保证失败时立即调用。
- [位图画刷](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitmapBrush.cpp#L145-L177)先提交主纹理，再提交存在的遮罩；共同出口归还局部遮罩引用，与条目另持引用分开。[基类混合／抗锯齿转发](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L822-L881)向上交接失败；抗锯齿仅在所需混合提交成功（或已有可用混合）后标记使用。[基类组装](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L178-L205)与既审 `Setup` 继续传递首错，未成功不会进入 `FinalizeOperations`，不把失败当作事务回滚。

**停止点／留账：** H59 的常量主色与常量 Alpha（`Set_Constant`、`Mul_ConstAlpha`）、径向（`Set_RadialGradient`、`Mul_RadialGradientInternal`）、照明（`Add_Lighting`、`SetupHwLighting`）、仅见的声明／条件项及有效配置均不由本批结清。常量主色与常量 Alpha 的后续交付见[下节](#h59-constant-color-review)。缓存内部仅复用既有证据；不审字节码生成、编码发射、漏洞或利用。候选与 C6 生产绑定／验收未在此展开，仍 `NeedsEvidence`；运行四格 `NotRun`。[局部权威账](index.md#h59-texture-source-local)不推进正式门。

<a id="h59-constant-color-review"></a>
## H59 常量主色与常量 Alpha 合成

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h59-constant-color-next)续接。仅以下两个 H59a 定义为 `SourceLocated / Reviewed`（限原生静态合同）；H59b 声明、复用旁证和[已审条目提交及句柄辅助](#h59-texture-source-review)不计。

- [x] [`HRESULT CHwShaderPipelineBuilder::Set_Constant(CHwConstantColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L408-L511)（[h57–59](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L57-L59)）：首色乘单位初值，不在本方法转换预乘方式。2D 且可生成 diffuse 时，将输入色源作为无采样器的 diffuse 条目提交；`HBO_Multiply` 选 `MultiplyByInputDiffuse`，另一分支断言为 `HBO_MultiplyAlphaOnly` 并选 `MultiplyByInputDiffuse_NonPremultipledInput`。成功才标记 AA 搭载，顶点／像素参数均为零。否则以 `MultiplyConstant` 提交同一色源，无采样器、无来源顶点属性，成功后取一个像素参数句柄（`DBG` 校验 `Float4`）并写回色源。两路成功均标记最早可乘 Alpha 的条目；提交失败直接返回该 HRESULT，跳过后续标记与句柄操作。
- [x] [`HRESULT CHwShaderPipelineBuilder::Mul_ConstAlpha(CHwConstantAlphaColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L523-L645)（[h69–71](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L69-L71)）：复用辅助返回 true 则直接以 `S_OK` 退出，不追加。返回 false 时，若为 2D 且可生成 diffuse，则以 Alpha 值创建无原色源的可缩放色源，沿用主色的两种 diffuse 片段选择，提交无采样器的 diffuse 条目；成功才标记 AA 搭载，顶点／像素参数均为零。否则直接提交输入 Alpha 色源，无采样器、无来源顶点属性；`HBO_MultiplyAlphaOnly` 选 `MultiplyAlpha_NonPremultiplied`，其余选 `MultiplyAlpha`，成功后写回一个像素 Alpha 参数句柄（`DBG` 校验 `Float4`）。本方法直接创建或提交失败时经共同出口返回该 HRESULT，出口归还可缩放色源的本地引用；条目若已增持，按既审提交与管线清理合同归还，缓存推进失败不回滚已追加条目。

**直接复用旁证（不计）：** [基类辅助](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L553-L684)把 Alpha 为 1 视为成功空操作；有可用阶段时，优先原地缩放不早于最早可乘位置的最近可缩放色源，否则从末项向该位置逆找常量色源。替换路径断言 `HBO_Multiply`；创建成功才移交新引用、释放条目的旧引用、重置新色源映射并标记最近可缩放位置。创建失败不替换；辅助返回 false 而非传播其 HRESULT，由 `Mul_ConstAlpha` 走新增路径。未展开工厂内部或设备端上传。

**停止点／留账：** 径向色源只在唯一串行入口登记，未启动、未计数；照明、声明／条件项、有效配置、候选映射及 C6 生产绑定／验收留原处。[局部权威账](index.md#h59-constant-color-local)不推进正式门。
