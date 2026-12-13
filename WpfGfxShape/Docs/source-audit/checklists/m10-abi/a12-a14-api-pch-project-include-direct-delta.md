# M10 A12–A14 — API 编译支持链直接余差

同责一表；三个 owner 仍独立。仅核仓内 src 与 eng 属性/目标声明，不求值、不展开传递定义。

| 分栏 | A12 PCH | A13 静态库项目 | A14 聚合头 |
|---|---|---|---|
| 物理 | [清单 35–36](../../inventory/m10-abi/files-001.md#L35-L36) ↔ [A12](checklist-001.md#a12-task)，两键 | [清单 37](../../inventory/m10-abi/files-001.md#L37) ↔ [A13](checklist-001.md#a13-task)，一键 | [清单 38](../../inventory/m10-abi/files-001.md#L38) ↔ [A14](checklist-001.md#a14-task)，一键 |
| 原签名定义 | [EOF/P03](a12-pch-static-closure.md)：一源一头，零本地定义 | [P01/P02](a13-project.md#p02)：项目 EOF，零本地定义 | [EOF/P02](a14-api-include-static-closure.md)：一头，零本地定义；包含不计方法 |
| 支持 | 复用 `api.vcxproj:42–54`：默认 Use，唯一 `precomp.cpp` 项指定 Create，同名 `precomp.hpp`；API 目录以继承路径后追加，不由同名推出同一有效头 | 复用四 import 和 D06/D07；补 `eng/WpfArcadeSdk/tools/Wpf.Cpp.props:110–113,202–215,288–305`：可选私有 props 受文件存在及开关约束；静态库加 `_LIB`，按 Architecture 定义 x86/x64/arm64，Debug（原生时含 `DBG=1`）与 Release `NDEBUG` 分列。没有把配置声明当求值 | 复用 [P02](a14-include.md#p02) 15 入/11 直消费。补 SDK `Sdk.targets:27` 的 `.vcxproj` 条件以及 `Wpf.Cpp.targets:17–28` 的可选私有 targets、条件 include 目录追加及 forced include；这层不是 C++ 聚合头的直接入边，不裁定各消费者解析顺序 |
| 映射 | [K9](a12-pch-static-closure.md#L18) 仅 NativeAOT/SDK 支持对照 | [D06/D07](a13-project.md#p02) 是原项目引用而非候选替代 | 无新的候选聚合实现或 `CandidateOnly` 裁决；保留被含头 owner |
| 问题 | [NE01](a12-pch.md#a12-ne01)：真实 Create/Use 与可见定义未证 | [NE01](a13-project.md#a13-ne01)：外部 VC/SDK、私有分支、覆盖与实际库到 DLL 链接未证 | [NE01](a14-include.md#a14-ne01)：有效路径及宏决定各直连的可见性，不用文本重复次数代替 |
| 运行递延 | 双架构冻结输入并核 PCH 身份、宏集与实际引用 | 双架构求值和原静态库/DLL 产物留待授权 | 消费侧有效包含待产物；实际加载/行为与静态产物分列 |

[核验与队列](module-verification-a13-d07.md)及 [A12 核验](module-verification-a03-a11.md#a12-verification)传递对齐：3 组 4 文件，物理、原签名双向差集 0／0，重复 0；本地方法 0／0。**净减 2 束：仓内编译配置/条件宏与私有 props 分支、SDK targets 条件与消费侧包含元数据边界。** 旧直连不重计，3 簇不销项。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
