# A06-P16 灯集合登记与计数

Owner `M10-S2-A06` · [领取](a06-p15-material.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p16-next)。

<a id="evidence"></a>

实读 A06a:144–263、943–984 与 A06b:121–137。签名以原账为准；以下各键只结转一次。

| 键 | 正常、边界和失败 |
|---|---|
| `A06a:145` AddAmbientLight | 断言输入；累计 RGB，不写 alpha、不登记指针，无状态返回。 |
| `A06a:164` AddDirectionalLight | 逆方向有限才向方向灯数组追加指针；不有限返回 S_OK 而不追加；IFC 传出追加失败。 |
| `A06a:187` AddPointLight | 本地 added 初始 false；委托内部函数，仅实际追加才增加点灯计数，失败直接退出。 |
| `A06a:220` AddSpotLight | 先筛逆方向，随后与点灯共用数组；只有 DBG 维护额外 spot 计数；跳过输入仍可 S_OK，追加失败仍传播。 |
| `A06a:254` SubtractAmbientLight | 断言输入；逐 RGB 减，不减 alpha、不删除条目、不钳制结果。 |
| `A06a:943` AddPointOrSpotLightInternal | 衰减须全有限且非负、至少一项正；range 严格大于零（允许正无穷），位置须有限。拒绝时 added=false、S_OK；追加成功才写 true；失败跳过写回，不能假定此私有入口失败时主动清零。 |
| `A06b:121` GetNumDirectionalLights | 取方向灯数组计数。 |
| `A06b:126` GetNumPointLights | 读独立点灯计数。 |
| `A06b:131` GetNumSpotLights | 取共享数组总数减点灯计数；DBG 断言与额外 spot 计数一致，不是 release 校验。 |

源边：实读 `resources/prerenderwalker.h:44–62`，四个 AddLight 包装均为 void，不转发登记 HRESULT；定位到 `hw/HwLightingColorSource.h:163` 的 spot 计数消费。非环境灯追加的是指针，不见保活或锁，不能由此认定整个集合寿命/并发合同；留给寿命证据。候选生产根搜索表中九个方法名无命中；[K4](../../plans/m10-abi/mapping.md#L15) 只作邻域线索，不判缺实现。

<a id="a06-ne04"></a>

`A06-NE04`：候选灯拒收/失败传播、存储寿命和点/聚光计数布局待证。由候选 3D 光源属性追到集合及 shader 计数消费者；核零/无穷 range、无效方向、追加失败、混合灯顺序、DBG/非 DBG，区分成功拒收与成功登记。+0 定位／+9 有限静态 Reviewed；原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不动。

<a id="next-scope"></a>

唯一后继 A06-P17：对象/灯集合寿命与复制，限 `A06a:29/1010`、`A06b:30/31`；只回链 P16 登记，不重审。
