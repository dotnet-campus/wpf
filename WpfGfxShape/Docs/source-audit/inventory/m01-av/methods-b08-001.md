# M01 B08 / F082 四inline source inventory

唯一源：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/WmpStateEngine.inl`，完整1–98（含文件尾）已读，四显式inline定义；H=同目录WmpStateEngine.h，仅声明归B07/F081，定义唯一owner为B08/F082，不复制计入B07的113。

| 稳定ID | 精确签名（static来自头声明） | 完整定义；签名/体 | H声明 | source / candidate |
|---|---|---|---|---|
| M01-F082-M001 | `static inline bool CWmpStateEngine::IsStatePartOfSet(__in ActionState::Enum playerState, __in_ecount(cPlayerState) const ActionState::Enum *aPlayerState, __in int cPlayerState)` | 23–45；23–30/31–45 | 580–586 | Reviewed / Reviewed |
| M01-F082-M002 | `static inline bool CWmpStateEngine::EvrStateToIsEvrClockRunning(__in RenderState::Enum renderState)` | 47–71；47–52/53–71 | 574–578 | Reviewed / Reviewed |
| M01-F082-M003 | `static inline LONGLONG CWmpStateEngine::SecondsToTicks(__in double seconds)` | 73–81；73–78/79–81 | 602–606 | Reviewed / Reviewed |
| M01-F082-M004 | `inline HRESULT CWmpStateEngine::AddItem(__in CStateThreadItem *pItem)` | 83–95；83–88/89–95 | 67–71 | Reviewed / Reviewed |

[四独立段报告](../../reviews/m01-av/M01-B08-M001-M004.md)已实际创建并全文回读，Reviewed仅指报告实际source及有限candidate窗口。候选入口均在`WpfGfxShape/Code/WpfGfxShape/Core/Av/`：M001 IndependentMediaIdentity.cs6–39；M002 IndependentVideoPlaybackOwner.cs143–171/327–387；M003 IndependentAudioPlaybackOwner.cs30–61；M004 IndependentVideoPlaybackOwner.cs81–106/327–387。必要枚举、常量和声明见报告，不重复计方法。精确映射Unknown，mapping/finding=NeedsEvidence；SourceLocated不是Equivalent/Confirmed。

H588–594的WMPPlayState重载不是M001；见[B07四声明支持review](../../reviews/m01-av/M01-B07-declaration-support.md)。H816 include只做交叉引用，不另登记定义。M004为public，其余三项private；头声明不再计known。

本批known不增，Reviewed+4：M01 Reviewed515→519/known519，已知未审0；B07仍113/113；B08 Reviewed4/known4。完整模块及支持分母Unknown，MethodInventoryIncomplete / SupportClosureUnknown；Confirmed/NotImplemented新增0。
- [ ] 四方法验收、B08 Stage2父组及支持闭包。
- [ ] B07/M01及全13模块二阶段门。

Stage3GlobalLocked；全13模块二阶段完成且另获授权前不修复。x86/x64/托管NotRun。下一真实queue组名仅读：E01（d3ddevicewrapper.h），不展开。仅文档，无委派、终端脚本、运行、构建测试或源码修改。
