using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000EF RID: 239
	[Guid("0002085E-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IToolbarButton
	{
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060006ED RID: 1773
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060006EE RID: 1774
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060006EF RID: 1775
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060006F0 RID: 1776
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060006F1 RID: 1777
		// (set) Token: 0x060006F2 RID: 1778
		[DispId(554)]
		bool BuiltInFace { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006F3 RID: 1779
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x060006F4 RID: 1780
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyFace();

		// Token: 0x060006F5 RID: 1781
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060006F6 RID: 1782
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060006F7 RID: 1783
		// (set) Token: 0x060006F8 RID: 1784
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060006F9 RID: 1785
		// (set) Token: 0x060006FA RID: 1786
		[DispId(355)]
		int HelpContextID { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060006FB RID: 1787
		// (set) Token: 0x060006FC RID: 1788
		[DispId(360)]
		string HelpFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060006FD RID: 1789
		[DispId(570)]
		int ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060006FE RID: 1790
		[DispId(561)]
		bool IsGap { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006FF RID: 1791
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000700 RID: 1792
		// (set) Token: 0x06000701 RID: 1793
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000702 RID: 1794
		// (set) Token: 0x06000703 RID: 1795
		[DispId(596)]
		string OnAction { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000704 RID: 1796
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteFace();

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000705 RID: 1797
		// (set) Token: 0x06000706 RID: 1798
		[DispId(560)]
		bool Pushed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000707 RID: 1799
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000708 RID: 1800
		// (set) Token: 0x06000709 RID: 1801
		[DispId(386)]
		string StatusBar { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600070A RID: 1802
		// (set) Token: 0x0600070B RID: 1803
		[DispId(122)]
		int Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
