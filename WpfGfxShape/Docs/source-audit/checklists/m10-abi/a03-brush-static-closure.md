# M10 A03 — 画刷对象静态收口

[原账](checklist-001.md#a03-task) · [权威账](index.md#a03-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a03-closeout-next)。复用 [十窗定位](a03-remainder-tenth-window.md#a03-located-reconciliation) 与 [P40 对账](a03-p40-shader-placement-reconciliation.md#a03-finite-key-reconciliation)：43 源＋27 头显式（含两 DBG 键）＋30 分配＋15 COM＝115。宏各签名已独立交付，不重审；共享被调体、声明、包含实例不再计。

**支持余项。** `api_brush.cpp:20–29` 的五个类 meter 与 `api_brush.h:30/93/147/217/500` 的 `MtExtern` 配对，合用 [Solid 共享链](a03-solid-inventory.md#a03-solid-support)与 P40 各类宏位点证据。另两项 `CMILBrushFocalGradient` 和 `MBitmapBrushData` 是 `MILApi`／`MILRawMemory` 的计量数据；在原 `core` 精确搜索只见定义，未见同名消费或类定义，不据此判生产无用，不另造方法。A02/A01 基类以及 PCH、项目项均保留原 owner。

**消费和候选边界。** 原 `core/resources` 搜五类限定 `::Create(`，位图入口命中 BlurEffect:574、DropShadowEffect:152、radialgradient:611；ShaderEffect:964 回接软件 effect 工厂。只是文本消费，不证明所有重载被调用。候选复用 [P04/P05](a03-p05-placement.md#a03-p05-evidence) 的 K3 owner／借用视图边界和 [P40](a03-p40-shader-placement-reconciliation.md#a03-p40-evidence) 的着色器 placement 对照：固定大小 owner 不能解释原数组 Cookie、placement 来源及失败配对；不判缺实现或等价。

<a id="a03-disposition"></a>
两原键静态收口，115／115，+0／+0；计量数据、构析与宏边各有处置。A03-NE01 保留，待授权核有效配置、实际分配/失败/引用绑定、着色器存储来源及双架构 ABI。原静态盘点已覆盖余窗，不把动态观察作本次闭合依据。正式验收未勾，四格 `NotRun`，`Stage3=GlobalLocked`。
