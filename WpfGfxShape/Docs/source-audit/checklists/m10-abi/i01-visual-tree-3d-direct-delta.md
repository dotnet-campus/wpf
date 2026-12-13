# M10 I01-P20–P25：视觉树与 3D 命令直接消费

[原问题账](module-issue-reconciliation-i01-i05.md#i01-issues)2 簇。复用 P20–P25 的发送字段及既有候选筛查、[记录器合同](i01-p06-p11-channel-direct-delta.md)的立即复制边，不重计定义，窗口/策略单列。

- **二维路由与树。** `core/uce/generated_process_message.inl:700–1210` 有 offset/transform/effect/cache/clip/alpha/options/content/mask、树变更、guideline、scroll clip 等入口，按目标类型取资源再委派。`core/resources/node.cpp:685–718` alpha 原值赋槽、选项拆字段后置脏；`:590–621` scroll 矩形转 float，有禁用释放和启用时的有限/有序筛选，不能将 `Rect.Empty` 与禁用位合并。`,node.cpp:287–327,917–943` 的插入拒绝已有父、把索引交容器、成功后 AddRef/绑定父；删除找不到项返回 `E_INVALIDARG`，成功清父再 Release。不用发送端断言推定生产索引域。
- **指导线尾包。** P23 两轴各排序、窄化、分段复制；分派 `:1150–1178` 的短头守卫在 `DEBUG` 下，consumer `node.cpp:946–991` 另核 `sizeof(float) × (countX+countY)` 严格相等；长度匹配才删除旧集合并尝试重建，失败后不恢复旧值。`guidelinecollection.cpp:228–256` 静态范围首元素拒 NaN，后续要求非降序（同时排 NaN）；不将此规则泛化为拒所有无穷值。候选两命令名 `GuidelineCollection/ScrollableAreaClip` 在已查 Core 只定位协议标识，未定位同形消费，仍不判缺实现。
- **视口与 3D。** 分派 `:1211–1541` 连视口相机/矩形/子对象及 3D 内容、变换和树命令。`viewport3dvisual.cpp:80–138` 相机零键可拆旧监听；新相机先注册再换旧，矩形直接比较后更新。`:140–172` 的 3D child 先 `ValidateNode`，`visual3d.cpp:99–111` 明确拒 null/错类型；原路径不能读成候选 P24 的零键清子槽。替换旧孩子先解父/Release，再给新孩子 AddRef/设父。`visual3d.cpp:199–235,410–465` 的插入无二维同形的已有父检查，命令先核类型；删除不在容器则失败，成功解父/释放。不能从这些局部分支推定上游未施加父关系约束或候选等价。

**裁决：** 2 簇的限定路由、载荷和亲缘/引用直边已处置。实际 Pack/尺寸、条件路由和候选绑定另取产物；分段失败、非法命令可达性、非有限值及引用/失效实际效果另留运行。未增方法、不勾正式门，四格 `NotRun`。调度只见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。