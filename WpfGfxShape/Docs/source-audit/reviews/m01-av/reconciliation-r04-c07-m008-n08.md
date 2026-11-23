# R04/C07 / M01-F025-M008 / N08 静态补证

仅核硬件媒体缓冲区错误转换、`NOMEDIATYPE` 例外和候选一个视频取帧调用点的返回链。N06/N07 不重开；不扩设备策略，支持方法不另计。

**原版（`src/Microsoft.DotNet.Wpf/src/WpfGfx`）**：`core/av/hwmediabuffer.cpp:182–255,418–519` 的 `CHWMFMediaBuffer::Init` 与 `CopyBitmap` 各自在 cleanup 先做 `EXPECT_SUCCESS(hr)`，再仅对不等于 `WGXERR_AV_NOMEDIATYPE` 的值调用 presenter helper，最后 `RRETURN(hr)`。`Init` 建立 mixer/系统内存表面，并调用 `CopyBitmap(false)`，该调用不取回渲染目标数据；`CopyBitmap(true)` 才可能由 `GetRenderTargetData` 失败进入转换，其失败清理中的解锁结果被忽略。`GetBitmapSource` 仅在显示设备不同且系统内存无效时调用 `CopyBitmap()`，该层 `IFC`/`RRETURN` 不再执行同一转换（同文件 95–143；`hwmediabuffer.h:103–106` 声明默认 `fetchData=true`）。`samplequeue.cpp:1366–1394` 在缺类型时于 `CMFMediaBuffer::Create` 之前就返回该错误；该来源不能被画成必经硬件 buffer 的链。

**HRESULT 归属**：`EvrPresenter.inl:25–52,118–138` 的 helper 把非 fallback、且不是 `MF_E_TRANSFORM_TYPE_NOT_SET` 的失败换成 `WGXERR_AV_UNKNOWNHARDWAREERROR`；成功值、已分类 fallback 值（包括该未知硬件错误）以及该 MF 值保留。`WGXERR_AV_NOMEDIATYPE` 是两个 buffer 调用点绕过 helper 的独立例外，不能与 helper 的 MF 特例混称。`include/wgx_error.h:18–24,188–204` 与 `include/wgx_error.cs:153–166` 对应 MIL 失败码 `0x88980501`、`0x8898050E`。`shared/util/UtilLib/instrumentationapi.h:242–243,304–314,507–515,707` 的定义文本显示 `IFC` 赋值并在失败时跳 cleanup，`RRETURN` 检查后返回收到的值；未做实际预处理。

**候选一条链（`WpfGfxShape/Code/WpfGfxShape/Core`）**：硬件视频绘制 `GeneratedHardwareVisualRenderer.cs:119–124,188–207` 的 `DrawVideo` 调用 `GeneratedMediaPlayerResource.AcquireSystemFrame`。当本地 source/独立帧都未选中且 `_systemMedia` 是调用方提供的有效 COM 身份时（`GeneratedMediaPlayerResource.cs:87–110,155–203`），`Av/SystemVideoSample.cs:22–64` 在 `syncChannel=true`、显示设备参数为 0 的调用中，原样返回 renderer 槽 4 的负值；该返回分支仍为 null/false，已开始的合成会清理，槽 6 清理结果不覆盖原返回。`AcquireSystemFrame` 不通知新帧且原样返回，`DrawVideo` 与外层 `Draw` 也原样返回该负值。本仓库可见边界是槽 4 的输出，不能证明其负值由硬件缓冲区生成，或槽内已如何改写。反向核对同一调用点：取帧成功后，`DrawWic` 才做 D3D 上传；例如 `Direct3D9InteropColorSource.cs:84–135` 的 D3D9 槽 23 创建默认池纹理失败，经 `DrawWic`（`GeneratedHardwareVisualRenderer.cs:249–258`）到 `DrawVideo`/`Draw` 原样返回，不回流到 `AcquireSystemFrame`，不充作取帧失败证据。

**配置边界**：原版 `core/av/av.vcxproj:3–82` 为 Win32/x64/arm64 Debug/Release 静态库，presenter、`hwmediabuffer.cpp` 编译项无单独条件；`hwmediabuffer.cpp:20–21`、`precomp.hpp:72–90` 可见 PCH、`.tmh` 和 presenter 包含，不绑定实际 SDK/生成或导入后的配置。候选 `WpfGfxShape.csproj:3–23` 默认 `net10.0` NativeAOT shared library，另有非 AOT managed acceptance 命名条件；本地 `Directory.Build.props:1–11` / `.targets:1–12` 不选媒体实现。上述分支取决于运行时媒体身份及硬件绘制路径；未证具体目标宿主、架构或构建模式实际选择该分支，也未证外部槽内部的硬件生产者及两个例外的 HRESULT 合同。

**状态**：N08 `CandidateOnly / NeedsEvidence`、Confirmed0。原版转换责任与候选可见传播已定位；候选同职责的硬件取帧生产端到槽 4 仍断链。缺证不宣称等价、不等价或缺实现；既有有限 Reviewed 保留，方法、覆盖、发现净增 0，窄门和父门不勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 `NotRun`；`Stage3GlobalLocked`。

**下一可独立分派（未启动）**：R04/C07 M004-N04，仅核原版 `GetCurrentMediaType` 的 shutdown 返回边界，以及候选本地 `IndependentMediaIdentity` 的 Close 命令入口到 `CompleteCloseAsync` 与 `IndependentVideoPlaybackOwner` 的完成结算（现有报告未读的 `Run` 376 行以后）。分别记同步返回、已接受工作及异步清理结果归属；不要求已知缺项中的外部 renderer、硬件取帧生产者或目标媒体分支绑定，不重开 N06/N07。
