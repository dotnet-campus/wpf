# M01 依赖、风险与证据门

阶段一Stage1PlanReady / MethodInventoryIncomplete，非行为结论。原/候选revision/hash均Unknown；总体OverallOpen。
源码前缀S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`，候选C=`WpfGfxShape/Code/WpfGfxShape/`。

## 已读事实与置信度

- S+av.vcxproj:1–92：静态库、Win32/x64/arm64配置、34项ClCompile含PCH；项目列表不替代85个物理文件。高置信。
- S+av.targets:1–29：RUN_WPP、中间目录tmh生成、Release frewpp.ini配置；未运行生成器。高置信。
- S+av.h:1–45聚合媒体/COM头；S+precomp.cpp:1–6仅include；S+precomp.hpp:1–114全文为依赖聚合/宏/声明。
- S+internal.h:1–111：IMediaDeviceConsumer、IAVSurfaceRenderer、IMILSurfaceRendererProvider、AvDll系列声明；未完成对应定义清单。
- CompositionNotifier两文件全文与候选两文件全文证据见[mapping](mapping-001.md)。高置信仅限定位。
- ClockWrapper.cpp:1–151/h:1–162只部分读到TimerWrapper/RenderClock/PresenterInvoker线索，类型方法数量未知。

## 跨模块边界（引用不重复分母）

| owner | 证据/依赖 | 本模块动作 |
|---|---|---|
| M02 | composition/channel调度消费者；实际原调用位置未枚举 | 后续定位调用边，只链接owner记录 |
| M03 | CompositionNotifier.h:22、43、89所涉MediaInstance/CMilSlaveVideo中后者为外部资源；cpp:143/190消费者回调 | CMilSlaveVideo定义具体文件NeedsEvidence，不凭名称迁入M01 |
| M04/M07 | precomp.hpp包含geometry/glyph头 | 只引用，不复制其方法 |
| M05 | precomp.hpp包含scanop/sw | 核软件surface消费合同，实际调用待续接 |
| M08 | precomp.hpp包含hw，internal.h声明CD3DDeviceLevel1 | D3D设备/丢失/重建与本模块surface所有权相接，不搬文件 |
| M09 | precomp.hpp包含targets | 保留呈现消费与设备寿命边界 |
| M10 | av.h/接口与导出/COM合同交界 | M01定义由M01计；M10导出表/调用方仅交叉引用 |
| M11/M12 | std/common、wgx_av_types与trace/生成协议相关include | 确认真实物理归属后链接，不由包含次数加分母 |
| 外部SDK | WMP、MF/EVR、DXVA2、D3D9、COM等include | 系统依赖不是M01物理文件；版本/环境NeedsEvidence |

## 规划风险（非已确认缺陷）

1. 原WMP/EVR与候选公开系统媒体组件架构不同；状态、事件与时钟不能由同名类型认定等价。影响A/B/C，置信度高为架构定位风险。
2. 媒体线程/合成线程、资源注销和callback重入；已定位通知调用落点，锁/所有权合同仍未审。阶段二M006/M007各独占。
3. HRESULT与托管异常、COM引用/返回指针/ABI位宽；导出和宏实现尚未枚举，影响Native双架构，不能称兼容。
4. sample/buffer/device寿命与失败清理、呈现设备丢失、异步取消/关闭/排空均待完整调用链；当前不裁决存在缺陷。
5. 生成tmh、模板/inline、仅声明、条件编译漏数风险；方法分母Unknown，不把生成宏或未知分支算零。
6. 基准身份未冻结；所有静态定位只绑定路径与读取范围，不继承历史绿。

## 后续证据与不运行项

阶段一文件级队列已覆盖85文件；详细方法清单不阻塞其他模块规划。阶段二在全部13模块Stage1PlanReady及M13对账后，每小批审查前先补详细方法清单，再核正常/边界/失败、状态/事件、引用/锁/callback。
后续另派运行须original→repeat→candidate独立唯一gfx，父/observer零gfx，同冻结合同，不放宽预期/容差，不生产委托原版。
x86=NotRun，x64=NotRun，ARM64=NotApplicable-UserScopeDecision；静态计划不声称兼容。
DLL驻留不免除对象/线程/callback清理（DEC-0004）。历史DecisionBlocked/DeviceBlocked/AudioNonZeroOneDspNotImplemented不解除。
本轮生产/测试修改0，无终端、脚本、构建、测试、发布、运行、其他子智能体、artifacts整理。
