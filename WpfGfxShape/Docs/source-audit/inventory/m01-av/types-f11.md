# F11 util 类型、配置与唯一归属

依据[queue-f](../../plans/m01-av/queue-f.md)及[物理owner规则](../ownership.md)，F069 util.cpp、F070 util.h均在src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/，唯一owner=M01；不因名称util而重分M11。F071 util.inl另归F12，同属M01。

前序目录已完整读取util.cpp1–202、util.h1–95；util.inl1–81仅为头94包含及四项声明定位。前序已登记前五报告逐份全文核回读，与真实框及库存一致：[M001](../../reviews/m01-av/M01-F11-M001.md)、[M002](../../reviews/m01-av/M01-F11-M002.md)、[M003](../../reviews/m01-av/M01-F11-M003.md)、[M004构造](../../reviews/m01-av/M01-F11-M004.md)、[M005析构](../../reviews/m01-av/M01-F11-M005.md)。前三为自由函数，后两为成员；有限静态Reviewed，不是映射验收。本次仅末四新增Reviewed，四报告已各自写后立即全文回读：[M006 setter](../../reviews/m01-av/M01-F11-M006.md)、[M007 getter](../../reviews/m01-av/M01-F11-M007.md)、[M008设备桥接](../../reviews/m01-av/M01-F11-M008.md)、[M009样本转换](../../reviews/m01-av/M01-F11-M009.md)；前五不重审重计。[完整目录](methods-f11.md) · [九完整定义短页](methods-f11-001.md) · [真实框及独立支持框](../../checklists/m01-av/methods-f11.md)。

| 类型键/实体 | 原位置 | 边界 |
|---|---|---|
| M01-T-F069-MediaDeviceConsumer | `class MediaDeviceConsumer : public IMediaDeviceConsumer`，cpp137–165 | 唯一本地具名类定义；构造、析构、SetIDirect3DDevice9、GetIDirect3DDevice9四体；字段m_pIDirect3DDevice9不造方法 |
| F070 CMFMediaBuffer前置声明 | `class CMFMediaBuffer;`，h61 | 仅声明/支持引用；不在F070计完整类型定义或复制其他组方法 |
| 全局自由函数域 | cpp37–135、168–201 | 五定义，无额外命名空间包装；不是虚构帮助类 |

## 去重及完整源结构

- cpp四个类内定义按隐式inline属性登记一次；STDMETHOD_宏式成员签名保留原形式，不复制SDK宏定义分母。类的隐式copy/assignment及基类继承成员不凭空造键。
- h九函数声明中五项指回F069；其余三显式inline及一模板指向F071/F12。h本地无普通函数定义；F12四体本轮仅定位、不新增known。声明逐项完整签名见目录，不把未审解释为缺实现。
- h75–77 COUNTOF为条件表达式宏；h85–91 IFCN为语句宏。两者与宏式签名、宏调用分开分类；均无额外本地独立函数体。
- cpp24–25 precomp.hpp/util.tmh、h24 pragma once/h94 util.inl单列支持；本地唯一显式条件为COUNTOF保护。WPP输出、SDK、SAL、调用约定、架构及真实包含配置闭包Unknown。
- IMediaDeviceConsumer、CD3DDeviceLevel1、CMFMediaBuffer、IMFSample、IDirect3DDevice9及共享错误/接口宏仅依赖引用。共享定义仍归真实物理owner（M11或其他模块），本组不重计；未为此广查跨模块源码。

candidate已读的必要局部及精确范围见上述九份报告，queue入口为WpfGfxShape/Code/WpfGfxShape/Core/Av/SystemMediaModule.cs、SystemMediaSource.cs。本次末四有限证据为Core/Direct3D9Factory.cs237–275引用helper、Core/Av/MediaFoundationSample.cs614–690样本转换及MediaFoundationReaderCallback.cs95–150回调局部；source util.cpp137–202、util.h55–67及core/hw/d3ddevice.cpp6520–6526必要调用已核读，外部调用仅支持引用不重计。不继续候选调查；逐方法替代映射及F11-N01–N09仍NeedsEvidence，Confirmed0，不推等价、不等价或缺实现。

本页不复制动态数量，唯一计数见[review index](../../reviews/m01-av/index.md)。完整分母Unknown / MethodInventoryIncomplete；目录数量不是已审数量，父验收不据此通过。F11九体有限静态Reviewed登记完成；下一F12仅名保留、未展开，不指定新方法、不新增known。

- [ ] 支持/宏/实际配置/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F11/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

仅串行静态文档；x86/x64/托管NotRun。无子委派、终端脚本、运行、源码修改或artifacts整理；不创建空review或issue。
