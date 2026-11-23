# M01 F04 avtrace 支持分类报告

## 物理范围及定义目录

串行全文读取原路径src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/avtrace.cpp 1–73 EOF、avtrace.h 1–92及93–140 EOF。F008定义只有两个显式DBG方法：构造cpp26–42（初始化33）和析构44–70；F009 h127–132/134–136仅声明，唯一计数归F008。完整签名见[库存](../../inventory/m01-av/methods-f04.md)，两个真实框先以未勾落盘。known1024→1026，Reviewed此分类阶段仍1024。

## 有限支持合同

- cpp21包含precomp.hpp（F08 owner），22包含avtrace.tmh；24–72为#ifdef DBG。h114–139同条件包含TRACEF/TRACEFID及AutoTrace声明。判断依据是DBG是否定义，不能直接把项目Debug/Release名称等同宏最终值。
- h27–28 EXPECT_SUCCESSINL/ID空宏；35–39级别2至6；41–58 provider GUID及11个组件bit配置；60–61 level/subcomp enabled/logger宏。均为宏/数据合同，不当独立C++函数体。
- h63–75是#ifndef DBG下PHR/ID_PHR enabled/logger，虽邻接注释称debug only，记录实际条件，不改源码、不据此确认缺陷。
- h80–91 EXPECT_SUCCESS/ID的HR门和PRE/POST片段；94–111 WPP注释扫描配置包含三个CUSTOM_TYPE、LogAVDataX、LogAVDataM及suffix、EXPECT_SUCCESS/ID及suffix。不是已经生成的函数定义；SDK/WPP生成数量Unknown。
- h115 TRACEF(x)建立局部AutoTrace __trace(m_uiID,this,__FUNCTION__,x)；116 TRACEFID(id,x)传id、NULL、__FUNCTION__、x。字段h121–124为UINT及三个借用指针，不新增方法。
- producer/配置引用已分类F01 av.targets、F02 av.vcxproj、F03 frewpp.ini报告：RUN_WPP、扫描avtrace.h、Release追加ini及tmh输出合同；实际宏定义、SDK版本、tmh内容/消费者和配置求值Unknown。共享M11/M12只引用owner，不重计。

## 候选与未验收项

有限检索WpfGfxShape/Code/WpfGfxShape/Core/Av的Trace|Log|AutoTrace，命中IndependentMediaIdentity.cs121；实际只读该文件85–160，诊断行为局部为98–130：环境变量WPFGFX_DIAGNOSTIC_LOG启用文件日志，按phase/state/result/sample key去重，包含hr及帧信息。它不是已证实的AutoTrace构造/析构映射，日志provider、级别/组件、作用域出入、HRESULT失败输出及配置对应均CandidateOnly / NeedsEvidence；不因有限搜索未命中同名而推缺实现。候选不继续展开。

分类子项已登记，配置/生成/映射和所有父验收未勾。Confirmed新增0；原/候选revision/hash/dirty=Unknown；完整分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段完成且另获授权；不修复、不推等价、不等价或缺实现。
