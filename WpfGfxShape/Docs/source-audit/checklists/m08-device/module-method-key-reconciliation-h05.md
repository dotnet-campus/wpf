# M08 H 批五：剩余原组反查

从 [C14 原组](../coverage-008-m08.md)取原 fileId。D 为独立全件/余项物理投影，R 为既有逐签名合同与具名支持。位置区间只投影所列定义族。包含、配对声明、宏接线、继承、隐式成员及实例化语句不作新的手写定义；条件正文保留位置，不推配置实际生效。21 条缺列路径不在本批。

## 色源、状态、几何与着色器包装

| D 原件 | R 反查及去重 | 源键 |
|---|---|---:|
| [H54/H55/H64–H66/H72 全件](static-group-brush-source-lifetimes.md) | 分别逆查[径向画刷四签](methods-h54-radial-brush.md)、[径向色源七签](methods-h55-radial-color-source.md)（同心、偏心两个内联句柄写入分别归 b）、[纯色画刷六签](methods-h64-solid-brush.md)、[纯色纹理十签](methods-h65-solid-color-texture-source.md)、[池六签](methods-h66-solid-color-texture-source-pool.md)、[纹理画刷五签](methods-h72-textured-source-brush.md)。池 b 的 Clear 不回 H65；H72 三个无体分配声明、H55 参数结构、H65 体内诊断不入。 | 4/7/6/10/6/5 |
| [H56/H83/H84 全件](static-group-h56-h83-h84-geometry.md) | H56 的 a16/b2 回[路径与边建立](methods-h56-path-edge-setup.md)、[边栅格化](methods-h56-rasterize-edges.md)、[梯形/终扫描](methods-h56-trapezoid-end-scan.md)、[几何尾五签](methods-h56-geometry-tail.md)。H83 回[线/三角](methods-h83-waffler.md)和[线段配置](methods-h83-line-configuration.md)的 a6/b6；a33–119 的 Score/Interpolate/SplitEdge 是另外三正文，回同一整组的具名支持。`waffler.cpp:502–503` 实见两条 `PointXYA` 显式类实例化，前面已闭合函数体，实例行不增加键；H84 全文说明只回[文档支持](support-h84-waffling-notes.md)，零正文。 | 18/15/0 |
| [H57 全件](h57-static-coverage.md) | a40/b26 反向逐职责对应原矩阵：绑定常量 11/2、单值与固定功能变换 8/2、阶段/采样 5/6、输入/裁剪/视口 7/10、槽/深度 3/5、生命周期/默认/诊断/Ex 6/1，各按矩阵所列签名窗。a1897–2081 的 `SetSupportedTable` 是已计 DBG 正文，b682–684 仅声明；b153/701 的引用与分配接线不计手写体，H67 不迁入。 | 66 |
| [H58/H61/H63 全件](methods-h63-float-constants.md#shader-device-static-closure) | H58a6 依[六签](methods-h58-mesh-shader.md)，b 的 `ValidTechniqueFound` 无体。H61a4/b3 回[原七签](methods-h61-shader-effect.md)，b100 另回 PERFMETER 具名支持。H63a 回[所有权原三签](methods-pipeline-shader-ownership.md)及[常量六签并末四签](methods-h63-float-constants.md)，a587 DBG `DbgVerifyParameter` 是另一定义，b 配对不重复。两个条件入口不从同名词推成 H02/H57 的键。 | 6/8/14 |
| [H59 全件](h59-static-coverage.md) | a17 普通体回[原组](checklist-003.md#h59-task)及[照明末账](index.md#h59-lighting-local)，按 builder、径向、纹理和照明分签名；实读 a1376–1393 为 `#if NEVER` 的 `ReplacePiggybackedItem` 有体，保留源键、不宣称目标启用。b `SetupPerPrimitiveAntiAliasingBlend` 仅声明，宏形参不复制 `GetShaderParameterHandles`。 | 18 |
| [H60 全件](methods-h60-cache-key.md#h60-static-closure) | a 四个键/遍历、五树寿命及[消费一签](methods-pipeline-shader-consumer.md)为十体；b52/58/72 三个节点访问各回原签名表。两计量／分配实例不入。 | 13 |
| [H71 全件](static-group-h49-h50-h71-linear-texture.md) | a15/b10 回[逐签名](methods-h71-textured-color-source.md)的映射、遮罩、采样及常量；b178–183 `DbgGetDevice() const`、b187–195 `DbgMarkXSpaceToTextureUVAsSet(XSpaceDefinition)` 是两独立 DBG 体，另回具名支持。H49/H50 已转不重计。 | 27 |

## 共享资源、渲染目标、回退及资源入口

| D 原件 | R 反查及去重 | 源键 |
|---|---|---:|
| [H69/H74 全件](methods-h69-ordinary-remainder.md#shared-transfer-static-closure) | H69a16 回[生命周期六签](methods-h69-shared-resources.md)、[包装交接一签](methods-pipeline-shader-ownership.md)及末九签；b8 回原共享账二签及 b98/145/152/159/169/175。ETW 留在 a848 体内，调用不重算。H74 三签回[传输与错误分类](methods-h74-texture-transfer.md#h74-d3d-failure-review)，b 仅三配对声明，分析宏形参不复制两传输体。 | 24/3 |
| [H70/H82 全件](static-group-h70-h82-software-fallback.md) | H70a{33,64,80,156,309,359,410,427,490,511,662,681} 回[回退签名](methods-h70-3d-software-fallback.md)，b53 COM 转发是宏支持，HrFindInterface 真体留 a。H82a{25,46,132,190,239,334,448,558,588,607,658,670,715,746,762,798}、b46 析构回[原签名](methods-h82-software-fallback.md)。两个文件的 46 各归本物理键。 | 12/17 |
| [H73/H77 全件](methods-h77-software-snapshot.md#texture-target-interop-static-closure) | H73a23/b0 回[生命周期](methods-h73-texture-target-lifetime.md)及[内容、导出及绘制](methods-h73-texture-target-content.md)，COM 转发只列支持。H77a{29,90,113,162,205,251,400,435,459,491,512,576,634,715,833,882,928,1032,1069,1146}/b{54,55} 回[累计原签名锚](index.md#h77-dirty-update-local)分生命周期、前缓冲、提交、依赖、快照和末三体；a162 导出与 a1032 实例入口分别计。 | 23/22 |
| [H76 全件](static-group-h39-h40-h76-texture-reuse.md) | a{27,42,67,82,102,117,150,166,243,275,354}/b{43,57} 回[原十三签](methods-h76-vidmem-texture-manager.md)。DBG 锁标记是已有锁体内状态；参数宏不复制 SetRealizationParameters/ComputeTextureDesc；H39/H40 不重计。 | 13 |
| [H78/H79 全件](static-group-h25-h78-h79-build-support.md)、[H80](static-group-h80-text-resource-ids.md)、[H81](h81-rc-static-coverage.md) | H78a/b PCH 编译单元与包含头、H79 项目目标、H80 数字 ID、H81 RC 字面量各回原支持；包含传递、目标声明、生成位置、RC 载荷都不产生签名。H80/H81 不与 S04/S13 归并。 | 0/0/0/0 |

**27 组／50 文件／337 源级规范键**；列明的 D/R 投影内双向差集为空，未新增 Reviewed。源级反查不关闭有效构建展开、外归配置、映射或运行验收；物理基线差集仍另走[独立入口](../../inventory/reconciliation/m08-h-physical-baseline-delta.md)。
