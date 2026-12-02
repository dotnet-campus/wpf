# M02-S2-Q16：生成资源工厂方法清单

[组](checklist-001.md#q16-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L27) · [Inventory](../../inventory/m02-composition/files-001.md#L40) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。唯一 owner M02/E/Q16。

原生 `core/uce/generated_resource_factory.cpp:1–350` 与 `generated_resource_factory.h:1–37` 已枚举。头文件 `31–36` 是 F028 工厂定义的配对声明，不重计；F029:24 的私有虚析构虽为空体，仍独立登记。switch、构造调用和宏没有本组独立定义；隐式特殊成员不计为物理定义。无文件内条件定义。按原队列工厂主路径先行，复杂项独占。

- [x] <a id="q16-b01"></a>B01 · **M02-F028-M001** `HRESULT CResourceFactory::Create(__in_ecount(1) CComposition* pComposition, __in_ecount(1) CMilSlaveHandleTable *pHTable, MIL_RESOURCE_TYPE type, __deref_out_ecount(1) CMilSlaveResource** ppResource)` · F028:19–349（独占）。[证据](../../reviews/m02-composition/q16-resource-factory.md#q16-b01)
- [x] <a id="q16-b02"></a>B02 · **M02-F029-M001** `virtual CResourceFactory::~CResourceFactory()` · F029:24（类内私有定义）。[证据](../../reviews/m02-composition/q16-resource-factory.md#q16-b02)
- [x] <a id="q16-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q16-resource-factory.md#q16-reconciliation)。仅局部对账，正式验收不勾。

## 待证

- [ ] 生成输入和实际产物、项目/PCH 归属、双架构及析构虚槽绑定。
- [ ] 原生/候选工厂全集、所有权与失败验收；正式组及父门未勾，四格 NotRun，Stage3GlobalLocked。
