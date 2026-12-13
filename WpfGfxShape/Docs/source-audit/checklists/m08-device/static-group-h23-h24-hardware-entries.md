# M08 H23／H24 硬件头与资源入口：静态整组复核

<a id="h23-h24-static-closure"></a>

按 [物理账](../../inventory/m08-device/files-001.md#L40-L41) 和[旧支持原证](support-h23-h24-hardware-header-resource.md#h23-h24-hardware-support-review)分别反查原组。旧证的包含、生产与消费边不重计；本次对原文件读至末尾，补上整组判定。

| 原组 | 全文件与本地合同 | 反查／停止点 |
| --- | --- | --- |
| H23 | [`hw.h` 1–110][header] 只有注释及有序包含：状态、资源与回退先于渲染类型、设备、显示目标和互操作；最后引效果 ID。无本地条件、守卫、类型或方法定义。 | 旧证的 H78 PCH 和 `BaseSurfRT` 直接消费闭合聚合职责；后者的实例化以及被包含的定义不计回 H23。 |
| H24 | [`hw.rc` 1–12][resource] 先取 Windows 定义，再取文字 ID／RC，随后取效果 ID／生成位置的 RC；无本地资源正文、方法或条件。 | H25 项目列入 `hw.rc`，H79 声明模板输出；分别回链 H80/H81 与 [S03/S04](static-group-s02-s03-s04-s09.md#effect-support-static-closure)，不把两套同名头或模板与中间文件混同。 |

H23、H24 均无本地定义余项，故分别从静态差集移出，方法净增 0。H25/H78/H79/H80/H81 只是边证，不随包关组。实际包含解析、编译／链接、资源装载、候选映射及验收留证；不改变正式门。

[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h#L1-L110
[resource]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.rc#L1-L12
