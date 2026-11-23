# M02-S2-Q13：DPI 签名与支持

[组](checklist-001.md#q13-expansion-next) · [队列](../../plans/m02-composition/queue-001.md#L24) · [清单](../../inventory/m02-composition/files-001.md#L35)

唯一 owner M02/D/Q13。`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`：F023 `DpiProvider.cpp:1–56` 五个类外定义；F024 `DpiProvider.h:1–67` 两个类内构造。三个接口纯虚槽与 override 声明不重计，宏只生成接口/类头（`common/shared/DelegatingIUnknown.h:109–111,142–143`），不在此生成 QI/AddRef/Release 方法体。基类实现及语言隐式特殊成员不入分母。无自由函数、模板或 lambda 定义、无 CandidateOnly；已展开 7/7 静态 Reviewed（F024 2/2 仅静态）。

<a id="dpi-constructors-next"></a>

## B01 · DPI 初态构造（静态已审）
- [x] **M02-F024-M001** `inline DpiProvider::DpiProvider(IUnknown* pControllingUnk, const DpiScale& dpi)` · h:49–52 · [review](../../reviews/m02-composition/M02-F024-M001-M002.md)。
- [x] **M02-F024-M002** `inline DpiProvider::DpiProvider(IUnknown* pControllingUnk)` · h:54–56 · [review](../../reviews/m02-composition/M02-F024-M001-M002.md)。

<a id="dpi-scale-state-next"></a>

## B02 · DPI 比例状态（静态已审）
- [x] **M02-F023-M002** `void DpiProvider::UpdateDpi(const DpiScale& dpi)` · cpp:24–27，h:64 · [review](../../reviews/m02-composition/M02-F023-M002-M004.md)。
- [x] **M02-F023-M004** `HRESULT DpiProvider::GetCurrentDpi(DpiScale* pDpiScale) const override` · cpp:34–48，h:60；接口 h:35 · [review](../../reviews/m02-composition/M02-F023-M002-M004.md)。

<a id="dpi-set-context-next"></a>

## B03 · 感知上下文建立（独占）
- [x] **M02-F023-M001** `void DpiProvider::SetDpiAwarenessContext(int context)` · cpp:19–22，h:65 · [review](../../reviews/m02-composition/M02-F023-M001.md)。

<a id="dpi-query-context-next"></a>

## B04 · 感知查询
- [x] **M02-F023-M003** `const DPI_AWARENESS_CONTEXT DpiProvider::GetDpiAwarenessContext() const override` · cpp:29–32，h:59；接口 h:34 · [review](../../reviews/m02-composition/M02-F023-M003-M005.md)。
- [x] **M02-F023-M005** `BOOL DpiProvider::IsPerMonitorDpiAware() const override` · cpp:50–56，h:61；接口 h:36 · [review](../../reviews/m02-composition/M02-F023-M003-M005.md)。

[局部对账已交付](../../reviews/m02-composition/q13-static-reconciliation.md)，不替代正式验收。

<a id="pending-evidence"></a>

## 支持与映射（未验收）

- [ ] [B04](../../reviews/m02-composition/M02-F023-M003-M005.md)：实际 V1/V2 与 SDK 绑定、并发、glyph 消费待证。

- [ ] [B03](../../reviews/m02-composition/M02-F023-M001.md)：SDK 校验、首次并发与异常、传播待证。

- [ ] [B02](../../reviews/m02-composition/M02-F023-M002-M004.md)：实际包消费、读取并发、双架构输出和 HWND 传播待证。

- [ ] [B01](../../reviews/m02-composition/M02-F024-M001-M002.md)：控制对象寿命、比例初态、ABI 与候选映射待证。

- [ ] **编译与包含。** `uce.vcxproj:67` 编译项拼作 `dpiprovider.cpp`，保留实际物理 `DpiProvider.cpp`。cpp:6 → `core/uce/precomp.hpp:91` → F024；`core/api/api_include.h:58`、`core/api/precomp.hpp:81` 另有头入口。双架构项目求值、大小写/实际 PCH 与 SDK 绑定仍待证。
- [ ] **条件与 ABI。** h:15–23 头保护及 SDK/共享头，h:25–27 缺 V2 宏时提供 -4 常量，消费 cpp:55，不产生方法；h:29–43 UUID、接口槽、delegate 多继承及 h:44–45 共享指针/比例字段为支持。出参、虚槽、布局和控制 IUnknown 寿命待证。
- [ ] **范围与映射。** 两物理文件没有独立坐标换算方法定义；共享 `DpiScale`/`DpiUtil`、HWND 传播只按签名核必要直边。Q24/M09 不扩审。正式门未勾、四格 NotRun、Stage3GlobalLocked。
