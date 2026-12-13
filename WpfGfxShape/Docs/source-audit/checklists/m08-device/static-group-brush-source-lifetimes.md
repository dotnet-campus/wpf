# M08 画刷、色源与池：六个原组静态对账

<a id="brush-source-static-closure"></a>

[原物理账](../../inventory/m08-device/files-002.md)逐组配对 a/b。用全文件旧证反查本地定义及支持边界，不把同责合批变成归属合并；池、基类、builder 其余职责不扩审。

| 原组 | 全文件旧证与 a/b 定义数 | 已核本地余项 |
| --- | --- | --- |
| H54 | [径向画刷](methods-h54-radial-brush.md#h54-radial-brush-review)，126/68 行，4/0 | 四个配对声明、计量分配实例无新手写体；H55 工厂给出的引用只移入继承槽一次，失败后成员仍由基类回收。 |
| H55 | [径向色源](methods-h55-radial-color-source.md#h55-radial-color-source-review)，260/91 行，5/2 | 两个局部参数结构无方法，两个内联句柄写入已勾；分配和计量留支持。先发继承数据，同心和偏心只按各自句柄发送，首错中断。 |
| H64 | [纯色画刷](methods-h64-solid-brush.md#h64-solid-brush-review)，70/74 行，3/3 | 头内固定返回值的引用方法和析构已勾。`m_cRef` 增减存在于 `Assert` 表达式，不是常规自销毁计数；不推断生产展开。分配宏保留支持。 |
| H65 | [纯色纹理色源](methods-h65-solid-color-texture-source.md#h65-solid-color-texture-source-review)，292/82 行，8/2 | a57–59 仅诊断坐标标记；a221–239 复制描述给能力检查、忽略其 HRESULT，断言比较副本，不用检查结果替换实际创建描述。两个条件块均在既审正文内。 |
| H66 | [纯色纹理池](methods-h66-solid-color-texture-source-pool.md#h66-solid-color-texture-source-pool-review)，140/52 行，5/1 | 头内 `Clear` 只归零游标；池归还自己的引用，扩池失败不写输出。配对声明、分配/计量支持均不加键。 |
| H72 | [纹理色源画刷](methods-h72-textured-source-brush.md#h72-textured-source-brush-review)，108/66 行，5/0 | 三个私有分配声明故意无定义；引用诊断与固定返回值已审，不延长主色源寿命。发送只归还本次收到的遮罩引用。 |

六个原组已覆盖本地正文及支持，38 个既有手写键不重计。尚待有效宏、候选映射、运行调用与验收不算本地文件缺口，不由此勾正式门。
