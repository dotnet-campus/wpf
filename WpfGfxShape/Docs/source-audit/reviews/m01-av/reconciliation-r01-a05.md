# M01 R01 / A05 有限既有文档对账

范围：M01-F042 milav.cpp、M01-F043 milav.h，物理owner=M01。仅既有文档，不读取源码/候选正文、不委派、不运行、不新增方法审查、不修复。

已全文读取[queue-a](../../plans/m01-av/queue-a.md)、[types-a05](../../inventory/m01-av/types-a05.md)、[唯一方法库存](../../inventory/m01-av/methods-a05.md)、[真实Reviewed框](../../checklists/m01-av/methods-a05.md)及下表五份报告（含R/D续接专属段和结尾）；另核[物理库存](../../inventory/m01-av/files-001.md):53–54。source/candidate是既有报告证据范围，本次不重读源码、不认证revision/配置。

键：下表methodId均加完整前缀M01-F042-；精确签名/SAL/参数逐项与库存及真实框核同，短名不产生新键。四个显式定义展开五配置键，owner均F042；M004两键完整签名相同但条件不同。R=!(DBG&&PRERELEASE)，D=DBG&&PRERELEASE，互斥，不是五个同时执行的方法；普通Debug不能自动当D，实际构建适用性Unknown。

| methodId / 签名短名与条件 | 定义 / 声明 | 已全文读报告专属段、source边界及candidate Pending | I / K双向核 |
|---|---|---|---|
| M001 HRESULT AvDllInitialize(void) / default | cpp33–48 / internal.h90–93（跨组） | [M001](M01-A05-M001.md)source/candidate/结论：StateThread101–115、DLL attach50–71仅局部；候选SystemMediaModule.cs1–2占位、identity1–74、StateThread14–107、proxy24–39延迟Acquire线索。attach完整失败Cleanup、锁Init、实际启动/导出链Pending | 唯一SourceLocated/NeedsEvidence/Reviewed；同签名真实[x]链同报告；专属M001反查一致 |
| M002 void AvDllShutdown(void) / default | cpp59–67 / internal.h95–98（跨组） | [M002](M01-A05-M002.md)实际证据/结论：cpp49–104含本体、StateThread118–205；候选StateThread73–171单共享线程关闭。实际detach可达性、两线程/Release析构排空、WPP及loader-lock安全Pending | 唯一Reviewed / 同签名真实[x] / 专属M002反查一致 |
| M003 static HRESULT CMILAV::CreateMedia(CEventProxy*, bool, IMILMedia**) / default | cpp74–98 / h33–37 | [M003](M01-A05-M003.md)原/候选/结论：cpp完整体及h25–45；MediaExports1–60中11–23→SystemMediaSource1–59中12–29→identity1–74事件关联。实例/identity寿命、异常回滚、bool策略及生产导出全链Pending | 唯一Reviewed / 同签名真实[x] / 专属M003反查一致 |
| M004-R static HRESULT CMILAV::ChoosePlayer(MediaInstance*, bool, IMILMedia**) / R | cpp105–270 / h40–44 | [M004-R](M01-A05-M004-R.md)原完整体/候选/续接/结论：分段合并覆盖105–270，按R排除fake；MediaExports1–34、SystemMediaSource1–59、identity132–231及243–365，续接132–216/243–365。real失败无fallback；原WmpPlayer/所有权宏、canOpen策略、候选365后错误通知/排空Pending | 唯一Reviewed / 同签名且R条件真实[x] / 报告仅R键反查一致 |
| M004-D static HRESULT CMILAV::ChoosePlayer(MediaInstance*, bool, IMILMedia**) / D | cpp105–270 / h40–44 | [M004-D](M01-A05-M004-D.md)原完整体/候选/续接/结论：engine.cpp35–96/h40–49必要注册表上下文；默认real，查询成功且非DWORD或非零才fake；四参数默认100且复用dwDataSize，失败无相互回退。候选同R局部链，仅内存身份表/延迟音视频选择，非Windows注册表映射；实际DBG/PRERELEASE、fake参数/类型长度边界、宏所有权及候选错误闭包Pending | 唯一Reviewed / 同签名且D条件真实[x] / 报告仅D键反查一致 |

## 差集、声明支持与质量项

D=I=R报告键=K真实定义框={M01-F042-M001,M01-F042-M002,M01-F042-M003,M01-F042-M004-R,M01-F042-M004-D}。D−R、R−D、D−K、K−D为空仅限上述五配置键；R/D各有独立报告专属段和真实框，不合并计审，不声称同时执行。报告存在不等于证据齐：上表每项source支持不足和candidate未证均保留Pending / NeedsEvidence I009。

F043两个CMILAV声明与cpp去重；NoDllRefCount两inline及RealComObject十二模板定义转A06/F044（14关联定义，不增A05 known/Reviewed）；包含者h159不复制定义。h141–143禁复制、h145–148赋值仅DeclarationOnly / NonCopyableSupport；全树定义/使用未知，不推NotImplemented。跨组internal.h声明不新增fileId，非本组定义不列缺实现。支持S01–S06均真实[ ]，本账不改：声明/包含者闭包、宏/生成producer-consumer、导出/ABI/架构、候选双向全量、问题验收未满足。

质量Pending：physical inventory F042/F043仍NE / P / 待建，与方法库存五Reviewed陈旧不一致，单列不修库存；报告/库存206历史累计及早期“下一未审”不作当前调度，当前仅index1026。源码本体陈述不能替代IFC/RRETURN/引用宏、PCH/tmh/WPP、锁/创建失败输出与实际链接配置证据；revision/hash Unknown。types中A06尚未审的时点陈述本次仅作owner转引，不认证A06当前状态。

原→候选五键各项仍Pending；候选→原生产入口、所有候选新增/CandidateOnly完整清单及反向闭包Unknown，不填0、不关闭NeedsEvidence。最小后续证据：固定实际配置下attach/detach与公开工厂链、输出引用/失败时点、fake配置及参数边界、异步错误通知与排空；本次不读取源码或执行验证。

- [x] A05四显式定义/五互斥配置键的有限既有文档双向对账完成。
- [ ] A05完整覆盖/声明支持/配置/候选验收：Unknown / Pending / NeedsEvidence。

A05仍5/5配置键，本次新增known0/Reviewed0；M01仍1026/1026，完整分母Unknown / MethodInventoryIncomplete。I009及其他NeedsEvidence保持未关闭。x86/x64/托管NotRun；全部13模块第二阶段完成且另获授权前Stage3GlobalLocked，不修复。
