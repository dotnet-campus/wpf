# M03/T/Q03 轴角旋转完整签名与支持

[任务](checklist-001.md#q03-expansion) · [队列](../../plans/m03-resources/queue-001.md#L13) · [物理登记](../../inventory/m03-resources/files-001.md#L16) · [组账](../../reviews/m03-resources/q03-axis-angle.md)。全读 F005 `axisanglerotation3d.cpp:1–64` 与 F006 `axisanglerotation3d.h:1–58`。原队列未分配方法/批 ID，按文件定义顺序首次登记；本地定义无显式编译分支，F006:28 六个 protected 成员共享 `MemUtils.h:229–235`，计量条件仅影响实参，定义不重计。

- [x] <a id="q03-b01"></a>B01 · F006:M007 · `CMilAxisAngleRotation3DDuce::CMilAxisAngleRotation3DDuce(__in_ecount(1) CComposition* pComposition)` · F006:30–33，protected。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b01)
- [x] B01 · F006:M008 · `override virtual bool CMilAxisAngleRotation3DDuce::IsOfType(MIL_RESOURCE_TYPE type) const` · F006:39–42。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b01)
- [x] <a id="q03-b02"></a>B02 · F005:M002 · `HRESULT CMilAxisAngleRotation3DDuce::GetRealization(__out_ecount(1) CMILMatrix* pRealization)` · F005:30–63，F006:52 override；复杂独占。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b02)
- [x] <a id="q03-b03"></a>B03 · F005:M001 · `CMilAxisAngleRotation3DDuce::~CMilAxisAngleRotation3DDuce()` · F005:25–28，F006:35 protected virtual；复杂独占。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b03)
- [x] <a id="q03-b04"></a>B04 · F006:M001 · `__allocator inline __bcount(cb) void* __cdecl CMilAxisAngleRotation3DDuce::operator new(size_t cb)` · F006:28 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b04)
- [x] B04 · F006:M002 · `__allocator inline __bcount(cb) void* __cdecl CMilAxisAngleRotation3DDuce::operator new[](size_t cb)` · F006:28 → `MemUtils.h:231`。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b04)
- [x] <a id="q03-b05"></a>B05 · F006:M003 · `inline void __cdecl CMilAxisAngleRotation3DDuce::operator delete(void* pv)` · F006:28 → `MemUtils.h:232`。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b05)
- [x] B05 · F006:M004 · `inline void __cdecl CMilAxisAngleRotation3DDuce::operator delete[](void* pv)` · F006:28 → `MemUtils.h:233`。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b05)
- [x] <a id="q03-b06"></a>B06 · F006:M005 · `inline __bcount(cb) void* __cdecl CMilAxisAngleRotation3DDuce::operator new(size_t cb, __bcount(cb) void* pv)` · F006:28 → `MemUtils.h:234`；复杂独占。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b06)
- [x] <a id="q03-b07"></a>B07 · F006:M006 · `inline void __cdecl CMilAxisAngleRotation3DDuce::operator delete(void* pv, void*)` · F006:28 → `MemUtils.h:235`；复杂独占。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-b07)

- [x] <a id="q03-s01"></a>S01 · F005:1–24,29,64 · PCH、dxlayer 命名空间及计量注册；无额外方法，独占。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-s01)
- [x] <a id="q03-s02"></a>S02 · F006:1–27,29,34–38,43–58 · 声明、数据/包含。[证据](../../reviews/m03-resources/q03-axis-angle.md#q03-s02)

F006:44–50,54 的 `ProcessUpdate`、`RegisterNotifiers`、`UnRegisterNotifiers`、`SynchronizeAnimatedFields` 按 `marshal_generated.cpp:185–259,261–271,273–277,280–295` 回连 F097/Q51，不立重复键；基类 Q83、共享堆模板及其他消费仅交叉引用。无本地自由函数、额外模板、嵌套/匿名定义；隐式成员无本地显式体。CandidateOnly：C3 `GeneratedAxisAngleRotation3DResource`、协议与可能的矩阵消费者，不入原分母。

<a id="q03-open-evidence"></a>

## 验收待证（owner M03/T/Q03）

- [ ] B01 构造、类型及旋转消费映射/ABI；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-b01)。
- [ ] B02 矩阵消费、后端与数值；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-b02)。
- [ ] B03 解绑平衡与 ABI；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-b03)。
- [ ] B04 清零、OOM 与数组 ABI；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-b04)。
- [ ] B05 重载、归堆与 ABI；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-b05)。
- [ ] B06 定位调用、存储及写范围；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-b06)。
- [ ] B07 匹配释放与堆源；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-b07)。
- [ ] S01 有效 PCH、计量和后端绑定；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-s01)。
- [ ] S02 有效包含、对象布局与动画绑定；[判据](../../reviews/m03-resources/q03-axis-angle.md#q03-s02)。
- [x] <a id="q03-reconciliation"></a>[组末局部双向对账](../../reviews/m03-resources/q03-axis-angle.md#q03-reconciliation)（不替代正式门）。
