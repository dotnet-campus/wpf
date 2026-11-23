# F12 util.inl 类型与支持配置

真实[queue-f](../../plans/m01-av/queue-f.md)：F12=M01-F071 util.inl，物理owner=M01；source根src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。已完整读取util.inl1–81及util.h1–95。局部实际四定义：三显式inline自由函数、一函数模板；无本地类/命名空间/额外lambda定义。模板不按实例或包含点复制。不是四个显式inline关键字。

[完整目录](methods-f12.md) · [四完整签名短页](methods-f12-001.md) · [真实框](../../checklists/m01-av/methods-f12.md)。初始四项NotReviewed，目录读取不算Reviewed；现已逐份全文回读既有四报告并核对真实框/唯一库存：F12 Reviewed4/known4，NotReviewed0，不重复新增计数。

四独立报告：[M001](../../reviews/m01-av/M01-F12-M001.md)、[M002](../../reviews/m01-av/M01-F12-M002.md)、[M003](../../reviews/m01-av/M01-F12-M003.md)、[M004](../../reviews/m01-av/M01-F12-M004.md)。mapping=CandidateOnly / NeedsEvidence；F12-N01–N04均NeedsEvidence，Confirmed0。全局唯一计数见[review索引](../../reviews/m01-av/index.md)，不以局部known推全模块覆盖。

## 支持配置单列

- h26–30、42–47、69–73、79–83仅声明；h94包含inl，不在F070重复计定义。[F11](methods-f11.md)九定义不重计，四项原交叉引用现在归F071。
- inl无本地条件编译、宏定义或额外类型定义；h24 pragma once、h75–77 COUNTOF条件宏、h85–91 IFCN语句宏为支持边界，不新增方法。
- HRESULT、PCWSTR、BSTR、D3DFORMAT、IMFVideoMediaType、MFVIDEOFORMAT、GUID及模板T仅外部类型/约束引用；SysAllocString、Release、GetVideoFormat及错误常量为支持引用，不复制SDK或其他owner定义。
- SDK/SAL/调用约定、NS_S_WMPCORE_COMMAND_NOT_AVAILABLE/WGXERR_AV_UNEXPECTEDWMPFAILURE具体值、BSTR分配器、模板实例集、真实包含树和x86/x64实际配置闭包Unknown；无本地条件不等于配置已验收。共享支持按物理owner归M11或其他模块，未广查实现。

candidate粗入口按queue为Core/Av/SystemMediaModule.cs（1–2仅退休占位）及SystemMediaSource.cs（完整1–59已读）；逐方法映射NeedsEvidence，不从占位推缺实现。精确局部证据已落上述四份独立报告；本轮仅核既有文档，不新读方法行为。

- [ ] 支持/配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及问题验收：NeedsEvidence。
- [ ] F12/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

仅串行静态文档；x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理。不推等价、不等价或缺实现。完整分母Unknown / MethodInventoryIncomplete。
