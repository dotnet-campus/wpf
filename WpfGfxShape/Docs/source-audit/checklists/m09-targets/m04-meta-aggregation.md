# M09／A／M04：meta 聚合与可见性（有限静态）

<a id="m04-meta-aggregation-evidence"></a>
[原组](checklist-001.md#m04-task) · [原队列 A／C6](../../plans/m09-targets/queue-001.md#L22) · [唯一物理键 M04](../../inventory/m09-targets/files-001.md#L32)

完整核读原树 `core/meta/meta.h:1–31`。15–17 行说明该头为目录间共享定义提供汇总入口，23–27 行是全部五条有效文本指令；文件本身没有类、方法、宏定义、包含防护或条件分支。下列是 `M04` 的支持行定位，不是方法 ID；不重复计入传递包含的声明、定义或消费者。

| 支持定位 | 包含顺序及可见性实证 | 被包含文件原 owner |
|---|---|---|
| `M04:23` | 首项 `metart.h`：类声明位于该头 86 行；`desktoprt.h:39–43` 与 `metabitmaprt.h:37–41` 均把 `CMetaRenderTarget` 列为基类。 | M13b |
| `M04:24` | `dummyrt.h` 在桌面头之前；23、43 行声明 `CDummyRenderTarget`、`sc_pDummyRT`，`desktoprt.cpp:75,1173` 可见该静态成员的实际引用。不把聚合头中的顺序注释当成桌面头本体的直接类型使用证明。 | M03b |
| `M04:25` | `desktoprt.h` 声明 `CDesktopRenderTarget`（39–43 行）；本行注释注明在 dummy 头之后。`core/api/api_factory.cpp:684` 使用该类型的 `Create`，同目录 `precomp.hpp:63` 列入本聚合头。 | M02b |
| `M04:26` | `desktophwndrt.h:41–43` 声明 `CDesktopHWNDRenderTarget` 派生自 `CDesktopRenderTarget`，印证本行注明的桌面头顺序依赖。 | M01b |
| `M04:27` | `metabitmaprt.h:37–42` 声明 `CMetaBitmapRenderTarget`，除 `CMetaRenderTarget` 基类外还列出位图目标和位图源接口；此处只证聚合入口可见该声明，不推导实现、ABI 或接口行为。 | M11b |

直接消费者：在原树 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 内按 include 行查找带路径或裸名的 `meta.h`，命中以下七个 `core` 下的 `precomp.hpp`：`api:63`、`dll:16`、`hw:61`、`meta:48`（裸名）、`resources:67`、`sw/swlib:62`、`uce:58`。同范围反查五个被聚合头的头名，直接 include 文本只命中 `meta.h:23–27`。这是直接文本边，不是求值后的翻译单元依赖；未展开消费者 PCH、生成内容或配置，也未接 M05。

<a id="m04-ne01"></a>
- [ ] `M04-NE01`（owner=M09/A/M04）：[C6](../../plans/m09-targets/mapping.md) 的相应候选聚合入口及实际生产可见性仍 `NeedsEvidence`。仅在 `WpfGfxShape/Code` 查 `meta.h` 相关路径名、`meta/meta.h` 或反斜杠写法及表中五个原类型名，未命中；不排除不同命名、布局或非文本入口，不判 `Equivalent` 或 `NotImplemented`。未来验收需同版本、同配置下可追溯的头解析和消费者绑定，并对照候选公开面和顺序约束；本批不追运行或诊断缺证。

交付仅为 **1 个聚合支持包／1 个既有物理键、5 条逐行包含边、7 个直接文本消费者**。本地方法 0，已定位与有限静态 Reviewed 净增均为 0，无方法框可勾；正式组及父门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
