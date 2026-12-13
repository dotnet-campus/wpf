# A16-P44 流包装器 COM 内联转发

Owner `M10-S2-A16` · [领取](a16-p43-macro-inventory.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p44-next)。仅 `:628@54–56` 三键。

- 原 `core/api/exports.cpp:623–635`、`common/shared/milcom.h:53–57`：分别单次转发到 `InternalAddRef`、`InternalRelease`、`InternalQueryInterface` 并回原结果。支持边 `milcom.cpp:20–102`：引用从零起始，原子调整；最后释放在删除前设置负计数哨兵，回零；查询对 IUnknown 直接分派，其余委派 `HrFindInterface`，成功加引用、失败清槽，空出参 `E_INVALIDARG`。不重计支持体或 :717。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:70–75,83–109`：发布时引用为 1，槽直接原子调整，零时回调并释放；候选查询按三个 IID 判断并递增，返回同一实例地址。未见同样的负计数诊断路径；不据此判无效生命周期操作可用。

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。真实槽布局、COM 身份、最后释放与回调重入、有效配置与两架构绑定均归原组；另领核调用者与描述符。+0／+3，A16 **66／60**、M10 **362／356**；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P45：仅 :629@222–225 普通/数组分配与释放；placement 一对另包。
