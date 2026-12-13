# M10 I01 — 托管前端静态收口

[原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-i01-closeout-next)。仅 `WpfGfx/include/exports.cs` 这一原键；复用 [P31 全文件对账](i01-p31-source-reconciliation.md)，不重审已勾定义。

| 分类 | 复用证据与处置 |
|---|---|
| 92 个有限静态 Reviewed 定义 | P31 按原签名账去重：锁／复制 3，Channel 24，Resource／ResourceHandle 8，双 Map 16，MultiChannelResource 9，视觉／视口／3D 节点 22，合成目标与尾部通知 10。已登记定义与批次之间无待补静态键。 |
| 19 个导入声明 | [P01](i01-p01-lock-copy-resource-imports.md)–[P04](i01-p04-channel-message-imports.md) 的 2＋6＋6＋5；无本体，不计方法。 |
| 5 个独立支持包 | P02–P04 的声明组、[P05](i01-p05-message-layout.md) 消息布局及 [P30](i01-p30-resource-interface.md) 七个无体接口声明；接口声明单列，P31 为对账，不另增包。 |

`DEBUG` 与 `ENFORCE_CHANNEL_THREAD_ACCESS` 条件片沿 P31 现有记录，不复计。字段、常量、无显式本体的包装不造方法键。P31 已区分项目文本指向的 `Common/Graphics/exports.cs` 同名文件；无直接纳入边不等于证明排除。partial、M12 生成定义与候选边不并入本键。

<a id="i01-disposition"></a>
静态父项可勾：原物理键、定义、导入与支持均已处置。正式 `NeedsEvidence`：有效项目导入及编译条件、生产出口与托管绑定、x86/x64 ABI 和封送、跨 owner 映射；还需独立验证线程／锁、通道批次与通知顺序、资源所有权及失败传播。实际产物与运行观察仅在后续授权下取证。方法 +0／+0，I01 **92／92**，M10 **562／562**；正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
