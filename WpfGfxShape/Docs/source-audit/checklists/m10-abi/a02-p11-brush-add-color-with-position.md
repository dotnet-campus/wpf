# M10／A／A02-P11 画刷追加颜色入口

<a id="a02-p11-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L80) · [原组逐签名框](checklist-001.md#a02-p11-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审既有键 `A02a:411`。原生锚相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选锚相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 原签名、转发与失败边界

- `A02a core/api/api_basebrushes.cpp:411–429` — `HRESULT CMILBrushGradient::AddColorWithPosition(__in_ecount(1) MilColorF const *pColor, FLOAT rPosition)`；`A02b core/api/api_basebrushes.h:182–185` 是配对声明，不另计。普通非虚、非 `const` 成员，无出参，体内无局部显式预处理分支。`A02a:407–408` 注释称当时仅由测试代码使用；不据此断言当前有效配置、调用闭包或生产绑定。
- **空指针（`:416–421/427–428`）：** `hr` 初始为 `S_OK`；`IFC(E_INVALIDARG)` 赋失败值并跳到 `Cleanup`（`shared/util/UtilLib/instrumentationapi.h:694–707`），由 `RRETURN(hr)` 返回 `E_INVALIDARG`。不调用追加、不改原颜色数据、不推进 token。SAL 要求 `pColor` 指向一个可读颜色；本层不验证非空指针是否可读或别名是否安全。
- **非空输入（`:423–428`）：** 将指针和 `FLOAT rPosition` 原样转发一次给内嵌的 `m_ColorData`（`A02b:214`）。本层不复制颜色，不校验位置的范围、有限性或顺序，也不钳位或排序。`MIL_THR` 将被调结果写入 `hr` 并做插桩检查，不因失败 HRESULT 跳转（同头 `:32–44`）；若控制流正常继续，`UpdateUniqueCount()` 执行一次，**无论被调成功还是失败**，随后 `RRETURN(hr)` 检查并返回该状态（同头 `:242–243/304–313`）。本层不重试、不回滚、不改码；token 推进语义只回链 [P07](a02-p07-gradient-properties.md#a02-p07-evidence)，不推定并发或缓存闭包。
- **下游失败仅回链 [P04](a02-p04-add-color-with-position.md#a02-p04-evidence)：** 既有证据记录颜色或位置追加返回失败时清空两逻辑数组，不恢复旧停靠点。因此下游失败可清空数据且 token 仍推进，与空指针拒绝不同。不重审 `A02a:111` 或被调体，不重计共享边；不将正常 HRESULT 路径外推到无效非空指针、异常或插桩中断。

<a id="a02-p11-ne01"></a>

## 限深候选与待证

- 在 `WpfGfxShape/Code` 按完整标识符检索 `AddColorWithPosition|CMILBrushGradient|UpdateUniqueCount|GetUniquenessToken`，仅命中 bitmap token 路径（`Core/Direct3D9BitmapColorSource.cs:1436–1448`、`Core/Direct3D9BitmapColorSourceTextureRealization.cs:105`）；不把 bitmap 查询当渐变 token，也不穷尽别名、生成及间接调用。
- 只看 `Core/GeneratedBrushResources.cs:149–158/165–172/186–194`：线性／径向协议更新校验后将完整停靠点 payload 交给 `CommitGradient`，所示提交回调替换 `Stops` 数组，不是原数据末尾追加单项；所见 malformed 早退不替换 `Stops`，所示窗口未见对应 token 推进。该窗口不足以映射空指针／追加失败，也不推断提交或分配失败的全路径状态。K3 仅定位。

仅 `A02a:411` 记 `source=SourceLocated / review=Reviewed`，不重计定位。`mapping=NeedsEvidence / finding=NeedsEvidence` 留 A02：另获授权后核实实际调用绑定、是否有对应单项追加，以及失败后的停靠点和 token 在绘制／缓存侧是否可见；若有原生边界再核有效配置及 x86/x64 ABI。不判等价、缺实现或缺陷。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。