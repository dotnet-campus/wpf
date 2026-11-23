# M01 B07 方法复选框第三页（局部Reviewed，非验收完成）

与[inventory 003](../../inventory/m01-av/methods-b07-003.md)同3个唯一methodId；F080=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp`，F081同目录WmpStateEngine.h；F082归B08，头声明不重复计数。
已实际创建并全文回读[M032–M036五独立段报告](../../reviews/m01-av/M01-B07-M032-M036.md)后登记下列局部source-review/candidate-review=Reviewed/Reviewed。source=SourceLocated；mapping/finding=NeedsEvidence，I017；x86/x64/托管NotRun。前序候选证据依监督者转交前序审查子智能体核读记录（非用户证据确认），本轮必要源行复核边界见报告，不冒称全链核读，不判Equivalent、Passed或NotImplemented。

- [x] M01-F080-M033 `HRESULT CWmpStateEngine::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppISurfaceRenderer)` — cpp:1164–1183，签名1164–1168；h:205–208；仅限[报告M033](../../reviews/m01-av/M01-B07-M032-M036.md#m033--getsurfacerenderer)，candidate精确签名/定位见inventory。
  - [ ] 验收gate：NeedsEvidence；player-provider映射、dummy/成功null、输出引用寿命及关闭错误对应待证。
- [x] M01-F080-M034 `void CWmpStateEngine::NeedUIFrameUpdate(void)` — cpp:1194–1201，签名1194–1198；h:210–213；仅限[报告M034](../../reviews/m01-av/M01-B07-M032-M036.md#m034--needuiframeupdate)。
  - [ ] 验收gate：NeedsEvidence；请求代合并/消费、无新帧与关闭竞态、错误及真正合成确认对应待证。
- [x] M01-F080-M035 `HRESULT CWmpStateEngine::Shutdown(__in int placeholder)` — cpp:1212–1249，签名1212–1216；h:197–200；仅限[报告M035](../../reviews/m01-av/M01-B07-M032-M036.md#m035--shutdown)。
  - [ ] 验收gate：NeedsEvidence；逻辑Closed与资源排空、注册引用、重复关闭、线程/事件及异步失败对应待证。

本页known3 / Reviewed3 / NotReviewed0。本批五项全计仅Reviewed+5：M01 433→438/known515、已知未审77；B07 31→36/known113、未审77；known不增、无重复计数。Confirmed新增0、NotImplemented新增0。唯一下一004页M037 Run，cpp:1278–1290、h:228–232，未审、不勾、不扩审。

- [ ] 支持、宏/配置/继承/ABI/生成及CandidateOnly双向闭包Unknown/NeedsEvidence。
- [ ] B07全组目录完成：known113，完整分母Unknown，MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] B07第二阶段完成：Reviewed36/known113、未审77；验收及B07/M01/全局父门均未满足，非Ready。

Stage3GlobalLocked：全部13模块第二阶段全局完成且另获授权前禁止修复。无委派、终端脚本、运行、构建测试或源码修改。
