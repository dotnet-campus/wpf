# R04/C03 S03：F026 M031–M043

[库存003](../../inventory/m01-av/methods-c03-003.md#L7)与[真实框003](../../checklists/m01-av/methods-c03-003.md#L5)逐行对应。键前缀 `M01-F026-`，签名为 `HRESULT STDMETHODCALLTYPE CFakePP::` 加表中成员，M036 无 `STDMETHODCALLTYPE`；`O`=`__out_ecount(1)`。全为 `DBG!=0`，SourceLocated / Reviewed（有限静态），CandidateOnly / NeedsEvidence。候选 I=IndependentMediaIdentity.cs、V=VideoSlave.cs（均 Core/Av）；各报告的 N01 独立待证。

| 键 / 独立报告 | 成员 | F026 定义 / F027 声明 | 候选局部与 N01 |
|---|---|---|---|
| [M031](M01-C03-M031.md) | `NeedUIFrameUpdate()` | 815–819 / 157 | I 583–612；帧请求代次及消费 |
| [M032](M01-C03-M032.md) | `Shutdown()` | 829–850 / 159 | I 819–863/892–896/959–960；同步等待与异步关闭完成 |
| [M033](M01-C03-M033.md) | `ProcessExitHandler()` | 859–865 / 161 | I 865–890/961–962；代理关闭与资源退休 |
| [M034](M01-C03-M034.md) | `HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 875–913 / 174（ppv 同参） | I 899–920/1219–1246、V 5–26；三接口身份及外层引用 |
| [M035](M01-C03-M035.md) | `BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pbFrameReady)` | 919–939 / 54–60 | V 132–195、VideoComposition.cs 32–57、IndependentVideoPlaybackOwner.cs 389–419、CompositionNotifier.cs 64–85；帧就绪/时钟通知 |
| [M036](M01-C03-M036.md) | `CreateDevice(__deref_out CD3DDeviceLevel1 **ppD3DDevice)` | 942–998 / 196–200 | Core/Direct3D9DeviceManager.cs 209–245、Core/Direct3D9Objects.cs 379–430；SW 请求与初始化/输出所有权 |
| [M037](M01-C03-M037.md) | `BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_out_ecount(1) IWGXBitmapSource **ppWGXBitmapSource)` | 1015–1094 / 62–65（ppMILBitmapSource 同参） | Core/Direct3D9Device.cs 3511–3518 与 M038 消费者窗口；生成器及服务/bitmap 所有权 |
| [M038](M01-C03-M038.md) | `EndRender()` | 1101–1112 / 67–68 | Core/Direct3D9SurfaceRenderTarget.cs 3631–3677、Core/Direct3D9SoftwareRenderTargetSurface.cs 657–705；借用配对及错误 |
| [M039](M01-C03-M039.md) | `EndComposition(__in CMilSlaveVideo *pCaller)` | 1114–1120 / 70–72 | V 20–27/132–195；结束配对和引用职责 |
| [M040](M01-C03-M040.md) | `GetContentRectF(O MilPointAndSizeF *prcContent)` | 1130–1160 / 78–80 | IndependentVideoFrameOwner.cs 11–33；浮点矩形、尺寸来源及终止输出 |
| [M041](M01-C03-M041.md) | `GetContentRect(O MilPointAndSizeL *prcContent)` | 1171–1191 / 74–76 | IndependentVideoFrameOwner.cs 11–33；整数域及提前返回输出 |
| [M042](M01-C03-M042.md) | `RegisterResource(__in CMilSlaveVideo *pSlaveVideo)` | 1199–1215 / 84–86 | V 12–17/51–112、CompositionNotifier.cs 22–45/64–85；单指针与借用/回调 |
| [M043](M01-C03-M043.md) | `UnregisterResource(__in CMilSlaveVideo *pSlaveVideo)` | 1222–1239 / 88–90 | V 94–112/178–195/212–233、CompositionNotifier.cs 48–85；注销身份及在途通知 |

D=R=C=F026 M031–M043；六向差集仅在已核文档内为空。13 条 h 声明只配对。M037/M038/M042/M043 的 cpp 返回类型文本与头文件宏拼写不同，按库存归一，不另立键；M034 引用 h:49 的 COM 支持不计此片，实际 COM/ABI、配置与生成仍 Unknown。原→候选缺真实 fake 绑定、关闭/引用和 bitmap 配对合同；候选→原缺具体设备/绘制/通知消费者的反向归属。最小后续取证（须另授权）：钉住 DBG renderer/provider 实例及其 Begin/End 成功失败配对。

片内覆盖 13（组内累计 43），组增量 0，新增 known/Reviewed 0；不计 B07 组外片。四格 NotRun，Stage3GlobalLocked，父门不勾。
