# I04-P01 内部 GUID 声明与消费者

Owner `M10-S2-I04` · [领取](i03-p01-graphics-include-project.md#next) · [物理账](../../inventory/m10-abi/files-002.md#L29) · [原账](checklist-003.md#i04-task) · [权威账](index.md#i04-local) · [动态](../../reviews/m01-av/index.md#m10-i04-p01-next)。原 `WpfGfx/include/InternalGUIDs.h:1–69` 全文；`:23` 为 pragma once，八个活动 `DEFINE_GUID` 为同一声明族，文件无显式方法。

| 声明行 | 标识 | 原生文本命中线索（不审其本体） |
|---|---|---|
| 26 | `IID_IRenderTargetInternal` | `core/targets/BaseRT.cpp:39` 比较；`core/uce/drawingcontext.cpp:168` 查询 |
| 30 | `IID_IEffectInternal` | `common/effects/effectlist.cpp:53` 比较 |
| 34 | `IID_CMetaBitmapRenderTarget` | `core/meta/metabitmaprt.cpp:193` 比较 |
| 49 | `IID_IMILResourceCache` | `common/scanop/bitmap.cpp:50` 比较；`core/hw/HwBitmapCache.cpp:554` 查询 |
| 53 | `IID_IAVSurfaceRenderer` | `core/av/DummyPlayer.cpp:218` 比较 |
| 57 | `IID_IMILSurfaceRendererProvider` | `core/av/fakepp.cpp:893` 比较；`core/resources/videoslave.cpp:262` 查询 |
| 61 | `IID_CMFMediaBuffer` | `core/av/mediabuffer.cpp:397` 比较 |
| 65 | `IID_IManagedStream` | `core/api/exports.cpp:731` 比较 |

`:37–45` 的旧 ResourceCache 值全在注释，不计第九条；注释说明为区分 WIC 与内部接口而更换，不当成运行结果。直接包含文字命中 `common/{effects,scanop}/precomp.hpp`、`common/shared/shared.h`、`core/api/api_include.h`，存在大小写写法区别。有效宏展开、唯一存储定义、跨项目实际链接及 QI 身份/引用计数仍 `NeedsEvidence`；后续核配置与接口实现，不凭文本边证明兼容或归并 owner。

支持 +1，方法 +0／+0；I04 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I05-P01：核 `WpfGfx/include/spec_string.h` 的使用配置、注解宏及消费者文字边，按条件分支划定支持窗。
