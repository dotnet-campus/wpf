# M02-S2-Q16：生成资源工厂证据账

[方法清单](../../checklists/m02-composition/methods-q16.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/E/Q16。

<a id="q16-b01"></a>
## B01 · F028:M001 Create（独占）

已读 `core/uce/generated_resource_factory.cpp:1–350`、配对声明 `generated_resource_factory.h:31–36`；`uce.h:46` 包含头，`codegen/mcg/generators/resourcefactory.cs:76,119` 定位同名生成输出与 Create 模板，实际构建绑定待证。

- `cpp:19–31,336–349`：按类型构造；未知类型诊断并经 IFC 返回 malformed，不写输出。已知类型若分配返回空由 IFCOOM 报失败，也不写输出；非空先 AddRef 再写输出，本方法不写句柄表、不初始化对象。`htslave.cpp:48–86` 是分配槽、调用工厂、初始化并转交引用的直接边，非本定义，不重计；实际 allocator 的失败模式与外层清理待证。
- `cpp:32–335`：从 MediaPlayer 到 D3DImage 的 76 个连续 case（每 4 行一个，无额外条件分派）；构造共同接收 composition。MaterialGroup、Transform3DGroup、TransformGroup、GeometryGroup、CombinedGeometry、VisualBrush、BitmapCacheBrush、DrawingGroup 另传 pHTable（84、100、212、248、252、280、284、312 行），其余不传；不展开构造器。
- 候选 `GeneratedValueResources.cs:241–326` 的工厂按类型构造、未知类型写 null 后返回 malformed；`GeneratedProtocol.cs:639–666` 先查槽约束，可给 MediaPlayer 注入上下文，成功后入表；原版 EtwEventResource 为专用类，候选工厂建通用对象。候选工厂本体未见将分配异常转换为 HRESULT，也没有对应的显式 AddRef 交接；不要把调用方策略当成工厂本体。

判据：已知类型对账具体类型和构造上下文（特别是八条表参数分支）；以预设输出核未知类型的输出是否被改写；分配失败分别核 HRESULT/异常、输出、槽和引用；区分 ETW 创建成功与后续事件能力。生产枚举/ABI、失败清理和引用等价仍待证，不把静态差异升级为正式验收。四格 NotRun，Stage3GlobalLocked。

<a id="q16-b02"></a>
## B02 · F029:M001 类内虚析构

[签名](../../checklists/m02-composition/methods-q16.md#q16-b02)。`generated_resource_factory.h:18–37`：私有虚析构在 24 行定义，空体、无成员声明或基类列表，无条件分支、资源释放、错误返回或回调。生成模板 `resourcefactory.cs:162–168` 同样发出私有空虚析构；配对的静态 `Create` 声明并非析构调用。对原生 WpfGfx 搜索构造、继承、析构及限定引用，实际消费命中 `htslave.cpp:55` 的静态 Create，未定位工厂实例生命周期，不能判二进制虚槽不存在。

候选直接工厂 `GeneratedValueResources.cs:241–326` 按 B01 的静态入口创建资源，不显示对应工厂实例销毁；资源释放不算此虚析构映射。判据：实际生产绑定若存在工厂实例/虚槽，核释放边及两架构 ABI；否则通过生成和链接证据记录仅静态入口。无运行结论，正式绑定待证。

<a id="q16-reconciliation"></a>
## 局部静态对账

[队列](../../plans/m02-composition/queue-001.md#L27)、[物理登记](../../inventory/m02-composition/files-001.md#L40)与[清单](../../checklists/m02-composition/methods-q16.md)同为 F028/F029；Create 只归 F028，F029 只登记虚析构且其 Create 声明回连 F028。两框均有审查锚点，无未审已登记定义。`uce.h`、生成器、构造器及调用者是引用证据，不迁入本组。实际生成产物/PCH/项目绑定、枚举及 ABI、析构虚槽、分配失败与外层清理仍待证；不勾正式门。
