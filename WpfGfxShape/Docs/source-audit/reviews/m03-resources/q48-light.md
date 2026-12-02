# M03/D/Q48 · Light

[物理](../../inventory/m03-resources/files-002.md#L28) · [队列](../../plans/m03-resources/queue-002.md#L19) · [组任务](../../checklists/m03-resources/checklist-003.md#q48-expansion)。全读 `light.cpp:1–24`、`light.h:1–43`。

- [x] F092:M007 `CMilLightDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：只转发 Model3D 构造；不创建灯光状态或计算变换。
- [x] F092:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（37–40）：本类型或 Model3D 基类。
- [x] F092:M001 `void* operator new(size_t cb)`（28）：CLEAR 同堆零填充。
- [x] F092:M002 `void* operator new[](size_t cb)`（28）：同堆零填充数组。
- [x] F092:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F092:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F092:M005 `void* operator new(size_t cb, void* pv)`（28）：清给定区间并返原址。
- [x] F092:M006 `void operator delete(void* pv, void*)`（28）：匹配定位失败释放；共享宏签名与限定见 [Q40](q40-glyph-run-geometry-sink.md)。

S01/F091：PCH、灯资源与类计量，无执行本体；S02/F092：计量 extern、友元、基类声明。WpfGfx 类限定名搜索只见 ambient/directional/point 的基类调用，不计派生，无 Q51 回挂。候选派生见 Q23 的生成 3D 资源入口，待沿 Q15/实际消费核类型、生命周期和变换，不证明等价。

2 内联＋6 宏＝8 定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
