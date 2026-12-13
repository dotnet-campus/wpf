# M10 C02／C03／C09：控制四出口接入、出参与对象寿命

[原问题账](module-issue-reconciliation-c01-c11.md#c01-c04-issues)：7 个整簇的限定静态余边（C02 1；C03 导入/接入、借用、节名 3；C09 创建、探查、对象寿命 3）；C03-P14／C09-P07 仅回链头部与 payload 边，字段布局归后继，不重复结转。原路径相对 WpfGfx，复用 [P18 四签名](c03-p18-import-export-marshalling.md)、[P19 纳入负证](c03-p19-source-reconciliation.md)、[P15 借用](c03-p15-data-pointer-borrow.md)及[异名负证](module-candidate-residual-contracts.md#milctrl-handoff)。

## 四出口：区分返回状态、出参与所有者

| 入口（`core/control/dll/exports.cpp:17–75`） | 已核直边 |
|---|---|
| CanAttach | 空名/空槽 → `E_INVALIDARG`，不写槽；参数通过后出口返回 `S_OK`，即使内部探查为 FALSE，也只是 BOOL 出参。`exports.cs:159–165` 先 `IFT` 后返回布尔；不能把内部失败当托管异常，也不能从 TRUE 推出另一次 Attach 成功。 |
| Attach | 包装先验外部槽、内部再验名称；`util/control.cpp:260–289` 的局部对象仅在初始化成功后移交。外部槽也只在成功路径写入，源码失败不置空该槽；不把这点外推为托管 `out SafeHandle` 的失败值。 |
| GetDataPtr | 空对象或空槽不写；成功写 `&(_pFile->_data)`（`control.cpp:309–313`），不是 `_dwVersion` 所在基址，也不返回新视图句柄。`exports.cs:142–143` 是持有者到裸 `_pFile` 的第二步，不新增引用协议。 |
| Release | 只删除对象；析构先解除视图再关闭映射句柄并清对象字段（`control.cpp:295–303`），不传播两个清理调用结果。托管 `ReleaseHandle` 调该出口后返回 true，仅是包装契约，不是系统清理结果。 |

## 生产、探查、附着与失败归属

- `core/uce/partitionmanager.cpp:196–258`：生产从默认关闭的 `EnableDebugControl` 设置出发，按当前 PID 创建 `wpfgfx_v0400-` 节。`control.cpp:103–165` 创建页文件映射，以整个包装的大小初始化，遇已存在节拒绝并关闭取得的句柄；映射成功后清零再写版本 3。传入默认安全属性并不证明实际 ACL。正常 `Shutdown:827–835` 先停工作线程、释放分区再删除生产对象。
- 上游失败边不等于 `CMediaControl::Create` 自身失败：若控制对象已写入全局，而其后 `m_cs.Init()` 或 `UpdateSchedulerSettings` 返回失败，`CPartitionManager::Create:141–154` 只删局部 partition manager；其析构 `:116–123` 只调 `ReleaseSchedulerResources`。`core/uce/global.cpp:110–165` 仅在已发布 manager 非空时调用 `Shutdown`；所核链未见该后续失败路径对控制对象的对应删除。保留为静态清理缺口，不断言运行已泄漏或不存在外部清理。
- 托管 Attach 拼 `wpfgfx_v0400-`；CanAttach 拼 `MilCore-`（都用 InvariantCulture）。两个前缀的树内反查复用原账：未定位 `MilCore-` 的生产/重写。`control.cpp:174–216,424–480` 两条都请求全访问并映射读/写，核版本；未见显式长度比较。探查使用通用 `OpenFileMapping`、临时视图/句柄、只返回布尔；附着用显式 W API，将视图和句柄留下供成功对象借用，错误由 `Attach` 销毁局部对象；探查不产生借用，宏展开及实际访问待证。
- `exports.cs:76–117,131–144,596–607`：先 Attach 到句柄字段，后 GetDataPtr；负 HRESULT 由 IFT 抛出，无局部 catch/finally 或显式 Dispose 处理第二步失败。SafeHandle 的拥有/释放声明与裸指针属性访问分开：后续源内未定位按次 `DangerousAddRef`/`KeepAlive`，不能把 P/Invoke 句柄参数等同跨调用保活，也不据此认定 GC 时序。`exports.cs:21–24` 是抑制属性，不是封送、checked 或寿命开关；源码纳入仍按 P19 的范围负证，checked 有效值不推定。

**差集与递延：** 7 个既有簇的限定直接静态余边均已查证或列明负证边界；不把未定位的节名生产和程序集纳入写成已确认不存在。候选四原名仍 `Unmapped / NeedsEvidence`，无命名、物理或方法增量。正式产物留有效 sidecar／托管纳入、选支、PE、封送、大小与布局；运行另核探查/附着、失败出参、失败清理和跨调用借用/释放。保持原簇、正式门不勾、四格 `NotRun`；调度只见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。