# M10 A01 — API 基类静态收口

[原账](checklist-001.md#a01-local-template-reviewed) · [权威账](index.md#a01-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a01-closeout-next)。复用[身份](a01-interface-identity.md#a01-identity-evidence)、[常规寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)与[模板及支持](a01-com-lifetime.md#a01-local-template-evidence)的 12 个既有签名。

**双向核对。** `api_base.cpp` 有 :22/:30/:39 三个显式键；头有 :28 的三个独立 COM 宏签名及 :82/:89/:113/:123/:143/:155 六个显式模板键，与原账三个证据组 2＋4＋6 对应。:89/:143/:155 仅 DBG；:113/:123 不拆条件体，末尾诊断字段不计。头 :105–107 仅声明，:45–48 包装宏只在消费者按所属类计；无新增签名、重复或缺回链。

**补消费边。** WpfGfx 搜 `LocalMILObject<`，直接存储例有 `core/hw/hwsurfrt.cpp:603` 的局部 realizer、`core/resources/BitmapCacheBrush.h:98` 的内嵌 bitmap、`core/resources/lineargradient.h:123–124` 的两个不同画刷实例。证据只到声明和存储形态，不增模板定义，不证明所有临时引用在所有路径退场，也不证明私有分配声明被调用。候选 K0 仍只证导出转发，不等于模板实例；[A03 K3 借用视图](a03-p05-placement.md#a03-p05-evidence)仅作邻近实现边，不能绑定为模板的固定引用返回和 DBG 拒绝合同。

<a id="a01-disposition"></a>
两原键静态收口，A01 **12／12**，+0／+0。[A01-NE01](a01-interface-identity.md#a01-ne01) 保留：获授权后沿实例化、对象退出和引用归还取有效预处理、布局与双架构绑定；原有运行验收不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
