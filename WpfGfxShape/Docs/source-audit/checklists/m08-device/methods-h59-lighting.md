# M08 H59 普通硬件照明组装

<a id="h59-lighting-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h59-lighting-next)续接 [H59a／H59b（S／C6）](../../inventory/m08-device/files-002.md#L42-L43)。以下两个 H59a 定义为 `SourceLocated / Reviewed`（原生有限静态）；声明、既审方法与同合同直接边不重计。

- [x] [`HRESULT CHwShaderPipelineBuilder::Add_Lighting(CHwLightingColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L945-L963)（[h77–79](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L77-L79)）：从借入色源取法线比例、照明 pass 及方向／点／聚光灯数量，连同原色源转交 `SetupHwLighting`；不单独增持，原失败 HRESULT 上返。
- [x] [`HRESULT CHwShaderPipelineBuilder::SetupHwLighting(float, CHwShader::LightingValues, UINT, UINT, UINT, CHwLightingColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L974-L1249)（[h81–88](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L81-L88)）：先为色源追加 `SystemVertexBuilderPassDiffuse`，仅法线比例恰为 `-1.0` 时再追加 `FlipNormal`；各条目均不绑定采样器或纹理坐标，只有首项持有色源。漫反射选环境光起始项，镜面反射选镜面指数起始项；其后按方向、点、聚光灯的顺序，以数量重复追加对应 pass 的片段。起始项取得一个顶点常量句柄；每盏方向／点／聚光灯分别推进 2／3／5 个顶点参数，不取回各自句柄，不分配像素参数。自发光只追加环境光片段并取一个顶点句柄；`LV_None` 不追加 pass 专用项，保持初始无效句柄。仅全程成功才把首句柄（或该无效值）写回。`m_fHwLightingAdded` 在构造时为 false，本体只断言、未置位，不据此认定有重复调用防护或 HRESULT 分支。

## 同合同直接边（不计键）

- **归属：** [几何端](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw3dgeometrystreambuffer.cpp#L1441-L1463)从 [Create](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.cpp#L34-L55) 接收一份引用，借给 builder，成功或失败均在自身清理中释放；创建失败不调用 builder。色源[构造](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.cpp#L92-L99)只借用灯光数据。条目另行增持色源；[管线资源清理](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L150-L159)或[析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L58-L67)归还条目引用，不把几何端归还等同于条目回滚。
- **透明选择：** [首槽绑定](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwHLSLShaderFragments.cpp#L1587-L1594)的 [NullFunction 元数据](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwHLSLShaderFragments.cpp#L1316-L1329)为 `BlendsColorSource`，因此既审 `FinalizeOperations` 的 `SourceOver` 透明扫描会考虑照明色源的 [IsOpaque](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L70-L73)。[灯光数据判据](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_lightdata.cpp#L889-L906)只有漫反射且材质漫反射 Alpha ≥ 1 才不要求目标混合；镜面与自发光要求混合。其他条目或抗锯齿仍可阻止改为 `SourceCopy`，本包不把 pass 分派本身视为合成状态设置。
- **首错与写回：** [既审条目提交与参数辅助](methods-h59-texture-source.md#h59-texture-source-review)中，当前槽追加失败不会增持或重置当前色源；若槽已追加而缓存推进失败，条目、阶段和已取得的引用仍留在管线，首项的[复用重置](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L132-L135)已清空旧句柄。任一条目首错均跳过后续提交和[最终句柄写回](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L166-L171)，不撤销已提交前缀或已推进的参数位置。[直接消费者](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.cpp#L66-L82)断言句柄有效，再借灯光数据发送并上返 HRESULT；本包不推定 `LV_None` 会进入该消费者。

**停止点／留账：** 普通显式定义的局部差集见[局部权威账](index.md#h59-lighting-local)；声明、条件支持与有效配置仍留 H59，候选映射及 C6 生产绑定／验收仍 `NeedsEvidence`，运行四格 `NotRun`。跨组直接边不结转。不审字节码生成、编码发射、漏洞或利用。
