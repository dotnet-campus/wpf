# F12 util.inl 完整四定义目录

真实[queue-f](../../plans/m01-av/queue-f.md)F12=M01-F071；source src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/util.inl1–81全文、util.h1–95全文已核读。实际四定义（三显式inline、一模板），四项头声明与F11交叉引用去重；h包含点、模板实例及SDK支持不重计。唯一键按物理定义顺序M001–M004，不按头声明顺序重排。

[完整签名及位置短页](methods-f12-001.md) · [类型/支持配置单列](types-f12.md) · [真实框](../../checklists/m01-av/methods-f12.md)。目录与四未勾框已先落盘全文回读；随后四完整体与candidate必要局部有限静态审查完成，四独立shortreport各自写后立即全文回读，才勾真实四框并同步唯一库存。当前F12 Reviewed4/known4，NotReviewed0；本次known与Reviewed各唯一增加4，F11不重计。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。动态全局数仅见[review index](../../reviews/m01-av/index.md)。

报告：[M001 HRESULT转换](../../reviews/m01-av/M01-F12-M001.md)、[M002 BSTR分配状态](../../reviews/m01-av/M01-F12-M002.md)、[M003释放清零模板](../../reviews/m01-av/M01-F12-M003.md)、[M004格式转换](../../reviews/m01-av/M01-F12-M004.md)。candidate实际必要局部为SystemMediaSource.cs12–29、IndependentMediaIdentity.cs950–956、Direct3D9Factory.cs250–256及269–275、MediaFoundationSample.cs495–547；各项精确归属与合同边界见报告。mapping=CandidateOnly / NeedsEvidence，F12-N01–N04均NeedsEvidence，Confirmed0。下一真实queue组仅名F13（F052 refdiagram.vsd），不展开、不新增known。

source四体无相互调用：HRESULT特殊值转换、BSTR分配状态、接口释放并清空、媒体格式Data1转换。名称不能替代实际签名/行为；候选仅有限必要局部，不展开其他组、不修复。F11九定义及支持引用不重计，宏、SDK、模板实例配置单列types不造方法。

- [ ] 支持/实际配置/声明闭包验收：Unknown。
- [ ] candidate映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F12/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

仅串行静态文档，x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理。不推等价、不等价或缺实现。
