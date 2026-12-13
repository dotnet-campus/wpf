# M08 H57b：阶段与采样索引助手

<a id="h57-stage-sampler-indices-review"></a>

[原组](checklist-003.md#h57-task) · [物理归属](../../inventory/m08-device/files-002.md#L38-L39)。两条均为头内自由函数显式定义，非管理器成员或宏生成正文。

| 静态 Reviewed 键 | 本地合同 |
| --- | --- |
| `DWORD CalcTextureStageStatePos(DWORD, D3DTEXTURESTAGESTATETYPE)` · [H57b 98–105][stage] | 返回 `stage * 33 + stateType`，将阶段及状态枚举摊平到纹理阶段标量表；不做范围检查或设备提交。 |
| `DWORD CalcSamplerStatePos(DWORD, D3DSAMPLERSTATETYPE)` · [H57b 112–119][sampler] | 返回 `sampler * 14 + stateType`，使用独立的采样标量表和步长；同样不验证输入，不改状态、不持有资源。 |

[常量][sizes]固定两个槽域为 8 个段；[初始化][init]分别分配 264 和 112 个槽。线性索引的有效域由调用者维持：段号小于 8、枚举数值小于对应步长。不能从两助手推导外部枚举校验；[两个内联入口][probe]均以 `m_nMaxTextureBlendStage` 截断，到边界直接返回 `S_OK`，只在较小段号查询缓存。强写分别在设备调用后的 cleanup 用[阶段同键][stage-write]和[采样同键][sampler-write]提交结果给缓存；[DBG 支持表][dbg]也用这两条公式注册槽位，不构成新的定义。

以物理文件＋限定名＋参数类型对照[既有十三片](index.md#h57-ex-handoff-local)：两键此前只作支持边，净增 H57a 0、H57b 2，包装、H67 和 DBG 定义不重计。不补 methodId，不推 H57 全量闭合；宏展开、生产绑定、候选映射及运行留证。

[stage]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L98-L105
[sampler]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L112-L119
[sizes]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L66-L73
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L106-L126
[probe]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L310-L362
[stage-write]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L368-L381
[sampler-write]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L434-L447
[dbg]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1963-L2022
