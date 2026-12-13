# M10 A03-NE01：画刷生产、失败交接与存储期

Owner `M10-S2-A03` · [原簇](a03-solid-inventory.md#a03-solid-support) · [既有收口](a03-brush-static-closure.md) · [定义反查范围](a03-ne01-definition-reconciliation.md) · [弱引用与 K3 续页](a03-ne01-shader-pass-and-candidate.md)。源码行号相对原 `WpfGfx` 根。本次只补生产者/调用者和存储期直边；P01–P40 构析、分类、计量及宏体结论沿用。

## 堆创建：五条标量路径、六处外部直接调用

- `core/api/api_brush.cpp` 的五处 `new T(...)`（53/185/725/851/990）均不带数组或 placement 实参。五类标量 new/delete 走 `MemUtils.h:221–227,244` → `MemUtils.inl:25–45,75–96` → `MemUtils.cxx:99–110,163–192,295–305` 的同一进程堆包装；`DllUtil/dllmainimpl.cxx:36,94` 是仓内建立/撤销边，初始化失败不当成画刷工厂内的 OOM。零引用构造、成功后第一次 AddRef 与末次 Release 的虚析构/删除回[共享寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)；位图还在析构归还纹理引用（`:171–174`），它不是画刷的首引用。
- 五个工厂的空分配分支均走 `E_OUTOFMEMORY`、不写出参，不承诺清空旧槽；成功交出一份引用（Solid `:44–91`、Bitmap `:176–218`、Linear `:717–745`、Radial `:843–872`、Shader `:982–1003`）。未见取得首引用后再产生本地 HRESULT 失败的步骤。调用方设置属性、配置 pass 或绘制失败是下一层，不回滚已经写入的缓存。此为源码分支，不推断 MSVC 异常下的选支。
- 原 `src` 搜五类限定 `::Create`、标量 `new`、数组/placement 表达式及显式类型别名/大小线索；剔除定义、头内重载互转和注释后，Solid/Linear/Radial 无外部直调命中；Bitmap 五处均走头 `:254` 的默认 wrapper；Shader 一处。未命中不是死代码证明，不能排除别名、间接或外部生成调用。数组/placement 只有运算符定义或共享支持，未定位这五类的直接生产表达式；因此无可绑定的调用者缓冲区、cookie 或回滚实例，不虚构大小、对齐或释放配对。

| Bitmap 直接生产者 | 首份引用落点、失败与归还 |
|---|---|
| `core/resources/BlurEffect.cpp:574,581,671`；`DropShadowEffect.cpp:152,159,407` | 零模糊/近零阴影透明度直通，各以空指针接收。`SetBitmap` 后 realizer 临时持有；成功显式归还局部引用，失败经作用域析构再到 Cleanup 归还。 |
| `core/resources/radialgradient.cpp:609–646,665–670,45` | 惰性缓存；成功出借 `NoRef`。后续设置失败的 Cleanup 只归还临时 RT/上下文/source，不销毁已创建的画刷。释放 primitive 资源清 source 并置 dirty；成员引用由资源析构归还。 |
| `core/uce/drawingcontext.cpp:74,390,1587–1634` | scratch 首引用驻留绘图上下文；setter 临时借入 source，局部 realizer 先析构，setter 后撤借。绘制失败也不丢弃缓存；上下文销毁归还。 |
| `core/hw/hwsurfrtdata.cpp:46,66,815–836` → `hwsurfrt.cpp:545,590–637` | 共享数据缓存出借 NoAddRef；DrawBitmap 用 setter 和短期 realizer，退出检查无多余引用；共享数据析构归还。`d3ddevice.cpp:1728–1739` 另有设备失效处理的线程保护及 DBG stepped-rendering 避让，不据此证明所有时序。 |
