# C04 PresenterWrapper 完整本地清单

owner=M01；queue-c C04：F050=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/PresenterWrapper.cpp`，F051=同目录`PresenterWrapper.h`。实读cpp1–177、175–307（覆盖全部307行），h1–97全文。revision/hash Unknown。

唯一显式类型PresenterWrapper（h7–94），无显式基类；字段为UINT id、CCriticalSection锁、三个bool状态、EvrPresenterObj指针。CCriticalSection/EvrPresenterObj/IAVSurfaceRenderer是外部支持，不另计本地类型方法。

| 本地目录 | 方法数量 | 真实完整签名框 |
|---|---|---|
| [001 M001–M007](methods-c04-001.md) | 7 | [001](../../checklists/m01-av/methods-c04-001.md) |
| [002 M008–M013](methods-c04-002.md) | 6 | [002](../../checklists/m01-av/methods-c04-002.md) |

本地InventoryComplete=13显式cpp定义；h共13对应声明按限定名/参数去重，额外仅声明0、手写inline0、模板0、本地方法生成宏调用0、文本条件编译分支0。隐式特殊成员和继承/外部支持不计显式体；未由此证明整个包含链或实际配置完整。TRACEF、RRETURN、IFC、EXPECT_SUCCESS、SetInterface、ReplaceInterface、ReleaseInterface是体内支持调用，非新增本地方法。cpp包含precomp.hpp与PresenterWrapper.tmh；实际生成trace和构建配置Unknown，不臆造配置副本。

A=`WpfGfxShape/Code/WpfGfxShape/Core/Av/VideoComposition.cs`；B=同目录`VideoSlave.cs`。各方法登记候选实际入口或NeedsEvidence；没有已证逐方法替代映射。枚举不等于行为审查。
有限静态Reviewed证据仅链接既有独立报告及内嵌N01：[M001](../../reviews/m01-av/M01-C04-M001.md)、[M002](../../reviews/m01-av/M01-C04-M002.md)、[M003](../../reviews/m01-av/M01-C04-M003.md)。另有既有报告[M004](../../reviews/m01-av/M01-C04-M004.md)、[M005](../../reviews/m01-av/M01-C04-M005.md)、[M006](../../reviews/m01-av/M01-C04-M006.md)。M002–M006已逐份全文回读并核对真实签名，真实框与库存已登记。新增有限静态报告[M007](../../reviews/m01-av/M01-C04-M007.md)、[M008](../../reviews/m01-av/M01-C04-M008.md)均先实际写入、全文回读，再勾真实签名框并同步库存；既有报告[M009](../../reviews/m01-av/M01-C04-M009.md)、[M010](../../reviews/m01-av/M01-C04-M010.md)、[M011](../../reviews/m01-av/M01-C04-M011.md)已逐份全文回读并核对真实签名，再补勾真实框及同步库存/index；新增有限静态报告[M012 DisplayHeight](../../reviews/m01-av/M01-C04-M012.md)、[M013 SetPresenter](../../reviews/m01-av/M01-C04-M013.md)均先实际写入并全文回读，再勾真实签名框并同步库存/index；C04全部本地显式方法完成有限静态登记，不代表支持闭包或父验收完成。C05保留未展开。候选保持CandidateOnly / NeedsEvidence、Confirmed0，必要支持不增计Reviewed。当前累计及唯一下一个真实签名仅见[review index](../../reviews/m01-av/index.md)，本页不复制可变计数。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。
- [ ] 实际宏配置/包含链/支持闭包：Unknown。
- [ ] 候选映射/问题验收：NeedsEvidence。
- [ ] C04/M01/全部13模块第二阶段父验收：Unknown。

x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。不推Equivalent、不等价、NotImplemented或缺实现；不修复、不运行、不修改源码。
