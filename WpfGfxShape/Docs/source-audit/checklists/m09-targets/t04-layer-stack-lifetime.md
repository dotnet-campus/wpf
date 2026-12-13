# M09／T04：CRenderTargetLayerStack 正常状态与寿命（有限静态）

[组内签名](checklist-001.md#t04-stack-reviewed) · [权威账](index.md#t04-local) · [原队列](../../plans/m09-targets/queue-001.md#L15) · [物理键](../../inventory/m09-targets/files-001.md#L20-L21)

<a id="t04-stack-evidence"></a>
## 整类边界与定义

`a`=`T04a/RTLayer.h`，`b`=`T04b/RTLayer.inl`。核 a96–132、b1–117：公开析构、Push、GetCount、Top、Pop 五个显式定义；a102–106、113–115 的配对声明及 a129 的 `.inl` 包含均不另计。五个定义本身无局部条件编译；容器内断言与分支不作为栈自身的发布校验。隐式成员不计；[层构析两键](t04-layer-lifetime.md#t04-layer-evidence)只回链。

- `T04a:108` `UINT GetCount() const`（a108–111）：直接返回容器当前元素数，无状态修改。a119–124 选择 `DynArrayIANoCtor<CRenderTargetLayer<TBounds, TTargetSpecificData>, 16, false>`；`common/shared/dynarray.h:607–626` 与 `dynarrayimpl.cpp:63–94` 给出初始 16 槽、计数 0，不预构造层，不要求清零底层字节。16 是内嵌容量，不是栈深上限。
- `T04b:59` `HRESULT Push(__deref_ecount(1) CRenderTargetLayer<TBounds, TTargetSpecificData> * &pRTLayer)`（b57–72）：`AddMultiple(1, &pRTLayer)` 先扩容（如需）、写出槽地址、加计数，成功后才 placement-new；容器扩容失败在写出地址和增计数前走错误出口，栈转回该 HRESULT，不构造新层。此结论不扩展为对模板成员构造异常的回滚保证。
- `T04b:86` `__outro_ecount(1) CRenderTargetLayer<TBounds, TTargetSpecificData> const &Top() const`（b84–90）：转调 `Last()`，返回当前顶层的只读借用，不复制、不移交所有权。正常前置为非空；`dynarray.h:96–104` 有断言，不是空栈可恢复返回合同。
- `T04b:103` `void Pop()`（b101–113）：正常前置同为非空；先析构当前顶层，再用 `AdjustCount(static_cast<UINT>(-1))` 将无符号计数减一（`dynarray.h:263–275`）。不收缩存储；该层借用随析构失效，不因槽仍存在而延寿。
- `T04b:34` `~CRenderTargetLayerStack()`（b33–45）：以当前计数为局部游标，从顶到底各析构一次残留层；空栈跳过，已退层不再处理。循环不写容器计数；随后容器基类析构只释放非内嵌缓冲（`dynarrayimpl.cpp:111–120`），不二次析构层。

## 存储、借用与调用边界

`dynarray.h:186–195` 转发元素大小；`dynarrayimpl.cpp:222–320,399–421` 显示容量够则不移动，首次扩容分配后按字节搬运，后续走重分配，成功才提交新基址和容量。扩容不逐层调用复制／移动构析。Push 的可写指针和 Top 的只读引用均借用槽；后续成功扩容可能使旧地址失效，不能跨可能扩容的操作保留；退层或整栈销毁结束对应借用。仅记源码所用存储行为，不据此证明任意模板参数均可按字节搬运。

T02 只作既有接缝回链（`BaseSurfRT.cpp:68,190,219,264,290–292`；[既有组账](index.md#t02-local)）：入层、取顶、退层及按计数清理；不重审定义，不追实际生产绑定。容器实现与层的两个旧键均不计为本批新增方法。

<a id="t04-ne02"></a>
## 映射反证与待证（owner=M09/T04）

C2 候选 `Abi/BitmapRenderTargetExports.Layers.cs:7–11,51–66` 用独立分配的前驱链节点，先初始化再发布栈顶；`Internal.cs:157–172` 中 End 先摘链再释放，空节点链返回错误，Abort 清空链；`BitmapRenderTargetExports.cs:151–160` 末次 Release 清理链后再释放位图及实例。顺序对应不等于合同等价：候选不使用内嵌槽／连续缓冲，不提供本类的计数和顶层借用合同，节点也不持有原层模板数据。只核上述文本，不推出生产可达或 C3 对应，`mapping=NeedsEvidence`。

- [ ] `T04-NE02`：后续按 C2/C3 的实际所有权与调用边核对嵌套、正常退层与残留销毁、扩容时借用失效、分配失败的状态与返回及 x86/x64 边界；具体模板参数的搬运、布局与析构仍待证。保留 [T04-NE01](t04-layer-lifetime.md#t04-ne01)，不重启 T02。未判等价、Confirmed 或 NotImplemented，未运行。
