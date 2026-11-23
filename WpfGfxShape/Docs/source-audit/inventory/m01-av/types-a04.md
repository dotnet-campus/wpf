# M01 A04 类型与完整文件枚举

owner=M01；真实[queue-a A04](../../plans/m01-av/queue-a.md)唯一文件F041=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/MediaInstance.inl`，已全文读取1–25；声明包含者F040 MediaInstance.h:1–102、定义邻组F039 MediaInstance.cpp:1–127亦核读。revision/hash Unknown。

| 项目 | 证据与分类 |
|---|---|
| MediaInstance | F040:24–99具名类，A03所有；F041无新类，只提供该类两个inline定义，不重复造typeId |
| 显式方法全集 | F041:6–14 GetCompositionNotifier；16–24 GetMediaEventProxy，共2。逐签名见[方法页](methods-a04.md)及[复选框](../../checklists/m01-av/methods-a04.md) |
| 声明去重 | h:58–62对应M001，h:52–56对应M002；h:101包含F041；包含者不重复计定义 |
| 其他可执行项 | 全文无自由函数、构析、运算符、模板、lambda、嵌套/匿名类型、宏调用/宏定义、include或本地条件编译分支；显式定义2，无需额外方法分页 |
| 支持与宏边界 | F041无本地宏定义/生成include；所属类F040的DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR及precomp/SDK/DBG/架构传递配置仍Unknown，归A03支持门追踪，不在A04重复造宏产物方法。无本地分支不等于全配置闭包完成 |
| 候选入口 | C=`WpfGfxShape/Code/WpfGfxShape/`；MediaInstance.cs:1–36完整读取，Notifier:17、Events:16为属性候选切片。IndependentMediaIdentity.cs:1–84已核读入口，事件字段与独立identity不证明访问器全链映射；CandidateOnly全量Unknown |

本文件显式清单完整，完整配置闭包仍NeedsEvidence / MethodInventoryIncomplete，模块完整方法分母Unknown。新增known2不是Reviewed2。支持分类见[A03逐声明处置](../../reviews/m01-av/a03-support-disposition.md)。每方法状态只由[方法页](methods-a04.md)及[进度真源](../../reviews/m01-av/index.md)确定。

后续最小补证：宏定义与实际配置、原引用消费与候选活跃入口/Dispose后可达性、CandidateOnly双向对账。x86/x64/托管NotRun。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权；无源码修改或运行。
