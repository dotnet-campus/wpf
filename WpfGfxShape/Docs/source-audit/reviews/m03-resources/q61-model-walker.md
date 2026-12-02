# M03/D/Q61 · ModelWalker 与 ModelIterator

[物理 F116/F117](../../inventory/m03-resources/files-002.md#L53) · [组任务](../../checklists/m03-resources/checklist-003.md#q61-expansion)。核 `modelwalker.cpp:16–339`、`.h:18–115`。只计显式本体；指针为借用，遍历中子表稳定性待证。

## CModelWalker

- [x] F116:M001 `CModelWalker()`（33–39）：空游标、无父，置未初始化深度。
- [x] F116:M002 `VOID BeginWalk(__in_ecount(1) CMilModel3DDuce* pRoot)`（47–59）：断言此前清理、栈空，装根及根序号，不 AddRef。
- [x] F116:M003 `VOID EndWalk()`（69–78）：复位深度、游标、父及序号，清栈并 Optimize，不恢复访问标记或调用 sink。
- [x] F116:M004 `HRESULT GotoFirstChild(__deref_out_ecount_opt(1) CMilModel3DDuce** ppFirstChild)`（87–122）：先清输出，仅组类型且有子时取第一项，检查空及压父帧后才提交游标；无子 S_FALSE，失败透传。
- [x] F116:M005 `HRESULT GotoSibling(__deref_out_ecount_opt(1) CMilModel3DDuce** ppSibling)`（134–163）：先清输出；有父且下一索引有效才定位，不跳过坏子项。空槽错误时当前节点已被置空但索引未推进。
- [x] F116:M006 `HRESULT GotoParent(__deref_out_ecount_opt(1) CMilModel3DGroupDuce** ppParent)`（171–202）：根无父 S_FALSE/空；否则弹父帧并恢复祖父和序号；弹栈失败报 E_FAIL，不承诺写输出。
- [x] F117:M007 `~CModelWalker()`（33）：空本体，成员析构不重计。
- [x] F117:M008 `__out_ecount_opt(1) CMilModel3DDuce* CurrentNode()`（42–46）：断言已初始化，借出当前节点。

F117:30 的 ALLOC 实例使用 `Mt(CModelIterator)` 而非 walker 计量；宏本体及完整限定沿 Q43，不重计：

- [x] F117:M001 `void* operator new(size_t cb)`：计量堆分配，不清零。
- [x] F117:M002 `void* operator new[](size_t cb)`：同堆数组分配。
- [x] F117:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F117:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F117:M005 `void* operator new(size_t cb, void* pv)`：原样返地址。
- [x] F117:M006 `void operator delete(void* pv, void*)`：匹配定位失败释放。

## CModelIterator

- [x] F116:M007 `HRESULT Walk(__in_ecount(1) CMilModel3DDuce *pRoot, __in_ecount(1) IModelIteratorSink* pSink)`（217–337）：先前序；仅输出 true 才下降。环边不发前后序，但仍 Leave 配对；常规子树后序、Leave 后找兄弟或回父。S_FALSE 归成功。失败沿父链尽力撤访问标记，不补发 PostSubgraph，最后 EndWalk；不支持断点续走。[Q60](q60-model-render-walker.md) 的组变换压弹不能依赖失败补发，外部 WorldTransform3D 恢复与祖先状态待证。
- [x] F117:M015 `CModelIterator()`（105）：空本体，walker 成员构造不重计。

F117:103 的独立 ALLOC 实例：

- [x] F117:M009 `void* operator new(size_t cb)`：计量堆分配，不清零。
- [x] F117:M010 `void* operator new[](size_t cb)`：同堆数组分配。
- [x] F117:M011 `void operator delete(void* pv)`：同堆释放。
- [x] F117:M012 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F117:M013 `void* operator new(size_t cb, void* pv)`：原样返地址。
- [x] F117:M014 `void operator delete(void* pv, void*)`：匹配定位失败释放。

S01/F116：PCH、计量和 NULL_HANDLE；S02/F117：访问接口的两项纯虚与纯数据 CFrame 不计执行类型，栈模板本体不重计。无 Q51 生成回挂；Q59 生成子表仅作为输入合同（拒绝空项），不重计。候选沿 Q59 的模型组依赖入口，尚无同一回调/失败展开证据。两类分别 14、8 个本地定义，共 22 定义、2 支持片；显式本体已对账。正式门未勾，四格 NotRun，Stage3GlobalLocked。
