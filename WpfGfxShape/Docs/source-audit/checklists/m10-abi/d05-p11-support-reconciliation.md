# D05-P11 DLL 模块定义有限支持对账

Owner `M10-S2-D05` · [领取](d05-p10-geometry-tail.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p11-next)。只结转 D05 的源码文本支持，不替代 D07 项目审查或 ABI 验收。

- **文本清点与对照。** [P01](d05-p01-def-first.md) 59 + [P02](d05-p02-def-tail.md) 47 = 106 个原 `.def` 文本出口；P03–P10 增量 4 + 6 + 9 + 13 + 8 + 14 + 21 + 31 = 106 个同名候选声明及原定义定位。按 `.def` 行去重；P09 的播放器条件分支、P10 的 AMD64 intrinsic 别名都不另计。106／106 是从原清单出发的对照，不证明候选无额外出口，不计入方法分母。
- **原配置声明链。** `core/dll/wpfgfx.vcxproj:40,52,155–161` 将 `wpfgfx.def` 声明为输入，`wpfgfx.i` 为输出，以 `$(IntermediateOutputPath)wpfgfx.i` 作链接输入。`eng/WpfArcadeSdk/tools/GenerateModuleDefinitionFile.targets:4–11,42–61,63–85` 声明两步预处理为该文件中的默认值：`DLL_NAME=$(TargetName)`、预处理项非链接或库输入、链接前移动至中间目录，VS 清理条件下移除临时输出。`LIBRARY DLL_NAME` 取值、有效宏与导入解析结果不能由这些声明推定。
- **候选配置声明链。** `WpfGfxShape/Code/WpfGfxShape/WpfGfxShape.csproj:3–23` 声明 `net10.0`、`PublishAot=true`、`NativeLib=Shared` 与 `wpfgfx_cor3`；托管验收名只在相应标志开启且非 AOT 时覆写。诊断 ABI 默认关闭，开启时有独立发布目录和 `WPFGFX_DIAGNOSTIC_ABI`，其条件探针见 `Abi/NativeAotAbiProbe.cs:19`。这些声明不等同签名或 PE 出口，也不证明任一 RID 可产出候选 DLL。

| 未证项（D05 持有） | 后续取证及判据 |
|---|---|
| 有效 `.i`、宏集和配置 | 经授权取得原 Win32／x64 的有效 `.i` 与配置记录；对照 `DLL_NAME`、原文本条目及条件分支，不以 106 替代有效导出数。 |
| 原／候选 PE 出口及真实绑定 | 取得各架构实际 DLL 和出口表，与各自条件配置、定义及调用方绑定逐项对应；标明额外、缺失、修饰或架构不可用，不能以名称命中代替。 |
| ABI 与边界语义 | 对照有效签名、调用约定、参数布局、所有权、失败语义及回调合同，保留已有 owner／分支键；未取得证据的项继续待证。 |

本包新增支持对账 1，文本命名净增 0，方法 +0／+0；D05 `PendingExpansion`，M10 局部 **363／363**，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。沿原队列继续不代表 D05 关门。

<a id="next"></a>
唯一后继 D06-P01：沿[原队列 D06](../../plans/m10-abi/queue-001.md#L33)只读 `core/dll/WpfGfx.sln` 的配置和项目关联，不执行，不替代 D07 项目配置取证。
