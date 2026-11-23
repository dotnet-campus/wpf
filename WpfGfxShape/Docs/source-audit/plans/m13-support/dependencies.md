# M13 支持边界、风险与依赖

[索引](index.md) · [队列](queue-001.md) · [映射](mapping.md)。以下为待核风险，非缺陷或漏洞结论。

| 键 | 已见证据/依赖 | 后续证据门 |
|---|---|---|
| B 构建/配置 | 两vcxproj声明Win32/x64；DbgXHelper静态库、exts动态库wpfx且ExcludeFromNuget；根/核心props导入链已定位 | 冻结SDK/编译器/宏/配置/平台、实际导出与链接条件；配置声明不是双架构执行结果。不得运行构建或加载扩展 |
| P 路径/处理输出 | Graphics.Paths.props设include/shared；Graphics.props:107–120列processed四文件并按目标不存在条件复制 | 路径属性求值、导入顺序、旧中间输出影响及覆盖策略需证据；复制不是当前生成producer证明。四文件owner仍M12；M10的.w/gencode源不挪入M13 |
| D 调试接口/生命周期 | exts引用DbgXHelper、core/common/common.vcxproj及shared工具/调试库（后两范围M11）；链接dbgeng/dbghelp/ntdll等 | 调试会话/COM接口引用、目标内存读取、输入输出、事件与错误/取消、缓冲区长度及指针宽度后续逐类核；工具输出不当生产渲染证据 |
| L 来源/内联 | minnt.h及各hxx物理存在；多数正文未读，Debug仅角色分类 | 核许可证/第三方/生成来源，声明/定义、内联与宏条件去重；不因支持头/PCH身份漏掉可执行内容或机械记零方法 |
| G 生成协议 | cmdstruct.h自动生成标记；M12记录生成器输出关联；候选GeneratedProtocol仅协议常量/枚举入口已读 | M12生产链、M02路由、M03资源、M10 ABI声明、M11布局依赖；核命令ID、payload、符号版本、布局与x86/x64目标地址宽度，不按同名认等价 |
| A 物理存在/配置纳入 | exts/debug.cxx、hwndlookup.cxx、milanalyze.cxx、vsprite.cxx未见于已读项目显式Compile列表 | 四文件保留分母；先读项目导入/历史适用性证据，不能静默删除，也不能据未列判死代码。DbgXMain/实际dbgxmain大小写不重计 |
| R 全根归属 | 支持限定范围45完整，common直属0；core/common/**连exts属M11 | 全根分母Unknown，下一任务独立递归全根逐路径核对M01–M13；登记Missing/Duplicate/NeedsAssignment及显式隔离路径，规则修订并回读后才能关闭阶段一全根门 |

M12收尾核对：七页已逐一完整回读，清单40+50+32=122单文件组；分类Generated16/Tool49/Build7/Data12/NeedsEvidence38；队列7+12+21+5+14+17+31+15=122，区间互斥覆盖。M10排除11+5接入，其中processed说明是Data，不是第16个生成输出。Ready来源是本次真实回读核对，而非先前失败调用或预先Ready文字。

本任务仅文档落地与回读，不开展全根对账、不深读实现、不建立完整方法清单；OverallOpen / MethodInventoryIncomplete，类型/方法Unknown，NotReviewed / GateClosed，x86=NotRun、x64=NotRun。
无子委派、终端/脚本、构建、测试、发布、程序运行、生产/测试源码修改或artifacts整理。旧绿/静态角色/生成标记均不是Equivalent / Passed。
