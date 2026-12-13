# C09-P04 工厂、释放与数据视图

Owner `M10-S2-C09` · [领取](c09-p03-attach-probe.md#next) · [原账](checklist-002.md#c09-task) · [权威账](index.md#c09-local) · [动态](../../reviews/m01-av/index.md#m10-c09-p04-next)。`core/control/util/control.cpp:226–313` 对照 `control.h:135–141,156–158`。

| 定义键 | 静态行为 |
|---|---|
| `C09a:226` `HRESULT CMediaControl::Create(PCWSTR, CMediaControl**)` ↔ h:135–137 | 判两个输入槽非空，分配对象，经 `Initialize` 成功后才交付；清空本地所有权槽，失败边删除本地对象。 |
| `C09a:261` `HRESULT CMediaControl::Attach(PCWSTR, CMediaControl**)` ↔ h:156–158 | 相同的参数、分配、交付及失败回收形状，但委托 `InitializeAttach`；两工厂均未先清空调用方出参槽。 |
| `C09a:296` `CMediaControl::~CMediaControl()` ↔ h:139 | 尝试解除视图，再关闭映射句柄，并分别清空对象槽；未将资源 API 返回值反馈给调用者。 |
| `C09a:310` `CMediaControlFile* CMediaControl::GetDataPtr()` ↔ h:141 | 返回映射内 `_data` 地址，无复制、额外持有或本体判空；不返回版本头地址。 |

只计本 owner 的四个定义，C03-P15 静态桥接不复计。实际分配行为、跨侧借用期、错误现场及布局仍 `NeedsEvidence`。

方法 +4／+4，C09 **12／12**，M10 **427／427**；C03 **47／47** 不变。C09 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C09-P05：从 `control.cpp:319` 起核 `UpdateMaxValuePair`、`UpdatePerFrameCounters` 的统计更新边，限两个定义；着色另包。
