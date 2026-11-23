# M01 类型分页 001：CompositionNotifier逻辑文件组

基准revision/hash=Unknown。owner=M01。范围仅F012/F013，两文件全文读取完成。
原始S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；候选C=`WpfGfxShape/Code/WpfGfxShape/`。
本页1个完整类型定义，模块类型分母Unknown / InventoryIncomplete；不将其他文件未枚举类型当0。

| typeId | 原限定名/种类 | 原定位 | 候选实际定位 | 状态 | 方法页 |
|---|---|---|---|---|---|
| M01-T-F013-CompositionNotifier | CompositionNotifier/class | S+CompositionNotifier.h:24–90；cpp:12–215 | C+Core/Av/CompositionNotifier.cs:9–108 | CandidateMapped / NotReviewed | [001](methods-001.md) |

## 非定义与声明登记（不重复类型分母）

- F013:22 `class MediaInstance;`：前置声明，实际定义待F040，归入口子域A。
- F013:89 `UniqueList<CMilSlaveVideo*>`：模板使用，不另计一个模板定义；UniqueList源F064–066待子域F。
- CMilSlaveVideo：M03/M02消费者依赖待owner定位，不从使用处复制类型/方法分母。
- F013:70–72 `CompositionNotifier(const CompositionNotifier&)`：私有仅声明，无本组定义，不计可执行分母；登记D001。
- F013:74–77 `CompositionNotifier& operator=(const CompositionNotifier&)`：私有仅声明，无本组定义，不计可执行分母；登记D002。
- 两个仅声明项未称NotImplemented；若后续发现跨文件定义，回填同键，不新建重复方法。
- 本组无静态成员函数/自由函数/COM导出/模板定义/显式条件分支定义；仅对本组已读源码成立。
- TRACEF/LogAVDataM等宏调用存在，生成函数数Unknown；统一挂接F004/F009/F028，不把宏调用本身逐次算方法。

## 去重与稳定键

methodId采用M01-F012-M001等固定流水号，签名变更须重开记录，不自动继承状态。
方法键=实际定义物理路径+限定类型+完整签名+分支default；头文件对应声明只交叉引用同ID。
可执行inline在h/inl实际定义文件单计；同一cpp模板定义与其声明合并，实例不自动算新方法。
显式不同条件分支另设键；宏无法展开与架构适用性未知分别保留Unknown，禁止填零。
构造/析构均纳入8个定义；仅声明D001/D002与隐式编译器成员不混入已定位定义数。
候选接口ICompositionVideoNotification（cs:3–7）是CandidateOnly边界，不增加原类型/方法分母。
候选完整新增方法清单尚未枚举；CandidateOnly总数Unknown。
