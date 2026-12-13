# M08 H48 普通照明色源交接

<a id="h48-lighting-source-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h48-lighting-source-next)续接 [H48a／H48b](../../inventory/m08-device/files-002.md#L21-L22)（B／C4）。下列为 `CHwLightingColorSource::` 的自有显式定义，各键为 `SourceLocated / Reviewed`（原生有限静态）。同一色源的资源、图形接口与参数交接合为一包；配对声明、继承和跨组直接边不计。

## H48a · 构造、引用交付与数据发送

- [x] [`HRESULT Create(CMILLightData const *, CHwLightingColorSource ** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.cpp#L34-L55)（[声明 h50–53](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L50-L53)）：分配后经 `IFCOOM` 检查；成功增持一次、写输出并清空局部引用以交付，清理只处理剩余局部引用。分配失败走清理并返回失败，未写输出，不承诺把输出置空。
- [x] [`CHwLightingColorSource(CMILLightData const *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.cpp#L93-L99)（[声明 h176–178 与字段 h181–183](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L176-L183)）：保存非拥有的 const 灯光数据指针，不增持，不复制；调用复用重置以初始化句柄。色源引用只保活色源，不替调用侧保活灯光数据。
- [x] [`HRESULT SendShaderData(CHwPipelineShader *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.cpp#L66-L82)（[声明 h137–139](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L137-L139)）：断言句柄非无效，再把句柄及借入的 shader 传给借用的数据对象；`IFC`／`RRETURN` 上返失败。本层不改句柄、不增持 shader，也不实现上传或回滚。断言不是 HRESULT 检查。

## H48b · 同一色源的图形、资源与参数接口

- [x] [`TypeFlags GetSourceType() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L55-L58)：固定 `Programmatic`，不按 pass 分类。
- [x] [`bool IsOpaque() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L70-L73)：取借用灯光数据 `RequiresDestinationBlending()` 的反值；自身不设置混合状态。
- [x] [`HRESULT SendVertexMapping(CHwVertexBuffer::Builder *, MilVertexFormatAttribute)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L86-L95)：可选 builder 与位置参数均不消费；不生成顶点映射，直接 `S_OK`。
- [x] [`HRESULT Realize()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L108-L111)：直接 `S_OK`，不分配或实现化本地设备资源。
- [x] [`HRESULT SendDeviceStates(DWORD, DWORD)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L124-L130)：不使用 stage／sampler，不写设备状态，直接 `S_OK`。三个成功空操作是本地合同，不等于候选 `NotImplemented`。
- [x] [`void ResetForPipelineReuse()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L132-L135)：只把参数句柄置为 `MILSP_INVALID_HANDLE`；不释放或替换灯光数据。
- [x] [`float GetNormalScale() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L141-L144)：读取借用数据的法线比例，不改状态。
- [x] [`CHwShader::LightingValues GetLightingPass() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L146-L149)：读灯光数据 pass 并转换为 shader 枚举；本层无分派或兜底。
- [x] [`UINT GetNumDirectionalLights() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L151-L154)：转发方向灯计数。
- [x] [`UINT GetNumPointLights() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L156-L159)：转发点光源计数。
- [x] [`UINT GetNumSpotLights() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L161-L164)：转发聚光灯计数；三个计数接口都不复制列表或持有灯光资源。
- [x] [`void SetFirstConstantParameter(MILSPHandle)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLightingColorSource.h#L166-L171)：只断言旧句柄无效后写入传入句柄；不校验新值，不分配常量槽，不返回 HRESULT。

## 跨组直接边与停止点（不计键）

- 复用 [H59 照明证据](methods-h59-lighting.md#h59-lighting-review)：几何调用侧接收并归还 `Create` 的引用；槽位另持色源引用，由管线归还。当前槽追加失败不会增持或重置；缓存推进失败可留下已追加、已增持、已重置的槽位，不回滚此前成功项。仅完成照明组装才写回首句柄；`LV_None` 的无效写回不等于证明它会进入发送。透明度消费、pass 选择、参数推进和 H59 组装均只回链。
- [H51a 直接消费者](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L694-L733)依槽顺序，仅对非空色源先发设备状态、再发 shader 数据；后者收到管线 shader。任一 `IFC` 失败立即退出，跳过剩余槽和后续顶点格式（仅 2D）、混合及 shader 状态提交。本段只证消费者的实际判据与调用顺序，不证明 `LV_None` 的生产可达性。
- 到此停止，不向下展开设备上传、编码发射、漏洞或利用。完整方法／支持分母仍 `Unknown / MethodInventoryIncomplete`：声明、分配宏支持、隐式成员／继承、有效配置不按普通显式定义计；C4 生产绑定、候选映射与验收仍 `NeedsEvidence`。正式门不动，四格 `NotRun`。局部计数仅在[模块主账](index.md#h48-lighting-source-local)一次结转。

<a id="component-base-lighting-static-closure"></a>

## H36／H37／H48 本地整组对账

| 原组 | 全文件证据与支持边界 |
| --- | --- |
| H36 | [a1–77/b1–172 原证](checklist-002.md#h36-ordinary-component-review)：2/9 个普通定义，分量枚举与计量分配是支持。空的实现/映射/提交体是有效本地合同，不能据此判缺实现；基类引用计数不迁入。 |
| H37 | [单头文件 1–199 原证](checklist-002.md#h37-color-source-contract-review)：2 个默认 alpha 缩放接口体、7 个纯虚声明；类型 flags 和引用计数继承留作支持。没有未覆盖的本地条件方法，不外推各派生类。 |
| H48 | a3/b12 个已审定义：工厂、借用光源数据、三类灯数量与首参数写入、无本地顶点/设备工作及常量转发。配对声明、计量标签和 b174 分配宏无额外手写体；借用数据不因色源引用延长寿命，不重计 H59 派发。 |

三个原组五文件本地签名及支持差集为空，既有 28 个方法不重计。配置生效、生产引用绑定、候选和运行不推定；正式门不动。
