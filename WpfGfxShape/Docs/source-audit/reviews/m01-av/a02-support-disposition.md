# A02 支持分类处置（非新增方法审查）

来源：[types-a02](../../inventory/m01-av/types-a02.md)、[methods-a02](../../inventory/m01-av/methods-a02.md)、[真实queue A02](../../plans/m01-av/queue-a.md)。本次实际读取方法框及支持门、类型分类、方法表可见段；重读avloader.cpp:19–153、698–851、862–900与avloader.h:1–75，候选SystemMediaModule.cs:1–2完整读取。沿用既有27定义去重清单，不声称本次重新审查27方法。

## 有限分类账

| ID | 支持项与证据 | 分类处置 | 未决边界/最小补证 |
|---|---|---|---|
| S01 | h:32–68的13个static声明；cpp:33–71内部14声明；既有methods-a02逐行定义关联 | DeclarationMatched：27声明不重复增加27唯一定义分母；ppBuffer/ppIMFBuffer参数名差异不拆重载 | 不认证宏引入的额外声明 |
| S02 | h:26 class CEvrFilterWrapper；cpp:75–96四个函数指针typedef | ForwardDeclaration / FunctionPointerTypeOnly：不按可执行方法审查、不新计定义 | typedef所指目标的外部ABI与驻留归S05 |
| S03 | 既有完整文件分类记录无本地inline定义；cpp:26–27仅include precomp.hpp/avloader.tmh | LocalInlineNoneRecorded / GeneratedInclude：不虚构inline方法；include不等于零生成体 | 生成及预编译头闭包归S04；本次未重新全读cpp |
| S04 | Assert、TRACEFID、RRETURN、IGNORE_HR、IFC、TW32、LogAVDataX、TEXT、SAL与SDK；avloader.tmh | MacroConfigurationNeedsEvidence：本地方法无显式条件变体不代表DBG/SDK/x86/x64宏闭包完成 | 固定revision、SDK与各配置，追踪宏定义、tmh生成来源及产生的可执行成员；本轮不展开无限追踪、不运行 |
| S05 | cpp:116–118全局对象/标志；698–724/735–762锁内LoadLibrary；831–851/862–880 FreeLibrary；882–897锁内CoCreateInstance；已有定义审查记录的GetProcAddress和函数指针消费 | ExternalDependency / GlobalLifetimeNeedsEvidence：不是本组新方法；全局变量不新增自由函数；只证明依赖入口存在 | 补CGuard/CCriticalSection合同、启动退出排空、COM对象/函数指针驻留与错误传播调用链，不能以S_OK认定系统卸载成功 |
| S06 | queue A02唯一候选SystemMediaModule.cs完整仅2行注释，明确retired/无loader或callable fallback | CandidateEntryInspected：该文件显式可调用方法0，文件局部CandidateOnly=0；不是逐方法映射、不是全候选域零方法证明 | 在实际消费路径建立27原方法到候选合同/替代所有者及反向CandidateOnly台账；全量待证，不据占位推NotImplemented |

## 分类完成与验收分开

S01–S03、S06的上述有限分类已有文本证据，可勾分类子框；S04/S05/S06的全量合同门独立未勾。没有Equivalent、Passed或新增Confirmed结论；I007仍NeedsEvidence，问题7、Confirmed0、NotImplemented0。仅完成支持项列账，不宣称A02支持闭包完成，不增加Reviewed或known。

续接回读补记：本次已实际完整回读本页、methods-a02支持门及末尾续接，并核读review index当前续接；S01–S06分类勾选与四个未勾闭包/父门一致。仅补回读记录，不新增A02方法审查或扩大支持调查；下一串行A03 M001。

A02 27/known27 Reviewed保留；M01 Reviewed193。支持待证独立保存后允许按queue继续A03完整枚举，不让配置宏调查无限占据调度。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。x86/x64/托管NotRun；无委派、终端、脚本、运行、构建、测试、源码修改或修复。
