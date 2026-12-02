# M02-S2-Q43：服务端通道表

[组](checklist-002.md#q43-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L27) · [物理登记](../../inventory/m02-composition/files-002.md#L42) · [证据账](../../reviews/m02-composition/q43-server-channel-table.md)。owner M02/A/Q43。

F079 `serverchanneltables.cpp:1–115` 有七个类外定义。F080 `serverchanneltables.h:1–62` 仅有对象宏、结构和声明，无本地执行体。下列成员均属 `CMilServerChannelTable`，省略 SAL。Q21 表基类与 Q42 通道不重计。

- [x] <a id="q43-b01"></a>B01 · F079:M001 `CMilServerChannelTable(UINT cbEntry)` · 17–19。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-b01)
- [x] B01 · F079:M002 `~CMilServerChannelTable()` · 21–23。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-b01)
- [x] B01 · F079:M003 `HRESULT AssignChannelEntry(HMIL_CHANNEL hChannel)` · 25–39。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-b01)
- [x] <a id="q43-b02"></a>B02 · F079:M004 `HRESULT GetServerChannelTableEntry(HMIL_CHANNEL hChannel, SERVER_CHANNEL_HANDLE_ENTRY** ppMasterEntry)` · 41–57。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-b02)
- [x] B02 · F079:M007 `HRESULT GetSlaveTableEntry(HMIL_CHANNEL hChannel, SERVER_CHANNEL_HANDLE_ENTRY** ppSlaveEntry)` · 97–113。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-b02)
- [x] B02 · F079:M006 `HRESULT GetServerChannel(HMIL_CHANNEL hChannel, CMilServerChannel** ppServerChannel)` · 76–95。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-b02)
- [x] <a id="q43-b03"></a>B03 · F079:M005 `VOID DestroyHandle(HMIL_CHANNEL hChannel)` · 59–74，独占。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-b03)

- [x] <a id="q43-s01"></a>S01 · F079 编译与基类/调用者分派支持。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-s01)
- [x] <a id="q43-s02"></a>S02 · F080 槽布局、常量及零本地定义证据。[证据](../../reviews/m02-composition/q43-server-channel-table.md#q43-s02)
- [x] <a id="q43-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q43-server-channel-table.md#q43-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
