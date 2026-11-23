# M01 B07 方法复选框第四页（M036–M037局部Reviewed）

与[inventory 004](../../inventory/m01-av/methods-b07-004.md)同2个唯一methodId；F080=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp`，F081同目录WmpStateEngine.h；声明去重，F082归B08。
source=SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告；mapping/finding=NeedsEvidence；x86/x64/托管NotRun。M037在[四方法报告](../../reviews/m01-av/M01-B07-M037-M040.md)写后全文回读才勾；前序候选来源为监督者转交前序审查核读记录，本轮定向复核界限见报告。非Equivalent/Passed/Confirmed/NotImplemented。

- [x] M01-F080-M036 `STDMETHODIMP CWmpStateEngine::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv)` — cpp:1255–1266；h:220–223；既有[报告M036](../../reviews/m01-av/M01-B07-M032-M036.md#m036--hrfindinterface)，不重复计数。
  - [ ] 验收gate：扩展钩子/公开QI、参数清零、错误优先级、IID身份引用及基类/ABI支持NeedsEvidence，见I017。
- [x] M01-F080-M037 `__override void CWmpStateEngine::Run(void)` — cpp:1278–1290（签名1278–1283）；h:228–232；[报告M037](../../reviews/m01-av/M01-B07-M037-M040.md#m037--run)。候选V Run 327–387、Enqueue 90–106及构造81–88精确签名见inventory/report，非全状态机映射。
  - [ ] 验收gate：单次状态处理与owner循环的调度/错误/重入/唤醒/关闭排空对应NeedsEvidence，见I017。

本页Reviewed2/known2、未审0；本批M037–M041仅Reviewed+5：M01 438→443/known515、已知未审72；B07 36→41/known113、未审72。known不增，支持不重计；Confirmed新增0、NotImplemented新增0。下一M042仅005签名清单，NotReviewed/NotReviewed，不扩审。

- [ ] 完整分母、宏/继承/ABI/配置/生成/隐式成员支持Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 精确候选映射及CandidateOnly双向闭包NeedsEvidence。
- [ ] B07全组目录完成：known113，完整分母Unknown。
- [ ] B07第二阶段完成：Reviewed41/known113；全部验收及B07/M01/全局父门未满足。

Stage3GlobalLocked：全部13模块第二阶段全局完成且另获授权前禁止修复。无委派、终端脚本、运行、构建测试或源码修改。
