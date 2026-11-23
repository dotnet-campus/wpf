# M01 B08 四inline checklist

[inventory精确签名与source边界](../../inventory/m01-av/methods-b08-001.md)。[四独立段报告](../../reviews/m01-av/M01-B08-M001-M004.md)已实际创建并全文回读后勾下列Reviewed子框；F082完整1–98已读，H声明跨组去重。source/candidate Reviewed只代表报告实际静态窗口，不代表映射或验收。候选路径相对`WpfGfxShape/Code/WpfGfxShape/Core/Av/`。

- [ ] M01-F082-M001 IsStatePartOfSet(ActionState::Enum, const ActionState::Enum*, int) 方法验收
  - [x] source Reviewed：23–45 / H580–586；playerstate.h23–36
  - [x] candidate Reviewed：IndependentMediaIdentity.cs6–39
- [ ] M01-F082-M002 EvrStateToIsEvrClockRunning(RenderState::Enum) 方法验收
  - [x] source Reviewed：47–71 / H574–578；EvrPresenter.h31–41
  - [x] candidate Reviewed：IndependentVideoPlaybackOwner.cs143–171/327–387
- [ ] M01-F082-M003 SecondsToTicks(double) 方法验收
  - [x] source Reviewed：73–81 / H602–606；globals.h28–36
  - [x] candidate Reviewed：IndependentAudioPlaybackOwner.cs30–61
- [ ] M01-F082-M004 AddItem(CStateThreadItem*) 方法验收
  - [x] source Reviewed：83–95 / H47及63–71
  - [x] candidate Reviewed：IndependentVideoPlaybackOwner.cs81–106/327–387

- [x] F082四定义inventory与头声明去重分类已完成。
- [ ] B08 Stage2父组：支持、合同、候选精确映射及反向闭包待证。
- [ ] B07 Stage2父组：四声明已有限分类而支持Unknown。
- [ ] M01及全部13模块二阶段完成。

当前M01 Reviewed519/known519，B08 Reviewed4/known4；B07 Reviewed113/known113。known不增，Reviewed+4；完整分母与父支持仍Unknown，MethodInventoryIncomplete / SupportClosureUnknown。Confirmed/NotImplemented新增0；精确mapping Unknown，mapping/finding=NeedsEvidence，补证归[I017](../../issues/m01-av/M01-AV-I017.md)。Stage3GlobalLocked至全13模块二阶段全部结束且另获授权前不修复；x86/x64/托管NotRun。仅文档，无运行、构建测试、委派、终端脚本、源码修改或artifacts整理。下一真实queue组名仅读：E01（d3ddevicewrapper.h），不展开。
