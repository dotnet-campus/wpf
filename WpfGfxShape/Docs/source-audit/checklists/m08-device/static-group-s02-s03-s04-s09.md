# M08 效果着色器的说明、模板与 ID：静态整组复核

<a id="effect-support-static-closure"></a>

[原物理账](../../inventory/m08-device/files-003.md#L19-L27)与[原队列](../../plans/m08-device/queue-002.md#L12-L19)反查每组正好一文件。本批复用并全文复读[说明旧证](support-s09-s02-shader-source-notes.md#shader-source-notes-review)和[八项模板／ID／目标旧证](support-s03-s04-effect-resources.md#s03-s04-effect-resource-review)，不重新累加支持或方法分子。

| 原组 | 已覆盖的全部本地合同 | 静态定义 |
| --- | --- | ---: |
| S02／CA | README 1–18：历史 SDK/FXC 与 S01，现行 H79 生成和模板复制；不列入八项输入。 | 0 |
| S03／CA | 模板 1–10：八条资源声明与 H79 八个输出名双向一一对应，H24 静态包含边接收复制位置；没有内嵌 shader 定义。 | 0 |
| S04／C6 | 头 1–22：八个 ID（900–907），无未配对的宏或条件体；VS、直通 PS、模糊、阴影均有直接消费者。 | 0 |
| S09／CA | 源目录说明 1 行：指向预编译源用途；对照 H79 的七个 `.fx` 输入、八个目标条目，不是生成输入。 | 0 |

四个文件的本地源码合同均覆盖，移出静态组差集。有效导入、包含解析、SDK、嵌入产物、生产绑定和映射仍归各原组；H24/H79 只是直接边，不随本批关组。正式状态及运行不变。
