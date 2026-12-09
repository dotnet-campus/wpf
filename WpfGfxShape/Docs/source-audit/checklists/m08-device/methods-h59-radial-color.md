# M08 H59 普通径向色源

<a id="h59-radial-color-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h59-radial-color-next)续接 [H59a／H59b（S／C6）](../../inventory/m08-device/files-002.md#L42-L43)。仅下列两个 H59a 定义为 `SourceLocated / Reviewed`（原生有限静态）；配对声明、直接交接边及既审辅助均不计。

- [x] [`HRESULT CHwShaderPipelineBuilder::Set_RadialGradient(CHwRadialGradientColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L373-L397)（[h65–67](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L65-L67)）：首色乘单位初值；原点与中心分离选 `MultiplyRadialGradientNonCentered`，否则选 `MultiplyRadialGradientCentered`。内部提交成功才标记末项为最早可乘 Alpha 项；失败传回该 HRESULT，旧标记不变。
- [x] [`HRESULT CHwShaderPipelineBuilder::Mul_RadialGradientInternal(CHwRadialGradientColorSource *, ShaderFunctions::Enum const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L790-L880)（[h120–123](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L120-L123)）：先预约一个采样器；可引用 UV1 时固定用 UV1，否则取该采样器对应的坐标属性。提交成功才通过[既审句柄辅助](methods-h59-texture-source.md#h59-texture-source-review)取零顶点参数和一个（同心）或四个（偏心）像素参数句柄，分别只读本地五槽数组的第 0 项或前四项。`DBG` 验证类型依次为 `Float` 或 `Float2, Float2, Float, Float`。偏心分支的片段值断言不是独立的 HRESULT 分支。这里写回句柄，不上传常量，也不分配纹理变换句柄。

## 同合同直接边（不计键）

- **借入与归还：** [H54 设置与提交](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientBrush.cpp#L65-L121)把新色源引用移入 `m_pLinGradSource`；`SendOperations` 借该指针调用 builder，不转让画刷引用，原 HRESULT 上返。[画刷基类析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L41-L44)归还画刷引用。H55 的[同心判据](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L136-L144)借底层渐变画刷指针转问，不增持。条目追加后另行 `AddRef`；[管线资源清理](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L150-L159)或[析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L58-L67)归还条目引用，不推定失败即清理。
- **写回与消费：** [H55 句柄设置](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.h#L56-L77)同心时只写半纹素句柄并清为无效的另外三个；偏心按原点、首纹素区域中心、归一化跨度、归一化半纹素写全四个。[直接消费者](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L157-L256)先调用基类数据发送，再按同一画刷判据分流：同心只发送半纹素，偏心顺序发送两组 `Float2`、两组 `Float`；首个失败即返回，不回滚较早的写入。止于此处调用合同，不展开设备上传实现。
- **两段提交失败：** [既审条目提交](methods-h59-texture-source.md#h59-texture-source-review)中，槽追加失败不推进阶段、不增持、不改顶点生成状态；缓存推进失败则不撤销已追加条目、阶段、增持、色源复用重置或已发生的顶点属性标记。两种失败均不回退本次采样器预约，均跳过像素句柄分配／径向字段写回及外层 Alpha 标记。继承的[纹理复用重置](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L82-L86)清的是纹理变换句柄和标志，不是 H55 的四个径向字段；失败不等于径向句柄已就绪。

**停止点／留账：** 照明整包（`Add_Lighting`／`SetupHwLighting`）、未处置声明／条件支持及有效配置仍留 H59；H54、H55 与 H60 直接边不推进其组账。不审字节码生成、编码发射、漏洞或利用。候选映射与 C6 生产绑定／验收仍 `NeedsEvidence`，运行四格 `NotRun`。[局部权威账](index.md#h59-radial-color-local)不推进正式门。
