# M02-S2-Q15：F027 生成命令分派支持清单

[组](checklist-001.md#q15-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L26) · [物理清单](../../inventory/m02-composition/files-001.md#L39) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。唯一 owner M02/E/Q15。

F027 `core/uce/generated_process_message.inl` 为生成的可执行支持片段，独立方法登记 0。依据原生文件 `1–34,3635–3681` 的首尾、唯一定位到的 `composition.cpp:395` 包含点，以及 `codegen/mcg/generators/commandprocessmessage.cs:63–121,134–212,215–414` 的输出结构：生成器把 case 块写入同一个 `switch`，消费点在 Q08/F013:M005 的方法体内。case、宏调用与局部变量不另计；既有处理器定义和生成器方法均不迁入 Q15。支持展开不等于逐 case 实读或实际项目/预处理绑定已验收。

## 有限支持批

- [x] <a id="q15-b01"></a>B01：首段传输同步刷新、通道资源清理（F027:15–55）及公共生成/包含合同。[报告](../../reviews/m02-composition/q15-b01-transport.md)
- [x] <a id="q15-b02"></a>B02：固定长度资源更新 `BitmapCache` 和未知命令出口（F027:3646–3681）。[报告](../../reviews/m02-composition/q15-b02-fixed-resource.md)
- [x] <a id="q15-b03"></a>B03：变长资源更新 `GuidelineSet`（F027:3612–3644）。[报告](../../reviews/m02-composition/q15-b03-variable-resource.md)
- [x] <a id="q15-b04"></a>B04：分区通知与 tier 请求（F027:57–98），与 Q08 已有处理器证据去重。[报告](../../reviews/m02-composition/q15-b04-notification-tier.md)
- [x] <a id="q15-b05"></a>B05：VBlank 同步与呈现通知（F027:99–139）。[报告](../../reviews/m02-composition/q15-b05-vblank-present.md)
- [x] <a id="q15-b06"></a>B06：通道创建、删除和复制资源句柄（F027:141–202）。[报告](../../reviews/m02-composition/q15-b06-channel-handles.md)
- [ ] <a id="q15-b07"></a>B07：从 F027:204 `D3DImage` 起的图像分派，按实际 case 边界核对。
- [ ] 其余 case 的物理分段及生成模板例外逐段追加，未读部分保持待证，不把样本推广为全覆盖。

## 待证

- [ ] 实际生成输入和产物绑定、Win32/x64 的 `DEBUG` 生效条件、解码与消费边界及剩余 case 覆盖。
- [ ] 候选生产 handler 绑定、刷新完成与资源清理生命周期、错误传播及 ABI。

组、模块和全局正式门未勾；四格 NotRun，Stage3GlobalLocked。
