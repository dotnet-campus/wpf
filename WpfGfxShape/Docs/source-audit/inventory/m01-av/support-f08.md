# M01 F08 precomp.cpp / precomp.hpp 有限支持分类库存

[独立短支持review](../../reviews/m01-av/M01-F08-support.md) · [真实分类子框](../../checklists/m01-av/support-f08.md)

S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。实际分别全文读取F048 precomp.cpp1–6 EOF、F049 precomp.hpp1–114 EOF；唯一物理owner均M01，不沿include复制定义。以下支持ID不是可执行methodId；仅本地文本分类完整，非预处理、配置或方法分母完整。

| 支持ID | 物理位置 | 实际内容及分类/处置 |
|---|---|---|
| F08-S01 | F048:1–6 | 1–3许可注释、4–5空行、6唯一`#include <precomp.hpp>`。本地声明/类型/数据/宏/条件/函数体均0；包含解析及PCH生成/复用模式Unknown，不能由cpp0推hpp/依赖0 |
| F08-S02 | F049:18 | `#define INITGUID`，无替换文本的对象宏；位于所有本地include之前。GUID定义/链接影响与外部宏配置待证，不伪作本地函数或实际生成GUID清单 |
| F08-S03 | F049:20–45 | 按顺序`<wpfsdl.h>`、`"std.h"`、`"d2d1.h"`、`"common\common.h"`、`"scanop\scanop.h"`、`"glyph\glyph.h"`、`"geometry\geometry.h"`、`"api\api_include.h"`、`"targets\targets.h"`、`"sw\sw.h"`、`"hw\hw.h"`、`"resources\resources.h"`。12条依赖入口；注释说明先后需求，不证明真实消费者/搜索路径。跨模块宏/inline沿物理owner引用，不展开所有行为 |
| F08-S04 | F049:47 | `#define EC_COMPLETE 0x01`，对象常量宏，非方法体；命名冲突、外部重定义及实际宏状态Unknown |
| F08-S05 | F049:49–63 | 15条尖括号包含，依次`wmprealestate.h`、`crescent\wmpdll_i.c`、`strmif.h`、`oleauto.h`、`stdio.h`、`wmp.h`、`wmpservices.h`、`wmpids.h`、`control.h`、`uuids.h`、`D3d9.h`、`Vmr9.h`、`time.h`、`attributesbase.h`、`objsafe.h`。特别保留`.c`文本包含：内容、来源/生成属性、GUID/数据/可执行实体Unknown，不能按头或后缀推0，也不能据文件名确认SDK版本 |
| F08-S06 | F049:65 | `#define NOTIMPL_METHOD { RIP("METHOD NOT IMPLEMENTED"); RRETURN(E_NOTIMPL); }`。对象式方法生成宏，替换文本含完整花括号及执行语句；宏模板定义物理owner为F049，不是具名可调用函数。RIP/RRETURN的物理定义、DBG及HRESULT/ABI展开未求值 |
| F08-S07 | F049:66–70 | 依次`"nserror.h"`、`"globals.h"`、`"util.h"`、`"av.h"`、`"wgx_av_types.h"`。五条引号包含；F05/F11/F07沿既有owner，wgx类型生成/来源待证，外部解析不由引号保证 |
| F08-S08 | F049:72–100、102 | 依次`StateThread.h`、`MediaEventProxy.h`、`UniqueList.h`、`CompositionNotifier.h`、`MediaInstance.h`、`mediabuffer.h`、`avtrace.h`、`dxvamanagerwrapper.h`、`internal.h`、`SampleQueue.h`、`SampleScheduler.h`、`ClockWrapper.h`、`EvrPresenter.h`、`DummyPlayer.h`、`fakepp.h`、`WmpEventHandler.h`、`PlayerState.h`、`WmpStateEngineProxy.h`、`PresenterWrapper.h`、`WmpStateEngine.h`、`SharedState.h`、`WmpPlayer.h`、`WmpClientSite.h`、`Wmp11ClientSite.h`、`avloader.h`、`EvrFilterWrapper.h`、`HwMediaBuffer.h`、`SwMediaBuffer.h`、`UpdateState.h`、`activate.h`。30条引号包含，关联既有A–F组唯一文件键；保持原拼写，实际搜索路径/大小写解析及传递闭包待证，不新计包含的定义 |
| F08-S09 | F049:104 | `#define OAFALSE (0)`，对象常量宏，非方法；实际配置/消费者待证 |
| F08-D01 | F049:106–112 | 注释称Streams.h命名冲突；唯一自由声明完整签名`void WINAPI DeleteMediaType(AM_MEDIA_TYPE *pmt);`，以分号结束无体。限定WpfGfx文本检索另见WmpClientSite.cpp355/363调用，未见定义；定义/链接owner Unknown / NeedsEvidence，不判缺实现，不新增known |

hpp直接include62条：16尖括号+46引号；cpp另1条尖括号入口，不把同名包含算第二物理owner。hpp本地宏定义4（INITGUID、EC_COMPLETE、NOTIMPL_METHOD、OAFALSE）、自由声明1、独立具名函数体0、显式inline/模板函数定义0、类型/数据定义0、条件分支0；无本地guard/#pragma once。零独立体证据是全文仅注释/空行、上述include/四define及D01分号声明；唯一花括号体属于S06宏模板，不能删略为“无可执行文本”。隐式/外部/生成实体数量Unknown。

## 方法生成宏定义与展开实例去重

限定core/av文本检索NOTIMPL_METHOD命中本定义及d3ddevicewrapper.h、EvrPresenter.h、Wmp11ClientSite.h、WmpClientSite.h四使用文件；d3ddevicewrapper命中行输出截断，不据搜索结果计算实例总数。实际回读[A07 types](types-a07.md)、[A08 types](types-a08.md)、[C06精确11体库存](methods-c06-007.md)，另检索既有[E01库存](methods-e01-001.md)及其后续页定位证据。A07/F075四实例归M004–M007；A08/F073六实例沿methods-a08及002原键；C06/F024五实例归M001–M005；E01/F014沿既有完整签名页原键，未本轮重新验证其全部实例数量/状态。声明处应用宏产生真实方法体，不因后缀分号误作纯声明；模板本体归F049，使用实例归使用文件/类型/完整签名/条件键，既有实例不转移到F08、不重计、不继承新的Reviewed。F08本地没有带签名的宏使用点，无新具名body，故不伪造F048/F049 NotReviewed methodId。若下一门发现遗漏/新变体，须先精确登记NotReviewed，再另领1–5方法有限批。

## 未闭门与候选

候选仅queue-f Core/Av目录粗入口，未读候选正文或建立逐项对应：CandidateOnly / NeedsEvidence，Confirmed0。实际SDK/导入/包含顺序、INITGUID及`.c`实体、PCH创建/使用、宏重定义/展开、ABI/架构/DBG、DeleteMediaType链接owner、全部消费者闭包均Unknown；本轮不扩所有include行为。

有限文本分类完成而非支持/配置/映射/父验收。不新增known/定义Reviewed，动态累计仅见[唯一review index](../../reviews/m01-av/index.md)；完整分母Unknown / MethodInventoryIncomplete。下一仅[覆盖对账R01：A01–A05五组](../../plans/m01-av/stage2-reconciliation.md)，本次未执行；声明支持、宏/生成/实际配置、双向候选及F13 Opaque独立Pending，分类完成不是问题验收关闭。revision/hash/dirty Unknown；x86/x64/托管NotRun。无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价、不等价或缺实现。
