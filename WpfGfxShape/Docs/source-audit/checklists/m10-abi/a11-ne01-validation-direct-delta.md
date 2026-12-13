# A11-NE01 — 联合校验的拒绝与下游改旗标边界

Owner `M10-S2-A11` · [旧核验](module-verification-a03-a11.md#a11-verification)。只补旧窗口之后的一跳。

| 分栏 | 对账与处置 |
|---|---|
| 物理 | [清单 A11a/b](../../inventory/m10-abi/files-001.md#L33-L34) ↔ [队列](../../plans/m10-abi/queue-001.md#L22) ↔ [原组](checklist-001.md#a11-task)：1 组 2 文件，双向差集 0／0。 |
| 原签名定义 | [P04](a11-utils.md#p04) 复用 P02 EOF、P03 独立签名；源 1、头 0、无本地宏体新增，双向差集和重复均 0，[权威](index.md#a11-local) 1／1。 |
| 支持 | [P04](a11-utils.md#p04) 已核仓内生成枚举与诊断宏；A12/A14 PCH 与汇总头、M12 枚举不转 owner，项目纳入复用[收口](a11-api-utils-static-closure.md)。 |
| 映射 | 复用[收口](a11-api-utils-static-closure.md) 的候选 `IsWindow` 窗口和无层/旗标形参差异；K4/K5 仅邻接，无新增映射裁决。 |
| 问题 | 原 `core/api/api_factory.cpp:674–696` 的 display set 获取在校验之前；校验失败不到 Desktop Create，仍走同一 Cleanup 释放局部 display set。`core/meta/desktoprt.cpp:67–123` 成功进入后先清出参、处理 Null；非 Null 中空显示集数量分支报 `WGXERR_DISPLAYSTATEINVALID`。非本地显示且不允许 RDP 加速，或无 D3D 对象时，不强制硬件才在此并入 `SoftwareOnly`；强制硬件先传播初始化错误，再落 `WGXERR_NO_HARDWARE_DEVICE`。这是 **校验之后** 的局部选路，不是校验器修正旗标或给它新增输入组合。保留 [A11-NE01](a11-utils.md#a11-ne01)，不把多个失败层的 HRESULT 当成同一结果。 |
| 运行递延 | 有效生成枚举/宏与真实路径须双架构产物；窗口状态、运行时选路及返回值观察须另行授权。四格 `NotRun`，`Stage3=GlobalLocked`。 |

**净减 1 束：校验拒绝释放与成功后下游旗标/错误分层。** 不重计旧 Null/dummy 与候选窗口证据；1 簇不销项，方法 +0／+0。
