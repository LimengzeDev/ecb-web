using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200022B RID: 555
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000208B9-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Name
	{
		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x06002FD9 RID: 12249
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x06002FDA RID: 12250
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x06002FDB RID: 12251
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x06002FDC RID: 12252
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x06002FDD RID: 12253
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x06002FDE RID: 12254
		// (set) Token: 0x06002FDF RID: 12255
		[DispId(934)]
		string Category { [DispId(934)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(934)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x06002FE0 RID: 12256
		// (set) Token: 0x06002FE1 RID: 12257
		[DispId(935)]
		string CategoryLocal { [DispId(935)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(935)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002FE2 RID: 12258
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x06002FE3 RID: 12259
		// (set) Token: 0x06002FE4 RID: 12260
		[DispId(936)]
		XlXLMMacroType MacroType { [DispId(936)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(936)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06002FE5 RID: 12261
		// (set) Token: 0x06002FE6 RID: 12262
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x06002FE7 RID: 12263
		// (set) Token: 0x06002FE8 RID: 12264
		[DispId(938)]
		object RefersTo { [DispId(938)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(938)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001753 RID: 5971
		// (get) Token: 0x06002FE9 RID: 12265
		// (set) Token: 0x06002FEA RID: 12266
		[DispId(597)]
		string ShortcutKey { [DispId(597)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(597)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x06002FEB RID: 12267
		// (set) Token: 0x06002FEC RID: 12268
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x06002FED RID: 12269
		// (set) Token: 0x06002FEE RID: 12270
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x06002FEF RID: 12271
		// (set) Token: 0x06002FF0 RID: 12272
		[DispId(937)]
		string NameLocal { [DispId(937)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(937)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x06002FF1 RID: 12273
		// (set) Token: 0x06002FF2 RID: 12274
		[DispId(939)]
		object RefersToLocal { [DispId(939)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(939)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x06002FF3 RID: 12275
		// (set) Token: 0x06002FF4 RID: 12276
		[DispId(940)]
		object RefersToR1C1 { [DispId(940)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(940)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x06002FF5 RID: 12277
		// (set) Token: 0x06002FF6 RID: 12278
		[DispId(941)]
		object RefersToR1C1Local { [DispId(941)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(941)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x06002FF7 RID: 12279
		[DispId(1160)]
		Range RefersToRange { [DispId(1160)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
