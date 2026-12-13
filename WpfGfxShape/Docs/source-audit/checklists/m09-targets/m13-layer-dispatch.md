# M09／M13 — `CMetaRenderTarget` 层操作派发

<a id="m13-layer-dispatch-evidence"></a>

唯一串行、有限原生静态审查。[原组](checklist-001.md#m13-task) · [原队列](../../plans/m09-targets/queue-001.md#L31) · [物理键](../../inventory/m09-targets/files-001.md#L43-L44)。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；M13a=`core/meta/metart.cpp`，M13b=`core/meta/metart.h`。仅计 a1116、a1241、a1272 三个定义；b184–197 为配对声明。[生命周期四键](m13-meta-target-lifetime.md#m13-lifetime-evidence)和[启用槽及普通派发六键](m13-enabled-slots.md#m13-enabled-slots-evidence)共十键只回链，不重审、不重计。

### 逐键静态证据

- [x] `M13a:1116` `HRESULT CMetaRenderTarget::BeginLayer(MilRectF const &, MilAntiAliasMode::Enum, IShapeData const *, CMILMatrix const *, FLOAT, CBrushRealizer *)`（a1115–1227 ↔ b184–191）：首个启用槽命中后才建迭代器，传入局部边界指针及可选局部变换，裁剪、上下文、位图参数为空。仅当有几何掩码且启用目标偏移时，才复制调用者矩阵或用单位矩阵补缺，不原位改写调用者矩阵；按槽调整边界／变换后同步派发，其余层参数原样转交。准备、设置目标或子 `BeginLayer` 失败即停；仅在非失败的子调用之后记录最后成功索引。退出迭代作用域后，非空 alpha 刷在 Cleanup 恢复中间体，成功、失败、空表或全禁用都走此处。若失败且已有成功槽，从首个启用索引到最后成功索引（含）正序重读 `fEnable`，对仍启用槽调用普通 `EndLayer` 并忽略其 HRESULT；不包含失败或未开始的后续槽，不用全层丢弃代替，返回触发退场的 HRESULT。空表／全禁用不调用子目标，保留初始 `S_OK`。
- [x] `M13a:1241` `HRESULT CMetaRenderTarget::EndLayer()`（a1240–1259 ↔ b193–194）：按槽序访问当前所有启用目标，禁用跳过；每次都求值，不因之前 HRESULT 失败而停；`MIL_THR_SECONDARY` 保留首个失败，非失败子结果不改初始 `S_OK`。空表／全禁用为 `S_OK`，没有本地已开始槽集合或空指针检查。
- [x] `M13a:1272` `void CMetaRenderTarget::EndAndIgnoreAllLayers()`（a1271–1286 ↔ b196–197）：按槽序向每个非空 `pInternalRT` 派发，不看 `fEnable`；禁用但仍持有目标的槽也参加，空指针跳过。此调用无 HRESULT，不等同于只结束当前层，也不改聚合槽状态。

### 同合同局部资源／失败

- [M12 迭代合同](m12-meta-iterator.md#m12-iterator-evidence)仅作为既审支持：`SetupForNextInternalRT` 成功才发布 NoAddRef 借用；调整后的边界只在迭代器寿命内解引用。离开作用域先退场迭代器与调整成员，再恢复刷中间体，最后才尝试结束此前成功的层（a1183–1224）。这条路径没有聚合槽快照，不能推出槽变化、重入或线程安全保证，也不能把尝试退场写作无条件事务回滚。
- `core/resources/BrushRealizer.cpp:422–426` 的恢复入口转发 `PutBackBrushMetaIntermediate`；`shared/util/UtilLib/instrumentationapi.h:73–79` 明确每次先求值、再在聚合状态尚未失败时才记子失败。支持边不另计方法。

<a id="m13-ne03"></a>

- [ ] **M13-NE03（owner=M09／M13）**：三键 `source=SourceLocated`、`review=Reviewed`（有限原生静态）；`mapping=NeedsEvidence`、`finding=NeedsEvidence`（验收缺口，非确认缺陷）。尚无候选聚合层的生产绑定、有效配置及双架构兼容证据。另获授权后，沿原队列 C7／C0 生效入口核对三项合同：开始首败停及此前成功槽的退场顺序、普通结束遍历启用槽并保留首败、全部丢弃仅按非空目标派发。不以单目标候选或静态记录认定等价、缺实现或运行通过。四格 `NotRun`，`Stage3=GlobalLocked`；既有待证与正式门不动。
