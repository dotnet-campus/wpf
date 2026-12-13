# M08 H 批一：原物理定义 ↔ 签名账

从 [C14](../coverage-008-m08.md) 取本批原组，每组 a/b 两文件。D 取独立盘点中的物理正文；R 取既有逐签名或具名支持证据。按原 fileId、限定域、参数类型／成员限定及正文位置回链；反查 R 时排除声明、调用、隐式成员、重复的历史勾项和只具宏接线证据的形态，不更改旧行为合同。手写条件正文计源键但不提升 Reviewed；实例不复制声明或模板。基线外的 [21 路径](../../inventory/reconciliation/m08-h-physical-baseline-delta.md)不入本批。

## 文字与交换链

| D 的原件和位置 | R 反向投影 | 规范键 |
|---|---|---:|
| [H05 三类独立窗口](h05-h06-local-reconciliation.md#h05-h06-difference) | bank a{52,87,128,160,315,418,490,562,609}、b{250–253,255,285} 回[原组](checklist-001.md#h05-glyph-bank-allocation-review)的分配／上传／回收等键；tank a{643,687,713,787,836,869}、b{104,124–130,132–134,152–154,157–158} 回[整类签名](h05-h06-local-reconciliation.md#h05-glyph-tank-review)；暂存面 a{893,918,932}、b{52–54,56} 回[七签](methods-h05-temporary-surface.md)。源码 b66 与 b146 实见 `PERFMETER` 下两个同名 `GetPerfMeterTag() const`，分别属于暂存面和 tank，回[原具名支持](h05-h06-local-reconciliation.md#h05-h06-static-closure)，不合为一键。 | 46 |
| [H06 原物理窗口](h05-h06-local-reconciliation.md#h05-h06-difference) | a{24,29,44,238,275,313,396,423,453,511,553,566,580,598,617,641,664}、b{92–94} 回构析、[入口](h06-painter-entry.md)、[循环](h06-painter-loop.md)、[画刷](h06-painter-brush.md)、[策略](h06-painter-draw.md)、[顶点](h06-painter-vertex.md)。实读 a510–511 模板定义及 a681–687：五条带 `_PREFIX_` 保护的成员指针取址全回同一个 a511，a423/453 是不同策略类的模板；b117 仅声明，BM 两条取址不是两个顶点定义。 | 20 |
| [H15 物理窗口及两条件体](static-group-h15-h16-h46-swapchains.md) | a{42,132,172,204,223} 回[创建](methods-h15-swapchain-create.md)，a{268,333,364} 回[DC](checklist-001.md#h15-dc-pilot)，a304/b45/b48 回[释放](methods-h15-swapchain-release.md)；b85 `DbgGetNumBackBuffers() const` 和 b107 `GetPerfMeterTag() const` 源内各有体，回整组具名支持；b69–71 只声明，不补键。 | 13 |
| [H16 全文件边界](static-group-h15-h16-h46-swapchains.md) | a{32,58,82} 回[构析与初始化](methods-h16-swdc-lifecycle.md)，a{155,201} 回[借还](checklist-001.md#h16-dc-pilot)；b37–46 是配对声明，不把继承体登记为 H16。 | 5 |
| [H46 全文件边界](static-group-h15-h16-h46-swapchains.md) | a{45,69,142,159,179,192} 回[派生类](methods-h46-hwnd-handoff.md)；a{211,247} 回[窗口换代](methods-h46-resize.md)，b 的友元及配对声明无体，不迁 H42 工厂。 | 8 |

## 位图、设备和着色器宿主

| D 的原件和位置 | R 反向投影 | 规范键 |
|---|---|---:|
| [H22／H47 全件](static-group-h22-h44-h47-device-support.md) | H22a{33,50,67,86,114}、b44 回 [CGPUMarker 六签](methods-h22-gpu-marker.md)；H47a35、a55 回[启动](methods-h47-startup.md)和[关停](checklist-002.md#h47-shutdown-handoff)，a54 是同一返回类型起行、b22/24 仅声明。 | 6＋2 |
| [H27 全件](methods-h27-bitblt-device-bitmap.md#h27-static-closure)、[H28 全件](methods-h28-bitmap-brush.md#h28-static-closure) | H27a{41,60,80,141,233,316} 分别回构析、Realize、Create、UpdateSurface、GetValidTransferSurfaceNoRef；H28a{36,53,68,87,109,144} 回 [H28-M01–M06](methods-h28-bitmap-brush.md#h28-bitmap-brush-review)。两头各六配对声明，不纳 H41 基类或 H34 历史边。 | 6＋6 |
| [H45 全件](methods-h45-fragments.md#h45-static-closure) | b{42,48,183,234,346,437,479,498} 反查四构造、一转换、三助手；a 的宏实例只是描述数据，HLSL 字符串不产生本地函数键。 | 8 |
| [H62 原余体枚举](methods-h62-converter-contract.md#h62-text-input-remaining)及[文件末边界](h62-static-coverage.md#h62-static-closure) | a235 回入口，a{298,321,336,386,438} 回[构析和缓冲](methods-h62-converter-contract.md#h62-buffer-lifetime-review)，a{488,497,534,675} 回通用助手；a{565,616,709,908,1078,1207,1254,1570,1606,1858,1892,1926,1950,1967,1984,2002,2020,2038,2059} 回末 19 签，b22–34 仅配对。**a488 旧签名写 `const ConstantString &`，实读 a488–490 和类内声明均为 `ConstantString &`。** 以字面算 D∖R 一条、R∖D 一条；同 fileId/行/限定名实证为同一方法的转录差异，不改行为合同，不当作 const 重载。 | 29（其中 1 条签名勘误） |

## 模板实例与手写特化

| D 的原件和位置 | R 反向投影 | 规范键 |
|---|---|---:|
| [H67 物理矩阵](methods-h67-state-table-lifecycle-support.md#h67-static-closure) | b 外层九体回[五入口](methods-h67-state-table-contract.md#h67-state-table-contract-review)与生命周期四体；b{149,156,168,175,182,189–191,194,195} 回十个独立 CEntry 模板正文。实读 b488–570 的 `template<>` 六个 `GetValue(T *&) const`，分别是 BaseTexture、VertexShader、PixelShader、IndexBuffer、VertexBuffer、Surface；与 a28/30/31/33/34/35 的六条 `template class CStateTable<...>` 同类型但不同性质：b 的六正文各一键，a 六实例无正文、计零。泛型 GetValue 保留一键；宏运算符留支持。 | 25 |
| [H75 全件边界](h75-static-coverage.md#h75-static-closure) | 原 13 包按[分签名源锚](h75-local-reconciliation.md#h75-local-reconciliation-review)投影 a41/b21；b431–541 八个计数/借用回本页对应签名；再回[构析/格式/工厂](h75-local-reconciliation.md#h75-factory-format-lifecycle-review) a7/b5、[末四体](h75-local-reconciliation.md#h75-final-four-review) a3/b1。实读 a768–798：四个 `GetOutVertexFormat()` 定义是 UV2、UV8、UV6、XYZNDSUV4 显式特化，已经包含于 a7；a3039/3040 是 UV2/UV8 类实例化，无新正文；b925 仅声明，b171–178 是旧账已计的 DBG 构造，非 DBG 隐式构造不补键。 | 86 |

本批 **13 组／26 文件，260 源键**（H05/06 66、H15/16/46 26、H22/47 8、H27/28 12、H45/62 37、H67/75 111）。原账字面双向差集只有 H62a:488 一对转录异文；按源码更正签名投影后，两向均为空。其余原 H 组未纳本批，不套用零差集。宏实际展开、生产绑定、候选与正式验收不关闭；不新增 Reviewed。
