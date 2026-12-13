# A16-P20 位图目标清屏

Owner `M10-S2-A16` · [领取](a16-p19-get-bitmap.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p20-next)。仅 `A16:166`。

- 原 `core/api/exports.cpp:165–195`：先建立 `CFloatFPU` 作用域守卫（注释要求 24 位精度），后判目标空并返回 `E_INVALIDARG`；查询 `IID_IMILRenderTarget`，仅在成功时用四分量全零色与 `CAliasedClip(NULL)` 调 `Clear`；查询或清屏后均释放非空临时接口，返回当前 HRESULT。`.def:22` 为名称证据。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/BitmapRenderTargetExports.cs:202–225`：同名 Stdcall，空目标短路；槽 0 查目标接口，失败跳过清屏；成功用四个零及 `IsNull=1` 的结构调用槽 4，`finally` 释放。出口未见对应 FPU 守卫；不据此推断实际像素或调用方浮点状态。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际目标、裁剪布局、有效精度与清除范围、两架构绑定留原组；影响画布内容和浮点状态。另领从目标生产与槽绑定核到实际清屏路径。+0／+1，A16 **57／9**、M10 **353／305**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P21：仅 `:201`、`:212`、`:221` 的媒体打开、停止、关闭出口，不展开会话实现。
