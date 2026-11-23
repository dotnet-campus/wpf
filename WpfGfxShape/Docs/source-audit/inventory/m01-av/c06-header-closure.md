# C06 完整头目录对账（仅清单）

F024=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/EvrPresenter.h，h1–716本轮连续分窗全文核读，所有截断均补齐。对照[001](methods-c06-001.md)至[006](methods-c06-006.md)的M01-F023-M001–M083，不重读3743行cpp、不开展行为审查。按限定类名+参数类型去重；返回宏、SAL、参数名及void/空参数不另建键。

## 类结构及已有83键

下表h为声明范围，M为M01-F023尾号；各组内按列出次序一一对应，完整签名及定义边界保留在001–006。

| owner/头结构 | h范围→已有键 |
|---|---|
| EvrPresenter public：创建及接口首段 | 63–71→M001；73–76→M002；81–84→M003；86–88→M004；93–95→M005；100–102→M006；104–106→M007 |
| 外层时钟/速率/服务 | 111–114→M009；116–118→M010；120–122→M011；124–126→M012；128–131→M013；136–140→M014；142–146→M015；148–152→M016；157–161→M017 |
| 外层显示控制 | 166–169→M018；176–179→M080；181–184→M081；186–188→M019；190–192→M020；194–196→M078；198–200→M079；220–222→M082；224–226→M083；228–230→M021；232–234→M022 |
| 外层普通public | 239–242→M023；244–247→M024；249–252→M025；254–257→M026；259–263→M027；265–268→M028；270–275→M029；277–280→M030；282–285→M051 |
| 外层protected | 313–318→M031；320–321→M032；323–326→M033 |
| AVSurfaceRenderer public构析/Init/IUnknown | 341–344→M053；346–348→M054；350–354→M055；359–362→M056；364–366→M057；368–370→M058 |
| renderer接口及普通public | 375–381→M059；383–386→M060；388–389→M061；391–393→M062；395–397→M064；399–401→M065；403–406→M066；408–411→M067；413–416→M068 |
| renderer private普通方法 | 445–448→M069；450–455→M070；457–460→M071；468–471→M072；473–476→M073；484–487→M074；489–492→M075；494–497→M076；499–502→M063 |
| ProcessSamplesData | 548–550→M077，定义在F023 cpp3638–3646；不是F025 |
| 外层private普通方法 | 570–573→M008；575–578→M035；580–583→M034；585–588→M038；590–593→M052；595–598→M036；600–603→M037；605–608→M039；610–614→M040；616–619→M041；621–624→M042；626–629→M043；631–634→M044；636–639→M045；641–644→M046；646–649→M047；651–654→M048；656–661→M049；663–666→M050 |

合计外层58、renderer24、ProcessSamplesData 1=83，无新普通定义。h31–41枚举、h24–26/43前向、h45别名、h507–543/552–555/679–712字段与静态数据均非方法；h50–57继承列表不是新增实现。h53为注释；本头未见条件方法分支或模板定义，不据此宣称全配置完整。

## 声明支持与跨owner排除

- h438–443 `HRESULT EvrPresenter::AVSurfaceRenderer::ChooseSample(__in LONGLONG currentTime, __in bool isPaused, __out LONGLONG *pThisSampleTime)`：001–006无此键。全src及工作区文本检索ChooseSample仅本头为该方法声明，其余源码为rechooseSample参数/ChooseCompositionSample，不是该定义。DeclarationOnly / DefinitionUnknown；不判缺实现、不增known。
- h668–671 `void EvrPresenter::CancelAndReleaseTimer(void)`：全src检索仅本头为该owner声明；ClockWrapper.cpp729–733限定名为TimerWrapper::CancelAndReleaseTimer，335/453为其调用，ClockWrapper.h226为其声明。不是EvrPresenter定义，不合并、不复制旧owner键。DeclarationOnly / DefinitionUnknown，不判缺实现、不增known。
- 禁复制4项：EvrPresenter复制构造h561–563、operator= h565–568；AVSurfaceRenderer复制构造h429–431、operator= h433–436。仅声明支持，非本轮可执行known，不推缺实现。
- F025/C07 inline声明8：外层IsSoftwareFallbackError h287–291、TreatNonSoftwareFallbackErrorAsUnknownHardwareError h293–297、IsMandatorySoftwareFallbackError h299–303、GetSampleScheduler h305–309、CheckForShutdown h673–677；renderer CurrentRenderDevice h418–422、FallbackToSoftwareIfNecessary h462–466、IsTransientError h478–482。h715包含EvrPresenter.inl；仅交叉登记，不读F025、不建C06重复键，定义对应待C07。

## 真实宏生成体：新增11，全部NotReviewed

[库存007](methods-c06-007.md)及[全未勾签名框007](../../checklists/m01-av/methods-c06-007.md)逐项登记M01-F024-M001–M011。precomp.hpp65的NOTIMPL_METHOD含完整花括号体，头5个调用不是纯声明；MemUtils.h229–235的DECLARE_METERHEAP_CLEAR含6个独立operator体，h61只调用一次。宏定义文件是支持来源，不再按支持owner重复计数。STDMETHOD/STDMETHOD_仅提供签名，不另增方法；MtExtern h22不当方法。未实际预处理，ABI/包含链/WPP生成配置与变体仍Unknown。

头文本显式方法声明/带体宏调用签名：83已有配对+2普通声明支持+4禁复制+8 C07 inline+5 NOTIMPL=102；另h61生成6，文本局部可识别108项。此108不是C06完整方法分母；可执行known仅83+5+6=94。新增known11 / Reviewed0；M01 known979→990 / Reviewed896不变 / NotReviewed94；C06 known83→94 / Reviewed0 / NotReviewed94。

头文本逐项处置完成，不等于支持/配置闭包验收。下一唯一首行为入口（本任务不执行）：M01-F023-M001 Create，cpp44–88、体53–88、h63–71，沿既有001签名框；不是从宏页或C07启动。

- [ ] C06完整清单/支持配置闭包：Unknown / MethodInventoryIncomplete。
- [ ] 候选逐方法映射：CandidateOnly / NeedsEvidence；仍仅VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs粗入口，不深查。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] 第三阶段Stage3GlobalLocked，全部13模块第二阶段全完且另获授权前不解锁、不修复。

仅文档；无行为审查/报告、委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。x86/x64/托管NotRun。revision/hash Unknown。
