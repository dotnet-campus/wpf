# M10 A15 — API 渲染上下文头静态收口

[原账](checklist-001.md#a15-task) · [权威账](index.md#a15-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a15-closeout-next)。

唯一原键 `core/api/api_rendercontext.h`。[P07](a15-rendercontext.md#p07) 将七个闭合定义与签名和评审回链逐一对齐：[P05](a15-rendercontext.md#p05) 的构造、析构及采样坐标访问器共三项，[P06](a15-rendercontext.md#p06) 的显示设置和 DPI 访问器共四项。双向差集、重复和缺审查回链均为零。头保护、前置声明和状态成员留支持账；A14 是直接包含边，经 A14 的 PCH 链不另计定义。

<a id="a15-disposition"></a>
静态父项可勾：1 原键，7 个既有方法及其支持处置已对账，不重审、不复计。正式 `NeedsEvidence`：[A15-NE01](a15-rendercontext.md#a15-ne01) 的 2D／3D 状态及释放顺序、[A15-NE02](a15-rendercontext.md#a15-ne02) 的显示集非空／索引／引用及 DPI 弱指针寿命，连同有效配置、布局与断言差异，待授权取证。A15 **7／7**，M10 **562／562**；正式分母仍 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
