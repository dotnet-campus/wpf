# A05-P20 呈现方式选择：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p19-query-caps.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p20-next)。

<a id="evidence"></a>

`A05a:517` `HRESULT CMILFactory::ComputeRenderTargetTypeAndPresentTechnique(__in_opt HWND hwnd, MilWindowProperties::Flags flWindowProperties, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags InFlags, __out_ecount(1) MilRTInitialization::Flags * const pOutFlags)`（517–616；A05b:89–96）。先令呈现方式为 HAL；有窗口才处理分层（应用管理层选 UpdateLayeredWindow，其他层选 BitBlt），若仍为 HAL，显式 GDI、旧系统 RTL 或非客户区标志使之改用 BitBlt。合成窗口分支只是注释。最终仅替换输入的 `PresentUsingMask` 位；无 out 判空或者本体内显式错误分支，OS 帮助器合同不展开。

在候选 `Abi/` 有界检索 `ComputeRenderTargetTypeAndPresentTechnique|PresentUsing|RenderNonClient|CreateDesktopRenderTarget|UpdateLayeredWindow|HWND`；所见未命中 K1 的 `BitmapRenderTargetExports` 主文件或三个同名部分。其已读工厂槽支持位图、WIC、媒体及显示查询，不因此推断 HWND 呈现算法缺失。其他命中属邻接文件，未做关联认定；有效路由、常量和配置仍挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)。

**+0 定位／+1 有限静态 Reviewed**。原待证、`PendingExpansion`、正式方法分母、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:626` 桌面目标创建单签名有限审查，限 A05a:626–697、A05b:98–104；K1 槽限定差异与 P20 搜索所见硬件目标 HWND 命中可作有界反证。校验、注册表、目标创建及显示集仅作直接调用边，不结转其他键。
