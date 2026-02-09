using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000EB RID: 235
	[Guid("00020857-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAddIn
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060006B8 RID: 1720
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060006B9 RID: 1721
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060006BA RID: 1722
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060006BB RID: 1723
		[DispId(574)]
		string Author { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060006BC RID: 1724
		[DispId(575)]
		string Comments { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060006BD RID: 1725
		[DispId(289)]
		string FullName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060006BE RID: 1726
		// (set) Token: 0x060006BF RID: 1727
		[DispId(550)]
		bool Installed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060006C0 RID: 1728
		[DispId(577)]
		string Keywords { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060006C1 RID: 1729
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060006C2 RID: 1730
		[DispId(291)]
		string Path { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060006C3 RID: 1731
		[DispId(953)]
		string Subject { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060006C4 RID: 1732
		[DispId(199)]
		string Title { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060006C5 RID: 1733
		[DispId(1523)]
		string progID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060006C6 RID: 1734
		[DispId(2043)]
		string CLSID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
