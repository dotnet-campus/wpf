# I11 effect 类型：GUID、参数块与静态收口

唯一 owner `M10-S2-I11` · [物理键](../../inventory/m10-abi/files-002.md#L37) · [队列 K3/G/L](../../plans/m10-abi/queue-001.md#L56) · [原账](checklist-003.md#i11-task) · [权威账](index.md#i11-local) · [动态](../../reviews/m01-av/index.md#m10-i11-next)。原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape`。

<a id="i11-definitions"></a>
## NE01：全文件与适用分支（静态闭合）

唯一原文件 `include/wgx_effect_types.h:1–48`。除注释和空白，只有 `:20` 的 `#pragma once`、`:24,26` 两个 `DEFINE_GUID`、`:28–45` 三个结构与其中两个构造器。`EffectParams` 是空的非多态基类；`AlphaScaleParams` 公开继承并只含 `FLOAT scale`；`AlphaMaskParams` 同样继承并只含 `D3DMATRIX matTransform`，位图以独立资源槽传递，不在结构内。无本地 pack 或架构/配置分支；不把隐式成员、GUID 宏或继承关系算方法。

| 效果 | GUID 位值 | 参数及资源合同 |
|---|---|---|
| AlphaScale | `00000520-a8f2-4877-ba0a-fd2b6645fb94` | 一个 float，原消费按 `sizeof`，0 个资源；候选按 4 字节。 |
| AlphaMask | `00000521-a8f2-4877-ba0a-fd2b6645fb94` | 4×4 float 矩阵，原消费按 `sizeof`，恰一位图资源；候选按 64 字节，资源槽独立。 |

`include/wgx_render.h:25,574,591,654` 是具名包含与列表接口边；`std.h:372` 聚合该头。M06 `common/effects/effects.vcxproj:4–30,50–56` 声明 Debug/Release × Win32/x64/arm64、静态库及 PCH/源项，取证只读。[M06 E-list](../m06-effects/methods-e-list.md#e-list-life) 回链其构建和槽合同。`core/av/precomp.hpp:18–21` 在 `std.h` 前定义 INITGUID；`core/uce/precomp.hpp:74–88` 另见后段定义，该头不能仅按宏名字认作 GUID 的最终提供者。不把 GUID 的实际发出、去重及物理布局静态推断为通过；正式范围仅 x86/x64。`core/fxjit/Public/effectparams.h` 是 [M06 P-params](../m06-effects/methods-p-params.md#p-params-contract) 的着色器状态，不是这里的 E-list 参数，无直接包含/继承/传递对应；不重计。

<a id="i11-methods"></a>
## NE02：两个构造器（静态闭合）

| 物理键／完整签名 | 静态路径与边界 |
|---|---|
| `I11:34` `AlphaScaleParams()` | 公有内联空体，无 scale 初始化。`hwpipelinebuilder.cpp:368–385` 和 `renderingbuilder.cpp:65–84` 先构造再取参，失败不读 scale；构造本身不保证可立即读取，亦不设置默认 0/1。候选消费在 `SoftwareBitmapEffects.cs:31–37` 用局部 float 由成功取参填充，不是同类型的构造。 |
| `I11:35` `AlphaScaleParams(FLOAT s)` | 公有内联，非 explicit，只用实参初始化 scale，不钳制或拒绝 NaN、无穷、负值；值检查在消费端。`drawingcontext.cpp:2901–2909` 先筛图层 alpha，再构造并以 `sizeof` 入表；候选 `Abi/MilEffectList.cs:50–54` 直接传 float 地址与 4 字节，并无同名包装构造器。 |

两构造器均不分配、不借用资源、不锁、不回调，不在内部返回 HRESULT。M06 列表和 M08/M09 渲染调用者只回链，不重计。

<a id="i11-consumption"></a>
## NE03：生产、消费与原/候选差集（静态闭合）

- 生产 `drawingcontext.cpp:2857–2911`：仅在有遮罩表面时用单位矩阵或平移，加 AlphaMask（1 槽）；之后有必要才加 AlphaScale，再绘制图层。其他 scale 生产位于 `drawingcontext.cpp:1461–1465`、`hwsurfrt.cpp:2566–2592,2662–2678`、`BrushRealizer.cpp:780–785`、`swsurfrt.cpp:1546–1554`。`effectlist.cpp:165–230` 泛型保存 CLSID、字节与独立资源，复制成功才给各槽 AddRef，不负责按 alpha GUID 校验形状；失败回滚见 M06 原账。
- 原消费 `hwpipelinebuilder.cpp:328–337,354–491` 按 GUID 分派，拒 `sizeof`／资源数不符；scale 比较 `<0` 或 `>1`，该比较本身不拒 NaN；mask 获取资源、QI `IWGXBitmapSource`，按矩阵得采样/目标映射。软件 `renderingbuilder.cpp:51–119` 同样检查形状并把 mask 矩阵与 effect-to-device 相乘；scale 交给 `Append_AlphaScale`，不外推软件和硬件全部值域相同。`BrushRealizer.cpp:71–75,1229–1235` 是另外的消费/识别路径。
- 候选 `Abi/MilEffectList.cs:50–54` 写同一 scale GUID；`Direct3D9SoftwareImageRenderer.ImageMask.cs:105–112,257,397` 及 `SolidMask.cs:63` 使用同一 mask GUID，其中前者具证的 AddWithResources 传 64 字节平移矩阵和一个位图槽。`SoftwareBitmapEffects.cs:31–68` 核同一两种形状；scale 拒非有限、钳制有限越界值，与原 HW 检查不同；mask 支持可逆的 2D 子集，非平面分量走 NotImplemented HRESULT、不可逆走 InvalidArgument，不能据此断定所有原路径接受该矩阵或把 HRESULT 记为审计 `NotImplemented`。`Direct3D9Pipeline.cs:1820–1845` 是另一条 scale 消费边，只在包装层检查 4 字节/0 槽后交给常量乘法。实际像素、资源身份、回调及错误等价不在本静态结论。

<a id="i11-disposition"></a>
## 静态父项与正式待证

- [x] I11 静态父项：NE01–NE03 闭合；一个既有文件键、一个支持包、两个物理方法，GUID、字段、消费和差异均已处置。
- [ ] NE04（`NeedsEvidence`）：获授权后验证有效头/宏与 GUID 生产者、x86/x64 空基类布局、参数大小/对齐、字节及独立资源槽的实际绑定。
- [ ] NE05（`NeedsEvidence`）：获授权后验证原/候选各路径合法与非法 scale、非有限值、矩阵子集及回滚/资源寿命、HRESULT 与输出；不把静态边记为通过。

各正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`；运行待证留本 owner，不占串行后继。
