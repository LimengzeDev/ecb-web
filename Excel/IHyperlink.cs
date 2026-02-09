using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000155 RID: 341
	[TypeLibType(4112)]
	[Guid("00024431-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IHyperlink
	{
		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x0600175E RID: 5982
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x0600175F RID: 5983
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001760 RID: 5984
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001761 RID: 5985
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001762 RID: 5986
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001763 RID: 5987
		[DispId(1582)]
		Shape Shape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001764 RID: 5988
		// (set) Token: 0x06001765 RID: 5989
		[DispId(1471)]
		string SubAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001766 RID: 5990
		// (set) Token: 0x06001767 RID: 5991
		[DispId(236)]
		string Address { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06001768 RID: 5992
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001769 RID: 5993
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x0600176A RID: 5994
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600176B RID: 5995
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Follow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HeaderInfo);

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x0600176C RID: 5996
		// (set) Token: 0x0600176D RID: 5997
		[DispId(1883)]
		string EmailSubject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x0600176E RID: 5998
		// (set) Token: 0x0600176F RID: 5999
		[DispId(1881)]
		string ScreenTip { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06001770 RID: 6000
		// (set) Token: 0x06001771 RID: 6001
		[DispId(1882)]
		string TextToDisplay { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001772 RID: 6002
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateNewDocument([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [In] bool EditNow, [In] bool Overwrite);
	}
}
