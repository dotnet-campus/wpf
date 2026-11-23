# M01 F03 / F028 frewpp.ini 支持合同静态记录

完整读取 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/frewpp.ini` 1–5（EOF）；唯一scope owner=M01-F028。五行是WPP配置指令，不是C++函数定义；FUNC名称不等于有方法体，本地函数体0仅限本配置文本，经分类后确认。生成宏/实体数及实际展开Unknown，不能填生成0或增加known/定义Reviewed。

| 支持项 | 全文合同 | 来源/依赖及边界 |
|---|---|---|
| F03-S01 TRACEF | 1行FUNC TRACEF(PHR);；2行USESUFFIX(TRACEF, "<->: %!FUNC!    [%u, %p]", m_uiID, this); | PHR为配置参数；suffix引用m_uiID/this及WPP FUNC格式；真实宏签名/调用环境由工具及扫描头决定，未生成 |
| F03-S02 TRACEFID | 4行FUNC TRACEFID(ID, PHR);；5行USESUFFIX(TRACEFID, "<->: %!FUNC!    [%u,]", ID); | ID/PHR为配置参数；只登记文本，不当成两个函数定义/行为Reviewed |
| F03-S03 构建producer/consumer | 已完整读取F01 av.targets：6行Release赋本文件为WppAdditionalConfigurationFile，24行非空才追加-ini，27行TraceWpp调用；扫描avtrace.h，输出IntermediateOutputPath下tmh | F01是调用合同owner，F04是扫描头owner，F02提供项目项；Debug并未在F01该条件赋此文件，不断言外部属性覆盖后一定不用。工具/SDK/配置版本及生成消费者闭包Unknown |
| F03-S04 candidate/共享scope | queue-f只给Core/Av目录级WPP候选入口 | 未读候选；跨M11/M12宏支持只引用owner，不复制定义；候选trace语义/构建替代NeedsEvidence |

[支持框](../../checklists/m01-av/support-f03.md)。本配置全文分类及有限生成合同登记完成；来源revision/hash/dirty、实际宏签名、生成实体及候选双向映射Unknown / NeedsEvidence。Confirmed新增0，不推等价、不等价或缺实现；父验收未勾。M01 Reviewed1024/known1024不变，完整分母Unknown / MethodInventoryIncomplete。

后继F04 / F008 avtrace.cpp、F009 avtrace.h，先全文分类/声明宏盘点；若有方法体仅建清单未审。x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权前不修复。
