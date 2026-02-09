using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A4 RID: 420
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("0002445E-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISmartTagAction
	{
		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06001D91 RID: 7569
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06001D92 RID: 7570
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06001D93 RID: 7571
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06001D94 RID: 7572
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001D95 RID: 7573
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06001D96 RID: 7574
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06001D97 RID: 7575
		[DispId(108)]
		XlSmartTagControlType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06001D98 RID: 7576
		[DispId(2297)]
		bool PresentInPane { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06001D99 RID: 7577
		// (set) Token: 0x06001D9A RID: 7578
		[DispId(2298)]
		bool ExpandHelp { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06001D9B RID: 7579
		// (set) Token: 0x06001D9C RID: 7580
		[DispId(2299)]
		bool CheckboxState { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06001D9D RID: 7581
		// (set) Token: 0x06001D9E RID: 7582
		[DispId(2300)]
		string TextboxText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06001D9F RID: 7583
		// (set) Token: 0x06001DA0 RID: 7584
		[DispId(2301)]
		int ListSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06001DA1 RID: 7585
		// (set) Token: 0x06001DA2 RID: 7586
		[DispId(2302)]
		int RadioGroupSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06001DA3 RID: 7587
		[DispId(2303)]
		object ActiveXControl { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
