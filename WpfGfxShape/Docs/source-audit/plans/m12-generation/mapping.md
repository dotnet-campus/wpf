# M12 候选真实入口与映射缺口

[索引](index.md) · [队列](queue-001.md) · [依赖](dependencies.md)。路径均仓库根相对；下表原始位置省略前缀`src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选位置省略`WpfGfxShape/Code/WpfGfxShape/`。仅文件/类型级候选入口，非methodId、非合同等价。所有方法mapping=NeedsEvidence、review=NotReviewed、finding=NeedsEvidence，双架构NotRun。

| 键/原始fileId | 原始证据与候选真实入口 | 待补证据/影响/下一动作 |
|---|---|---|
| C1 F008/F107–F108 | CommandStructure.cs:17–18说明h/cs输出，Go:86、FileCodeSink:94–95；候选Core/GeneratedProtocol.cs:14 MilCommand、文本定位265/273/286/301/316命令结构、332 PacketWriter、386 Router | 签名、pack、字段偏移、变长长度/溢出、错误返回；逐命令从schema到消费者核，不按同名认等价 |
| C2 F009/F028/F109–F110/F115–F116 | CommandType.Go:72、ResourceType.Go:74及输出87/90；候选Core/GeneratedProtocol.cs:160 MilResourceType、627 HandleTable（文本定位） | ID顺序、别名、哨兵、未知ID行为及创建/删除所有权；先补完整定义范围和调用链 |
| C3 F025/F084–F085 | ProtocolFingerprint.Go:60，当前已读Resources.rsp未列该文件；候选Core/GeneratedProtocol.cs:6–11已读常量MilSdkVersion/DwmSdkVersion/LastCommandId/LastResourceTypeId | 版本输入与算法、条件实例化和候选常量来源Unknown；不能据候选常量认定原生成链仍启用，也不能据rsp缺项判NotImplemented |
| C4 F022/F031/F114/F117 | MilRenderTypesGenerated.Go:55/输出:63、WincodecPrivateGenerated.Go:55/输出:63；Resource.xml:4212/4235、Resource.xsd:713/717注释文本定位 | 候选全局对应NeedsEvidence；只见命令结构不等于WIC/全部类型已映射，需按类型宽度/枚举值逐合同搜索 |
| C5 F026/F113/F001–F031 | mcg/README:13–39输出既跨原模块也越出本根；候选Core/Generated3DResources.cs:10–187命令结构、193 PacketWriter、220 Dependency；GeneratedBrushResources.cs:18–77命令、86 Writer；GeneratedEffectResources.cs:10–22命令及196 Writer（文本命中） | 这里只登记协议消费者/结构切片；资源行为分别归M03/M06/M08等，不能把候选Generated文件名作生成来源证明。renderdata及动画/Element生成器对等工具入口仍NeedsEvidence |
| C6 F119–F122 | processed/README:1–3证明历史中间输出复制；M10 gencode.pl/.w仍属M10；候选Abi/UceChannelExports.cs:264 CreateOrAddRef（文本命中）及Core/GeneratedProtocol.cs:160类型入口 | AV/core精确producer、Graphics.props与schema依赖未核；候选导出只是消费者线索，不是processed完整映射 |
| C7 F063–F064/F091–F106/F032–F062 | 原mcg/README:49–52记ResourceGenerator.Main→GeneratorBase.Go；原Main:74/76文本定位；csp.csproj:5–9为net48/x86/StartupObject MainClass，13–18显式Compile | 未定位候选生成器/CSP/模型/运行库同合同工具，不判NotImplemented；后续先候选项目/工具引用搜索，再判工具缺失是否影响交付与协议维护 |

实际读取候选仅Core/GeneratedProtocol.cs:1–30；其余为受限文本命中，方法正文/调用链未读。候选搜索maxResults=15及12均有限额，不能用未命中声称不存在。原始生成标记读取为全文本命中(cs:6/h:8)，Generated/Elements.cs:1–22已读；未深读所有生成实现。
候选新增工具或辅助实现若后续发现，单列CandidateOnly，不挤入122原文件/未知方法分母。共享候选缺陷一单、多模块交叉引用。
