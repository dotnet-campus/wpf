# C09-P02 控制对象构造与映射初始化

Owner `M10-S2-C09` · [领取](c09-p01-performance-counter.md#next) · [原账](checklist-002.md#c09-task) · [权威账](index.md#c09-local) · [动态](../../reviews/m01-av/index.md#m10-c09-p02-next)。`core/control/util/control.cpp:91–167` 对 `control.h:116–130`，只计两定义。

- `C09a:91` `CMediaControl::CMediaControl()` ↔ h:126：映射句柄与视图指针均置空；构造自身不获取外部资源。
- `C09a:102` `HRESULT CMediaControl::Initialize(PCWSTR)` ↔ h:127–128：空名称返回参数错误；创建页文件支持、可读写、`sizeof(MemoryMappedFile)` 的命名映射。若系统报告同名已存在，则关闭该句柄、清空槽并失败。否则取读写视图，清零整个映射结构，再写版本字段；失败路径返回 `hr`，对象清理由调用者负责，详审留后包。

与 [C03-P17](c03-p17-section-name-version.md) 仅交叉引用；本窗不审实际访问控制、系统状态、生效布局及运行时清理，保留 `NeedsEvidence`。

方法 +2／+2，C09 **6／6**，M10 **421／421**；C03 **47／47** 不变。C09 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C09-P03：核 `control.cpp:173–218,425–481` 的 `InitializeAttach` 和 `CanAttach`，独立记录失败、版本和探查释放分支；只计两定义。
