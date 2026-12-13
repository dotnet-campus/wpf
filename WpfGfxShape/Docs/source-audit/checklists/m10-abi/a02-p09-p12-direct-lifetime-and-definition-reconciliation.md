# M10／A02-P09–P12 — 视图、更新、生灭及定义总对账

唯一 owner `M10-S2-A02`。[物理文件](../../inventory/m10-abi/files-001.md#L15-L16) → [原队列](../../plans/m10-abi/queue-001.md#L13) → [原组](checklist-001.md#a02-task) → [权威账](index.md#a02-closeout)／[待证账](module-verification-a02.md#问题与待证往返)。唯一调度见[动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。

## 原始定义双向总对账

以[原始定义表](a02-basebrushes-inventory.md#a02-inventory)为左集，以原组逐条独立框的物理键、限定签名、条件为右集，而非从右集回填左集。前两片已有独立逐签名核对，末片补下列五键，正反均无缺项、额外项、重复或缺失的审查回链。

| 原定义 | 完整签名的既有证据 | 原框 |
|---|---|---|
| `A02b:203` `CMILBrushGradient::GetColorData` | [P09](a02-p09-color-data-view.md#a02-p09-evidence) | [P09](checklist-001.md#a02-p09-reviewed) |
| `A02a:379` `CMILBrushGradient::SetColors` | [P10](a02-p10-brush-set-colors.md#a02-p10-evidence) | [P10](checklist-001.md#a02-p10-reviewed) |
| `A02a:411` `CMILBrushGradient::AddColorWithPosition` | [P11](a02-p11-brush-add-color-with-position.md#a02-p11-evidence) | [P11](checklist-001.md#a02-p11-reviewed) |
| `A02a:225` `CMILBrushGradient::CMILBrushGradient` | [P12](a02-p12-gradient-lifetime.md#a02-p12-evidence) | [P12](checklist-001.md#a02-p12-reviewed) |
| `A02a:245` `CMILBrushGradient::~CMILBrushGradient` | [P12](a02-p12-gradient-lifetime.md#a02-p12-evidence) | [P12](checklist-001.md#a02-p12-reviewed) |

- `A02a` 原表 `33,111,152,190,225,245,257,278,340,360,379,411,439`：分别归 P03、P04、P05、P06、P12、P12、P07、P07、P08、P08、P10、P11、P07。
- `A02b` 原表 `33,38,86,91,96,101,147,165,200,203`：依次 P01 两项、P02 四项、P08 一项（仅 DBG）、P07 两项、P09 一项。
- [P01–P05](a02-p01-p05-direct-gradient-data-delta.md) 的 9 键＋[P06–P08](a02-p06-p08-direct-gradient-render-delta.md) 的 9 键＋本片 5 键，共 23 个显式定义，对 [23 个原框](index.md#a02-finite-reconciliation) 双向差集 0／0。13 配对声明、2 纯虚、空缓存子类、共享宏／模板实例和非 DBG 继承体均不增分母。物理两键有唯一原组；K3 邻近类型仅作对照，无新增 CandidateOnly，完整候选差集仍未知。原支持与 12 个正式待证同 owner 回链，无新增或合并；这不是模块全链正式闭包。

## 四簇实际直边

- **[P09](a02-p09-color-data-view.md#a02-p09-ne01)：** 活画刷的成员地址与元素缓冲、托管旧数组分列。复用 P01–P05 的软硬读端、局部源向成员的 `CopyFrom` 和候选当前数组替换；直接写成员不是经过 P10/P11 推进 token。`core/resources/lineargradient.h:123`、`radialgradient.h:132` 确认源链交付的是 `LocalMILObject` 成员，而非独立堆分配的画刷；`core/api/api_base.h:58–98` 把栈／成员范围与 DBG 引用诊断分开。该证据不授权跨 owner 保留指针；候选代码树已定位 `Stops` 提交，仍未定位实际绘制持有者。保留真实持有范围、替换后观察和同步待证。
- **[P10](a02-p10-brush-set-colors.md#a02-p10-ne01)、[P11](a02-p11-brush-add-color-with-position.md#a02-p11-ne01)：** 原树的 P03/P04 搜索及资源链反证已有：`SetColors` 在原树仅定位到定义、声明和画刷向下转发；`gradientbrush.h:209` 追加到局部数据，而非调用画刷转发器。两入口拒绝分别是空／少于两项和空颜色指针，均保旧且不推进；有效输入转发后，只要控制流未被中断，即使 HRESULT 失败也推进，数据层失败双清空。结合 P07 在用且 token 不同即失效的读边，可以给出条件性观察：若该对象随后进入相应缓存路径，新 token 可触发失效，但未找到该生产调用链，也不证明一定重建或渲染成功。候选整数组提交、畸形包保旧与早退、未见对应 token，不能替代最小基数或单项追加合同。真实调用和失败观察留各自原簇。
- **[P12](a02-p12-gradient-lifetime.md#a02-p12-ne01)：** 成员范围及 DBG 引用诊断同 P09。补核 `core/resources/lineargradient.cpp:101–126`、`radialgradient.cpp:191–227`：由旧渐变切至空或固色才在所示路径调 `ReleaseResources`；径向渐变／位图互换不走此分支。`common/shared/ResourceCache.cpp:704–745` 通过单线程入口或多线程独占等待后逐槽 `CacheRelease` 并置空；不把提前释缓存等同于销毁成员或数据缓冲。析构释放与数据逻辑 `Clear` 沿旧证据。候选 `Core/GeneratedTransformResources.cs:168–178` 的最终释放移除依赖监听并清空列表；该回调不等于原成员／缓存释放路径，也不证明实际最后持有者。有效宏、实际初末持有和资源清理留正式待证。

限定直边已处置，不判等价、缺实现或运行通过。依次补实际资源／绘制和缓存桥、有效 DBG／模板与生成配置、实际初末持有；确有原生边界再核双架构 ABI。仅在真实接线明确且另获授权后，检验旧视图、失败数据与 token、退化切换和退出清理；这些验收观察仍待证，并非全部剩余项均只能靠运行。方法、Reviewed 和父门不变，四格 `NotRun`，`Stage3=GlobalLocked`。
