# M02 物理文件清单 001

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`，表中路径拼接S，保留实际大小写；owner全部M02。
递归maxResults=300、非递归maxResults=200两次枚举一致，无子目录、无截断，共91物理文件。
本页F001–F045共45行；[后页](files-002.md)46行；fileId与物理路径一一对应。
分类：NE=NeedsEvidence（内容/来源待核，继续纳入扫描）；G=Generated（已读自动生成标记）；B=Build；D=Data。
用途是排程标签，不凭扩展名认定手写或排除。NE与G均保留方法枚举义务；B/D不作手写方法分母，仍核配置合同。
未展开组默认 review=NotReviewed；Q03–Q08 方法状态见签名清单，正式组门未勾。本页 mapping=NeedsEvidence；execution-x86/x64=NotRun。
除 Q03–Q08 已展开外，方法枚举 Pending、数量 Unknown；模块分母仍 Unknown。组号对应计划队列，不是审查授权。

| fileId | 原始物理路径（S+） | 分类 | 用途/纳入依据 | 唯一组 |
|---|---|---|---|---|
| M02-F001 | alphamaskwrapper.cpp | NE | 遮罩入口待核 | Q01 |
| M02-F002 | alphamaskwrapper.h | NE | 遮罩声明/内联待核 | Q01 |
| M02-F003 | apifunc.cpp | NE | 39 个原定义均静态 Reviewed；支持 2/2，正式验收待证 | [Q02 静态对账](../../checklists/m02-composition/methods-q02.md#q02-reconciliation) |
| M02-F004 | clientchannel.cpp | NE | 25 个独立定义均静态 Reviewed；正式验收待证 | [Q03 F004 签名](../../checklists/m02-composition/methods-q03.md) |
| M02-F005 | clientchannel.h | NE | 18 个独立定义均静态 Reviewed；配对声明不重计，支持配置已登记，正式验收待证 | [Q03 F005 签名与支持](../../checklists/m02-composition/methods-q03-f005.md) |
| M02-F006 | clientchanneltables.cpp | NE | 8 个显式定义，8/8 静态 Reviewed；正式验收待证 | [Q04 签名与支持项](../../checklists/m02-composition/methods-q04.md) |
| M02-F007 | clientchanneltables.h | NE | 0 个本地显式定义；声明回连，宏/布局支持项已登记 | [Q04 签名与支持项](../../checklists/m02-composition/methods-q04.md) |
| M02-F008 | clipstack.cpp | NE | 5 个类外定义，5/5 静态 Reviewed、0 未审；包含及宏支持已登记，正式验收待证 | [Q05 签名与支持](../../checklists/m02-composition/methods-q05.md) |
| M02-F009 | clipstack.h | NE | 10 个类内定义，10/10 静态 Reviewed、0 未审；5 条配对声明不重计，含显式虚析构及模板包装；[成员、计量与堆静态补证](../../checklists/m02-composition/methods-q05.md#member-meter-heap-support)已交付，正式验收待证 | [Q05 签名与支持](../../checklists/m02-composition/methods-q05.md) |
| M02-F010 | cmdbatch.cpp | NE | 5 个独立定义；5 静态 Reviewed，0 未审；构建/计量静态支持已登记，实际配置及绑定待证 | [Q06 签名](../../checklists/m02-composition/methods-q06.md) |
| M02-F011 | cmdbatch.h | NE | 11 个独立定义（6 宏生成 + 5 类内）；11 静态 Reviewed，0 未审；配对声明只回连，纯虚声明不计定义；正式支持/映射仍待证 | [Q06 签名与支持对账](../../checklists/m02-composition/methods-q06.md#support-evidence-reconciliation-next) |
| M02-F012 | compatsettings.h | NE | 3 个类内 `inline` 定义（含显式构造）；3 静态 Reviewed、0 未审；成员初值和包含配置另记支持 | [Q07 签名与支持](../../checklists/m02-composition/methods-q07.md) |
| M02-F013 | composition.cpp | NE | 45 个类外定义；45 静态 Reviewed，0 未审；条件与生成包含已登记，正式支持/映射待证 | [Q08 F013 签名](../../checklists/m02-composition/methods-q08-f013.md) |
| M02-F014 | composition.h | NE | 19 个定义（11 类内、8 宏生成）；19 静态 Reviewed，0 未审；配对声明不重计，正式支持/映射待证 | [Q08 F014 签名](../../checklists/m02-composition/methods-q08-f014.md) |
| M02-F015 | connection.cpp | NE | 12 个类外定义，12 静态 Reviewed（B01–B03、B09–B16），余 0，仅静态方法完成；计量/包含支持待证 | [Q09 签名及支持](../../checklists/m02-composition/methods-q09.md) |
| M02-F016 | connection.h | NE | 12 个定义（9 宏、1 类内、2 自由函数），12 静态 Reviewed（B04–B08），余 0，仅静态方法完成；配对声明不重计 | [Q09 签名及支持](../../checklists/m02-composition/methods-q09.md) |
| M02-F017 | connectioncontext.cpp | NE | 15 个类外定义，15 静态 Reviewed（B01、B06–B16），余 0，仅方法静态完成；包含、计量待证 | [Q10 签名及支持](../../checklists/m02-composition/methods-q10.md) |
| M02-F018 | connectioncontext.h | NE | 9 个宏实例，9 静态 Reviewed（B02–B05），余 0，仅静态方法完成；声明不重计 | [Q10 签名及支持](../../checklists/m02-composition/methods-q10.md) |
| M02-F019 | crossthreadcomposition.cpp | NE | 15 个类外定义，15 静态 Reviewed（B01–B02、B06–B18），余 0，仅方法静态完成；日志/PCH 待证 | [Q11 签名及支持](../../checklists/m02-composition/methods-q11.md) |
| M02-F020 | crossthreadcomposition.h | NE | 8 个宏实例，8 静态 Reviewed（B03–B05），余 0，仅静态方法完成；声明不重计 | [Q11 签名及支持](../../checklists/m02-composition/methods-q11.md) |
| M02-F021 | dirtyregion.cpp | NE | 16 个定义（13 成员、3 自由函数），16 静态 Reviewed（B01–B02、B05–B14），余 0，仅方法静态完成；构建/统计待证 | [Q12 签名及支持](../../checklists/m02-composition/methods-q12.md) |
| M02-F022 | dirtyregion.h | NE | 10 个定义（6 宏、3 访问器、1 嵌套构造），10 静态 Reviewed（B03–B07），余 0，仅方法静态完成；声明不重计 | [Q12 签名及支持](../../checklists/m02-composition/methods-q12.md) |
| M02-F023 | DpiProvider.cpp | NE | 5 类外定义，5 静态 Reviewed（B02–B04），仅方法静态完成；保留物理大小写 | [Q13](../../checklists/m02-composition/methods-q13.md) |
| M02-F024 | DpiProvider.h | NE | 2 类内定义，2 静态 Reviewed（B01）；接口与宏类头不重计 | [Q13](../../checklists/m02-composition/methods-q13.md) |
| M02-F025 | drawingcontext.cpp | NE | 87 定义（86 类外、1 自由函数），87 静态 Reviewed（B01–B14、B25–B97）；[局部对账](../../reviews/m02-composition/q14-static-reconciliation.md)，条件/计量待证 | [Q14](../../checklists/m02-composition/methods-q14.md) |
| M02-F026 | drawingcontext.h | NE | 14 定义（8 类内、6 宏），14 静态 Reviewed（B15–B24，仅方法静态完成）；配对声明不重计，布局待证 | [Q14](../../checklists/m02-composition/methods-q14.md) |
| M02-F027 | generated_process_message.inl | G | 生成分派 switch，Q08/F013:M005 的支持片段；独立方法 0，[支持清单](../../checklists/m02-composition/methods-q15.md)，协议验收待证 | [Q15](../../checklists/m02-composition/checklist-001.md#q15-expansion-next) |
| M02-F028 | generated_resource_factory.cpp | G | 工厂定义 F028:M001，见 Q16 清单 | [Q16/B01](../../checklists/m02-composition/methods-q16.md#q16-b01) |
| M02-F029 | generated_resource_factory.h | G | 类内虚析构 F029:M001；工厂配对声明不重计 | [Q16/B02](../../checklists/m02-composition/methods-q16.md#q16-b02) |
| M02-F030 | geometry_api.cpp | NE | 几何桥自由函数已枚举，物理归 M02；绑定及 ABI 待证 | [Q17](../../checklists/m02-composition/methods-q17.md) |
| M02-F031 | global.cpp | NE | 全局对象与四个物理方法已枚举 | [Q18](../../checklists/m02-composition/methods-q18.md) |
| M02-F032 | global.h | NE | 配对和 extern 声明，无独立定义 | [Q18](../../checklists/m02-composition/methods-q18.md) |
| M02-F033 | glyphcacheslave.cpp | NE | 类外定义已枚举 | [Q19](../../checklists/m02-composition/methods-q19.md) |
| M02-F034 | glyphcacheslave.h | NE | 类内方法及计量宏运算符已枚举，配对声明去重 | [Q19](../../checklists/m02-composition/methods-q19.md) |
| M02-F035 | graphwalker.cpp | NE | 类外定义已枚举 | [Q20](../../checklists/m02-composition/methods-q20.md) |
| M02-F036 | graphwalker.h | NE | 类内方法与计量宏运算符已枚举；声明去重 | [Q20](../../checklists/m02-composition/methods-q20.md) |
| M02-F037 | handletable.cpp | NE | 类外定义已枚举，布局及绑定待证 | [Q21](../../checklists/m02-composition/methods-q21.md) |
| M02-F038 | handletable.h | NE | 类内构造与分配宏已枚举，配对声明去重 | [Q21](../../checklists/m02-composition/methods-q21.md) |
| M02-F039 | htmaster.cpp | NE | 类外方法已枚举；主从绑定待证 | [Q22](../../checklists/m02-composition/methods-q22.md) |
| M02-F040 | htmaster.h | NE | 宏运算符已枚举，声明去重 | [Q22](../../checklists/m02-composition/methods-q22.md) |
| M02-F041 | htslave.cpp | NE | 类外定义和跟踪支持已对账；正式待证 | [Q23](../../checklists/m02-composition/methods-q23.md#q23-reconciliation) |
| M02-F042 | htslave.h | NE | 内联、宏运算符和布局支持已对账；正式待证 | [Q23](../../checklists/m02-composition/methods-q23.md#q23-reconciliation) |
| M02-F043 | hwndtarget.cpp | NE | 类外方法已枚举；窗口目标合同待证 | [Q24](../../checklists/m02-composition/methods-q24.md) |
| M02-F044 | hwndtarget.h | NE | 内联及宏实例已枚举，配对声明去重 | [Q24](../../checklists/m02-composition/methods-q24.md) |
| M02-F045 | idrawingcontext.h | NE | 一条默认内联；纯虚声明回连 Q14 | [Q25](../../checklists/m02-composition/methods-q25.md) |

本页NE=42、G=3；没有移出物理分母的文件。来源置信度：路径/生成标记高，功能用途仅文件级推断。
未全面读方法体，不建立SourceLocated方法行，不报告方法覆盖率。项目Include大小写不是第二份物理文件。
