# M09／M06：CAdjustAliasedClip 整类（有限静态）

[组内签名](checklist-001.md#m06-aliased-clip-reviewed) · [权威账](index.md#m06-local) · [原队列 G／C5](../../plans/m09-targets/queue-001.md#L24) · [物理键](../../inventory/m09-targets/files-001.md#L34)

<a id="m06-aliased-clip-evidence"></a>
## 整类边界与逐定义证据

原 owner=M09／M06；核 `core/meta/metaadjustaliasedclip.h:1–209`，只有 `CAdjustAliasedClip` 一个类、七个本地显式定义，无自由函数、额外嵌套类型或本地显式模板实例。未见既有独立 methodId，沿用物理键 M06＋定义起行。36–49、60–61 的同文件声明不另计；`MIL_FORCEINLINE` 在前五项的配对声明上。`DBG` 另控制保存字段、构造初始化项和末两项定义；构造本身仍只计一键。隐式成员、继承成员及 PCH 包含不另计。

- `M06:77` `CAdjustAliasedClip::CAdjustAliasedClip(__inout_ecount_opt(1) CAliasedClip *pAliasedClip)`（77–85）：保存可空借用指针，不取得所有权、不修改输入；原值快照初始化为 null clip，诊断快照只在 `DBG` 初始化。
- `M06:96` `CAdjustAliasedClip::~CAdjustAliasedClip()`（96–99）：调用基类 `EndPrimitiveAdjust()`，它按恢复标志决定是否恢复；不释放借用对象。
- `M06:110` `HRESULT CAdjustAliasedClip::BeginPrimitiveAdjustInternal(__out_ecount(1) bool *pfRequiresAdjustment)`（110–131）：仅非空指针且既非 null clip 又非空矩形时复制原值并写 `true`；三种跳过路径写 `false`，均不改输入对象；本体返回 `S_OK`，出参须有效。
- `M06:143` `HRESULT CAdjustAliasedClip::BeginDeviceAdjustInternal(__in_ecount(idx+1) MetaData *prgMetaData, UINT idx)`（143–160）：每次从原快照复制浮点矩形，按当前目标偏移的负值平移（取负后转换为 `FLOAT`），再以该矩形构造裁剪并写回借用对象；切换目标不叠加上次偏移。不在此与目标边界求交，不在本体检查索引或提供失败支路；成功路径为 `S_OK`，两个断言不当作发布校验。
- `M06:171` `void CAdjustAliasedClip::EndPrimitiveAdjustInternal()`（171–174）：把原快照写回，不反向计算偏移，不重新分类矩形。仅在已保存且借用对象仍有效的合同下使用。
- `M06:186` `void CAdjustAliasedClip::DbgSaveState()`（186–189，`#if DBG`）：把当前对象复制到诊断快照；不改原快照或调用方对象。
- `M06:201` `void CAdjustAliasedClip::DbgCheckState() const`（201–204，`#if DBG`）：以 `sizeof` 快照做字节比较并断言相等，诊断借用对象是否被内部目标改写；不是矩形语义比较或发布错误返回。

## 同语境直接支持边（仅回链，保留各原归属）

- M09／M09 `metaadjustobject.h:106–128,140–160,171–222`：只有 primitive 返回要求调整才设恢复标志；设备调整前检查诊断态，成功后更新诊断快照。结束时有标志才检查、恢复并清标志；诊断转发仅在 `DBG` 生效。这是本次恢复合同的依据，不作基类整审或方法结转。
- M09／M12 `metaiterator.cpp:54–58,78–90,150–160,242–248`：不使用目标偏移就给调整器传空指针；否则优先借用上下文裁剪，无上下文才用显式裁剪。primitive 不要求调整则清掉分派指针，只有保留指针才按目标索引调用。M09／M14b `precomp.hpp:50–57` 只证实源码包含顺序；不推导有效 PCH 产物。
- [M11／F003](../../inventory/m11-foundation/files-001.md#L16) `core/common/AliasedClip.h:21–48`：null 标志与非 null 的矩形空态有别，提取非 null 矩形时为值复制，构造也复制局部矩形而非借用其地址。此处只回链表示合同，不增加 M09 或 M11 的方法账。

<a id="m06-ne01"></a>
## C5 候选及待证（owner=M09／M06）

有界核对候选工程 `Abi/BitmapRenderTargetExports.Drawing.cs:63–77,94–96` 和 `Core/SoftwareImageRenderSession.cs:92–105`：前者读取裁剪并与当前层／目标求交，后者在单次绘制上下文的值副本中设置有效矩形。两处是裁剪消费邻边，均不能证明逐目标从同一浮点原快照平移或迭代退出时恢复。未追生产绑定，不据此判仓内缺实现。

- [ ] `M06-NE01`（`mapping=NeedsEvidence`）：恢复取证时先确认 C5 实际分派及 M09/B、M04、M05 的相关前置，再核对无偏移、空指针／null clip／空矩形、不等偏移的连续子目标、浮点矩形精度及退化边界、跳过调整和提前退出时原状态是否保留／恢复，以及 x86/x64 有效布局与 `DBG`／非 `DBG` 配置。未判 `Equivalent`、`Confirmed` 或 `NotImplemented`；四格 `NotRun`，`Stage3=GlobalLocked`。
