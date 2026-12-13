# D06-P01 DLL solution 配置与项目关联

Owner `M10-S2-D06` · [领取](d05-p11-support-reconciliation.md#next) · [物理键](../../inventory/m10-abi/files-001.md#L47) · [原队列](../../plans/m10-abi/queue-001.md#L33) · [原账](checklist-002.md#d06-task) · [权威账](index.md#d06-local) · [动态](../../reviews/m01-av/index.md#m10-d06-p01-next)。证据限定 `core/dll/WpfGfx.sln` 的项目登记、DLL 配置和归组；其他项目的配置表不作逐项验收。

- `WpfGfx.sln:6–75` 登记项目及 solution folder，DLL 项 :6 指向同目录 `WpfGfx.vcxproj`，GUID `{875C13F8-C8CF-470C-ADEF-9C63E15E8F34}` 与 `wpfgfx.vcxproj:38` 一致；项目文件 :29–32 声明原生动态库。:395、:397 把 DLL 节点归入 `WpfGfx/core`，这是展示层关系，不是项目引用或链接边。
- `WpfGfx.sln:77–82` 声明四种 solution 配置；DLL 的 `ActiveCfg`、`Build.0` 和 `Deploy.0` 每组三项映射相同（:84–95）。这些仅是 Visual Studio 消费的配置声明，不代表有任何构建、部署或产物。

| Solution 配置 | DLL 项目配置 | 原行 |
|---|---|---|
| `Debug|x64` | `Debug|x64` | 84–86 |
| `Debug|x86` | `Debug|Win32` | 87–89 |
| `Release|x64` | `Release|x64` | 90–92 |
| `Release|x86` | `Release|Win32` | 93–95 |

`wpfgfx.vcxproj:3–28` 另声明 Debug／Release `arm64`；该 `.sln` 的配置节没有对应入口。这是文件间范围差异，不推定 arm64 实际可用或不可用，也不更改四格验收范围。实际项目解析/导入、库引用、`.def`／资源消费及各配置产物留待 D07 或既有 ABI 证据。

新增 1 个零方法支持包、1 个 D06 文件键；方法 +0／+0，M10 **363／363**，D06 保持 `PendingExpansion`，正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D07-P01：沿[原队列 D07](../../plans/m10-abi/queue-001.md#L34)核 `core/dll/wpfgfx.vcxproj` 的配置声明、`.def`／资源及库引用和架构条件；只读，不执行。
