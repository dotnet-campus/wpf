# M08 H29／B／C4：普通位图缓存的设备槽合同

<a id="h29-bitmap-cache-review"></a>

范围：[H29a／H29b](../../inventory/m08-device/files-001.md#L49-L50)。以下记录已确认的槽读取与挂接、普通 realization 的键、插入和淘汰。

## 已确认：设备索引与外层资源槽

- `CHwBitmapCache::RetrieveFromBitmapSource`（`HwBitmapCache.cpp` 51–113；h42–47）：先清两个输出；`IWGXBitmap` 查询成功即归还 QI 引用，输出是借用指针。若资源缓存接口查询失败（注释举 `CDummySource`），清两个输出并返回 `S_OK`。否则按设备 `GetCacheIndex` 读取资源槽，将槽返回引用转给调用者，释放临时缓存接口；索引或读取失败并不走上述成功归一化分支。
- `CHwBitmapCache::GetCache`（cpp515–613；h69–75）：先取设备索引。有位图时使用其 `IMILResourceCache`（借用；源码经 `pBitmap->Release()` 抵消 QI），否则借用备用缓存；两者均无返回 `E_NOTIMPL`。命中时仅断言设备匹配；空槽时新建并持一引用，尝试 `SetResource`。挂接失败且 `fSetResourceRequired` 为真时返回失败、释放本地引用，不提交输出；为假则转为 `S_OK` 并交付新缓存，即成功不保证已挂接。成功路径转移本地引用；失败路径没有统一清空调用者输出。

## 已确认：普通 realization 的键、插入与淘汰

- **键与读命中**（cpp697–711、996–1036、1078–1171、1196–1257、1273–1304）：外层设备槽内按位图源接口指针关联，换源时清内部列表；列表按 `fmtTexture` 分链，再按宽高、U/V texel 布局、全图／子矩形标志、mip 级别下限及子矩形相交／包含判定。等宽高的无边框全图项还可能只作复用候选，不等于命中。扫描遇到首个至少部分重叠的项即停；有效且满足全部要求才作直接命中并 `AddRef`，回填缓存尺寸布局但保留请求的 U/V `d3dta`。
- **插入是尽力而为**（cpp124–179、730–747、1009–1035、1264–1272、1363–1406）：未命中则创建，再以非空 `pbcs` 写回；现有匹配项更新参数并 `ReplaceInterface`，无匹配时尝试追加，读模式也可追加空占位；追加非空源另持一份引用。格式节点或数组分配失败不向调用者传递缓存写入失败；外层取缓存失败则改走直接创建，区别于 `ChooseBitmapColorSource` 自身返回失败。
- **淘汰不是生产 LRU**（cpp1282–1358、1369–1403）：读取所选项时，无效源释放并置空；部分重叠也释放原源并更新有旧源的首项为新参数占位。随后扫描其余部分重叠项，释放、末项回填并缩短数组，回检移来的项。仅在 `DBG` 且 `tagLimitBitmapSizeCache` 启用、数组满时按环形索引覆盖；普通无匹配分支尝试扩容，调试增长提示不构成生产上限。独立的最近使用槽仅按条件持有单项（cpp749–792），不是数组淘汰策略。
- **整表释放**（h170–175；cpp697–708、810–818、963–982、1062–1069）：`CleanCache` 析构并原位重建格式链，逐项释放缓存引用；换源时清此表，`ReleaseD3DResources` 还另外释放最近使用及设备位图槽。此结论不外推到设备位图的创建或更新。

## 局部计数边界

仅计上述证据直接覆盖的显式定义：H29a `{52, 124, 516, 666, 811, 963, 978, 997, 1062, 1079, 1186}`，H29b `{170}`（定义起始符号行）。配对声明、调试初始化、最近使用槽及设备位图调用边不另计。本包的键／插入／淘汰已核对；H29 整组方法盘点及正式验收未关闭。见[权威局部账](index.md#h29-bitmap-cache-local)。

<a id="h29-static-gap"></a>

## H29 本轮复核：仍有本地定义余项

以[原物理键](../../inventory/m08-device/files-001.md#L49-L50)和上述 12 键为准重新定位。`HwBitmapCache.cpp` 中至少有三束未被原键覆盖的本地定义，不能用设备位图组或调用边代替：

| 本地职责 | 实际待审定位点（H29a，定义名行） |
| --- | --- |
| 可复用源选择 | 192 `TryForDeviceBitmapOrLastUsedBitmapColorSource`、238 `TryForDeviceBitmapColorSource`、338 `TryForLastUsedBitmapColorSource`、486 `AddDeviceBitmapColorSourcesToReusableList` |
| 包装来源与引用交接 | 832 `CreateSharedColorSource`、874 `CreateBitBltColorSource`、924 `CreateColorSourceForTexture`；三体均先拒绝已有设备色源，工厂成功才在外层设备色源槽增持该对象，不是旧键中的普通 realization 插入。 |
| 存储/条件支持 | 622/651 缓存构析、1046 尺寸链构造；b155–160 的 `PERFMETER` 计量标签为独立条件体，不归入既审 `CleanCache`。 |

a1369–1403 的 DBG 限额/增长诊断仍属已审插入体，不另计。此复核只登记明确缺口，不冒充全量未审清单，不新增 Reviewed，H29 在该次复核时保留在静态差集，实际收口见下节。

<a id="h29-static-closure"></a>

## 可复用源、设备色源交接与整组对账

以下为补齐的 H29 原定义，`a/b` 分别为实现/头，按物理键＋限定签名去重；复用首包 12 键，不重计其内部语句。

| 定义名行 | 本地合同 |
| --- | --- |
| a192 `TryForDeviceBitmapOrLastUsedBitmapColorSource` | 清选中输出；先查设备位图槽，未命中才试最近使用槽；不清复用链或覆盖已经命中的对象。 |
| a238 `TryForDeviceBitmapColorSource` | 设备位图态先算最小实现范围、查有效区域，再查 wrap 与尺寸能力（双二次幂、条件 NPOT 双 Clamp、或无条件 NPOT）；命中才更新 wrap 并交引用。其他状态用 `CheckCached` 边界检查而非相同路径；只有选中对象才 `AddRef`，未命中不返回错误。 |
| a338 `TryForLastUsedBitmapColorSource` | 逐项核槽非空、唯一性、预滤波、mip 使用与否、画刷身份、目标格式及 wrap；设备位图态用 `CheckPossibleAndUpdateRequired`，否则 `CheckRequired`。通过才交最近使用槽引用；有设备色源才另尝试可复用链。 |
| a486 `AddDeviceBitmapColorSourcesToReusableList` | 仅非空且有效的设备色源交其入链接口；本层不遍历外部缓存、不自己拼接或额外取第二份引用。 |
| a622 `CHwBitmapCache`；a651 `~CHwBitmapCache` | 构造借位图与设备，以零资源大小登记，设备色源和最近槽初空；`DBG` 初存借用的位图源供一致性断言，其他配置初空。析构归还两个非空槽引用，格式链按成员析构，不释放借用设备。 |
| a832 `CreateSharedColorSource`；a874 `CreateBitBltColorSource`；a924 `CreateColorSourceForTexture` | 已占设备槽均 `E_UNEXPECTED`；否则分别转交共享句柄、依赖标志、现成纹理。工厂失败不提交成员，成功从工厂输出另持一份成员引用；BitBlt 的设备位图态要求是断言。各工厂自身实现不归 H29。 |
| a1046 `CacheEntryList::CacheEntryList()` | 仅 DBG 把轮换计数置零；定义本身不受外层条件包围，数组初态由成员构造，不写旧项。 |
| b95 `bool IsValid() const` | 直接返回 `CD3DResource::IsValid()`，满足缓存资源接口，不检查某个色源、位图或实现化是否有效。 |
| b156 `PERFMETERTAG GetPerfMeterTag() const` | 仅 `PERFMETER` 返回本缓存标签，不写状态；单列条件支持，不记入普通分子。 |

全文件边界 a1412/b340；a 共 **21** 个普通定义（既审 11，本批 10）；b 普通两体（95、170），条件一体（156）。计量和分配宏、b79 两个引用转发支持、配对声明与结构不另算。源内 DBG 的槽限额只在列表体内，构造或布局调试不产生重复键。普通静态 Reviewed **12→23**，两个原文件的定义/支持差集空；保留正式构建、设备失效绑定、映射和运行待证。
