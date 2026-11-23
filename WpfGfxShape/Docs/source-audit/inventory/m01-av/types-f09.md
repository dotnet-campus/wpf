# F09 UniqueList 类型、归属及完整目录边界

依据[真实queue-f](../../plans/m01-av/queue-f.md)、[物理文件](files-002.md)、[唯一owner规则](../ownership.md)：F09=M01-F064 UniqueList.cpp + M01-F065 UniqueList.h；F10=M01-F066 UniqueList.inl。三者均core/av，唯一物理owner=M01，不因容器属于基础能力重分M11。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/。

实际全文读取S+core/av/UniqueList.cpp1–9、UniqueList.h1–57；为头56包含关系和声明归属，另全文读取UniqueList.inl1–141，仅作目录去重，不启动F10行为review。F09目录见[methods-f09](methods-f09.md)、[宏方法短分页001](methods-f09-001.md)及[真实框](../../checklists/m01-av/methods-f09.md)。

| 类型键 | 完整类型及原位置 | 目录边界 |
|---|---|---|
| M01-T-F065-UniqueList | `template <typename Type> class UniqueList`，h9–54 | 6个外层成员声明；定义均在F066 |
| M01-T-F065-UniqueList-Node | `UniqueList<Type>::Node : ListNodeT<Node>`，h31–40 | Node构造声明1；h33宏生成6体；字段Type instance不是方法 |

## 定义、模板、宏及仅声明去重

- F064 cpp6为precomp.hpp包含，cpp8 MtDefine为计量数据初始化/空展开，不是本地函数定义；显式本地函数体0，不推所有包含树或配置方法为0。
- F065 h13–50共7个普通成员声明，均已在F066找到定义，逐项完整签名/边界见目录。无本组独立手写inline体；不虚构copy/assignment声明、隐式特殊成员或模板具体实例。F066的7体不计入F09 known，不抢F10 owner。
- F065 h33 `DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(UniqueListNode))`：实际读取S+shared/util/UtilLib/MemUtils.h221–227，恰6个inline运算符；实例键F065-M001–M006归M01，宏定义物理owner=M11仅引用，不复制M11模板/函数方法分母。
- ListNodeT<Node>、List<Node>、WPFAlloc/WPFFree及precomp包含者均仅支持引用，不在本组计共享方法；普通模板按限定owner及参数类型登记一次，不按Type实参、返回类型、SAL或每个使用点重复计数。
- 实际读取S+shared/inc/AvalonDebugP.h192–245：PERFMETER分支MtExtern为extern数据、MtDefine为PERFMETERTAG初始化，另一分支为空；不新增方法键。DbgExMtRegister仅调用依赖，不变成本地定义。
- cpp/h/inl本地无显式条件编译分支；宏注解、PERFMETER、ProcessHeap、SDK、架构及真实包含/实例配置闭包仍Unknown。内联7体已定位不等于配置验收；不存在未定位普通声明被推为缺实现的结论。

## candidate及局部计数

queue粗入口为WpfGfxShape/Code/WpfGfxShape/Core/Av/StateThread.cs、CompositionNotifier.cs；仅文件级CandidateOnly / NeedsEvidence，尚未建立逐方法映射。有限source/candidate证据仅链接[首三宏M001–M003独立段报告](../../reviews/m01-av/M01-F09-M001-M003.md)及[末三宏M004–M006独立段报告](../../reviews/m01-av/M01-F09-M004-M006.md)，不在types复制审查正文。

当前登记仅链接[唯一review index](../../reviews/m01-av/index.md)、[唯一目录](methods-f09.md)、[六签名库存](methods-f09-001.md)和[六框](../../checklists/m01-av/methods-f09.md)，不在types复制动态计数。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率；F066交叉定位与M11支持定义不重计。下一仅名F10 / M01-F066 UniqueList.inl，不启动审查。

- [ ] 支持/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F09/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁、不修复。

仅串行静态文档；x86/x64/托管NotRun。无子委派、终端脚本、运行、源码修改或artifacts整理；不推等价、不等价或缺实现。
