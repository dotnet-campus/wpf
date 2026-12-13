# M08 H 批二：设备、缓冲、位图与目标

口径沿用[批一](module-method-key-reconciliation-h01.md)：D 为原物理定义索引，R 为旧逐签名／具名支持投影；仅核身份与归属，不重审合同或求值配置。同签名互斥体保留所有物理位置、规范键只计一次；声明和宏接线不冒充正文。

| 原组及 D | R 反查范围与身份边界 | 源键 |
|---|---|---:|
| H01 [全件](methods-h01.md#h01-static-closure) | a 两限定类按 M001–M022 回[寿命](methods-h01.md#h01-source-lifetime)、[有效区](methods-h01.md#h01-valid-area)与[锁和默认入口](methods-h01.md#h01-lock)，b 两体分别是 `SourceState() const` 与 `DeviceBitmapInfo` 析构；析构调用 `Destruct()` 不等同其 a740 正文。`AssertRgnBoundsMatch` 的条件在单个定义中，不另计。 | 24 |
| H02 [独立物理索引](h02-remainder-inventory.md)和[文件尾及职责矩阵](h02-static-coverage.md) | a1–6694／b1–1170 按矩阵四分区回 [B01–B47](checklist-001.md#h02-task)，再回[能力 21](h02-capability-read-contract.md)、[图元两重载](h02-primitive-buffer-handoff.md)、[纹理两读口](h02-texture-pool-contract.md)。B16 仅旁系包装不增加键；B46 三条件体已在 156 内，b759、1085–1093 仅声明。另列诊断见下。 | 164 |
| H03 [全件](h03-manager-static-coverage.md) | a1–1879 的 26 成员回[原组职责](checklist-001.md#h03-task)（管理锁／D3D 引用、池、监听、窗口匹配与创建设备、软件单例、丢失通知），另两自由函数 `ChooseTargetFormat` 和 `CheckDisplayFormat` 回[本地签名](checklist-001.md#h03-format-helpers)。b1–200 的监听接口与配对声明不入，`DbgPresentParams` 是字段。 | 28 |
| H04 [全件边界](static-group-h04-h19-h21-vertex-bounds.md) | [四类签名表](methods-h04-primitive-vertex-buffer.md)：基类 a{38,57,72,102}/b{53,55,56,58,79}；DUV2 b111/115、DUV6 b140/144、XYZNDSUV4 b167/171。三个同名 `GetNewVertices` 按类和出参类型区分。 | 15 |
| H30 [物理盘点](checklist-002.md#h30-remaining-physical-difference)及[全件](h30-static-coverage.md) | 普通 48 回[原组各职责](checklist-002.md#h30-task)与[尾簇](checklist-002.md#h30-ordinary-tail-review)，a4250 仅在生产者分片认一次，a4458 `SelfCopyPixels` 是本地自由函数，b66/381/386 是真体。七个条件体回整组支持，规范化如下。 | 52 |
| H42 [全件](h42-static-coverage.md) | [原组](checklist-002.md#h42-task)的构析、3D、绘制、失效、呈现及帧节拍共 20；另 a26 `IsOnPixelBoundary(float)`、a258 `HrFindInterface(REFIID, void **)` 回末包，不混入 b71 三条宏转发。七条件体按下节投影。 | 27 |
| H68 [全件](h68-static-coverage.md) | 39a/6b 回[原组分段](checklist-003.md#h68-task)与[末批九键](checklist-003.md#h68-ordinary-remainder-review)；九物理条件体回下节，b `IntersectsRenderTargetBounds` 只声明，不补造定义。 | 53 |

## 条件多体实证：物理正文数与规范键数分开

- **H02：** a79–83 `!DBG` 和 a6528–6557 `DBG` 都确有 `DbgInjectDIE(HRESULT *)` 体，后者参数顶层 `const` 不造成重载，a75 是声明。其余 a138、b760、b1073/1077/1081/1095 逐一回[诊断支持](h02-diagnostic-condition-contract.md)；b605 的 `bool IsPureDevice() const` 回[能力支持](h02-capability-read-contract.md)（`const` 由表头统一说明）。即 156 个旧键含 B46 三体，另 9 物理体折 8 键，合计 165 体／164 键；不把支持回链当成新 Reviewed。
- **H30：** 实读 b656–705 的声明／`#else` 分流，与 a4269/4302/4329 的 DBG 定义分别配 `AssertMinimalTextureDesc`、`AssertSysMemSurfaceDescriptionNotChanged`、`AssertSysMemTextureDescriptionNotChanged`。三对 6 体为 3 键；a4378 `DbgTintDirtyRectangle` 另 1，a32 仅声明。与普通合计 55 体／52 键。
- **H42：** 实读 b207–221，b209↔217 和 b210↔218 是 `DbgSetValidContents()`／`DbgSetInvalidContents()` 两对；b211 `DbgAssertNothingDirty()` 只有 DBG 声明，b219 非 DBG 有体，范围内无其他正文。a614/997 两步进体各一。与普通合计 29 体／27 键；不凭口头语义倒转 b209/210 身份。
- **H68：** a3457 DBG `CHwSurfaceRenderTarget::DbgResetStateUponTraceTag()` 与 b424 非 DBG 空体是一键，b422 仅声明。a1514/1587/1603 的两个成员和一个自由函数分别回旧支持，b433/439/446/447 的四步进体也各一。与普通合计 54 体／53 键。

本批 **7 组／14 文件／363 个规范键**。在列明的原定义与既有签名／支持投影内，D∖R 与 R∖D 均空；确证七对互斥替代体各合一个键（H02 一、H30 三、H42 二、H68 一，共七对）。宏有效展开、候选和正式验收不归零，不新增 Reviewed。
