# M06 C-Mapper：子例程三入口记录边界

<a id="c-mapper-subroutine"></a>

三定义仅核记录接口的调用顺序、输入和返回，不能证明实际调用约定或记录执行。当前操作、span 索引以及所需位集有效是前置。`FreeRegs`、`MapOperator` 只作为被调接口，定义不重计；`Setup` 复用 [C-Locator 作用域与标记](c-locator-scope-review.md#c-locator-scope)。

- [x] F102:540–562 ↔ F103:96 `__checkReturn HRESULT CMapper::MapSubroutineCall()`：先调用清理记录入口，再普通分派当前项，再调清理记录入口；全成功后，取当前 span 的下一项之进入位集，交给定位器重设标记。
- [x] F102:564–580 ↔ F103:97 `__checkReturn HRESULT CMapper::MapSubroutineStart()`：清理记录成功后取当前 span 的进入位集交给定位器；不走普通分派，也不查询下一 span。
- [x] F102:582–596 ↔ F103:98 `__checkReturn HRESULT CMapper::MapSubroutineReturn()`：调用清理记录、普通分派、清理记录三个接口；无位集查询或显式定位器 `Setup`。

三定义各自在首个 `IFC` 失败处停止，返回该状态码；正文无显式先前状态回滚。**本批 +3，累计 24（F102 18，F103 6/6）。** 三入口定义差集为零，被调正文保持原未审；有效配置、ABI、生命周期、消费者及 C4 仍待证。
