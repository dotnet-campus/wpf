# M08 H63 普通浮点与矩阵常量设置

<a id="h63-float-constants-review"></a>
[串行来源](../../reviews/m01-av/index.md#h63-float-constants-next) · [H63／S／C6](../../plans/m08-device/queue-001.md#L63) · [H63a/H63b](../../inventory/m08-device/files-002.md#L50-L51) · [组任务](checklist-003.md#h63-task)。从有效参数句柄和普通浮点输入起，到 VS／PS 常量接口、结果返回和缓存写回止。不审发射、绘制执行或漏洞利用。

## 逐键证据

以下为 `CHwPipelineShader` 原生有限静态 `SourceLocated / Reviewed`；键为 H63a 物理文件＋限定签名，下列行号为定义名行。H63b 仅配对。共用出口、边界及候选见下文。

- [x] H63a:360 `HRESULT CHwPipelineShader::SetFloat(MILSPHandle, float)` · [定义359–388][scalar]／[声明73–76][hfloat]。按值取 `x`，栈上组装 `(x,0,0,0)`；DBG 按 `Float` 核对；一次交共享助手。
- [x] H63a:320 `HRESULT CHwPipelineShader::SetFloat2(MILSPHandle, const float *)` · [定义319–348][float2]／[声明78–81][hfloat]。读两项，组装 `(x,y,0,0)`；DBG 类型 `Float2`；一次交共享助手。
- [x] H63a:279 `HRESULT CHwPipelineShader::SetFloat3(MILSPHandle, const float *, float)` · [定义278–308][float3]／[声明83–87][hfloat]。只读数组前三项，第四槽取显式实参而非补零或读数组第四项；DBG 类型 `Float3`；一次交共享助手。
- [x] H63a:246 `HRESULT CHwPipelineShader::SetFloat4(MILSPHandle, const float *)` · [定义245–267][float4]／[声明89–92][hfloat]。四项原指针转交，不重排、不做颜色变换或保留指针；DBG 类型 `Float4`。
- [x] H63a:123 `HRESULT CHwPipelineShader::SetMatrix4x4(MILSPHandle, const CMILMatrix *)` · [定义122–159][matrix4]／[声明63–66][hmatrix]。DBG 类型 `Matrix4x4`；与四个浮点入口同样按句柄切 VS／PS，PS 先扣偏移，矩阵原表示一次传入四寄存器，不在本入口转置。直接调用同一设备常量接口，不经单槽助手。
- [x] H63a:172 `HRESULT CHwPipelineShader::SetMatrix3x2(MILSPHandle, const MILMatrix3x2 *)` · [定义171–234][matrix3]／[声明68–71][hmatrix]。DBG 类型 `Matrix3x2`；断言句柄属 VS，不提供 PS 分支或运行时 `E_NOTIMPL` 路径。按 `(m_00,m_10,m_20,0)`、`(m_01,m_11,m_21,0)` 打包两个连续寄存器，一次走 VS；编译期断言寄存器数为二。

## 共用图形接口与验收判据（未运行）

- **路由与载荷。** [共享私有助手][internal] 对四个浮点入口只提交一个 float4 寄存器；句柄小于 [PS 表偏移][offset] 走 VS，等于或大于偏移走 PS，先减偏移（等于偏移对应 PS 槽 0）。[寄存器索引辅助][reg] 原样返回索引，[traits][traits] 给出 1／2／4 槽。矩阵两键复用相同设备写入及失败判据，3×2 只适用合法 VS 窗口；不合入非写常量的 `SetState`，也不把其他组的色源调用计成本组入口。
- **设备与写回。** [设备转发][forward] 原样把索引、数据、槽数和结果交给 [H57 常量状态既有证据](methods-shader-constant-state.md#shader-constant-state-review)。在合法窗口，VS／PS 各用独立缓存；全部已知且相等不提交并返回 `S_OK`，任一槽未知或不同则向对应 D3D 接口提交整段一次。成功更新请求槽的值与已知位；失败沿 `IFC`／`RRETURN` 返回，清请求段已知位但不回滚或读取设备，下一次同值仍应重交。VS 普通写入在判重前检查 2D 变换保留窗口，相交时清标记；PS 不走该分支。分别核阶段、起点、载荷、整段槽数、命中／失败后的写回及其他槽不受影响；实际设备内容不能从缓存失效反推。
- **前提与借用。** 不把头文件注解、[DBG 类型断言][dbg]当发布态的空指针、范围或类型 HRESULT 校验。入口不新增缓冲所有权或设备 COM 引用；以有效输入、存活的借用设备和正确设备状态为前提。[既有包装交接](methods-pipeline-shader-ownership.md#pipeline-shader-ownership-review)及 H45／H57／H67 底层支持只回链。私有 `SetFloat4Internal` 在本批仅作共享直边；`DbgVerifyParameter`、参数表、声明与已审签名不重计。

<a id="h63-float-constants-pending"></a>
## 映射与留项

- **已查候选范围：** `WpfGfxShape/Code/WpfGfxShape/Core` 内按浮点／矩阵入口、`PipelineShader` 及常量设置接口定位。[颜色][color]／[Alpha][alpha] 是可选 Float4 委托的调用端，未据调用端证明句柄分流；[通用 PS][managedps]／[VS][managedvs] 设备端接收已经选好阶段的寄存器和 `Vector4` span，不单独证明四个 H63 写入入口的打包和路由。有限搜索未建立 `SetFloat`／`SetFloat2`／`SetFloat3` 及 `SetMatrix4x4` 的逐键包装映射；不据此判缺实现。
- **3×2 候选边：** [托管 `SetMatrix3x2`][managed3] 组装同形两槽并交 VS setter；其先拒绝零 shader 令牌（异常），原入口没有对应的令牌形参或检查，不把内部分支形似当作外部合同等价。实际委托绑定、句柄来源、发布配置／ABI、设备寿命、逐键映射和实机写回留 H63 `NeedsEvidence`；后续应从普通色源和包装调用点对到实际 writer，再以本页判据核对返回、载荷和缓存。不是缺陷确认或通过结论。
- **停止点：** 只结转以上六个公共定义，私有直边及条件支持、`SetState` 与构造／参数表余项留 H63。见[权威局部账](index.md#h63-float-constants-local)；未改变正式组门或运行格。

<a id="shader-device-static-closure"></a>

## H58／H61／H63 整组静态对账

按[三个原组各自 a/b](../../inventory/m08-device/files-002.md#L40-L51)独立结转，不重复登记既有签名。

- **H58**：复用[两文件全文与六键](methods-h58-mesh-shader.md#h58-mesh-shader-review)，a6/b0。`ValidTechniqueFound` 和纯虚入口仅声明，遍数/照明标记是字段；PCH 与计量不引入新手写体。固定功能回退留同一网格职责，外部派生体不计。
- **H61**：复用[两文件全文与七键](methods-h61-shader-effect.md#h61-shader-effect-review)，a4/b3。[b90–104](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.h#L90-L104) 的 `PERFMETERTAG GetPerfMeterTag() const` 仅 `PERFMETER`，返回占位标签而非 `E_NOTIMPL`；复核为条件支持。DBG 设备字段只借用，创建成功才记录、提交时断言；引用宏与清零分配不改普通键数。
- **H63**：a1–633/b1–140；[工厂、初始化和析构原证](methods-pipeline-shader-ownership.md#pipeline-shader-ownership-review)三键，本页上文公共常量六键。下表补四个普通体；b 仅配对声明、字段、计量分配与常量宏，无独立内联体。

| H63a 新增静态 Reviewed | 本地合同 |
| --- | --- |
| [`HRESULT SetState(bool)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L85-L113) | 先设 VS 的 2D/3D 变换（槽 0），再依次绑定 VS、PS，最后恢复默认纹理坐标索引；首错停止、不回滚之前状态。 |
| [`CHwPipelineShader(CD3DDeviceLevel1 * const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L399-L411) | 借用设备，VS、PS 槽清空；DBG 同时清空源文本槽，不增引用。 |
| [`HRESULT InitParameterTable(const HwPipelineItem *, UINT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L494-L528) | 按片段顺序向独立 VS/PS 数组追加各常量类型；追加失败即退出，不撤销已经追加的前缀；工厂不发布失败对象。 |
| [`HRESULT SetFloat4Internal(MILSPHandle, const float *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L540-L574) | 上文已有直边，此次单独按定义结转；按 PS 偏移分流，PS 减偏移，借用四项数据，提交一个寄存器，返回设备结果。 |

[H63a `void DbgVerifyParameter(MILSPHandle, ShaderFunctionConstantData::Enum)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L585-L629) 仅 DBG：按句柄选表，逐项累计类型寄存器宽度，对容量、表索引和类型作断言；不是发布态校验，也不写设备。单列为条件支持。H63 普通静态 Reviewed 9→13；H58/H61 普通旧键不重计。三组本地差集为空，产物、生产绑定和验收留原组，正式门不动。

[scalar]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L359-L388
[float2]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L319-L348
[float3]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L278-L308
[float4]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L245-L267
[matrix4]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L122-L159
[matrix3]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L171-L234
[hfloat]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.h#L73-L92
[hmatrix]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.h#L63-L71
[internal]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L543-L574
[offset]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.h#L27
[reg]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwHLSLShaderFragments.h#L477-L484
[traits]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwHLSLShaderFragments.h#L385-L420
[forward]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.h#L111-L135
[dbg]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L585-L629
[color]: ../../../../Code/WpfGfxShape/Core/Direct3D9Pipeline.cs#L128-L148
[alpha]: ../../../../Code/WpfGfxShape/Core/Direct3D9Pipeline.cs#L415-L429
[managedps]: ../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L2837-L2857
[managedvs]: ../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L2931-L2940
[managed3]: ../../../../Code/WpfGfxShape/Core/Direct3D9BitmapColorSourceDeviceState.cs#L40-L74
