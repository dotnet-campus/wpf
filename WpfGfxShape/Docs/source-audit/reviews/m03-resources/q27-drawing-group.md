# M03/V/Q27 · DrawingGroup 类组账

[物理 F050/F051](../../inventory/m03-resources/files-001.md#L61) ↔ [队列](../../plans/m03-resources/queue-001.md#L37) ↔ [任务](../../checklists/m03-resources/checklist-002.md#q27-expansion)。只读核完 `drawinggroup.cpp:1–291`、`DrawingGroup.h:1–83`；下列方法键前缀 M03。手写 `CMilDrawingGroupDuce` 整类**部分**。

## 遍历和边界（F050）

- [x] M001 `HRESULT CMilDrawingGroupDuce::Draw(__in_ecount(1) CDrawingContext *pDrawingContext)`（26–248；F051:68–70）：进入资源后按渲染选项→变换→guideline→效果压栈，压栈成功才置清理标志。`m_pContent` 路径用 1.0 不透明度及可选 clip，直接向上传 Draw 错误；否则求当前 opacity、类型化 clip/mask，只有 mask 存在且非求界限时取子项边界，随后逐项虚调 Draw，子项 HRESULT 留在 `hrDrawing`，不替换组的 `hr`。无子项仍可压状态。失败及循环共用清理：先 LeaveResource，再按标志逆序弹栈，PopEffects 用 secondary 错误路径。`resslave.h:197–208` 显示 Enter 即使返回 false 也加访问计数，因此循环出口仍需 Leave。压栈失败的原子性与设备消费者留待证。
- [x] M002 `HRESULT CMilDrawingGroupDuce::GetChildrenBounds(__in_ecount(1) CContentBounder *pContentBounder, __out_ecount(1) CRectF<CoordinateSpace::LocalRendering> *pBounds)`（257–287；F051:74–75）：短暂退出访问保护、立求界限标记、借存并清空 transform/clip，用整个组作 bounder 输入以复用遍历。成功后重新 Enter 并还原标记；无论成功失败都还原指针。若 bounder 返回失败，`IFC` 跳过 Enter 和标记复位，再由 Draw 进入统一 Leave；这是可见的清理不对称，未确认实际可达性或运行后果。待按可注入 bounder 失败的合同对照 DBG 断言、访问余额及下一次 mask 求界限是否被跳过。

## 寿命、类型和分配（F051）

- [x] M007 `CMilDrawingGroupDuce(__in_ecount(1) CComposition* pComposition, __in_ecount(1) CMilSlaveHandleTable *pHTable)`（34–41）：构造 Drawing 和循环资源基类，显式清 `m_pContent`，其他未显式赋值的字段不得脱离分配路径推断。
- [x] M008 `virtual ~CMilDrawingGroupDuce()`（43–47）：先解除 `m_pContent` 通知，再解除生成字段的通知；不在这里另计基类析构或生成函数。
- [x] M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（51–54）：匹配 `TYPE_DRAWINGGROUP`，否则交 Drawing 基类。

F051:32 的 CLEAR 实例（共享 `MemUtils.h:230–235` 本体不重计；实际异常/数组/定位配置待证）：

- [x] M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充分配。
- [x] M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组分配。
- [x] M003 `inline void __cdecl operator delete(void* pv)`：归还同一计量堆。
- [x] M004 `inline void __cdecl operator delete[](void* pv)`：数组归还同一计量堆。
- [x] M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用者区间，返回原地址。
- [x] M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败路径，调用同堆释放。

## 归属、支持与待证

- 原 WpfGfx 内搜索 `CMilDrawingGroupDuce::`，除 F050 两本体外，F051:56–66 对应 Q51/F097 `marshal_generated.cpp:7459 ProcessUpdate、7615 RegisterNotifiers、7631 UnRegisterNotifiers、7648 GetResource`，本批不计。`_Data` 回连 Q20/F038；原生包分派和生成更新合同见 [M02/Q15 B63](../m02-composition/q15-dispatch-volume-3.md#q15-b63-replacement-contract)，不重审。Q25 的纯虚为声明，不与 F050 重复计数。
- S01/F050：14 PCH、16–17 计量绑定、注释；计量不是额外执行键。S02/F051：14–15 计量 extern、友元、生成数据成员及声明；读完无额外自由函数或类型。构建绑定、布局及循环资源寿命待证。
- 候选搜索限 `WpfGfxShape/Code` 中 `DrawingGroup`：`GeneratedDrawingResources.cs:202–217` 是数据更新入口；`GeneratedDrawingInstructions.cs:30–32,62–95` 为候选遍历，明确拒绝循环/过深和若干非默认选项、guideline；与原生循环短路和子项错误隔离不宜等同。待追到实际渲染消费者，分别验证子项顺序、失败隔离、效果/mask 边界和栈平衡；不判 Confirmed/NotImplemented。
- 局部对账：2 外置＋3 内联＋6 宏实例＝11 个独立定义，2 个支持片；四个生成本体未入账，所有正式门未勾，四格 NotRun，Stage3GlobalLocked。
