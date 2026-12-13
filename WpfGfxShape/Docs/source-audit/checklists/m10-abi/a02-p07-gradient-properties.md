# M10／A／A02-P07 渐变画刷插值、环绕及唯一性属性族

<a id="a02-p07-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L76) · [原组逐签名框](checklist-001.md#a02-p07-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审下列五个定义。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 原签名和分支

`A02a` 为 `core/api/api_basebrushes.cpp`，`A02b` 为同名 `.h`；五体均无局部显式预处理条件。三个配对声明不另计。以下均以有效接收者为前提。

| 独占定义键与签名 | 原文行为及边界 |
|---|---|
| `A02a:257` `HRESULT CMILBrushGradient::SetColorInterpolationMode(MilColorInterpolationMode::Enum colorInterpolationMode)`（`:256–268`；配对 `A02b:161–163`） | 初始化 `hr=S_OK`，直接写 `m_ColorInterpolationMode`，再调用 `UpdateUniqueCount()`，最后 `RRETURN(hr)`。无值域检查、同值短路、钳位或失败分支；传入未列名但可表示的枚举值也不由本体拒绝。同值重复调用仍推进 token。 |
| `A02a:278` `HRESULT CMILBrushGradient::SetWrapMode(MilGradientWrapMode::Enum wrapMode)`（`:277–297`；配对 `A02b:168–170`） | `Extend`／`Flip`／`Tile` 均直接赋值并返回 `S_OK`（同值也赋值）；其他值进入 `default`，返回 `E_INVALIDARG` 并保留旧环绕值，不回退到 `Extend`。成功及失败均不推进 token，也没有异常转换或回滚分支。 |
| `A02a:439` `STDMETHODIMP_(void) CMILBrushGradient::GetUniquenessToken(__out_ecount(1) UINT *puToken) const`（`:438–444`；配对 `A02b:172–174`，`STDMETHOD_(void, GetUniquenessToken)(...) const override`） | 取 `GetUniqueCount()` 并无条件写出一个 `UINT`；只读计数、不推进，无 HRESULT、空指针检查、回退或本地异常处理。调用者须提供有效可写出参；无效指针不属于可恢复错误合同。宏原拼写保留，不推出调用约定或槽位。 |
| `A02b:165` `MilColorInterpolationMode::Enum CMILBrushGradient::GetColorInterpolationMode() const`（`:165–166`） | 按值直返 `m_ColorInterpolationMode`，不重验、不重算默认值或改变 token。 |
| `A02b:200` `MilGradientWrapMode::Enum CMILBrushGradient::GetWrapMode() const`（`:200–201`） | 按值直返 `m_WrapMode`，无回退、额外校验或 token 更新。 |

## 默认值来源与共享边（仅回链，不重审或计数）

- 本地属性默认值只取构造赋值锚 `A02a:234–235`：`Extend`／`SRgbLinearInterpolation`，不是 setter 或 getter 的回退，也不是两字段同为零；字段锚 `A02b:216–217`。`A02a:225,245` 的构析审查仍归 [P12](a02-basebrushes-inventory.md#L81)。上游另有独立默认源：`PresentationCore/System/Windows/Media/Generated/GradientBrush.cs:291–317` 注册 `SRgbLinearInterpolation`／`Pad`，带各自验证回调；不把依赖属性验证当成本地 setter 验证。
- [A02 支持边界](a02-basebrushes-inventory.md#a02-support-boundary)中的 `A02b:116–119` → `common/shared/milcom.h:68–96`：继承的 `CObjectUniqueness` 初始为 `1`；读当前计数，推进时无符号回绕跳过保留的 `Invalid=0`，不是全局唯一 ID，不承诺并发原子性。虚声明回链 `common/shared/ResourceCache.h:80`；`RRETURN`、SAL、SDK 宏及枚举来源均回链支持边，不扩审有效宏或 ABI。
- 直接边锚 `core/resources/lineargradient.cpp:184–194`、`core/resources/radialgradient.cpp:337–347`：先按 `core/common/typeconvert.inl:79–84` 作枚举转换，再经 `IFC` 调环绕 setter，失败跳 Cleanup，不到随后插值 setter，不推定此前状态回滚。盘上枚举锚 `include/processed/wgx_core_types.h:112–122/146–161/980–984` 支持 `Pad/Reflect/Repeat` 对应 `Extend/Flip/Tile`（0/1/2）；仅为文本配对。读边锚 `core/sw/swlib/swrast.cpp:795–796/835–836/848–849`、`core/hw/hwlineargradientcolorsource.cpp:408–409`；`core/hw/HwLinearGradientBrush.cpp:130–158` 取 token，在所示在用分支中比较缓存值并在不同时使已有颜色源 realization 失效。只记调用点，不概括所有消费者的缓存合同。

<a id="a02-p07-ne01"></a>

## 限深候选与待证

- `Core/GeneratedBrushResources.cs:5–7/89–92`：候选包写入器的可选参数默认值为 `SRgbLinearInterpolation`／`Pad`，与上游默认成对；包参数不是原生画刷成员初始化，更不能以线性 `Value` 的自动属性默认值替代。`:111–113/165–172/186–194` 的两个包更新入口均对无符号插值和 spread 枚举作范围验证，拒绝时返回 `UceMalformedPacketHResult`，并非原插值 setter 的无校验 `S_OK`，也不是环绕 setter 的 `E_INVALIDARG` 边界。线性在有效提交回调中将两个枚举保存在 `Value`，仍是 spread 而非 wrap；径向在所见窗口验证但未在回调保留这两个枚举（空回调）。只限此更新窗口，不推断其他绘制路径。
- 在 `WpfGfxShape/Code` 检索 `SetColorInterpolationMode|GetColorInterpolationMode|GetWrapMode|CMILBrushGradient|GetUniqueCount|UpdateUniqueCount` 无匹配；同名 token 的 `Core/Direct3D9BitmapColorSource.cs:1436–1449` 接收 bitmap，空句柄返回零，非空走 bitmap vtable，不是渐变画刷 override，不为其提供 ABI 或绑定证据。K3 仍只是定位标签。

仅五键记 `source=SourceLocated / review=Reviewed`；`mapping=NeedsEvidence / finding=NeedsEvidence` 留原组。候选与实际渐变绘制/缓存消费者的绑定、默认传播、无效值可见状态、token 变化及生产 ABI 未证，不判缺实现、缺陷或等价。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
