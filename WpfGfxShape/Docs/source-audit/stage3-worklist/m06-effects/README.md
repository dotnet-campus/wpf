# M06 Effects

选题提示：`effect-output-bounds`（模糊或阴影输出的延伸范围）、`shader-sampling`（像素着色器在输入边缘的采样结果）。

[阶段二入口](../../checklists/m06-effects/index.md) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M06-0011 [核验] 软件着色器读取外部常量和程序常量时匹配原版像素
  原版按寄存器槽惰性读取外部常量，并按通道广播，程序内定义独立写入；候选每次执行先清寄存器，再复制外部常量并覆盖程序内定义。最终的分量、覆盖和缺省值待对照。[寄存器证据](../../checklists/m06-effects/p-reg-group-review.md#p-reg-group)
  入口：`Core/SoftwarePixelShaderProgram.cs` 的 `ExecuteFloat`。以四分量互异的常量、同槽程序定义和未提供的常量槽分别渲染；连续两次仅更新外部常量，逐通道像素须与原版一致，不得沿用上次值。

- [ ] M06-0010 [核验] 软件着色器接收空字节码或不同版本时匹配原版回退
  原版调用层对空字节码走直通，翻译入口按低 16 位的 2.0 条件过滤；候选 `Compile` 在解析入口替换空输入并自行判版本，调用方最终结果未对照。[创建与消费](../../checklists/m06-effects/p-shader-lifetime-review.md#p-shader-lifetime) · [翻译入口](../../checklists/m06-effects/p-trans-review.md#p-trans-review)
  入口：`Core/PixelShaderGeneration.cs` 的 `GetSoftwareProgram` 和 `Core/SoftwarePixelShaderProgram.cs` 的 `Compile`。分别用空输入、正常 PS 2.0 和原版拒绝版本对照；成功或回退、失败返回和通知次数须一致，空输入像素须直通。

- [ ] M06-0009 [核验] 软件着色器在纹理边缘按原版钳位并插值
  原版 `SampleTexture` 按宽高缩放，最近邻钳位后取单样本，双线性将相邻坐标分别钳位后混合四样本；候选边缘坐标、混合和通道顺序尚未对照。[采样证据](../../checklists/m06-effects/p-shader-helpers-review.md#p-shader-helpers) · [候选入口定位](../../plans/m06-effects/mapping.md#L14)
  入口：`Core/GeneratedSoftwareShaderSampler.cs` 经软件着色器渲染。用四角颜色互异的 2×2 和单列纹理，在四边内外、分数坐标及角点分别以最近邻和双线性取样；逐像素 ARGB 须与原版一致。

- [ ] M06-0008 [核验] 查询公开及内部效果列表 IID 时匹配接口身份与引用
  原版公开 IID 返回接口子对象、内部 IID 返回类指针；候选三个受支持 IID 均返回同一指针，内部调用者是否依赖原版指针身份或布局待核。[QI 证据](../../checklists/m06-effects/methods-e-list.md#e-list-life)
  入口：`Abi/MilEffectList.cs` 的 `QueryInterface` 槽。x86/x64 分别查询各 IID，返回码、接口间指针相等关系及内部调用读取结果须与原版一致；成功恰增一引用，未知 IID 返回 `E_NOINTERFACE` 并清空输出。

- [ ] M06-0007 [差异] 效果列表工厂分配失败时保留输出槽
  原版工厂返回 `E_OUTOFMEMORY` 而不写输出；候选先清空输出再分配，失败时调用方预置的值丢失。[工厂证据](../../checklists/m06-effects/methods-e-list.md#e-list-closeout)
  入口：`Abi/MilEffectList.cs` 的工厂（35–47 行）。预置非空哨兵并使分配失败，须返回 `E_OUTOFMEMORY` 且哨兵不变；成功须交付一个由调用者释放的引用。

- [ ] M06-0006 [差异] 替换有效资源槽时保持旧资源释放回调所见的槽值
  原版先释放旧值、再写新值并增引；候选先增引、换值后才释放旧值，回调所见槽值与顺序不同。[替换证据](../../checklists/m06-effects/methods-e-list.md#e-list-mutation)
  入口：`Abi/MilEffectList.cs` 的 `ReplaceResource` 槽。旧、新资源各有独立持有引用且不同；回调只读借用槽，须先记录旧值的 `Release` 且槽仍为旧值，再记录新值的 `AddRef` 且槽已为新值；最终槽为新值。

- [ ] M06-0005 [差异] 清表或最后释放时按原版顺序逐槽释放资源
  原版按平坦槽正序 `Release`，显式清表到最后才清总资源计数；候选先摘链清计数，条目内逆序释放。[清表证据](../../checklists/m06-effects/methods-e-list.md#e-list-mutation) · [析构证据](../../checklists/m06-effects/methods-e-list.md#e-list-life)
  入口：`Abi/MilEffectList.cs` 的 `Clear`、`Release` 槽。分别清表和归零释放，每个条目内至少两个可区分资源，重复指针也按槽计次；回调日志须为原版槽序，且显式清表时回调内总资源计数须与原版相同，返回后为零。

- [ ] M06-0004 [差异] 按平坦索引读取资源时先写输出再增引
  原版先写资源指针，再对该指针 `AddRef`；候选先增引再写，回调观察输出时仍见调用方预置值。[平坦资源证据](../../checklists/m06-effects/methods-e-list.md#e-list-flat)
  入口：`Abi/MilEffectList.cs` 的 `GetResource` 槽。用有效索引和预置哨兵的输出槽，资源 `AddRef` 回调须已见目标资源指针；返回成功且恰增引一次。

- [ ] M06-0003 [差异] 借用零字节效果参数时保留原版指针表现
  原版 `GetParamRef` 无零字节特判，返回内部字节缓冲加偏移；候选零字节条目固定返回空，且其他条目追加不会搬移既有条目的独立分配。[参数借用证据](../../checklists/m06-effects/methods-e-list.md#e-list-paramdata)
  入口：`Abi/MilEffectList.cs` 的 `GetParamRef` 槽。先添加非空参数确保已有缓冲，再加零字节条目；用有效索引连续借用两次，输出是否为空、两次指针是否相等均须与原版一致；不解引用零字节指针。

- [ ] M06-0002 [差异] 添加带资源效果时首次增引回调已能看见新增条目
  原版追加元数据、参数字节和资源槽后才 `AddRef`；候选对暂存资源增引后才链入，回调观察到旧计数。[添加事务证据](../../checklists/m06-effects/methods-e-list.md#e-list-addtxn)
  入口：`Abi/MilEffectList.cs` 的 `AddWithResources` 槽。用合法参数及会只读查询列表的资源，首次回调的条目和总资源计数均须已含本次追加；成功后每槽恰增引一次。

- [ ] M06-0001 [核验] 软件着色器的向量最值在相等及无序比较时匹配原版
  候选按分量比较，不成立时取右项；原生着色器走向量 `Min`/`Max`，两侧对 NaN 和有符号零的取值尚未对照。[向量数值证据，第 114 行](../../checklists/m06-effects/methods-j-f32x4.md#L114)
  入口：`Core/SoftwarePixelShaderProgram.cs` 的 `ExecuteFloat`。用普通有限值作对照，并交换 NaN 与有限值、正零与负零的左右次序；四个分量的有限值、NaN 所在位置和零值符号均须与原版一致，不能只比打包后的颜色。
