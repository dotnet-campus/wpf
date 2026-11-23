# M11 foundation：文件级计划入口

## 状态与边界

- M11Ready / Stage1PlanReady / FileInventoryComplete；229物理文件，229唯一单文件组，5互斥物理子域，9个子目录。
- MethodInventoryIncomplete；方法分母Unknown；全部NotReviewed / NeedsEvidence；第二阶段GateClosed；x86=NotRun，x64=NotRun。
- 原始根 R=`src/Microsoft.DotNet.Wpf/src/WpfGfx`；唯一范围为R下 `core/common/**`（含exts）、`core/regkeys/**`、`common/DynamicCall/**`、`common/shared/**`、`shared/**`。
- [归属规则](../../inventory/ownership.md)。M13 common直属仅为R/common直属；不是core/common。R/exts属于M13，R/core/common/exts仍M11。
- revision/hash、候选dirty身份Unknown；本计划仅绑定实际列举路径，不宣称冻结二进制或语义等价。

## 精确分母与导航

| 页 | fileId / 唯一组数字范围 | 文件/组 | 分类 |
|---|---|---|---|
| [files-001](../../inventory/m11-foundation/files-001.md) | 001–103 | 103/103 | NE101 / Build2 |
| [files-002](../../inventory/m11-foundation/files-002.md) | 104–169 | 66/66 | NE55 / Build2 / Data8 / Tool1 |
| [files-003](../../inventory/m11-foundation/files-003.md) | 170–229 | 60/60 | NE55 / Build5 |

五范围分母为103+9+4+53+60=229，页分母103+66+60=229。
fileId M11-F001–229连续不重号，每行组M11-G同数字；229/229为文件规划覆盖，不是方法覆盖率。
NE=NeedsEvidence 211，Build9，Data8，Tool1；Handwritten/Generated/ThirdParty/Debug均未确认，不能推为不存在；排除0。

- [有限队列](queue-001.md)：每组确切文件由fileId回连，分区完整不重叠；列组内拆分顺序、风险、前置。
- [候选入口与缺证据](mapping.md)：全部文件级NeedsEvidence，不把目录缺失当NotImplemented。
- [依赖与门禁](dependencies.md)：共享定义去重、架构分支及后续证据合同。

## 已读证据与置信度

事实：五原始范围分别完整递归列目录，上限400/100/100/100/200，均未截断；文件路径及大小写来自本工作区，不采用网上列表。
core/common直属101+exts 2；shared子目录8；其他三范围无子目录。
候选实际目录读取：`WpfGfxShape/Code/WpfGfxShape/{Common,Shared}`仅.gitkeep；`Core/Common`不存在；`Core`递归上限80被截断，仅作为入口样本，绝不作为候选分母或缺实现证据。
实际见到候选Core文件：BoundsCheckProtection.cs、ChannelGraphicsCapabilities.cs、Direct3D9Factory.cs、Direct3D9DisplaySetManager.cs、Direct3D9DisplaySetFactory.cs、Direct3D9HardwareCapabilities.cs。
本轮未读原/候选实现体，未定位任何完整方法签名；未新增known method list、空方法页或review页。
职责/风险按路径及扩展名提出审查假设（低置信度），文件存在/归属与计数为目录事实（高置信度）。
规则已读：章程及两主题、source-audit工作流/模板/归属/源基准、README/module-index；恢复/对照页仅读当前摘要，历史运行证据不重查、不继承。

## 未决与交付

来源/生成/第三方头标记、构建条件、候选调用链与完整类型方法分母留后续小批；不妨碍阶段一文件计划Ready，但阻止方法/等价状态升级。
队列和mapping对全部组保留证据需求；数学边界、内存/COM寿命、锁/回调、失败路径、配置视图与DLL装载均为风险而非已确认缺陷。
本轮只写Docs；未构建、测试、发布、运行、执行终端或脚本、子委派、改源码、整理artifacts。
交付回读范围：三页files、本index、queue-001、mapping、dependencies、README、module-index共9份；修订处再次回读。
唯一后继阶段一任务：M12 m12-generation（codegen、tools、include/Generated、include/processed），由监督者串行分派；本轮不探索M12。
全部模块阶段一Ready并完成M13全根对账前不进入第二阶段；每正式小批先补完整方法分母，第三阶段才按独立问题修复。
