# M10 I02 — schema 生成脚本静态收口

[原账](checklist-003.md#i02-task) · [物理键](../../inventory/m10-abi/files-002.md#L27) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-i02-closeout-next)。

唯一原键 `include/gencode.pl`，入口参数及输入契约回链 [P01](i02-p01-generator-entry.md)。模板块／外部文件分发、C# 转换和 C++ 输出分别回链 [P02](i02-p02-generator-blocks.md)、[P03](i02-p03-generator-csharp.md)、[P04](i02-p04-generator-cpp-reconciliation.md)；P04 对账六个本地显式定义，入口支持不计方法，不把文本扫描外推为完整正式分母。分支状态、写出错误和外部头形状保留其既有证据边界。

[I03](i03-graphics-include-static-closure.md) 的项目调用与 Copy 是声明边，脚本处理的 schema、外部包含及落地头／托管生成件不转入本原键；不从参数与输出路径推定实际运行或输出 ABI。

<a id="i02-disposition"></a>
静态父项可勾：1 原键、6 个既有显式方法、入口及写出和调用边界已处置。正式 `NeedsEvidence`：工具链、有效调用、模板与包含闭包、写出失败及产物消费／ABI。方法 +0／+0，I02 **6／6**，M10 **562／562**，四格 `NotRun`，`Stage3=GlobalLocked`。
