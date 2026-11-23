# D05 独立方法框

完整签名/source/候选逐项真表：[cpp 1–26](../../inventory/m01-av/methods-d05-001.md)、[cpp 27–52](../../inventory/m01-av/methods-d05-002.md)、[inline/宏12](../../inventory/m01-av/methods-d05-003.md)。[类型/支持](../../inventory/m01-av/types-d05-001.md) · [当前进度](../../reviews/m01-av/index.md)。

本页用唯一methodId去重关联完整签名；F076/F077来自files-002。F076-M001–M052 及 F077-M001–M012 已独立静态 review 交付，候选合同仍待证；[有限对账短账](../../reviews/m01-av/reconciliation-r05-d05.md)不改以下原方法框与支持门。累计进度及下一实体仅见[唯一索引](../../reviews/m01-av/index.md)，本页不复制入口计数。勾仅独立静态review交付，非Equivalent/Passed。

## F076 显式定义52

- [x] M01-F076-M001 CWmpEventHandler（构造）— [独立R001](../../reviews/m01-av/M01-D05-R001.md)，I005 NeedsEvidence
- [x] M01-F076-M002 ~CWmpEventHandler（析构）— [独立R002](../../reviews/m01-av/M01-D05-R002.md)，I005 NeedsEvidence
- [x] M01-F076-M003 Create — [独立R003](../../reviews/m01-av/M01-D05-R003.md)，I005 NeedsEvidence
- [x] M01-F076-M004 HrFindInterface — [独立R004](../../reviews/m01-av/M01-D05-R004.md)，I005 NeedsEvidence
- [x] M01-F076-M005 Invoke — [独立R005](../../reviews/m01-av/M01-D05-R005.md)，I005 NeedsEvidence
- [x] M01-F076-M006 OpenStateChange — [独立R006](../../reviews/m01-av/M01-D05-R006.md)，I005 NeedsEvidence
- [x] M01-F076-M007 PlayStateChange — [独立R007](../../reviews/m01-av/M01-D05-R007.md)，I005 NeedsEvidence
- [x] M01-F076-M008 AudioLanguageChange — [R008独立小节](../../reviews/m01-av/M01-D05-R008-010.md)，I005 NeedsEvidence
- [x] M01-F076-M009 StatusChange — [R009独立小节](../../reviews/m01-av/M01-D05-R008-010.md)，I005 NeedsEvidence
- [x] M01-F076-M010 ScriptCommand — [R010独立小节](../../reviews/m01-av/M01-D05-R008-010.md)，I005 NeedsEvidence
- [x] M01-F076-M011 NewStream — [R011独立小节](../../reviews/m01-av/M01-D05-R011-015.md)，I005 NeedsEvidence
- [x] M01-F076-M012 Disconnect — [R012独立小节](../../reviews/m01-av/M01-D05-R011-015.md)，I005 NeedsEvidence
- [x] M01-F076-M013 Buffering — [R013独立小节](../../reviews/m01-av/M01-D05-R011-015.md)，I005 NeedsEvidence
- [x] M01-F076-M014 Error — [R014独立小节](../../reviews/m01-av/M01-D05-R011-015.md)，I005 NeedsEvidence
- [x] M01-F076-M015 Warning — [R015独立小节](../../reviews/m01-av/M01-D05-R011-015.md)，I005 NeedsEvidence
- [x] M01-F076-M016 EndOfStream — [独立R016](../../reviews/m01-av/M01-D05-R016.md)，I005 NeedsEvidence
- [x] M01-F076-M017 PositionChange — [独立R017](../../reviews/m01-av/M01-D05-R017.md)，I005 NeedsEvidence
- [x] M01-F076-M018 MarkerHit — [R018独立段](../../reviews/m01-av/M01-D05-R018-021.md#r018--m01-f076-m018markerhit)，I005 NeedsEvidence
- [x] M01-F076-M019 DurationUnitChange — [R019独立段](../../reviews/m01-av/M01-D05-R018-021.md#r019--m01-f076-m019durationunitchange)，I005 NeedsEvidence
- [x] M01-F076-M020 CdromMediaChange — [R020独立段](../../reviews/m01-av/M01-D05-R018-021.md#r020--m01-f076-m020cdrommediachange)，I005 NeedsEvidence
- [x] M01-F076-M021 PlaylistChange — [R021独立段](../../reviews/m01-av/M01-D05-R018-021.md#r021--m01-f076-m021playlistchange)，I005 NeedsEvidence
- [x] M01-F076-M022 CurrentPlaylistChange — [R022独立段](../../reviews/m01-av/M01-D05-R022-026.md#r022--m01-f076-m022currentplaylistchange)，I005 NeedsEvidence
- [x] M01-F076-M023 CurrentPlaylistItemAvailable — [R023独立段](../../reviews/m01-av/M01-D05-R022-026.md#r023--m01-f076-m023currentplaylistitemavailable)，I005 NeedsEvidence
- [x] M01-F076-M024 MediaChange — [R024独立段](../../reviews/m01-av/M01-D05-R022-026.md#r024--m01-f076-m024mediachange)，I005 NeedsEvidence
- [x] M01-F076-M025 CurrentMediaItemAvailable — [R025独立段](../../reviews/m01-av/M01-D05-R022-026.md#r025--m01-f076-m025currentmediaitemavailable)，I005 NeedsEvidence
- [x] M01-F076-M026 CurrentItemChange — [R026独立段](../../reviews/m01-av/M01-D05-R022-026.md#r026--m01-f076-m026currentitemchange)，I005 NeedsEvidence
- [x] M01-F076-M027 MediaCollectionChange — [R027独立段](../../reviews/m01-av/M01-D05-R027-031.md#r027--m01-f076-m027mediacollectionchange)，I005 NeedsEvidence
- [x] M01-F076-M028 MediaCollectionAttributeStringAdded — [R028独立段](../../reviews/m01-av/M01-D05-R027-031.md#r028--m01-f076-m028mediacollectionattributestringadded)，I005 NeedsEvidence
- [x] M01-F076-M029 MediaCollectionAttributeStringRemoved — [R029独立段](../../reviews/m01-av/M01-D05-R027-031.md#r029--m01-f076-m029mediacollectionattributestringremoved)，I005 NeedsEvidence
- [x] M01-F076-M030 MediaCollectionAttributeStringChanged — [R030独立段](../../reviews/m01-av/M01-D05-R027-031.md#r030--m01-f076-m030mediacollectionattributestringchanged)，I005 NeedsEvidence
- [x] M01-F076-M031 PlaylistCollectionChange — [R031独立段](../../reviews/m01-av/M01-D05-R027-031.md#r031--m01-f076-m031playlistcollectionchange)，I005 NeedsEvidence
- [x] M01-F076-M032 PlaylistCollectionPlaylistAdded — [R032独立段](../../reviews/m01-av/M01-D05-R032-036.md#r032--m01-f076-m032playlistcollectionplaylistadded)，I005 NeedsEvidence
- [x] M01-F076-M033 PlaylistCollectionPlaylistRemoved — [R033独立段](../../reviews/m01-av/M01-D05-R032-036.md#r033--m01-f076-m033playlistcollectionplaylistremoved)，I005 NeedsEvidence
- [x] M01-F076-M034 PlaylistCollectionPlaylistSetAsDeleted — [R034独立段](../../reviews/m01-av/M01-D05-R032-036.md#r034--m01-f076-m034playlistcollectionplaylistsetasdeleted)，I005 NeedsEvidence
- [x] M01-F076-M035 ModeChange — [R035独立段](../../reviews/m01-av/M01-D05-R032-036.md#r035--m01-f076-m035modechange)，I005 NeedsEvidence
- [x] M01-F076-M036 MediaError — [R036独立段](../../reviews/m01-av/M01-D05-R032-036.md#r036--m01-f076-m036mediaerror)，I005 NeedsEvidence
- [x] M01-F076-M037 OpenPlaylistSwitch — [R037独立段](../../reviews/m01-av/M01-D05-R037-041.md#r037--m01-f076-m037openplaylistswitch)，I005 NeedsEvidence
- [x] M01-F076-M038 DomainChange — [R038独立段](../../reviews/m01-av/M01-D05-R037-041.md#r038--m01-f076-m038domainchange)，I005 NeedsEvidence
- [x] M01-F076-M039 SwitchedToPlayerApplication — [R039独立段](../../reviews/m01-av/M01-D05-R037-041.md#r039--m01-f076-m039switchedtoplayerapplication)，I005 NeedsEvidence
- [x] M01-F076-M040 SwitchedToControl — [R040独立段](../../reviews/m01-av/M01-D05-R037-041.md#r040--m01-f076-m040switchedtocontrol)，I005 NeedsEvidence
- [x] M01-F076-M041 PlayerDockedStateChange — [R041独立段](../../reviews/m01-av/M01-D05-R037-041.md#r041--m01-f076-m041playerdockedstatechange)，I005 NeedsEvidence
- [x] M01-F076-M042 PlayerReconnect — [R042独立段](../../reviews/m01-av/M01-D05-R042-046.md#r042--m01-f076-m042playerreconnect)，I005 NeedsEvidence
- [x] M01-F076-M043 Click — [R043独立段](../../reviews/m01-av/M01-D05-R042-046.md#r043--m01-f076-m043click)，I005 NeedsEvidence
- [x] M01-F076-M044 DoubleClick — [R044独立段](../../reviews/m01-av/M01-D05-R042-046.md#r044--m01-f076-m044doubleclick)，I005 NeedsEvidence
- [x] M01-F076-M045 KeyDown — [R045独立段](../../reviews/m01-av/M01-D05-R042-046.md#r045--m01-f076-m045keydown)，I005 NeedsEvidence
- [x] M01-F076-M046 KeyPress — [R046独立段](../../reviews/m01-av/M01-D05-R042-046.md#r046--m01-f076-m046keypress)，I005 NeedsEvidence
- [x] M01-F076-M047 KeyUp — [R047独立段](../../reviews/m01-av/M01-D05-R047-051.md#r047--m01-f076-m047keyup)，I005 NeedsEvidence
- [x] M01-F076-M048 MouseDown — [R048独立段](../../reviews/m01-av/M01-D05-R047-051.md#r048--m01-f076-m048mousedown)，I005 NeedsEvidence
- [x] M01-F076-M049 MouseMove — [R049独立段](../../reviews/m01-av/M01-D05-R047-051.md#r049--m01-f076-m049mousemove)，I005 NeedsEvidence
- [x] M01-F076-M050 DisconnectStateEngine — [R050独立段](../../reviews/m01-av/M01-D05-R047-051.md#r050--m01-f076-m050disconnectstateengine)，I005 NeedsEvidence
- [x] M01-F076-M051 MouseUp — [R051独立段](../../reviews/m01-av/M01-D05-R047-051.md#r051--m01-f076-m051mouseup)，I005 NeedsEvidence
- [x] M01-F076-M052 RaiseEvent — [独立R052](../../reviews/m01-av/M01-D05-R052.md)，I005 NeedsEvidence

## F077 inline3与宏9

- [x] M01-F077-M001 GetIDsOfNames — [R053独立段](../../reviews/m01-av/M01-D05-R053-055.md#r053--m01-f077-m001-getidsofnames)，I005 NeedsEvidence
- [x] M01-F077-M002 GetTypeInfo — [R054独立段](../../reviews/m01-av/M01-D05-R053-055.md#r054--m01-f077-m002-gettypeinfo)，I005 NeedsEvidence
- [x] M01-F077-M003 GetTypeInfoCount — [R055独立段](../../reviews/m01-av/M01-D05-R053-055.md#r055--m01-f077-m003-gettypeinfocount)，I005 NeedsEvidence
- [x] M01-F077-M004 operator new(size_t) — [R056独立段](../../reviews/m01-av/M01-D05-R056-058.md#r056--m01-f077-m004)，I005 NeedsEvidence
- [x] M01-F077-M005 operator new[](size_t) — [R057独立段](../../reviews/m01-av/M01-D05-R056-058.md#r057--m01-f077-m005)，I005 NeedsEvidence
- [x] M01-F077-M006 operator delete(void *) — [R058独立段](../../reviews/m01-av/M01-D05-R056-058.md#r058--m01-f077-m006)，I005 NeedsEvidence
- [x] M01-F077-M007 operator delete[](void *) — [R059独立段](../../reviews/m01-av/M01-D05-R059-061.md#r059--m01-f077-m007)，I005 NeedsEvidence
- [x] M01-F077-M008 operator new(size_t, void *) — [R060独立段](../../reviews/m01-av/M01-D05-R059-061.md#r060--m01-f077-m008)，I005 NeedsEvidence
- [x] M01-F077-M009 operator delete(void *, void *) — [R061独立段](../../reviews/m01-av/M01-D05-R059-061.md#r061--m01-f077-m009)，I005 NeedsEvidence
- [x] M01-F077-M010 AddRef — [R062独立段](../../reviews/m01-av/M01-D05-R062-064.md#r062--m01-f077-m010)，I005 NeedsEvidence
- [x] M01-F077-M011 Release — [R063独立段](../../reviews/m01-av/M01-D05-R062-064.md#r063--m01-f077-m011)，I005 NeedsEvidence
- [x] M01-F077-M012 QueryInterface — [R064独立段](../../reviews/m01-av/M01-D05-R062-064.md#r064--m01-f077-m012)，I005 NeedsEvidence

## 声明/配置/父门

仅声明独立方法0；52个h匹配声明不是新增定义。支持与父门不因局部清单齐备而勾。

- [ ] D05-S001 包含、Mt及WPP生成闭包Unknown。
- [ ] D05-S002 SDK/COM/SAL/分配宏配置与架构ABI Unknown/NeedsEvidence。
- [ ] D05-S003 生命周期、线程、断连及调用闭包NeedsEvidence。
- [ ] D05-S004 CandidateOnly与逐方法双向映射/事件合同NeedsEvidence。
- [ ] D05-S005 问题验收、完整D05组及M01父门Unknown。

全M01分母Unknown / MethodInventoryIncomplete；第三阶段GlobalLocked直到13模块阶段二全部审完。x86/x64/托管NotRun；无运行/构建/测试/发布或源码/expected修改。
