# M08 H02 设备能力读口与缓存策略（有限静态）

<a id="h02-capability-read-review"></a>

[原组](checklist-001.md#h02-task) · [头内未勾索引](h02-remainder-inventory.md)。只核 `CD3DDeviceLevel1` 自有能力与上限读口，位置为 [H02b 540–608](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L540-L608)。读缓存，不发 D3D 调用、不更新状态；不并入身份、格式试验、多采样退避或 GPU marker 旧键。

| 原定义名行（均 `const`） | 静态合同 |
| --- | --- |
| 550 `BOOL CanAutoGenMipMap()` | 按位取 Caps2 自动生成标志，保留 BOOL 整数掩码，不归一化。 |
| 552 `bool CanStretchRectGenMipMap()`；553 `bool CanStretchRectFromTextures()` | 分别判断 StretchRect 最小线性过滤位、纹理源 StretchRect 位是否非零；一个不能替代另一个。 |
| 554 `bool CanMaskColorChannels()`；555 `bool CanHandleBlendFactor()` | 各自将 `m_caps` 原样交 `HwCaps` 同名谓词；不在本层重算或修改能力。 |
| 559 `bool SupportsBorderColor()` | 读寻址能力的 BORDER 位。 |
| 560 `bool SupportsAnisotropicFiltering()`；585 `DWORD GetMaxDesiredAnisotropicFilterLevel()`；602 `const FilterMode *GetSupportedAnistotropicFilterMode()` | 级别取缓存最大值与 4 的较小者，正数只是断言；大于 1 才通过能力谓词。滤波模式入口直接返缓存指针，不据级别重新选择、分配或取得所有权。 |
| 561 `bool SupportsNonPow2Conditionally()`；562 `bool SupportsNonPow2Unconditionally()` | 条件路径要求 `NONPOW2CONDITIONAL` 和 `POW2` 都为真；无条件恰要求两位均无，不能把两谓词当逻辑反。 |
| 573 `bool SupportsTextureCap(DWORD)` | 断言位型后只判断与 `TextureCaps` 相交非空，非发布态参数校验；不要求请求的多位全命中。 |
| 578 `DWORD GetMaxStreams()`；579 `DWORD GetMaxTextureBlendStages()`；580 `DWORD GetMaxSimultaneousTextures()` | 分别借同一能力快照按值返回三个不同上限，不互相换算或比较。 |
| 581 `DWORD GetMaxTextureWidth()`；582 `DWORD GetMaxTextureHeight()` | 分别原样读两轴上限，不裁剪实际尺寸。 |
| 583 `DWORD GetVertexShaderVersion()`；584 `DWORD GetPixelShaderVersion()` | 返回两个独立的版本编码；能力选路留调用者。 |
| 598 `BOOL SupportsScissorRect()`；600 `BOOL SupportsLinearTosRGBPresentation()` | 分别读取 RasterCaps 裁剪位、Caps3 线性到 sRGB 呈现位；原掩码为 BOOL 整数返回。 |
| 605 `bool IsPureDevice()` | 仅 `DBG==1`，根据创建行为位判断 PUREDEVICE；只列条件支持，不混入普通计数。 |

新增 **21 个普通原定义**，条件一体单列。`SupportsD3DFMT_*`、`ShouldAttemptMultisample`、`SetMultisampleFailed` 和 `IsExtendedDevice` 都有原键，不重计。H02 其他内联/源码条件、诊断自由函数及所有尚未覆盖的职责仍留原组；本包不声称完整定义差集或有效设备配置已关闭。正式门不动。
