# M10 I14b · 本地软件位图目标槽 7／8／10 回配

归口 `M10-S2-I14`，沿 [P03 声明槽](i14-p03-interface-consumption.md#i14-p03-slots)（`wgx_render.h:302–323`）往返。编号是源码槽序，不是有效 vtable 的收据。范围是本地软件位图目标；A16-P19/P20 既证槽 9／4、硬件及 HWND 不重审。

**生产边。** 原 `core/sw/swlib/swsurfrt.cpp:1869–1900,1925–1930` 创建软件目标、设置内部位图、以 `IID_IMILRenderTargetBitmap` 交出目标视图并归还局部引用。候选 `Abi/BitmapRenderTargetExports.cs:46–59,105–124,348–388` 的新位图与已有位图路径均安装同一 `Tables.Target` 并转交所持位图。候选槽 8 与 9 同址于 7，不因此合并声明槽或推断三个接口合同相同。

| 原声明键 → 本地定义 | 候选表项 → 本地体 | 直接消费或有界负证 |
|---|---|---|
| **7 `GetBitmapSource(IWGXBitmapSource**)`** → `swsurfrt.cpp:2169–2189`：可按控制标志染色，交出内部位图源并 `AddRef`。 | `BitmapRenderTargetExports.cs:56,179–189`：`GetMilBitmap` 检查输出、先清零，对所持位图查 MIL 位图 IID，只有 `NoInterface` 才转接。不能据此认定源视图身份、着色副作用或失败合同等价。 | 原 `core/uce/VisualCache.cpp:779–797` 明确以 `IMILRenderTargetBitmap` 调用、移交位图源并释放目标；该点不是软件实例运行证明。候选已查入口、别名及显式大写 `Vtable` 索引范围未定位直接槽 7 消费；其他对象上的同号槽不计。 |
| **8 `GetCacheableBitmapSource(IWGXBitmapSource**)`** → `swsurfrt.cpp:2201–2211`：转发槽 7，不另做可缓存转换。 | `BitmapRenderTargetExports.cs:57,179–189`：复用槽 7 的入口，未见该入口内的独立缓存操作。 | 原 `core/resources/ViewportAlignedIntermediateRealizer.cpp:262–292` 在新建中间目标且启用缓存时取源并交 `StoreIntermediate`，软件创建者分支使用软件缓存索引。候选在同一有界核查中未定位直接槽 8 消费；位图锁槽 8 不属目标表。 |
| **10 `GetNumQueuedPresents(UINT*)`** → `swsurfrt.cpp:2246–2253,1619–1626`：转发软件基类，写零并返回 `S_OK`。 | `BitmapRenderTargetExports.cs:58,324–329`：`Queued` 对有效出参写零并返回成功，空出参返回 `InvalidArgument`；原软件基类直接写出参。 | 候选 `BitmapRenderTargetExports.Internal.cs:64,188–190` 的独立内部视图经 `Owner->Vtable[10]` 明确调用该槽。原在 `WpfGfx/core` 已查同名调用中未定位以 `IMILRenderTargetBitmap` 直接调此槽的点；`meta/metart.cpp:1572–1586` 使用 `pInternalRT`，HWND/呈现管理调用也不作本槽直接命中。 |

**反向与净减。** 对本片候选表项反查，`GetMilBitmap` 的槽 7 与别名槽 8 分别回原键，`Queued` 及内部转发回原槽 10；别名槽 9 只回既证边界。原→候选与候选→原的三键静态表项差集各为 0，无重复归属；直接消费与未定位分列。净减 3 条限定静态回配余边，新增原方法、候选命名出口、正式问题销项及正式验收勾选均为 0。

**保留待证。** I14-NE04 收同基线 x86/x64 的有效类型、IID、槽及调用约定和绑定证据；I14-NE05 保留实际 QI/视图身份、持有与失败、着色/缓存及调用行为。不把有界负证判为缺实现，不宣布等价。I03 生效生成、Copy 与消费仍由 [I03](module-support-effective-input-gate.md) 归口，不重搜。四格 `NotRun`，`Stage3=GlobalLocked`。
