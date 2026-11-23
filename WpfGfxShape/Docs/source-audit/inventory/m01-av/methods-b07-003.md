# M01 B07 方法目录 003：public剩余小区

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=wmpstateengine.cpp，F081=WmpStateEngine.h；F082 inline归B08。E003原签名展开3个完整定义，头声明不重复计数；本轮仅M033–M035按已写且全文回读的[M032–M036报告](../../reviews/m01-av/M01-B07-M032-M036.md)登记局部source-review/candidate-review=Reviewed/Reviewed。候选前序证据来源为监督者转交前序审查子智能体核读记录（非用户证据确认），本轮必要源行复核范围见报告，不冒称全链核读。

所有行source=SourceLocated；mapping/finding=NeedsEvidence；x86/x64/托管NotRun；非Equivalent、Passed、Confirmed或NotImplemented。C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`；R=同目录VideoSlave.cs。

| methodId | 完整定义签名 | F080完整定义范围 | F081声明 | candidate精确签名/范围 | review(source/candidate) | mapping/finding |
|---|---|---|---|---|---|---|
| M01-F080-M033 | HRESULT CWmpStateEngine::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppISurfaceRenderer) | 1164–1183（签名1164–1168） | 205–208 | R:197–208 internal int GetSurfaceRenderer(out IVideoSurfaceRenderer? renderer)；178–195 internal int EndComposition()；player-provider映射未证，见[报告M033](../../reviews/m01-av/M01-B07-M032-M036.md#m033--getsurfacerenderer) | Reviewed/Reviewed | NeedsEvidence，I017 |
| M01-F080-M034 | void CWmpStateEngine::NeedUIFrameUpdate(void) | 1194–1201（签名1194–1198） | 210–213 | C:599–609 private int RequestUiFrame()；611–612 private static int UiFrame(nint self)；583–597 private void OnFrame(IndependentVideoPlaybackOwner owner, long timestamp)，见[报告M034](../../reviews/m01-av/M01-B07-M032-M036.md#m034--needuiframeupdate) | Reviewed/Reviewed | NeedsEvidence，I017 |
| M01-F080-M035 | HRESULT CWmpStateEngine::Shutdown(__in int placeholder) | 1212–1249（签名1212–1216） | 197–200 | C:959–960 private static int Shutdown(nint self)；819–863 private int BeginClose(bool terminal = false)；892–896 private Task CompleteCloseAsync(IndependentVideoPlaybackOwner? owner, Task pending, MediaEventProxy? events)，见[报告M035](../../reviews/m01-av/M01-B07-M032-M036.md#m035--shutdown) | Reviewed/Reviewed | NeedsEvidence，I017 |

本页known3 / Reviewed3 / NotReviewed0。本批M032–M036全计仅Reviewed+5：M01 433→438/known515、已知未审77；B07 31→36/known113、未审77，known不增。唯一下一真实未审004页M037 Run，cpp:1278–1290、h:228–232，不在本批扩审。Confirmed新增0、NotImplemented新增0。

唯一键owner F080 + CWmpStateEngine + 方法名/参数类型/限定；SAL与定义参数名保留，均非static、无const方法限定/默认参数；与M001–M032及F082去重。此段无显式#if/#else不代表宏、继承、ABI、配置、生成或支持闭包完成。完整分母和CandidateOnly双向闭包Unknown/NeedsEvidence；MethodInventoryIncomplete / SupportClosureUnknown。

[同号checklist](../../checklists/m01-av/methods-b07-003.md)；[I017](../../issues/m01-av/M01-AV-I017.md)；[当前索引](../../reviews/m01-av/index.md)。全部验收gate及支持/B07/M01/全局父门未勾。全部13模块第二阶段完成且另获修复授权前Stage3GlobalLocked。不修复，无委派、终端脚本、运行、构建测试或源码修改。

历史展开快照：E003 known+3，B07 known35/Reviewed0，M01 known434→437/Reviewed402；仅表示当时目录，不覆盖上述当前进度。
