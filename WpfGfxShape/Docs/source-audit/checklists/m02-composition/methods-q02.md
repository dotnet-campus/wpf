# M02-S2-Q02：MIL 平面 API

[组](checklist-001.md#q02-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L13) · [物理登记](../../inventory/m02-composition/files-001.md#L15) · [证据账](../../reviews/m02-composition/q02-flat-api.md)。owner M02/A/Q02。

F003 `core/uce/apifunc.cpp:1–1067`：39 个自由函数；下列签名统一 `WINAPI`，省略 SAL 与不影响类型的参数名。M032/M033 各有两个独立条件分支键，不进入定义分母；[M039 的 AMD64 intrinsic 别名](../../reviews/m02-composition/q02-flat-api.md#q02-b29)归既有 S01 配置支持，不另立分支键；实际编译与 ABI 待证。诊断数据、计量及外部声明不另立执行键。位置为名称行。候选边、引用和错误由批证据记录。

- [x] <a id="q02-b01"></a>B01 · M001 `HRESULT MilVersionCheck(UINT)` · 38。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b01)
- [x] <a id="q02-b02"></a>B02 · M002 `HRESULT MilCompositionEngine_InitializePartitionManager(int)` · 73。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b02)
- [x] B02 · M003 `HRESULT MilCompositionEngine_UpdateSchedulerSettings(int)` · 92。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b02)
- [x] B02 · M004 `HRESULT MilCompositionEngine_DeinitializePartitionManager()` · 111。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b02)
- [x] <a id="q02-b03"></a>B03 · M005 `HRESULT WgxConnection_SameThreadPresent(HMIL_CONNECTION)` · 129。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b03)
- [x] B03 · M006 `BOOL WgxConnection_ShouldForceSoftwareForGraphicsStreamClient()` · 150。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b03)
- [x] <a id="q02-b04"></a>B04 · M007 `HRESULT WgxConnection_Create(bool, HMIL_CONNECTION*)` · 186，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b04)
- [x] <a id="q02-b05"></a>B05 · M008 `HRESULT WgxConnection_Disconnect(HMIL_CONNECTION)` · 212。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b05)
- [x] <a id="q02-b06"></a>B06 · M009 `HRESULT MilConnection_CreateChannel(HMIL_CONNECTION, MIL_CHANNEL, MIL_CHANNEL*)` · 228，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b06)
- [x] <a id="q02-b07"></a>B07 · M010 `HRESULT MilConnection_DestroyChannel(MIL_CHANNEL)` · 261。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b07)
- [x] <a id="q02-b08"></a>B08 · M011 `HRESULT MilChannel_CloseBatch(MIL_CHANNEL)` · 276。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b08)
- [x] B08 · M012 `HRESULT MilChannel_CommitChannel(MIL_CHANNEL)` · 291。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b08)
- [x] B08 · M013 `HRESULT MilComposition_SyncFlush(MIL_CHANNEL)` · 308。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b08)
- [x] <a id="q02-b09"></a>B09 · M014 `HRESULT MilComposition_PeekNextMessage(MIL_CHANNEL, MIL_MESSAGE*, size_t, BOOL*)` · 323。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b09)
- [x] <a id="q02-b10"></a>B10 · M015 `HRESULT MilComposition_WaitForNextMessage(MIL_CHANNEL, DWORD, const HANDLE*, BOOL, DWORD, DWORD*)` · 343，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b10)
- [x] <a id="q02-b11"></a>B11 · M016 `HRESULT MilResource_CreateOrAddRefOnChannel(MIL_CHANNEL, MIL_RESOURCE_TYPE, HMIL_RESOURCE*)` · 385。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b11)
- [x] <a id="q02-b12"></a>B12 · M017 `HRESULT MilResource_DuplicateHandle(MIL_CHANNEL, HMIL_RESOURCE, MIL_CHANNEL, HMIL_RESOURCE*)` · 403，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b12)
- [x] <a id="q02-b13"></a>B13 · M018 `HRESULT MilResource_ReleaseOnChannel(MIL_CHANNEL, HMIL_RESOURCE, BOOL*)` · 425。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b13)
- [x] B13 · M019 `HRESULT MilResource_GetRefCountOnChannel(MIL_CHANNEL, HMIL_RESOURCE, UINT*)` · 444。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b13)
- [x] <a id="q02-b14"></a>B14 · M020 `HRESULT MilChannel_SetReceiveBroadcastMessages(MIL_CHANNEL, bool)` · 463。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b14)
- [x] B14 · M021 `HRESULT MilChannel_GetMarshalType(MIL_CHANNEL, MilMarshalType::Enum*)` · 481。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b14)
- [x] <a id="q02-b15"></a>B15 · M022 `HRESULT MilResource_SendCommand(VOID*, UINT32, bool, MIL_CHANNEL)` · 499。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b15)
- [x] <a id="q02-b16"></a>B16 · M023 `HRESULT MilChannel_BeginCommand(MIL_CHANNEL, VOID*, UINT32, UINT32)` · 523。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b16)
- [x] B16 · M024 `HRESULT MilChannel_AppendCommandData(MIL_CHANNEL, VOID*, UINT32)` · 547。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b16)
- [x] B16 · M025 `HRESULT MilChannel_EndCommand(MIL_CHANNEL)` · 570。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b16)
- [x] <a id="q02-b17"></a>B17 · M026 `HRESULT MilResource_SendCommandMedia(HMIL_RESOURCE, IMILMedia*, MIL_CHANNEL, bool)` · 600，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b17)
- [x] <a id="q02-b18"></a>B18 · M027 `HRESULT MilResource_CreateCWICWrapperBitmap(IWICBitmapSource*, IWICBitmapSource**)` · 662，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b18)
- [x] <a id="q02-b19"></a>B19 · M028 `HRESULT MilResource_SendCommandBitmapSource(HMIL_RESOURCE, IWICBitmapSource*, MIL_CHANNEL)` · 718，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b19)
- [x] <a id="q02-b20"></a>B20 · M029 `HRESULT MilChannel_SetNotificationWindow(MIL_CHANNEL, HWND, UINT)` · 757。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b20)
- [x] <a id="q02-b21"></a>B21 · M030 `VOID MilCompositionEngine_EnterCompositionEngineLock()` · 783。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b21)
- [x] B21 · M031 `VOID MilCompositionEngine_ExitCompositionEngineLock()` · 797。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b21)
- [x] <a id="q02-b22"></a>B22 · M032 `HRESULT MilPlayer_Create(HMIL_PLAYER*)` · 802。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b22)
- [x] <a id="q02-b23"></a>B23 · M033 `HRESULT MilPlayer_Process(HMIL_PLAYER, const BYTE*, const BYTE*, const BYTE*, UINT)` · 824，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b23)
- [x] <a id="q02-b24"></a>B24 · M034 `HRESULT MilCompositionEngine_GetComposedEventId(UINT*)` · 865。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b24)
- [x] <a id="q02-b25"></a>B25 · M035 `VOID MilUtility_GetTileBrushMapping(const D3DMATRIX*, const D3DMATRIX*, MilStretch::Enum, MilHorizontalAlignment::Enum, MilVerticalAlignment::Enum, MilBrushMappingMode::Enum, MilBrushMappingMode::Enum, const MilPointAndSizeD*, const MilPointAndSizeD*, MilPointAndSizeD*, MilPointAndSizeD*, D3DMATRIX*, BOOL*)` · 888，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b25)
- [x] <a id="q02-b26"></a>B26 · M036 `VOID SetMilPerfInstrumentationFlags(UINT)` · 953。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b26)
- [x] <a id="q02-b27"></a>B27 · M037 `HRESULT MilGlyphRun_GetGlyphOutline(IDWriteFontFace*, USHORT, bool, double, byte**, UINT*, MilFillMode::Enum*)` · 970，独占。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b27)
- [x] <a id="q02-b28"></a>B28 · M038 `HRESULT MilGlyphRun_ReleasePathGeometryData(byte*)` · 1024。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b28)
- [x] <a id="q02-b29"></a>B29 · M039 `LONGLONG GetNextPerfElementId()` · 1055，独占；AMD64 intrinsic 别名。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-b29)

- [x] <a id="q02-s01"></a>S01 · PCH、导出表、调用者及架构/配置支持（仅静态）。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-s01)
- [x] <a id="q02-s02"></a>S02 · 计量、仪表全局与生成协议/布局支持（仅静态）。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-s02)
- [x] <a id="q02-reconciliation"></a>局部静态对账：39/39 签名、2/2 支持片。[证据](../../reviews/m02-composition/q02-flat-api.md#q02-reconciliation)
<a id="q02-player-branches"></a>

### B22/B23 · 条件分支静态登记

以下勾选只核销源码分支与验收判据登记，不核销[实际 Win32/x64 编译绑定、导出、映射及行为](../../reviews/m02-composition/q02-flat-api.md#q02-player-config)。

- [x] <a id="q02-m032-ordinary"></a>`F003:M032/ORDINARY` · 宏未定义或为 0；空出参拒绝，非空槽原值不变。[证据与判据](../../reviews/m02-composition/q02-flat-api.md#q02-m032-ordinary)
- [x] <a id="q02-m032-prerelease"></a>`F003:M032/PRERELEASE` · 宏非零；工厂失败保留槽，成功写所得句柄。[证据与判据](../../reviews/m02-composition/q02-flat-api.md#q02-m032-prerelease)
- [x] <a id="q02-m033-ordinary"></a>`F003:M033/ORDINARY` · 宏未定义或为 0；必需项非空后返回 `E_NOTIMPL`，不读缓冲。[证据与判据](../../reviews/m02-composition/q02-flat-api.md#q02-m033-ordinary)
- [x] <a id="q02-m033-prerelease"></a>`F003:M033/PRERELEASE` · 宏非零；必需项非空后转交包头、数据与长度。[证据与判据](../../reviews/m02-composition/q02-flat-api.md#q02-m033-prerelease)

<a id="q02-b25-mapping-disposition"></a>

**B25/M035：** [坐标、变换顺序及空/退化输出判据](../../reviews/m02-composition/q02-flat-api.md#q02-b25-mapping-contract)已静态落账；区分原生矩阵不写与托管保留 Identity。实际导出/加载、双架构 ABI 和布局、非有限值及舍入输出仍 `NeedsEvidence`；原方法勾选和正式门不变。

<a id="q02-glyph-buffer-disposition"></a>

**B27/M037 与 B28/M038：** [所有权合同](../../reviews/m02-composition/q02-flat-api.md#q02-glyph-buffer-contract)已补静态场景；两个既有方法框保持独立。托管释放前异常跳过 B28 是静态反例；实际触发、face/sink 引用、堆余额、同模块绑定及双架构 ABI 仍 `NeedsEvidence`。不新增问题单或定义键。

- [ ] 静态交付处置：[共享证据分类、冻结判据与未决边界](../../reviews/m02-composition/q02-flat-api.md#q02-high-value-disposition)已登记；未满足静态穷尽条件，不勾。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
