# M09／D／M02 — 五个 `#if DBG` 绘制转发

<a id="m02-dbg-drawing-evidence"></a>

[物理归属](../../inventory/m09-targets/files-001.md#L28-L29) · [原组签名](checklist-001.md#m02-dbg-drawing-reviewed) · [权威账](index.md#m02-local)。`a`、`b` 分别为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktoprt.cpp`、`desktoprt.h`。本批只计以下五个派生定义。

## 条件、普通绘制和状态

声明共用 `b:176–218` 的 `#if DBG`；实现各有独立的 `#if DBG`，无 `#else`。门为预处理表达式 `DBG` 为真，不是运行时绘制开关，也不是 `DBG_ANALYSIS` 或 `DBG_STEP_RENDERING`。头文件注释说明 checked 构建用这些覆盖断言状态；这里只记录源码条件，不推断任何实际构建的宏值。

`CDesktopRenderTarget` 继承 `CMetaRenderTarget`（b:39–42）；基类仍有五个普通绘制定义，未套用这组派生声明门。`DBG` 为假时仅移除这五个派生覆盖，不移除普通位图、网格、路径、字形和视频绘制；不据此认证生产入口或 ABI 槽。已审 `Clear`、`Begin3D`、`End3D`、`Present` 不是这五个条件定义；`Present` 的内部调试分支仍属原键。

五个覆盖均先读 `m_eState` 并断言等于 `Ready`（b:263–283 将其定义为正常运行状态），随后以限定名同步调用同名基类入口并直接返回其 `HRESULT`。`Assert` 不是“非 Ready 返回错误”的判断；包装层没有状态写入或 `TransitionToState` 调用，不筛槽、不持有新引用、不加锁、不做参数拷贝、失败码转换或回滚。透传不等于基类无副作用，也不等于成功已画出像素。

## 逐键证据

| 键／入口 | 定义含条件门 ↔ 声明 | 实参及基类边界（只回链，不重计） |
|---|---|---|
| `M02a:982` `DrawBitmap` | a:971–996 ↔ b:185–189 | 上下文、位图及可选效果表原样传递。M13a:614 按启用槽调整上下文和局部位图指针，效果表原样下传。 |
| `M02a:1009` `DrawMesh3D` | a:998–1027 ↔ b:191–197 | 上下文、可选画刷上下文、网格、标注可选的着色器及效果表原样传递。M13a:683 断言着色器非空且清理时无条件用它恢复中间资源，不把标注读成端到端可空保证。 |
| `M02a:1040` `DrawPath` | a:1029–1060 ↔ b:199–206 | 上下文、可选画刷上下文、形状、可选笔、描边和填充画刷原样传递。M13a:763 在清理中分别恢复非空描边和填充画刷的中间资源。 |
| `M02a:1074` `DrawGlyphs` | a:1063–1082 ↔ b:208–210 | 传同一个 `DrawGlyphsParameters &pars`，不复制。M13a:975 按槽写入设备边界，清理恢复原页面边界和画刷中间资源；不承诺恢复所有字段。 |
| `M02a:1095` `DrawVideo` | a:1084–1111 ↔ b:212–217 | 上下文、渲染器、位图和可选效果表原样传递。M13a:1457 断言渲染器、位图至少有一，可能在派发前取源矩形并更新上下文；各退出路径的预滤波及有效位处理不是完整回滚。仅核图形交接。 |

基类证据见 [M13 普通派发](m13-drawing-dispatch.md#m13-drawing-evidence)和[共享上下文派发](m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)，不重新领取基类、目标槽或媒体链。

## 局部差集复核

以[两份物理文件的既有显式定义盘点](m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-evidence)为基线，保留旧键 `a:1189/1238`（对应方法名行 `1190/1239`）。原签名账为 `a:{58,151,193,466,487,517,552,572,585,605,793,890,1125,1189,1238,1259,1293,1313,1341}`、`b:{92}`，共 20。24 个 cpp 定义加 1 个头内定义，减去这 20 键恰余本批五键；再次扣除本批后差集为空（5 → 0）。纯虚声明 `b:70,292`、配对声明、隐式成员、字段、宏生成体和已审 M13 定义均不另计。仅是本地显式定义差集，不是完整方法分母或正式覆盖。

<a id="m02-dbg-drawing-ne"></a>

- [ ] **M02 待证：条件覆盖的生产绑定与兼容验收。** 五键 `source=SourceLocated`、`review=Reviewed`（有限原生静态），`mapping=NeedsEvidence`、`finding=NeedsEvidence`。另获授权后核 x86／x64 的有效宏、包含及生产工厂／调用入口的槽绑定，分别验收有覆盖与无覆盖时的普通绘制、断言与 HRESULT 透传、无启用槽及首败。既有 M02 待证保留；不判 `Equivalent`、`Confirmed` 或 `NotImplemented`。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m03-dummy-identity-handoff"></a>

## 独立后继（只登记）

M09／I／M03：`CDummyRenderTarget` 静态实例、接口身份与引用合同。[原组](checklist-001.md#m03-task) · [队列](../../plans/m09-targets/queue-001.md#L21) · [物理键](../../inventory/m09-targets/files-001.md#L30-L31)。只定位 `dummyrt.cpp` 的显式定义 `M03a:{41,58,71,87}`（构造、`AddRef`、`Release`、`QueryInterface`），配对声明 `dummyrt.h:37,56–61`；静态实例与暴露指针 a:29–36 是支持，不另作方法。四键均 `NotReviewed`，不在本次审查、勾选或结转；M02 的 dummy 返回交接不替代 M03 独立审查。调度以[唯一续接](../../reviews/m01-av/index.md#m09-m03-dummy-identity-next)为准。
