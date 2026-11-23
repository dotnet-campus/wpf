# M01 B07 方法复选框第二页（M013–M032局部Reviewed，非验收完成）

与[inventory 002](../../inventory/m01-av/methods-b07-002.md)同20个唯一methodId，E002按原定义顺序，M013–M032；完整签名/范围及声明参数差异一一对应。
F080=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp`，F081同目录WmpStateEngine.h；F082归B08不重复计数。
所有项source=SourceLocated；mapping/finding=NeedsEvidence；x86/x64/托管NotRun。M013–M016 source-review/candidate-review=Reviewed/Reviewed，仅依据已完整读取的[报告](../../reviews/m01-av/M01-B07-M012-M016.md)，精确签名/定位见inventory逐行登记；M017–M021 source-review/candidate-review=Reviewed/Reviewed，仅依据已完整读取的[五方法报告](../../reviews/m01-av/M01-B07-M017-M021.md)，五个完整签名已与本页核对，candidate精确入口/签名/位置见inventory逐行登记；M022–M026依据已写且全文回读的[五段报告](../../reviews/m01-av/M01-B07-M022-M026.md)登记Reviewed/Reviewed，候选精确签名及局部范围见inventory；M027–M031依据已写且全文回读的[五段报告](../../reviews/m01-av/M01-B07-M027-M031.md)登记局部Reviewed/Reviewed，候选既有核读来源及本轮必要复核范围见报告和inventory；M032依据已全文回读的[M032–M036报告](../../reviews/m01-av/M01-B07-M032-M036.md)登记局部Reviewed/Reviewed，candidate精确签名/范围见inventory。
本轮仅落地M032–M036既有核读成果及必要定向确认，不扩范围；不作等价/缺实现判定。
复选框代表方法行为审查，登记完整定义边界不勾选。

- [x] M01-F080-M013 `void CWmpStateEngine::SetDownloadProgress(__in double downloadProgress)` — cpp:520–536；h:513–516；source/candidate=Reviewed/Reviewed，见[报告M013](../../reviews/m01-av/M01-B07-M012-M016.md#m013--setdownloadprogress)。
  - [ ] 验收gate：NeedsEvidence；连续double快照/超时失效与Progress/LocalStatus的0/1及错误对应待证，见I017。
- [x] M01-F080-M014 `void CWmpStateEngine::SetBufferingProgress(__in double bufferingProgress)` — cpp:538–554；h:518–521；source/candidate=Reviewed/Reviewed，见[报告M014](../../reviews/m01-av/M01-B07-M012-M016.md#m014--setbufferingprogress)。
  - [ ] 验收gate：NeedsEvidence；独立buffering进度、超时失效及共享Progress入口合同待证，不混同byte Buffering，见I017。
- [x] M01-F080-M015 `HRESULT CWmpStateEngine::Close(void)` — cpp:562–587；h:122–125；source/candidate=Reviewed/Reviewed，见[报告M015](../../reviews/m01-av/M01-B07-M012-M016.md#m015--close)。
  - [ ] 验收gate：NeedsEvidence；目标排队与立即逻辑关闭/异步清理、失败保留及旧回调排空待证，见I017。
- [x] M01-F080-M016 `HRESULT CWmpStateEngine::SetTargetOcx(__in bool isOcxCreated)` — cpp:596–611；h:127–130；source/candidate=Reviewed/Reviewed，见[报告M016](../../reviews/m01-av/M01-B07-M012-M016.md#m016--settargetocx)；BeginOpen仅局部前缀，不登记其全方法Reviewed。
  - [ ] 验收gate：NeedsEvidence；OCX目标bool与打开/关闭生命周期、失败后目标保留对应待证，不由架构不同判缺实现，见I017。
- [x] M01-F080-M017 `HRESULT CWmpStateEngine::SetTargetUrl(__in LPCWSTR url)` — cpp:619–639；h:132–135；source/candidate=Reviewed/Reviewed，见[报告M017](../../reviews/m01-av/M01-B07-M017-M021.md#m017--settargeturl)。
  - [ ] 验收gate：NeedsEvidence；先清后拷贝与先创建后替换、同路径短路、null清除、失败保留及异步通知对应待证，见I017。
- [x] M01-F080-M018 `HRESULT CWmpStateEngine::SetTargetActionState(__in ActionState::Enum actionState)` — cpp:647–662；h:137–140；source/candidate=Reviewed/Reviewed，见[报告M018](../../reviews/m01-av/M01-B07-M017-M021.md#m018--settargetactionstate)。
  - [ ] 验收gate：NeedsEvidence；独立action枚举与rate/seek表达、目标持久性、顺序及异步完成对应待证，见I017。
- [x] M01-F080-M019 `HRESULT CWmpStateEngine::SetTargetVolume(__in long volume)` — cpp:670–685；h:142–145；source/candidate=Reviewed/Reviewed，见[报告M019](../../reviews/m01-av/M01-B07-M017-M021.md#m019--settargetvolume)。
  - [ ] 验收gate：NeedsEvidence；long与归一化double精确换算、立即/异步失败保留及视频音量合同待证，见I017。
- [x] M01-F080-M020 `HRESULT CWmpStateEngine::SetTargetBalance(__in long balance)` — cpp:693–708；h:147–150；source/candidate=Reviewed/Reviewed，见[报告M020](../../reviews/m01-av/M01-B07-M017-M021.md#m020--settargetbalance)。
  - [ ] 验收gate：NeedsEvidence；平衡单位缩放、错误优先级、失败保留及无音频owner接纳对应待证，见I017。
- [x] M01-F080-M021 `HRESULT CWmpStateEngine::SetTargetRate(__in double rate)` — cpp:716–731；h:152–155；source/candidate=Reviewed/Reviewed，见[报告M021](../../reviews/m01-av/M01-B07-M017-M021.md#m021--settargetrate)。
  - [ ] 验收gate：NeedsEvidence；独立rate目标与联动播放、暂停保留非零rate、接纳/执行错误及支持范围对应待证，见I017。
- [x] M01-F080-M022 `HRESULT CWmpStateEngine::SetTargetSeekTo(__in Optional<double> seekTo)` — cpp:739–754；h:157–160；source/candidate=Reviewed/Reviewed，见[报告M022](../../reviews/m01-av/M01-B07-M022-M026.md#m022--settargetseekto)。
  - [ ] 验收gate：NeedsEvidence；Optional有效性、秒/tick换算、校验及接纳/执行错误、失败保留待证，见I017。
- [x] M01-F080-M023 `HRESULT CWmpStateEngine::SetTargetIsScrubbingEnabled(__in bool isScrubbingEnabled)` — cpp:762–784；h:162–165；source/candidate=Reviewed/Reviewed，见[报告M023](../../reviews/m01-av/M01-B07-M022-M026.md#m023--settargetisscrubbingenabled)。
  - [ ] 验收gate：NeedsEvidence；延后开关与Failed/Seeking拒绝、并发及暂停seek效果待证，见I017。
- [x] M01-F080-M024 `HRESULT CWmpStateEngine::InvalidateDidRaisePrerolled(void)` — cpp:786–801；h:167–170；source/candidate=Reviewed/Reviewed，见[报告M024](../../reviews/m01-av/M01-B07-M022-M026.md#m024--invalidatedidraiseprerolled)。
  - [ ] 验收gate：NeedsEvidence；无已证一对一setter，失效重发/去重、事件次序及完成取消闭包待证，见I017。
- [x] M01-F080-M025 `HRESULT CWmpStateEngine::UpdateHasVideoForWmp11(void)` — cpp:809–839；h:533–536；source/candidate=Reviewed/Reviewed，见[报告M025](../../reviews/m01-av/M01-B07-M022-M026.md#m025--updatehasvideoforwmp11)。
  - [ ] 验收gate：NeedsEvidence；render-config尺寸OR与候选双正尺寸、状态提交/动态尺寸及失败保留待证，见I017。
- [x] M01-F080-M026 `void CWmpStateEngine::ErrorInTransition(__in HRESULT failureHr)` — cpp:854–902；h:283–286，声明参数hr；source/candidate=Reviewed/Reviewed，仅限[报告M026](../../reviews/m01-av/M01-B07-M022-M026.md#m026--errorintransition)的局部catch候选证据。
  - [ ] 验收gate：NeedsEvidence；状态回退、Copy/Clear短路、scrub/fake-pause及volumeMask、关闭/事件/双错误对应待证，见I017。
- [x] M01-F080-M027 `void CWmpStateEngine::PlayerReachedActionState(__in WMPPlayState state)` — cpp:916–990；h:99–102；source/candidate=Reviewed/Reviewed，仅限[报告M027](../../reviews/m01-av/M01-B07-M027-M031.md#m027--playerreachedactionstate)。
  - [ ] 验收gate：NeedsEvidence；buffering/状态映射、重复Play、结束及控制完成次序、排队失败待证，见I017。
- [x] M01-F080-M028 `void CWmpStateEngine::PlayerReachedOpenState(__in WMPOpenState state)` — cpp:1003–1030；h:104–107；source/candidate=Reviewed/Reviewed，仅限[报告M028](../../reviews/m01-av/M01-B07-M027-M031.md#m028--playerreachedopenstate)成功路径局部，非整个ObserveOpenAsync。
  - [ ] 验收gate：NeedsEvidence；pending URL确认与Opened/preroll提交、失败保留及事件顺序待证，见I017。
- [x] M01-F080-M029 `void CWmpStateEngine::PlayerReachedPosition(__in double newPosition)` — cpp:1043–1060；h:94–97；source/candidate=Reviewed/Reviewed，仅限[报告M029](../../reviews/m01-av/M01-B07-M027-M031.md#m029--playerreachedposition)。
  - [ ] 验收gate：NeedsEvidence；秒/tick、重复通知、pending串行耗尽及完成/取消/位置对应待证，见I017。
- [x] M01-F080-M030 `HRESULT CWmpStateEngine::EvrReachedState(__in RenderState::Enum renderState)` — cpp:1072–1089；h:109–112；source/candidate=Reviewed/Reviewed，仅限[报告M030](../../reviews/m01-av/M01-B07-M027-M031.md#m030--evrreachedstate)，不覆盖底层时钟/线程全链。
  - [ ] 验收gate：NeedsEvidence；EVR时钟通知与owner命令/实际时钟、同态短路及错误返回待证，见I017。
- [x] M01-F080-M031 `HRESULT CWmpStateEngine::ScrubSampleComposited(__in int placeHolder)` — cpp:1101–1116；h:114–117，声明参数placeholder；source/candidate=Reviewed/Reviewed，仅限[报告M031](../../reviews/m01-av/M01-B07-M027-M031.md#m031--scrubsamplecomposited)，Pump仅完成/通知局部。
  - [ ] 验收gate：NeedsEvidence；帧发布/通知与真正合成确认、scrub完成次序、关闭竞态及失败保留待证，见I017。
- [x] M01-F080-M032 `HRESULT CWmpStateEngine::NewPresenter(__deref_out EvrPresenterObj **ppNewPresenter)` — cpp:1128–1150；h:86–89；source/candidate=Reviewed/Reviewed，仅限已全文回读的[报告M032](../../reviews/m01-av/M01-B07-M032-M036.md#m032--newpresenter)，非renderer全链核读。
  - [ ] 验收gate：NeedsEvidence；presenter输出/引用转移、wrapper提交、异步资源准备与错误对应待证，见I017。

## 当前计数、续接与父门

本页known20 / Reviewed20 / NotReviewed0；M01 known515 / Reviewed438 / 已知未审77；B07 known113 / Reviewed36 / NotReviewed77。本轮仅登记M032–M036五项，433→438、B07 31→36；本页仅新增M032一个Reviewed，known不增、不重复计数。Confirmed新增0、NotImplemented新增0。
唯一下一取自004页真实清单：M01-F080-M037 Run，cpp:1278–1290、h:228–232；未审、不勾，不在本批扩审。

- [ ] 支持闭包及完整分母Unknown/NeedsEvidence；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] B07第二阶段完成：Reviewed36/known113、未审77；验收及B07/M01/全局父门均未满足，非Ready。

## E002展开历史快照（非当前计数或续接）

- [ ] PendingExpansion：下一E003-01/M033，cpp:1164–1168签名 `HRESULT CWmpStateEngine::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppISurfaceRenderer)`，完整定义1164–1183；h:205–208。先展开public剩余至1252，不跨区凑数。
- [ ] PendingExpansion：protected、private、节点/嵌套栈及尾部SetSafeForScripting / RaisePrerolledIfNecessary，其余方法数Unknown。
- [ ] PendingExpansion：h:259–266复制/赋值仅声明；分配/COM宏、继承/模板/ABI支持不伪造方法分母。
- [ ] PendingExpansion：配置/生成/实例全集及自由函数/局部闭包排除；本页default不代表所有配置闭包。
- [ ] PendingExpansion：精确候选映射及CandidateOnly双向闭包；缺证不是NotImplemented。
- [ ] B07全组目录完成：当前known32，MethodInventoryIncomplete，完整分母Unknown。
- [ ] B07第二阶段完成：当前Reviewed0 / known32，NotReviewed32；非Ready。

本页known+20、Reviewed+0；M01 known434 / Reviewed402，Confirmed新增0、NotImplemented新增0。h声明及001页、B08 inline不重复计数。
[展开队列](../../plans/m01-av/b07-expansion-queue.md)。Stage3GlobalLocked：全部13模块第二阶段全局完成且另获授权前禁止修复。
无委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。
