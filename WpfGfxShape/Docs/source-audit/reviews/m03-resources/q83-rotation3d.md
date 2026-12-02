# M03/T/Q83 · Rotation3D

[物理 F156/F157](../../inventory/m03-resources/files-003.md#L24) · [任务](../../checklists/m03-resources/checklist-004.md#q83-expansion)。核实现至 23、头至 44；以下均属 `CMilRotation3DDuce`。

- [x] F157:M007 `CMilRotation3DDuce(__in_ecount(1) CComposition* pComposition)`（30–32）：空本体，不存 combination 或建立实现。
- [x] F157:M008 `virtual ~CMilRotation3DDuce()`（34）：空本体，子类解绑和基类析构不重计。
- [x] F157:M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（37–40）：仅 TYPE_ROTATION3D。
- [x] F157:M001 `void* operator new(size_t cb)`（28）：同堆清零分配。
- [x] F157:M002 `void* operator new[](size_t cb)`（28）：同堆清零数组。
- [x] F157:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F157:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F157:M005 `void* operator new(size_t cb, void* pv)`（28）：清给定区间返址。
- [x] F157:M006 `void operator delete(void* pv, void*)`（28）：定位失败匹配释放，共享 CLEAR 限定见 Q40。

S01/F156：PCH、两项计量，无执行本体。S02/F157：计量 extern、友元、纯虚 `GetRealization` 只登记声明。轴角和四元数实现及各自生成键归 Q03/Q73/Q51；本类无生成回挂。候选沿 Q73 的四元数更新及 Q82 消费核类型识别、矩阵和寿命，入口定位不证明等价。9 手写定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
