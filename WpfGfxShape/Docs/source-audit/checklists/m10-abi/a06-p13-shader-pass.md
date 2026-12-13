# A06-P13 shader pass 选择及常量上传

Owner `M10-S2-A06` · [领取](a06-p12-source-tail.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p13-next)。

<a id="evidence"></a>

| 已盘点签名键 | 实读及原行为 |
|---|---|
| [A06a:761 `SendShaderData`](a06-p11-shader-location.md#evidence) | :761–876；Diffuse 先上传 ambient RGB 和 diffuse alpha，后续灯用 diffuse RGB、alpha 0；Specular 先写 `(power,0,0,0)` 并进一 Float4 槽，后续用 specular 色（断言 alpha 0）。两支均按 directional、非 spot、spot 顺序，同类保留数组顺序，各委托写入共享局部游标。Emissive 只写 emissive Float4 并推进局部游标；其余 pass 无写入返回初始 `S_OK`。首个 `IFC` 失败退出，无局部回滚，之前成功的写入可能留存；形参游标按值传入。原调用边 HwLightingColorSource.cpp:66–82 只断言句柄有效并转发借入的 shader，方法无持有或取锁操作。 |
| [A06a:889 `RequiresDestinationBlending`](a06-p12-source-tail.md#evidence) | :889–906；仅 Diffuse 且 alpha ≥ 1 返回 false（含恰好 1）；低值、NaN 或非 Diffuse 返回 true。源调用 HwLightingColorSource.h:70–73 取反用于 `IsOpaque`；函数不改状态、不返 HRESULT。 |
| [A06a:995 `SetLightingPass`](a06-p12-source-tail.md#evidence) | :995–999；直接写入 `int`，不验证或归一化未知值，无失败返回。源定位命中 hwshader.cpp:144 从 `GetRequiredLightingValues()` 传入。 |
| [A06b:116 `GetLightingPass`](a06-p02-second-location.md#evidence) | :116–119 直接返回所存 `int`，无验证、失败返回或额外取锁。源定位命中 HwLightingColorSource.h:146–148 转回 `LightingValues`，HwShaderBuilder.cpp:954 消费该值。 |

候选取证边界：生产根 `WpfGfxShape/Code/WpfGfxShape` 查 `CMILLightData|SendShaderData|RequiresDestinationBlending|GetLightingPass|SetLightingPass|LV_Diffuse|LV_Specular|LV_Emissive`。实读 Core/Direct3D9GeometryRenderer.cs:680–711：可选回调在进入 pass 循环前接收所需 lighting 值；未显示回调绑定、保存或读取同一状态。Core/Direct3D9Pipeline.cs:1030–1087 的通用 color-source 上传链有 HRESULT 短路和缺失委托例外；未显示 A06 灯类分组、混合判定或寄存器布局。K4 仅定位线索。这些邻接调用不构成四签名对应，也不能由未命中判缺实现。

<a id="a06-ne01"></a>

`A06-NE01`（四签名；owner `M10-S2-A06`）：候选实际 pass 绑定和读回、alpha 边界及混合消费者、寄存器布局与失败时已上传数据、有效配置及 ABI 仍 `NeedsEvidence`。后续确认生产回调构造点及其状态 owner，再追到实际 light color source 的上传/混合代码，逐项比对上述 pass、布局与失败边界。只结转有限静态 Reviewed，不认定等价、不关闭待证；+0 定位／+4 有限静态 Reviewed。A06 `PendingExpansion`，正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A06-P14：CPU 光照贡献职责片，有界审查 `A06a:557` 与 `A06a:917`；仅作必要的调用边及候选定位，不纳入自由函数的独立审查。