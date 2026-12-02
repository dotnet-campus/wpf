# M03/S/Q51 · 首片：句柄数组解包

[归属与组内后继](q51-generated-member-map.md) · [组任务](../../checklists/m03-resources/checklist-003.md#q51-expansion)。核 F097 `marshal_generated.cpp:1–183`，仅两非成员定义。

- [x] F097:M001 `template <class TResourceType> inline HRESULT UnmarshalResourceArray(__inout_pcount_in_bcount(1, cbRawArray) BYTE const *&pbRawArray, __inout_ecount(1) UINT32 &cbRawArray, UINT32 cbReqArray, MIL_RESOURCE_TYPE resType, PERFMETERTAG mt, __out_ecount(1) UINT32 &cResources, __out_pcount_out_out_ecount_full(1,cResources) TResourceType ** &rgpResources, __in_ecount(1) CMilSlaveHandleTable *pHandleTable, bool fAllowNullHandles = true)`（15–55）：以静态转换要求派生关系，委派非模板版，再把输出数组重解释为目标指针类型，原样传 HRESULT；不分配第二份数组；按模板定义单计。
- [x] F097:M002 `HRESULT UnmarshalResourceArray(__inout_pcount_in_bcount(1, cbRawArray) BYTE const *&pbRawArray, __inout_ecount(1) UINT32 &cbRawArray, UINT32 cbReqArray, MIL_RESOURCE_TYPE resType, PERFMETERTAG mt, __out_ecount(1) UINT32 &cResources, __out_pcount_out_out_ecount_full(1,cResources) CMilSlaveResource ** &rgpResources, __in_ecount(1) CMilSlaveHandleTable *pHandleTable, bool fAllowNullHandles = true)`（57–183）：先清输出，拒绝越过剩余字节或非整句柄倍数；零项成功且不消费。非零按计量分配指针表，非零句柄走资源类型查找，零句柄仅策略允许时存空；不 AddRef 也不订阅。完成后经检查的算术更新游标和余长。失败释放分配并清输出；本层不恢复调用者其他资源状态。指针数组成功移交，元素借用；通知登记及错误处置留各调用类。

支持定位：1–13 生成标识及 PCH 已识别，生成器与整文件支持尚未交付，支持片不计。复用 [Q01](q01-affine-transform3d.md) 已定位的变换组非空子句柄链、[Q27](q27-drawing-group.md) 的 DrawingGroup 候选更新；独立候选不能证明原生游标/空句柄/归属合同等价。以后逐调用检查空尾、空句柄策略、类型拒绝、分配释放与通知余额，不判缺实现。

本片 2 个定义、0 支持片、0 类；其余 F097 不计。正式门未勾，四格 NotRun，Stage3GlobalLocked。
