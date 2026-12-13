# M10 A13 — API 项目静态收口

[原账](checklist-001.md#a13-task) · [权威账](index.md#a13-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a13-closeout-next)。

单原键 `core/api/api.vcxproj`。[P01](a13-project.md#p01) 已盘至 70 行 EOF：六个配置项，`StaticLibrary`、`CLRSupport=false`，四处导入，PCH 的 `Use`／`Create` 及 13 个编译项。[P02](a13-project.md#p02) 已定位 `WpfCppProps` 文本来源并核对同 GUID 的 D06／D07 消费边。解决方案文本的 x86→Win32／x64 映射不证明其他入口下 arm64 的生效情况。PCH、解决方案及 DLL 项目保留 A12、D06、D07 原归属。

<a id="a13-disposition"></a>
静态父项可勾：单一 B 类物理键与支持处置双向差集为零，无原方法定义，不增签名或支持计数。[A13-NE01](a13-project.md#a13-ne01) 正式 `NeedsEvidence`：属性优先级、VC 导入／覆盖、实际 PCH 绑定、静态库及 DLL 链接产物，待授权后按配置取证。A13 **0／0**，M10 **562／562**；正式分母仍 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
