# M08 H80 文字资源 ID：静态整组复核

<a id="h80-static-closure"></a>

[原 H80](../../inventory/m08-device/files-002.md#L83) 唯一文件 [`Shaders.h` 1–39][header] 读至末尾；只有生成说明和 16 条无条件数字宏。按 [旧支持表](support-h80-h81-text-shader-resource.md#h80-h81-text-shader-resource-review)逐一反查：11A 100–103、11L 104–107、20A 108–111、20L 112–115；每段依次 CTSB/GSSB/CTTB/GSTB，符号及值无重复。没有额外包含、条件或定义。

生产边与消费边分别复用 [S16 ID 写出](methods-s16-resource-generator.md#s16-resource-generator-review)、[S17 从 100 起派发](methods-s17-shadergen-entry-support.md#s17-shadergen-entry-support-review)和旧证的 H57 四槽选择、H24 先包含 ID 后包含 RC。编译路径上的 `shaders.h` 拼写及真实生成来源仍待证；不从连续编号推定已生成载荷等价。

H80 的全部本地声明已核，零方法，移出静态补集；H81 旧证只覆盖前言及 16 条资源声明，本批未读取本地载荷，不将 H81 移出差集。保持两组归属及正式状态，方法净增 0。

[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Shaders.h#L1-L39
