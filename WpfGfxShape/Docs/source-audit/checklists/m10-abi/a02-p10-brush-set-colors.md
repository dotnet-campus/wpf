# M10／A／A02-P10 画刷设置颜色入口

<a id="a02-p10-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L79) · [原组逐签名框](checklist-001.md#a02-p10-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审既有键 `A02a:379`。原生锚相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选锚相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 原签名、转发与失败边界

- `A02a core/api/api_basebrushes.cpp:378–398` — `HRESULT CMILBrushGradient::SetColors(__in_ecount(nCount) MilColorF const *pColors, UINT nCount)`；`A02b core/api/api_basebrushes.h:187–190` 是配对声明，不另计。普通非虚成员，无出参、接收者非 `const`，体内无局部显式预处理分支。SAL 要求输入指向 `nCount` 个可读颜色；本体只检查指针是否为空和计数下界，不保证非空指针可读、实际缓冲长度、别名安全或超大计数可处理。以下以有效画刷接收者和遵守输入合同为前提。
- **入口拒绝（`:384–391`）：** `hr` 初始为 `S_OK`；`pColors == NULL || nCount < 2` 时通过 `MIL_THR` 记 `E_INVALIDARG`，`SUCCEEDED(hr)` 不成立，既不调用数据 setter，也不推进 token。原颜色数据不因本入口拒绝而被清空；零或一个颜色即使指针非空也拒绝。
- **有效输入（`:391–397`）：** 把指针、计数原样转发一次给内嵌成员 `m_ColorData.SetColors`（`A02b:214`），本层不复制、钳位或生成位置。`MIL_THR` 将结果赋给 `hr` 并走插桩检查，不是失败跳转宏（`shared/util/UtilLib/instrumentationapi.h:32–44`）。若控制流正常返回，`UpdateUniqueCount()` 执行一次，**即使被调返回失败**；没有第二次成功检查或同值短路。`RRETURN(hr)` 检查并返回该状态（同头 `:242–243/304–313`），不在本层改码、重试或回滚。token 的推进语义只回链 [P07](a02-p07-gradient-properties.md#a02-p07-evidence)，不推定并发或缓存闭包。
- **下游失败只回链 [P03](a02-p03-set-colors.md#a02-p03-evidence)：** 按既有证据，数据追加返回失败时清空两逻辑计数，不恢复旧停靠点；所以这条失败返回与入口拒绝不同：数据可被清空而 token 已推进。此处不重读被调体、不重审 `A02a:33`、不结转共享边，也不把 HRESULT 返回路径外推为无效指针、异常或插桩中断的保证。

<a id="a02-p10-ne01"></a>

## 限深候选与待证

- 在 `WpfGfxShape/Code` 按完整标识符检索 `SetColors|CMILBrushGradient|UpdateUniqueCount|GetUniquenessToken`，仅见 bitmap 路径的同名 token 查询及其引用（回链 [P07 候选边界](a02-p07-gradient-properties.md#a02-p07-ne01)），未见对应渐变签名或推进方法；不穷尽别名、生成和间接调用。
- 只看 `Core/GeneratedBrushResources.cs:149–158/165–172/186–194` 的相近路径：线性／径向协议更新校验包及依赖，再转发带位置的记录 payload 给 `CommitGradient`。该处验证记录大小整除，所见窗口无至少两点的检查；所示 malformed 早退不替换 `Stops`，格式合法的空记录可以进入提交；成功提交回调替换数组，所见窗口没有与渐变 token 推进相配的步骤。不把协议包错误等同于 `E_INVALIDARG` 或原被调返回失败，不推断候选分配、提交失败的全路径状态。K3 仅定位。

仅 `A02a:379` 记 `source=SourceLocated / review=Reviewed`，不重计定位。`mapping=NeedsEvidence / finding=NeedsEvidence` 留 A02：另获授权后，从实际渐变更新与绘制／缓存消费者核实最小数量合同、两类失败后的可见数据及 token、生产绑定；若确有原生边界，再核有效配置与 x86/x64 ABI。不判等价、缺实现或缺陷。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
