# M08 H 批四：色源、缓存、固定功能与聚合入口

从 C14 原组取物理归属。D 为原全件/末项枚举，R 为同 fileId 的旧逐签名或具名支持合同。以定义位置和限定签名双向投影，不重审旧合同；21 条当前缺列路径不入本批。所有行号按原锚位，a/b 为对应原实现/头。

| D 全件或原定义分区 | R 逆向投影及排除 | 源键 |
|---|---|---:|
| [H31](checklist-002.md#h31-static-closure)、[H32](checklist-002.md#h32-static-closure) | H31a{26,49,62,100,117,147,194,228}/b{53,69,92} 回[盒形色源](checklist-002.md#h31-ordinary-box-review)构析、工厂、alpha、提交、实现、上下文及填充；DBG 在 a194 体内。H32:38 只回[基类构造](checklist-002.md#h32-ordinary-brush-base-review)，不吸收派生或继承的接口。 | 11＋1 |
| [H36/H37/H48 全件](methods-h48-lighting-source.md#component-base-lighting-static-closure) | H36a{35,69}/b{52,67,82,98,120,136,144,148,160} 回[分量签名](checklist-002.md#h36-ordinary-component-review)；H37{100,115} 回[默认 alpha 能力与操作](checklist-002.md#h37-color-source-contract-review)，七条 PURE 不计。H48a{34,66,93} 与 b{55,70,86,108,124,132,141,146,151,156,161,166} 分别回[借用工厂/转交和 12 个头体](methods-h48-lighting-source.md)，不重计 H59 调度。 | 11＋2＋15 |
| [H38/H51 全件](methods-h38-constant-color-source.md#constant-pipeline-static-closure) | H38a{46,65,80,97,119,181,210,241,287,321,339,366,385,399,420,463,497,524,540,566,583}/b{71,80,103,145,185,190,199,271} 回本页四限定类，独立计构造与工厂，不计分配宏。H51 的 a17/b3 回[原三类签名并集](checklist-002.md#h51-shader-class-review)，按基类、固定功能与 shader 派生分槽，a85 与 a837 的 `Execute()` 不同限定类；颜色／包装实现分别仍归 H38/H63。 | 29＋20 |
| [H39/H40 全件](static-group-h39-h40-h76-texture-reuse.md) | H39a 普通 {37,67,99,114,164,182,202,234,269,303,340,382,651}，b{50,98} 回[原签名](methods-h39-destination-texture.md)。实读 `hwdestinationtexture.cpp:686–702` 的 DBG a698、`.h:119–124` 的 PERFMETER b120，分别回全件具名支持，不与 `SetContents` 合并。H40a{37,56,99,115,146,193,213,259,279}/b87 回[池十签](methods-h40-destination-texture-pool.md)，b 的 Decrement 不与 a99 Release 合键。 | 17＋10 |
| [H41 文件末和差集](methods-h41-device-bitmap-sync.md#h41-static-closure) | a{297,588,625,692,764} 回同期五签，a{39,75,107,206,275,316,377,395,439,459,492,844}/b71 回末十三体；`GetRealizationDesc` 仅声明；H27 override 不是 H41a844 的替代体。 | 18 |
| [H43/H53 全件](methods-h53-primary-color-source.md#material-primary-static-closure) | H43a17/b3 回[网格原签名](methods-h43-mesh-pass.md)：首十三＋六工厂/派生＋a123 拒绝入口；三类引用宏留支持，不复制基类 AddRef/Release。H53 唯一纯虚 SendOperations 无体，不吸收 H52 调用或派生实现。 | 20＋0 |
| [H49/H50 全件](static-group-h49-h50-h71-linear-texture.md) | H49a7/b0 回[画刷签名](methods-h49-linear-brush.md)构析、色源工厂、缓存/绑定与提交；H50a9/b4 回[线性色源签名](methods-h50-linear-color-source.md)端点、生成/上传与状态；其 a180–185 诊断标记留在已有正文。同族径向、基础色源不迁入。 | 7＋13 |
| [H52 全件矩阵](h52-static-coverage.md) | a26/b17 回[原六个签名窗](checklist-002.md#h52-builder-entry-review)的构建、剪裁/效果、输入/派发、辅助访问、阶段/资源与混合收尾；`FinalizeBlendOperations` 的三处 DBG 块都在其单一正文内，静态混合表和哨兵不入键。 | 43 |
| [H22/H44/H47 全件](static-group-h22-h44-h47-device-support.md)（仅 H44 投影） | H44 全头 48 行两枚举，反查[数据支持](support-h44-graphics-card-table.md)无本地匹配函数；不重计已转 H22/H47。 | 0 |
| [H23/H24 全件](static-group-h23-h24-hardware-entries.md)、[H25 全件](static-group-h25-h78-h79-build-support.md)（本批只取 H25） | 聚合头包含、RC 入口包含及项目编译项分别回[原支持](support-h23-h24-hardware-header-resource.md)和[项目配置](checklist-001.md#h25-shared-config)，无本地函数，不把缺列文件、PCH 或生成产物计作聚合体。 | 0＋0＋0 |

本批 **19 组／31 文件／217 个源级规范键**；在列明的 D/R 投影内双向无余差。条件具名体不是新 Reviewed；配置、宏有效展开、候选、正式验收均不关闭。
