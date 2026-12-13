# M10 I01-P26–P29：窗口、通用目标、策略及事件

[原簇](module-issue-reconciliation-i01-i05.md#i01-issues)只结转这一簇。复用 P26–P29 的包装/候选形状及[通道提交](i01-p06-p11-channel-direct-delta.md)，不重计视觉树或显示设备 owner。原生路径相对 WpfGfx/core。

- **窗口建立与 DPI。** `uce/generated_process_message.inl:1545–1581,1798–1825` 的 HWND 创建走合成特例，DPI 则向已有 HWND 目标委派。`uce/hwndtarget.cpp:398–437` 创建写入 HWND、清色、DPI 及 awareness context 并更新 flags；变更路径只用两轴，不读 `AfterParent`。托管 `HwndTarget.cs:746,1789` 为不同生产点；不从无读字段推断消息布局可删，也不从 HWND `UIntPtr` 转换证明有效 ABI。P26 所查候选 switch 无同形 DPI 分支，保留限定负证与目标创建/失败路径差异。
- **通用目标与根。** `Renderer.cs:63–119` 先建目标、发送原始指针，再建/设根并提交，绘制后另提交和 Present；`uce/printtarget.cpp:136–146` 消费宽高与指针，`UtilMisc.h:69` 的 `ReplaceInterface` 释放旧引用、赋值、再加新引用。后者不能证明入队到消费之间持有，也不同于候选 P27 的先取新引用。`uce/rendertarget.cpp:138–168` 先注销旧根监听，非零才查类型、注册并赋值；零键和注册失败处本体未显式清根槽，不能当先验证再原子替换。待证运行寿命留原簇。
- **窗口设置、颜色/flags 和失效。** `HwndTarget.cs:2221–2269` 禁用推进 cookie 并走带外通道，启用用最新 cookie 在带内，首禁用可闭批、提交、SyncFlush；`hwndtarget.cpp:511–578` 校验层/透明位，子窗口按启用处理；非子窗口启用必须匹配已收禁用 cookie，否则成功边直接退出。`:660–717` 清色按字段拷贝，可能因 alpha 添加目标重建标志；设置 flags 仅接受原允许集并保留其余本地位。`:724–741` 失效先解除无屏访问标记再看矩形，发送侧闭批/提交不等于立即呈现。求值、透明效果和跨批交错未实测。
- **策略作用域与 ETW。** `MediaContext.cs:1188–1215` 建通道后发送策略，随后通知注册、建立 ETW 资源与 tier 请求，最后闭批/提交；`uce/composition.cpp:1219–1231,635–652` 策略写全局 partition manager 兼容设置，读边位于显示状态无效分支，不是候选的分区局部状态。ETW 有原消费者：`MediaContext.cs:2016–2031` 条件发送 renderID，并另发托管 begin 事件；`generated_process_message.inl:642–670` 查资源后更新，`resources/etwresource.cpp:54–89` 保存 id、非零置待发，零值不显式清既有待发位；`composition.cpp:2074–2090` 在 FlushChannels 调 OutputEvent，调用 provider 后清位。不是提交即发，也不保证多次更新各产生一条。候选仅有声明/资源创建的既有负证不升级为缺实现。

**裁决：** 最后一簇的限定静态直边已处置，I01 的 12 个正式簇继续开放。配置、实际导入/命令布局及 PE 归产物；窗口重排、指针有效期间、显示设备与事件记录另获授权。无新增签名或候选键；不勾正式门，四格 `NotRun`。只从[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)续接。