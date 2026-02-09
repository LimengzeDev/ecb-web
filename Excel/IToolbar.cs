using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000ED RID: 237
	[TypeLibType(4112)]
	[Guid("0002085C-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IToolbar
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060006CF RID: 1743
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060006D0 RID: 1744
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060006D1 RID: 1745
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060006D2 RID: 1746
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006D3 RID: 1747
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060006D4 RID: 1748
		// (set) Token: 0x060006D5 RID: 1749
		[DispId(123)]
		int Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060006D6 RID: 1750
		// (set) Token: 0x060006D7 RID: 1751
		[DispId(127)]
		int Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060006D8 RID: 1752
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060006D9 RID: 1753
		// (set) Token: 0x060006DA RID: 1754
		[DispId(133)]
		int Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060006DB RID: 1755
		// (set) Token: 0x060006DC RID: 1756
		[DispId(176)]
		XlToolbarProtection Protection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006DD RID: 1757
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060006DE RID: 1758
		[DispId(964)]
		ToolbarButtons ToolbarButtons { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060006DF RID: 1759
		// (set) Token: 0x060006E0 RID: 1760
		[DispId(126)]
		int Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060006E1 RID: 1761
		// (set) Token: 0x060006E2 RID: 1762
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060006E3 RID: 1763
		// (set) Token: 0x060006E4 RID: 1764
		[DispId(122)]
		int Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
