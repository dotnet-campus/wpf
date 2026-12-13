# M10 主 DEF 候选声明签名余差

[命名枚举](module-candidate-named-exports.md) · [原组 D05](checklist-002.md#d05-task)。仅补 D05 名称表未抄录的候选声明，不新增原定义键、不复审方法体。已有完整候选类型序列：D05 [P03](d05-p03-com-factory-exports.md) 4、[P04](d05-p04-factory-resource-target.md) 6、[P05](d05-p05-media-control.md) 9、[P06](d05-p06-media-state.md) 13，共 32，直接复用。以下 74 条以仓内 `wpfgfx.def` 行为唯一键；每组标题回链逐名原定义及 owner。`Abi/` 文件以短名标识，`:行` 是候选属性行；签名保留返回及按序的参数类型，所有条目明示 Stdcall。参数名不参与此静态 ABI 声明索引。

## P07–P08（22）

| 原 DEF 行 | 候选声明锚 | 候选签名 |
|---|---|---|
| [47–50](d05-p07-buffer-stream-version.md) | DoubleBufferedBitmapExports :33/:73/:86/:83 | `int Create(uint,uint,double,double,Guid*,nint,nint*)`；`int GetBack(Instance*,nint*,uint*)`；`int AddDirty(Instance*,Direct3D9BitmapSourceRectangle*)`；`int Protect(Instance*)` |
| 52–53 | ManagedStreamExports :64/:111 | `int Create(Descriptor*,nint*)`；`int WriteExport(nint,byte*,uint,uint*)` |
| 55；57 | SystemPolicyExports :20；ComIdentityExports :8 | `int UpdateSystemParameters()`；`int VersionCheck(uint)` |
| [59–61](d05-p08-composition-connection.md) | UceChannelExports.Notifications :9/:12/:15 | `void EnterCompositionLock()`；`void ExitCompositionLock()`；`int GetComposedEventId(uint*)` |
| 62–66 | UceChannelExports :149/:220/:444/:433/:40 | `int CreateChannel(nint,nint,nint*)`；`int DestroyChannel(nint)`；`int Commit(nint)`；`int Close(nint)`；`int Create(byte,nint*)` |
| 67–69 | SystemPolicyExports :23；UceChannelExports :80/:133 | `int ShouldForceSoftwareForGraphicsStreamClient()`；`int Present(nint)`；`int Disconnect(nint)` |
| 70–72 | PartitionManagerExports :58/:84/:90 | `int Initialize(int)`；`int Update(int)`；`int Deinitialize()` |

## P09（21）

| [原 DEF 行与 owner](d05-p09-player-messages-commands.md) | 候选声明锚 | 候选签名 |
|---|---|---|
| 74–75 | RetailPlayerExports :9/:12 | `int Create(nint*)`；`int Process(nint,byte*,byte*,byte*,uint)` |
| 77–78 | TileMappingExports :10；PixelBufferExports :9 | `void GetMapping(Matrix4x4*,Matrix4x4*,uint,uint,uint,uint,uint,MilRectD*,MilRectD*,MilRectD*,MilRectD*,Matrix4x4*,int*)`；`int Copy(byte*,uint,uint,uint,byte*,uint,uint,uint,uint,uint)` |
| 80；82–83 | UceChannelExports :463/:121；UceChannelExports.Notifications :52 | `int SyncFlush(nint)`；`int PeekNextMessage(nint,void*,nuint,int*)`；`int WaitForNextMessage(nint,uint,nint*,int,uint,uint*)` |
| 85–88 | UceChannelExports :257/:272/:290/:344 | `int CreateResource(nint,uint,uint*)`；`int Duplicate(nint,uint,nint,uint*)`；`int ReleaseResource(nint,uint,int*)`；`int GetRefCount(nint,uint,uint*)` |
| 90–91 | UceChannelExports.Notifications :18/:30 | `int GetMarshalType(nint,uint*)`；`int SetReceiveBroadcastMessages(nint,byte)` |
| 92–95 | UceChannelExports :357/:308/:321/:333 | `int Send(void*,uint,byte,nint)`；`int BeginCommand(nint,void*,uint,uint)`；`int AppendCommandData(nint,void*,uint)`；`int EndCommand(nint)` |
| 96–99 | BitmapSourceExports :9；UceChannelExports :392/:417；UceChannelExports.Notifications :41 | `int CreateWrapper(nint,nint*)`；`int SendBitmapSource(uint,nint,nint)`；`int SendMedia(uint,nint,nint,byte)`；`int SetNotificationWindow(nint,nint,uint)` |

## P10（31）

| [原 DEF 行与 owner](d05-p10-geometry-tail.md) | 候选声明锚 | 候选签名 |
|---|---|---|
| 101 | GeometryExports :10 | `void Arc(MilPoint2D,MilPoint2D,double,byte,byte,MilPoint2D,Matrix*,MilPoint2D*,int*)` |
| 102 | 同 :39 | `int WidenPath(Pen*,double*,Matrix*,MilFillMode,byte*,uint,double,byte,nint,MilFillMode*)` |
| 103；106 | 同 :35/:31 | `Outline`／`Flatten` 均为 `int(Matrix*,MilFillMode,byte*,uint,double,byte,nint,MilFillMode*)` |
| 104 | 同 :247 | `int PointAtLength(Matrix*,MilFillMode,byte*,uint,double,MilPoint2D*,MilPoint2D*)` |
| 105 | 同 :69 | `int Combine(Matrix*,Matrix*,MilFillMode,byte*,uint,Matrix*,MilFillMode,byte*,uint,double,byte,nint,MilCombineMode,MilFillMode*)` |
| 107 | 同 :130 | `int PolygonBounds(Matrix*,Pen*,double*,MilPoint2D*,byte*,uint,uint,Matrix*,double,byte,byte,MilRectD*)` |
| 108 | 同 :125 | `int PathBounds(Pen*,double*,Matrix*,MilFillMode,byte*,uint,Matrix*,double,byte,byte,MilRectD*)` |
| 109 | 同 :186 | `int PolygonHit(Matrix*,Pen*,double*,MilPoint2D*,byte*,uint,uint,double,byte,MilPoint2D*,int*)` |
| 110 | 同 :181 | `int PathHit(Matrix*,Pen*,double*,MilFillMode,byte*,uint,double,byte,MilPoint2D*,int*)` |
| 111 | 同 :222 | `int Relation(Matrix*,MilFillMode,byte*,uint,Matrix*,MilFillMode,byte*,uint,double,byte,uint*)` |
| 112 | 同 :102 | `int GetArea(MilFillMode,byte*,uint,Matrix*,double,byte,double*)` |
| 114 | PerformanceInstrumentation :13 | `void SetFlags(uint)` |
| 116–117；119–120 | HwndBindingExports :26/:36/:43/:51 | `AttachVisualTarget`／`DetachVisualTarget`／`AttachContent`／`DetachContent` 均为 `int(nint)` |
| 122 | ProjectedBoundsExports :9 | `int Calculate(Matrix4x4*,float*,float*)` |
| 124–127 | InteropDeviceBitmapExports :195/:395/:408/:440 | `int Create(nint,double,double,uint,nint,int,nint*,uint*,uint*)`；`void Detach(nint)`；`int AddDirty(int,int,int,int,nint)`；`int Snapshot(nint,nint*)` |
| 129–130 | GlyphOutlineExports :34/:68 | `int Outline(nint,ushort,byte,double,byte**,uint*,uint*)`；`int Free(byte*)` |
| 132–134 | ColorContextExports :10/:17/:24 | `int GetProfileBytes(nint,uint,byte*,uint*)`；`int GetType(nint,uint*)`；`int GetExifColorSpace(nint,uint*)` |
| 136；138–140 | SystemPolicyExports :31/:11/:14/:17 | `long GetNextElementId()`；`void ForceSoftware(int)`；`int IsSoftwareForced()`；`void EnableHardwareInRdp(int)` |

**裁决：** 32＋22＋21＋31＝106；候选源码声明索引无剩余未抄录键，不证明 ABI 等价。例：`WgxConnection_Create`／广播通知／发送命令／发送媒体的 `byte` 对接原 `apifunc.cpp:186–189,463–466,499–504,600–605` 的 C++ `bool`，不能与候选进程策略的 `int` 标志一律当成同宽 BOOL；`nint`/`nuint`、布局指针、回调地址以及 `MilPoint2D` 按值参数必须回原 owner 的参数/架构合同；资源、字形 buffer 释放及交互位图寿命不由签名对等推出。Retail Player 的候选是检查必要参数后返回错误的 retail 路线（`E_INVALIDARG`/`E_NOTIMPL`），不覆盖原 `PRERELEASE` 分支。有效项目、生成/链接与双架构 PE 仍 `NeedsEvidence`；运行四格 `NotRun`。不更改已审签名框和问题状态。
