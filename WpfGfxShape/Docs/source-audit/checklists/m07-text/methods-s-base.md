# M07 / S-base · `CBaseGlyphRun` 签名与静态证据账

<a id="cbaseglyphrun"></a>

[模块现行账](index.md#next-base-glyph-class) · [组任务](checklist-001.md#s-base-task) · [物理 F003](../../inventory/m07-text/files-001.md#L17) · [原队列](../../plans/m07-text/queue-001.md#L15)。本页兼方法清单与 review；每框仅表示原本体静态 Reviewed，不表示候选等价或运行通过。

## 原定义与逐签名证据

F003=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/baseglyphrun.h`，实读 1–104。限定类型统一为 `CBaseGlyphRun`；下列均为类内显式定义，无显式预处理分支。读写标记只作用于实例，不返回错误码、不加锁。标记的 SW/HW 语义来自注释和下列消费切片，不是条件编译。

- [x] F003:M001 `CBaseGlyphRun::CBaseGlyphRun()`（31–34）：空本体，无初始化列表、不分配或接管资源；初始零状态来自已见派生分配路径（B1），不是本构造函数保证。
- [x] F003:M002 `bool CBaseGlyphRun::IsAlphaValid() const`（37）：只读 `mIsAlphaValid`；SW 验证用它判定是否重取 alpha，不能据此确认缓冲区仍可借用（B1/B2）。
- [x] F003:M003 `bool CBaseGlyphRun::IsGeomValid() const`（38）：只读 `mIsGeomValid`；HW 用它判定是否准备分块几何，不表示每块已具备 alpha（B2）。
- [x] F003:M004 `bool CBaseGlyphRun::IsEmpty() const`（39）：只读 `mIsEmpty`；已见生产者在滤波矩形为空时置位，SW 据此判不可见；不是按字形数或矩形即时重算（B2/B3）。
- [x] F003:M005 `bool CBaseGlyphRun::IsPersistent() const`（40）：只读 `mIsPersistent`；已见 HW 缓存槽复用时置位，不延长寿命（B1/B2）。
- [x] F003:M006 `bool CBaseGlyphRun::IsBig() const`（41）：只读 `mIsBig`；HW 正常生成几何时取决于分块数是否大于一，不按尺寸即时判断（B2）。
- [x] F003:M007 `RECT const& CBaseGlyphRun::GetFilteredRect() const`（43）：借用实例内滤波空间矩形，不复制、转换或延长寿命；后续写入可改变同一引用所见值（B1/B3）。
- [x] F003:M008 `int CBaseGlyphRun::GetPitch() const`（44）：直接取 `right - left`；相等边返回零，无取绝对值、规范化或额外行对齐，不是通用字节 stride 合同（B3）。
- [x] F003:M009 `int CBaseGlyphRun::GetHeight() const`（45）：直接取 `bottom - top`；相等边返回零，无取绝对值、规范化或坐标转换（B3）。
- [x] F003:M010 `void CBaseGlyphRun::SetAlphaValid(bool yes = true)`（50）：委派 M015；缺省置位，`false` 清位；不生成或释放 alpha（B2）。
- [x] F003:M011 `void CBaseGlyphRun::SetGeomValid(bool yes = true)`（51）：委派 M015；缺省置位，`false` 清位；不生成或移除几何（B2）。
- [x] F003:M012 `void CBaseGlyphRun::SetEmpty(bool yes = true)`（52）：委派 M015；缺省置位，`false` 清位；不检查也不修改矩形（B2/B3）。
- [x] F003:M013 `void CBaseGlyphRun::SetPersistent(bool yes = true)`（53）：委派 M015；缺省置位，`false` 清位；不接管设备槽或纹理资源（B1/B2）。
- [x] F003:M014 `void CBaseGlyphRun::SetBig(bool yes = true)`（54）：委派 M015；缺省置位，`false` 清位；不统计分块（B2）。
- [x] F003:M015 `void CBaseGlyphRun::SetFlag(bool yes, UINT mask)`（61）：按 `yes` 对掩码位做 OR 或 AND-NOT，保留未选位；零掩码不变。五个包装器使用 F003:65–71 的互异单比特掩码（B2）。
- [x] F003:M016 `void CBaseGlyphRun::SetFlags(UINT value, UINT mask)`（62）：仅将掩码内的位替换为 `value` 对应位，掩码外原样；零掩码不变。在 `WpfGfx` 下用 `CBaseGlyphRun::|\bSetFlags\s*\(` 搜索只命中本定义，不推断全配置无调用（B2）。

## 共享合同、兼容边界与待证

- **B1／初始化与借用（NeedsEvidence，owner M07 S-base）。** 已先核 [S-storage L1/L2](methods-s-storage.md#共享合同待证与去重) 与 [M03 Q41 realization](../../reviews/m03-resources/q41-glyph-run-realization.md#f078--生命周期设备槽及-alpha)：前者负责源字形/字体，后者管理 SW/D3D 槽和 alpha；基类不是两者的所有者。原侧实读 `core/sw/swglyphrun.h:21–43`、`core/hw/d3dglyphrun.h:96–117` 与 `shared/util/UtilLib/MemUtils.h:229–235`：两个派生类使用同堆清零分配；`core/sw/swlib/swglyphpainter.cpp:69–89`、`core/hw/d3dglyphpainter.cpp:280–294` 先借已有槽，仅空槽时 `new` 后交 realization。Q41 记录 realization 销毁槽对象，alpha 失效不等同销毁槽；矩形引用最迟随槽对象寿命结束。只确认这些静态路径；实际配置、所有创建方式及跨失效借用次序待证，后续按 M03/M05/M08 与 A 域核实，不能据此推定其余路径或候选寿命等价。
- **B2／状态消费（NeedsEvidence，owner M07 S-base）。** `core/sw/swlib/swglyphrun.cpp:34–68` 可见 SW 丢弃时清 Empty/AlphaValid，重取后置 AlphaValid；`core/hw/d3dglyphrun.cpp:152–168,225–239` 可见 HW 在分块成功后置 GeomValid、按 `n > 1` 更新 Big，失败清分块链；复用时置 Persistent 的写边见 B1。均为调用边，不重审消费者。候选限定在[映射计划 C1](../../plans/m07-text/mapping.md#L11)：实读 `Core/GeneratedGlyphRunResource.cs:21–38,64–94`（复制及字体面槽/租约）和 `Core/Direct3D9GlyphModel.cs:13–62`（绘制数据）。未确认 M001–M003、M005–M006、M010–M016 的逐签名对应或共同状态机；不判缺实现。后续按 T-painter/M05/M08 核复用、清除与设备失效的生产/消费顺序，再对照候选是否具有相同状态转换。
- **B3／空值和边界表示（NeedsEvidence，owner M07 S-base）。** `core/glyph/baseglyphpainter.cpp:243–255` 从 realization 取 alpha 时写回矩形，遇空置 Empty，不在此分支自动清除旧位；SW 随后读标记及矩形（B1），HW 几何从 `core/hw/d3dglyphrun.cpp:192–197` 借用矩形。候选 `Direct3D9GlyphModel.cs:13–22,37–45,62` 用 `MilRectF Bounds` 值；`IsEmpty` 按索引数/边界即时计算。候选空判断与原置位顺序、浮点数据与原滤波矩形/整数差值不能互代（M004/M007–M009）。后续在原/候选实际调用边核同一字形的空值状态、空间、单位及更新时机，再判结果是否相同；实际布局/ABI 不由头文件推定。
- **支持与去重。** F003:23–26 的比例宏与前置声明，48–49、101 的友元（同一 painter 重复声明），56、59、65–91、97–99 的字段/位常量/说明均不计方法。基类未显式声明析构、复制/移动或赋值；隐式成员不作源码定义键。F003 无独立 `.cpp` 配对证据，派生实现、realization 与聚合包含不重计。`core/glyph` 对比例宏与三个动画字段的文本搜索只见本头定义；[F003 组对账](s-base-group-reconciliation.md#s-base-reconciliation)已补充原/候选范围；实际绑定/使用仍待证，不计分支或推断无用。未分析漏洞或利用。
