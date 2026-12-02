# M03/T/Q01 完整签名与支持项

[组任务](checklist-001.md#q01-first-static-batch) · [原队列](../../plans/m03-resources/queue-001.md#L11) · [物理登记](../../inventory/m03-resources/files-001.md#L12) · [紧凑证据账](../../reviews/m03-resources/q01-affine-transform3d.md) · [权威汇总](index.md#m03-stage2-summary)。

F001 `affinetransform3d.cpp:1–24` 无本地方法体；计量初始化调用按 S01 记账。F002 `affinetransform3d.h:1–43` 有两个显式内联定义和六个堆宏生成的成员定义。原队列未分配方法/有限批 ID；本页按物理顺序首次登记 F002:M001–M008，不重编号外组。M001–M006 均在 F002:28、`protected`，共享宏定义只引用 `MemUtils.h:229–235`，不迁入、不重复计数；六个定义不因计量条件增减，条件仅改变 `Mt(...)` 实参，见 S01。以下保留原注解及调用约定，`__override` 为原标记。

## 签名框

- [x] B01 · F002:M007 · `CMilAffineTransform3DDuce::CMilAffineTransform3DDuce(__in_ecount(1) CComposition* pComposition)` · F002:30–33，protected，无本地条件。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b01)
- [x] B01 · F002:M008 · `__override virtual bool CMilAffineTransform3DDuce::IsOfType(MIL_RESOURCE_TYPE type) const` · F002:37–40，public，无本地条件。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b01)
- [x] <a id="q01-b02"></a>B02 · F002:M001 · `__allocator inline __bcount(cb) void* __cdecl CMilAffineTransform3DDuce::operator new(size_t cb)` · F002:28 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b02)
- [x] B02 · F002:M002 · `__allocator inline __bcount(cb) void* __cdecl CMilAffineTransform3DDuce::operator new[](size_t cb)` · F002:28 → `MemUtils.h:231`。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b02)
- [x] <a id="q01-b03"></a>B03 · F002:M003 · `inline void __cdecl CMilAffineTransform3DDuce::operator delete(void* pv)` · F002:28 → `MemUtils.h:232`。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b03)
- [x] B03 · F002:M004 · `inline void __cdecl CMilAffineTransform3DDuce::operator delete[](void* pv)` · F002:28 → `MemUtils.h:233`。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b03)
- [x] <a id="q01-b04"></a>B04 · F002:M005 · `inline __bcount(cb) void* __cdecl CMilAffineTransform3DDuce::operator new(size_t cb, __bcount(cb) void* pv)` · F002:28 → `MemUtils.h:234`，复杂独占。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b04)
- [x] <a id="q01-b05"></a>B05 · F002:M006 · `inline void __cdecl CMilAffineTransform3DDuce::operator delete(void* pv, void*)` · F002:28 → `MemUtils.h:235`，复杂独占。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b05)

## 支持与排除边界

- [x] <a id="q01-s01"></a>S01 · F001:1–24 · PCH、计量父子定义及 `PERFMETER` 配置；零本地方法，初始化行为不跳过。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-s01)
- [x] <a id="q01-s02"></a>S02 · F002:1–27,34–36,41–43 · 计量声明、继承、friend、访问段、隐式成员及包含合同。[证据](../../reviews/m03-resources/q01-affine-transform3d.md#q01-s02)

无外置配对方法体、自由函数、局部类/匿名体、独立模板定义；编译器隐式析构（继承虚析构）、可能的复制/移动特殊成员及赋值没有本地显式/默认化定义，非原签名分母，是否实际生成属于 ABI 待证。用户声明的构造不是默认构造。基类、派生类、句柄表及共享宏只作交叉证据；Q94 不迁入。

**CandidateOnly（不入分母）：** C3 `GeneratedFixed3DResource` 及其 `IsTransform3D`、具体资源构造和 `GeneratedVisual3DResource` 的类型筛选；计量及类内堆重载未预设替换映射。

<a id="q01-open-evidence"></a>

## 验收待证（唯一 owner M03/T/Q01）

- [ ] B01 构造/类型映射与实际 ABI：接受的类型域会影响句柄更新和消费；[静态判据与下一取证](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b01)。
- [ ] B02 分配映射、调用和数组 ABI：影响清零范围及 OOM 交付；[判据与取证](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b02)。
- [ ] B03 释放映射、实际选中重载和 ABI：影响释放次数、地址及堆匹配；[判据与取证](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b03)。
- [ ] B04 定位分配调用、存储来源与映射：影响写范围及清零时序；[判据与取证](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b04)。
- [ ] B05 匹配失败释放、堆来源及 ABI：影响异常清理所有权；[判据与取证](../../reviews/m03-resources/q01-affine-transform3d.md#q01-b05)。
- [ ] S01 有效配置、链接绑定及计量映射：影响标签层级与归账；[判据与取证](../../reviews/m03-resources/q01-affine-transform3d.md#q01-s01)。
- [ ] S02 有效包含、ABI 与映射：影响基类/具体类绑定；[判据与取证](../../reviews/m03-resources/q01-affine-transform3d.md#q01-s02)。
- [x] <a id="q01-reconciliation"></a>[组末局部双向对账及回读](../../reviews/m03-resources/q01-affine-transform3d.md#q01-reconciliation)（不替代正式门）。
