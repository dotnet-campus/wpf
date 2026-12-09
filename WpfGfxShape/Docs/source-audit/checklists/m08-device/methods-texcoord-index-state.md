# M08 H57 默认纹理坐标索引恢复

<a id="texcoord-index-state-review"></a>

[串行交付记录](../../reviews/m01-av/index.md#m08-texcoord-index-state-next) · [H57 组任务](checklist-003.md#h57-task) · [H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39) · [权威账](index.md#texcoord-index-state-local)。只审合法阶段的 `D3DTSS_TEXCOORDINDEX` 默认恢复。

| 原定义签名（均属 `CHwRenderStateManager`） | 文件与范围 | 静态合同 |
| --- | --- | --- |
| `HRESULT SetDefaultTexCoordIndices()` | [H57a 392–415](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L392-L415) | 默认标记已置则直接成功；否则按阶段递增遍历 `[0, m_nMaxTextureBlendStage)`，经普通入口请求坐标索引等于阶段号。首个失败即返回；仅遍历完成才置标记，已成功项不回滚。 |
| `HRESULT SetTextureStageState(DWORD, D3DTEXTURESTAGESTATETYPE, DWORD)` | [H57b 178–189](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L178-L189) | 原参数及 HRESULT 直传内联入口，无独立缓存或标记写入。 |
| `HRESULT SetTextureStageStateInline(DWORD, D3DTEXTURESTAGESTATETYPE, DWORD)` | [H57b 310–335](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L310-L335) | 断言阶段不大于上界；等于上界时不访问缓存、不向设备提交。范围内已知且同值跳过，否则强写并传播结果。 |
| `HRESULT ForceSetTextureStageState(DWORD, D3DTEXTURESTAGESTATETYPE, DWORD)` | [H57a 351–382](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L351-L382) | 非默认坐标索引在设备调用前清默认标记，失败也保留清除结果；默认值强写本身不置标记。共同出口按 HRESULT 更新请求槽。 |

复用 [H02 B13](checklist-001.md#h02-b13) 的阶段缓存证据：成功将请求值记为已知，失败只清该槽的已知位，不覆盖旧值。恢复失败时默认标记仍为假；重试按原顺序遍历，已知同值项可跳过，失败槽不能凭旧值命中。这里不推定失败后的实际设备状态，也不把标记当作设备读回。

仅计物理文件＋限定名＋参数类型的四个原定义：H57a **2**、H57b **2**。与[绑定](methods-shader-binding-state.md#shader-binding-state-review)、[常量](methods-shader-constant-state.md#shader-constant-state-review)、[变换](methods-transform-state.md#transform-state-review)三批无重键；H02 B13、阶段索引计算、H67、设备转发及[管线恢复调用](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L106)只作支持边，不重计。其他阶段状态、采样器、生产绑定、候选映射、运行验收及完整方法分母不在本批。
