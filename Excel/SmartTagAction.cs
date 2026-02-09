using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000287 RID: 647
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("0002445E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SmartTagAction
	{
		// Token: 0x17001B96 RID: 7062
		// (get) Token: 0x0600371E RID: 14110
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B97 RID: 7063
		// (get) Token: 0x0600371F RID: 14111
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B98 RID: 7064
		// (get) Token: 0x06003720 RID: 14112
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B99 RID: 7065
		// (get) Token: 0x06003721 RID: 14113
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003722 RID: 14114
		[DispId(2211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17001B9A RID: 7066
		// (get) Token: 0x06003723 RID: 14115
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B9B RID: 7067
		// (get) Token: 0x06003724 RID: 14116
		[DispId(108)]
		XlSmartTagControlType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B9C RID: 7068
		// (get) Token: 0x06003725 RID: 14117
		[DispId(2297)]
		bool PresentInPane { [DispId(2297)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B9D RID: 7069
		// (get) Token: 0x06003726 RID: 14118
		// (set) Token: 0x06003727 RID: 14119
		[DispId(2298)]
		bool ExpandHelp { [DispId(2298)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2298)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B9E RID: 7070
		// (get) Token: 0x06003728 RID: 14120
		// (set) Token: 0x06003729 RID: 14121
		[DispId(2299)]
		bool CheckboxState { [DispId(2299)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2299)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B9F RID: 7071
		// (get) Token: 0x0600372A RID: 14122
		// (set) Token: 0x0600372B RID: 14123
		[DispId(2300)]
		string TextboxText { [DispId(2300)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2300)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001BA0 RID: 7072
		// (get) Token: 0x0600372C RID: 14124
		// (set) Token: 0x0600372D RID: 14125
		[DispId(2301)]
		int ListSelection { [DispId(2301)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2301)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA1 RID: 7073
		// (get) Token: 0x0600372E RID: 14126
		// (set) Token: 0x0600372F RID: 14127
		[DispId(2302)]
		int RadioGroupSelection { [DispId(2302)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2302)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA2 RID: 7074
		// (get) Token: 0x06003730 RID: 14128
		[DispId(2303)]
		object ActiveXControl { [DispId(2303)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
