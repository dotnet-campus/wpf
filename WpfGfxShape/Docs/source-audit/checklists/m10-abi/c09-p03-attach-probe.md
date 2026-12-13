# C09-P03 附着初始化与探查

Owner `M10-S2-C09` · [领取](c09-p02-control-init.md#next) · [原账](checklist-002.md#c09-task) · [权威账](index.md#c09-local) · [动态](../../reviews/m01-av/index.md#m10-c09-p03-next)。`core/control/util/control.cpp:173–218,425–481` 对 `control.h:129–130,160`。

- `C09a:174` `HRESULT CMediaControl::InitializeAttach(PCWSTR)`：用 `OpenFileMappingW` 请求全访问、非继承，随后取读写视图并记录在对象槽。打开或映射失败走 `IFCW32`；版本不符返回 `E_FAIL`，不在本体释放，由外层处理。源码注释提出大小核验，但本体未执行。
- `C09a:426` `BOOL CMediaControl::CanAttach(PCWSTR)`：空名走参数错误，临时打开与映射失败或版本不符记失败；清理路径尝试解除视图并关闭句柄（即使局部槽仍为空），不检查清理返回值，最终只返回 `SUCCEEDED(hr)`。该体用未显式带 W 的 `OpenFileMapping` 名称，不据此替代实际宏及编译配置证据。

本窗仅原生定义，C03-P17 名称链不复计；实际映射大小／访问、探查与后续附着关系、平台宏和运行时清理仍 `NeedsEvidence`。

方法 +2／+2，C09 **8／8**，M10 **423／423**；C03 **47／47** 不变。C09 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C09-P04：核 `control.cpp:226–313` 的 Create、Attach、析构、GetDataPtr 四签名及其头声明；区分交付、失败回收、视图借用，不复计 C03 支持。
