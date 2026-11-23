# C07 F025 inline目录

F025=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/EvrPresenter.inl`，实际全文读取1–140（至EOF），逐体计数8，不沿用C06预测。头F024=`EvrPresenter.h`，八声明实际核读h287–309、418–422、462–482、673–677，h715包含本inl。

owner只有EvrPresenter（5体）与嵌套EvrPresenter::AVSurfaceRenderer（3体）；本inl无新增类型定义、宏实例或其他方法。静态5、非静态3；GetSampleScheduler返回引用、CurrentRenderDevice返回裸指针，均不得另计类型或方法。

完整签名/定义及体边界见[methods-c07](methods-c07.md)，真实框见[checklist](../../checklists/m01-av/methods-c07.md)。按限定owner+参数类型去重，SAL/返回类型/inline/static不产生额外键。对照[C06头闭包](c06-header-closure.md)：八项在那里仅交叉登记且明确排除于C06 known94，不重复其83个cpp或11个宏体；ProcessSamplesData构造属于F023，不是F025。头中两个普通仅声明及四个禁复制声明不在C07增known。

首次目录历史：known8、Reviewed0、NotReviewed8；M01 known990→998、Reviewed990不变。当前方法状态只以[methods-c07](methods-c07.md)及真实框为准，不在types重复可变计数；known仅已展开M01局部，不是完整分母或覆盖率。完整分母Unknown / MethodInventoryIncomplete。

独立报告：[M001 IsSoftwareFallbackError](../../reviews/m01-av/M01-C07-M001.md)、[M002 IsMandatorySoftwareFallbackError](../../reviews/m01-av/M01-C07-M002.md)、[M003 GetSampleScheduler](../../reviews/m01-av/M01-C07-M003.md)、[M004 CheckForShutdown](../../reviews/m01-av/M01-C07-M004.md)、[M005 CurrentRenderDevice](../../reviews/m01-av/M01-C07-M005.md)、[M006 FallbackToSoftwareIfNecessary](../../reviews/m01-av/M01-C07-M006.md)、[M007 IsTransientError](../../reviews/m01-av/M01-C07-M007.md)、[M008 TreatNonSoftwareFallbackErrorAsUnknownHardwareError](../../reviews/m01-av/M01-C07-M008.md)（M005–M008逐文件实际写后立即全文回读；有限静态Reviewed，CandidateOnly / NeedsEvidence；既有报告不重计）。

候选粗入口：WpfGfxShape/Code/WpfGfxShape/Core/VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs；CandidateOnly / NeedsEvidence，非已证一一映射。八方法入口均NeedsEvidence，不据未映射推缺实现。

- [ ] 支持/实际配置/声明闭包验收：Unknown。
- [ ] candidate映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] C07/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

仅串行静态文档；x86/x64/托管NotRun，无委派、终端脚本、运行、源码修改或artifacts整理。
