# M01-S2-A06 完整签名框

[组父项](checklist-001.md) · [inventory](../../inventory/m01-av/methods-a06.md) · [类型与支持](../../inventory/m01-av/types-a06.md)。全部14定义先展开为未勾；现仅据已完整回读的末四方法报告同步交付状态，不新增审查；Checked仅表示静态报告交付，不表示Equivalent/Passed。

- [x] M01-F044-M001 `static inline void NoDllRefCount::AddRef(void)` — inl:18–25；h:51–55。
- [x] M01-F044-M002 `static inline void NoDllRefCount::Release(void)` — inl:27–34；h:57–61。
- [x] M01-F044-M003 `template<class Base,class DllRefCount> RealComObject<Base,DllRefCount>::RealComObject(void)` — inl:39–46；h:69–71。
- [x] M01-F044-M004 `template<class Base,class DllRefCount> template<typename P1> RealComObject<Base,DllRefCount>::RealComObject(__in P1 p1)` — inl:48–56；h:73–76。
- [x] M01-F044-M005 `template<class Base,class DllRefCount> template<typename P1,typename P2> RealComObject<Base,DllRefCount>::RealComObject(__in P1 p1,__in P2 p2)` — inl:58–67；h:78–82。
- [x] M01-F044-M006 `template<class Base,class DllRefCount> template<typename P1,typename P2,typename P3> RealComObject<Base,DllRefCount>::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3)` — inl:69–79；h:85–90。
- [x] M01-F044-M007 `template<class Base,class DllRefCount> template<typename P1,typename P2,typename P3,typename P4> RealComObject<Base,DllRefCount>::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4)` — inl:81–92；h:92–98。
- [x] M01-F044-M008 `template<class Base,class DllRefCount> template<typename P1,typename P2,typename P3,typename P4,typename P5> RealComObject<Base,DllRefCount>::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4,__in P5 p5)` — inl:94–106；h:100–107。
- [x] M01-F044-M009 `template<class Base,class DllRefCount> template<typename P1,typename P2,typename P3,typename P4,typename P5,typename P6> RealComObject<Base,DllRefCount>::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4,__in P5 p5,__in P6 p6)` — inl:108–121；h:109–117。
- [x] M01-F044-M010 `template<class Base,class DllRefCount> RealComObject<Base,DllRefCount>::~RealComObject(void)` — inl:123–130；h:119–121。
- [x] M01-F044-M011 `template<class Base,class DllRefCount> HRESULT STDMETHODCALLTYPE RealComObject<Base,DllRefCount>::QueryInterface(__in REFIID riid,__deref_out void **ppv)` — inl:132–165；h:123–126；宏实际展开待证。
- [x] M01-F044-M012 `template<class Base,class DllRefCount> ULONG STDMETHODCALLTYPE RealComObject<Base,DllRefCount>::AddRef(void)` — inl:166–174；h:128–130；宏实际展开待证。
- [x] M01-F044-M013 `template<class Base,class DllRefCount> ULONG STDMETHODCALLTYPE RealComObject<Base,DllRefCount>::Release(void)` — inl:176–191；h:132–134；宏实际展开待证。
- [x] M01-F044-M014 `template<class Base,class DllRefCount> inline void RealComObject<Base,DllRefCount>::Construct(void)` — inl:193–204；h:150–154。

M001–005均依据[首批五个独立段报告](../../reviews/m01-av/M01-A06-M001-005.md)实际完整写后回读再勾；各项NeedsEvidence/I009，非Equivalent。M006–010均依据[第二批五个独立段报告](../../reviews/m01-av/M01-A06-M006-010.md)完整写后回读再逐签名勾选；共享多arity证据但不合并方法键。[M011独立报告](../../reviews/m01-av/M01-A06-M011.md)及[M012–014三个独立段](../../reviews/m01-av/M01-A06-M012-014.md)已完整回读；保留M011/M012已勾框，补勾M013/M014。A06 Reviewed14/known14，累计Reviewed220/known220（相对216仅补登记末四项，不重复计审）。各项NeedsEvidence/I009，非Equivalent/Passed。下一仅从queue-a读取组名A07 — F074 WmpClientSite.cpp；F075 WmpClientSite.h，不展开或调度。

## 支持与验收（全部Unknown，不勾）

- [ ] S01 包含者、声明↔定义跨组去重及模板全部实例闭包。
- [ ] S02 D001/D002禁复制声明的全树定义/使用闭包（与A05同物理项，不重复计数）。
- [ ] S03 SAL、COM、IFCN/RRETURN宏及原子API、配置/架构实际适用性。
- [ ] S04 每原方法候选调用链与CandidateOnly完整双向对账。
- [ ] S05 问题待证与验收决定、完整inventory/queue/checklist/review/issues闭环。

完整模块方法分母Unknown / MethodInventoryIncomplete；父项不勾。x86/x64/托管NotRun；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。
