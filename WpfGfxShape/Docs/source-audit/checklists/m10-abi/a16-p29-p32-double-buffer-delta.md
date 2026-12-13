# A16-P29–P32 软件双缓冲位图直接合同

Owner `M10-S2-A16` · [问题账](module-issue-reconciliation-a16-d07.md#a16-issues) · [DEF 47–50](d05-p07-buffer-stream-version.md) · [创建／包引用](a16-p14-p15-com-object-delta.md) · [原生位图职责](../m05-raster/methods-q06.md) · [命令及完成事件](../../reviews/m03-resources/q24-double-buffered-bitmap.md)。只处置此生产—使用链的四个既有原键。`Common/Graphics/wgx_exports.cs:154–184` 对应 Create 的 `ref Guid`／可选调色板句柄／`out SafeMILHandle`，GetBackBuffer 的 WIC 安全句柄和 `out uint`，AddDirtyRect 的 `ref Int32Rect`，Protect 的显式 HRESULT；GetBackBuffer 和 AddDirtyRect 文本声明 `PreserveSig=false`。不把声明当有效绑定。

<a id="p29"></a>

**P29 `A16:425` 创建。** [原出口](a16-p29-double-create.md)不预清：`wincodec_private.h:111–140` 校验 GUID 前缀及末字节上界，失败在进对象前留下调用者原槽；`writeprotectedbitmap.cpp:209–237` 再拒 DontCare、计算 DWORD 步长/容量，索引格式必须有调色板，非索引禁止调色板。`doublebufferedbitmap.cpp:95–179,222–253` 原后缓冲封成 WIC 包装，调色板 QI 给转换器，前缓冲按 alpha 选 PBGRA32/BGR32，异格式才设转换；初始化成功才移交经 AddRef 的对象，原临时对象清理回引上账。候选 `DoubleBufferedBitmapExports.cs:33–71` 在对象和格式指针检查后预清，采用同类前缓冲选择；`SoftwareBitmap.cs:61–126` 查 WIC 前缀、0x1c 上界和 bpp，索引时克隆 palette，转换器另收原参数。发布后释放责任归实例，发布前回收暂存缓冲与转换器；声明支持范围不等于外部转换器实际接受全集。

<a id="p30"></a>

**P30 `A16:458` 取背缓冲。** [原出参证据](a16-p30-double-back.md)取 WIC 包装加一引用，大小取创建时保存的位图字节数，不是页分配大小。候选 `DoubleBufferedBitmapExports.cs:73–81,168–177` 返回同一后缓冲身份并加一独立引用；`SoftwareBitmap.cs:71–76,90–91,136–149` 保存 `(height−1) × DWORD 对齐 stride + 有效行字节`，不含保护尾页；末次引用才释放存储。`WriteableBitmap.cs:943–969,1267–1280` 需要时等上次复制再取，将句柄留在 `_pBackBuffer` 和 `WicSourceHandle`；置其中一个字段为 null 不是同步 Release。`BitmapSourceSafeMILHandle` 继承 `SafeMILHandle`，后者 `:61–65` 调 `MILUnknown.ReleaseInterface`。WIC 锁和外部持有者分别有寿命，不能用裸像素地址的缓存推“始终可访问”。

<a id="p31"></a>

**P31 `A16:477` 脏区及提交。** [原出口](a16-p31-double-dirty.md)逐分量有符号转无符号；本地 `DoubleBufferedBitmapExports.cs:86–118` 负数先报溢出、零面积不提交、64 位右下边界判断，再存 LTRB。两边满幅替换、已有区域包含即跳过，原 `doublebufferedbitmap.h:111` 与候选阈值均为 5，第六个需入表的区域合包围矩形。原 `doublebufferedbitmap.cpp:415–482` 与候选 `DoubleBufferedBitmapExports.cs:133–155` 都先弹条目、转 XYWH，再锁前缓冲并从后缓冲或转换器复制；复制失败可已消费该条且未处理剩余，不能假设整批回滚。原 `doublebufferedbitmapres.cpp:250–290` 和候选 `GeneratedDoubleBufferedBitmapResource.cs:69–82` 在已识别复制命令的清理边完成事件，成功才通知；完成事件不等于复制成功。`WriteableBitmap.cs:1267–1337` 重置事件、清缓存句柄、传重复句柄并关闭批次。

<a id="p32"></a>

**P32 `A16:510` 写保护。** [原出口](a16-p32-double-protect.md)不换内存；`writeprotectedbitmap.cpp:209–278,294–337` 给同一地址留只读尾页，显式保护对位图字节范围走 `IFCW32(VirtualProtect)`；DBG 写锁可解保护、失败尝试恢复，Unlock 有条件重新保护（`:104–175`），不外推非 DBG。候选 `SoftwareBitmap.cs:53–59,71–85,129–149,305–354,376–396` 同址同字节范围转只读，失败取 Win32 HRESULT；普通写锁可转回可写，失败清理及末次锁释放未在这些路径重设页保护。`WriteableBitmap.cs:572–637` 仅无锁且非检查冻结时检查保护 HRESULT、保存 WIC 句柄，再转换资源并 Dispose 双缓冲句柄；活的 WIC 引用与旧裸指针不是同一所有权。

**正式递延决定（四原簇各保留）。** P29：获授权后对照有效 x86/x64 绑定，记录索引/非索引调色板、未知 GUID、转换失败哨兵及构造引用；P30：记录对齐/尾行字节、WIC 释放先后和剩余引用；P31：记录空/越界及第六条覆盖、复制失败与事件/画面；P32：按有效 DBG 配置观察冻结、旧地址写入保护与后续锁、失败 HRESULT 和末次释放。当前不执行。四个原键的直接静态余差已处置，不重计签名、候选、问题；四格 `NotRun`，`Stage3=GlobalLocked`。
