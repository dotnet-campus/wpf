# M11 文件级候选入口与NeedsEvidence

[入口](index.md) / [完整组队列](queue-001.md)。本页只建立文件级寻找入口，不逐方法、不读实现体、不认证等价。

## 搜索事实与边界

候选根 P=`WpfGfxShape/Code/WpfGfxShape`。
实际列目录：P/Common与P/Shared仅.gitkeep；P/Core/Common不存在。P/Core递归上限80被截断，不能据此推候选完整性或缺实现。
以下C1–C4均为该目录结果中实际存在的文件入口样本；职责关联是低置信度假设，未核签名/调用链。全部映射状态NeedsEvidence，不是CandidateMapped。
未做完整候选搜索，不记录NotImplemented；不把候选空镜像目录当作源合同已不存在。

| 入口键 | 实际候选文件（P下）或NeedsEvidence | 对应唯一组数字 | 缺什么、影响、下一动作 |
|---|---|---|---|
| C1 | Core/BoundsCheckProtection.cs | 055–062 | 缺缓冲读写合同与调用者；可能只是保护设施，不证明memreader/memwriter迁移；正式小批查类型/调用并逐定义映射 |
| C2 | Core/Direct3D9Factory.cs | 015–016 | 缺D3DLoader到工厂装载/失败/寿命链；公开D3D入口不证明等价；正式小批定位系统DLL解析与失败返回 |
| C3 | Core/Direct3D9DisplaySetManager.cs；Core/Direct3D9DisplaySetFactory.cs | 021–022 | 缺原display类型到候选snapshot/更新链；影响DPI/拓扑/失效；正式小批定位对象所有权与更新入口 |
| C4 | Core/Direct3D9HardwareCapabilities.cs；Core/ChannelGraphicsCapabilities.cs | 096–097 | 缺Tier阈值、注册表开关与消费者关联；影响可观察能力；正式小批静态追踪配置/输出，不借M08审查状态 |
| NE0 | NeedsEvidence；没有已确认文件入口 | 其余所有组 | 缺候选真实路径、类型、调用者及合同；影响覆盖与失败/清理行为；后续限定该单文件合同搜索候选Core/Abi，仍未知就保留NeedsEvidence |

## 逐组完整适用规则

清单每个M11-Fnnn唯一对应M11-Gnnn；采用下面互斥规则，不复制文件分母。
- G015–016→C2；G021–022→C3；G055–062→C1；G096–097→C4，共14组。
- G001–014、G017–020、G023–054、G063–095、G098–229→NE0，共215组。
- 14+215=229；每个组均有入口样本或明确NeedsEvidence。C1–C4本身也仍NeedsEvidence。
- 每个单文件均继承对应队列行风险/前置；同一候选可供多组寻找，不产生多个原methodId，不宣称多个原合同已映射。

## 证据需求细化（适用于NE0及样本关联）

| 文件域 | 缺少的最小证据 | 后续动作与影响 |
|---|---|---|
| core/common数学/矩形/色彩 | 原类型布局、浮点/舍入/退化输入与候选路径 | 先声明/定义定位，再单类或1–5方法；没有证据不能认定像素/矩阵合同一致 |
| core/common内存/容器/缓存 | 分配器配对、溢出/越界、池/栈寿命及线程归属 | 按分配→使用→失败→释放追踪一个小批；GC存在不替代原所有权证明 |
| core/common系统/初始化 | 模块来源、装载时机、COM工厂、HRESULT与清理链 | 只允许公开系统组件；禁止候选生产加载官方wpfgfx，查实际路径而非假设 |
| core/regkeys | 每文件值、作用域、消费者、WOW64视图 | 静态核文本并关联配置读取；本轮不读脚本正文、不导入注册表、不执行cmd |
| common/DynamicCall | DelayCall/ModuleHandle到候选解析及调用约定 | 记录装载/解析失败及句柄所有权，架构差异独立留格 |
| common/shared | 算术/CPU分支、COM/refcount、DPI/像素、错误转换、LUT来源 | h/cpp/inc定义去重并找候选实际合同；GammaLUTs.inc来源待核不直接标Generated |
| shared | 启动/退出、内存/锁、宏/inl、断言/计时/追踪是否可观察 | 从项目Include与分支开始，不能把Debug/Util自动排除或以托管替代为等价 |

方法source状态尚未实例化，不将物理文件定位直接升级SourceLocated。全模块MethodInventoryIncomplete / Unknown / NotReviewed / GateClosed；x86=NotRun，x64=NotRun。
