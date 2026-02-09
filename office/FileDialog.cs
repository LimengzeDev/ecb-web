using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AD RID: 173
	[DefaultMember("Item")]
	[Guid("000C0362-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FileDialog : _IMsoDispObj
	{
		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060006C9 RID: 1737
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060006CA RID: 1738
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060006CB RID: 1739
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060006CC RID: 1740
		[DispId(1610809345)]
		FileDialogFilters Filters { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060006CD RID: 1741
		// (set) Token: 0x060006CE RID: 1742
		[DispId(1610809346)]
		int FilterIndex { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060006CF RID: 1743
		// (set) Token: 0x060006D0 RID: 1744
		[DispId(1610809348)]
		string Title { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060006D1 RID: 1745
		// (set) Token: 0x060006D2 RID: 1746
		[DispId(1610809350)]
		string ButtonName { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060006D3 RID: 1747
		// (set) Token: 0x060006D4 RID: 1748
		[DispId(1610809352)]
		bool AllowMultiSelect { [DispId(1610809352)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809352)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060006D5 RID: 1749
		// (set) Token: 0x060006D6 RID: 1750
		[DispId(1610809354)]
		MsoFileDialogView InitialView { [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060006D7 RID: 1751
		// (set) Token: 0x060006D8 RID: 1752
		[DispId(1610809356)]
		string InitialFileName { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060006D9 RID: 1753
		[DispId(1610809358)]
		FileDialogSelectedItems SelectedItems { [DispId(1610809358)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060006DA RID: 1754
		[DispId(1610809359)]
		MsoFileDialogType DialogType { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060006DB RID: 1755
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060006DC RID: 1756
		[DispId(1610809361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show();

		// Token: 0x060006DD RID: 1757
		[DispId(1610809362)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();
	}
}
