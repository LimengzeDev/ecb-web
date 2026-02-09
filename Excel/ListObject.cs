using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200029A RID: 666
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00024471-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListObject
	{
		// Token: 0x17001C09 RID: 7177
		// (get) Token: 0x060037C9 RID: 14281
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x060037CA RID: 14282
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x060037CB RID: 14283
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060037CC RID: 14284
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060037CD RID: 14285
		[DispId(1895)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Publish([MarshalAs(UnmanagedType.Struct)] [In] object Target, [In] bool LinkSource);

		// Token: 0x060037CE RID: 14286
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x060037CF RID: 14287
		[DispId(2308)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x060037D0 RID: 14288
		[DispId(2309)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Unlist();

		// Token: 0x060037D1 RID: 14289
		[DispId(2310)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UpdateChanges([In] XlListConflict iConflictType = XlListConflict.xlListConflictDialog);

		// Token: 0x060037D2 RID: 14290
		[DispId(256)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Resize([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x060037D3 RID: 14291
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x060037D4 RID: 14292
		[DispId(2312)]
		bool Active { [DispId(2312)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C0E RID: 7182
		// (get) Token: 0x060037D5 RID: 14293
		[DispId(705)]
		Range DataBodyRange { [DispId(705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C0F RID: 7183
		// (get) Token: 0x060037D6 RID: 14294
		[DispId(1774)]
		bool DisplayRightToLeft { [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C10 RID: 7184
		// (get) Token: 0x060037D7 RID: 14295
		[DispId(2313)]
		Range HeaderRowRange { [DispId(2313)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C11 RID: 7185
		// (get) Token: 0x060037D8 RID: 14296
		[DispId(2314)]
		Range InsertRowRange { [DispId(2314)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C12 RID: 7186
		// (get) Token: 0x060037D9 RID: 14297
		[DispId(2315)]
		ListColumns ListColumns { [DispId(2315)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C13 RID: 7187
		// (get) Token: 0x060037DA RID: 14298
		[DispId(2316)]
		ListRows ListRows { [DispId(2316)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C14 RID: 7188
		// (get) Token: 0x060037DB RID: 14299
		// (set) Token: 0x060037DC RID: 14300
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C15 RID: 7189
		// (get) Token: 0x060037DD RID: 14301
		[DispId(1386)]
		QueryTable QueryTable { [DispId(1386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C16 RID: 7190
		// (get) Token: 0x060037DE RID: 14302
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C17 RID: 7191
		// (get) Token: 0x060037DF RID: 14303
		// (set) Token: 0x060037E0 RID: 14304
		[DispId(2317)]
		bool ShowAutoFilter { [DispId(2317)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2317)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C18 RID: 7192
		// (get) Token: 0x060037E1 RID: 14305
		// (set) Token: 0x060037E2 RID: 14306
		[DispId(2318)]
		bool ShowTotals { [DispId(2318)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2318)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C19 RID: 7193
		// (get) Token: 0x060037E3 RID: 14307
		[DispId(685)]
		XlListObjectSourceType SourceType { [DispId(685)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C1A RID: 7194
		// (get) Token: 0x060037E4 RID: 14308
		[DispId(2319)]
		Range TotalsRowRange { [DispId(2319)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C1B RID: 7195
		// (get) Token: 0x060037E5 RID: 14309
		[DispId(2320)]
		string SharePointURL { [DispId(2320)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001C1C RID: 7196
		// (get) Token: 0x060037E6 RID: 14310
		[DispId(2253)]
		XmlMap XmlMap { [DispId(2253)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
