# M10 A16 — API 导出源静态收口

[原账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a16-closeout-next)。

单原键 `core/api/exports.cpp`：[P42](a16-p42-support.md) 回连 EOF 盘点与 57 个既有显式定义。[P43](a16-p43-macro-inventory.md) 分类 9 个宏内联定义，按调用点与宏体去重；[P47](a16-p47-reconcile.md) 核对 P44／P45／P46 的 3＋4＋2 个审查回链。`MtDefine` 为数据或空替换，声明与已计定义不重复登记。既有 66 个静态 Reviewed 键无待补差集，未重审。

共享 PCH 归 A12；A13 项目项、D07 的项目引用及 `.def` → `.i` → 链接文本边只回链，不合并物理键，也不据此断言实际 PE 导出或候选绑定。

<a id="a16-disposition"></a>
静态父项可勾：单原键、显式及宏定义和支持已分账。保留 P47 正式 `NeedsEvidence`：有效宏与配置、`.i` 消费、导出／托管导入与候选映射、x86/x64 ABI，及回调、引用、堆／placement、失败出参合同。生产产物和实际观察递延至另行授权。[后续直接静态终账](a16-p45-p47-remaining-static-delta.md)补齐限定余差，不改变正式待证。方法 +0／+0，A16 **66／66**，M10 **562／562**；正式分母仍 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
