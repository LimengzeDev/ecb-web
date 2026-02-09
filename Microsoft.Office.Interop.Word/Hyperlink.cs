using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000153 RID: 339
	[TypeLibType(4288)]
	[Guid("0002099D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Hyperlink
	{
		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06000E54 RID: 3668
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06000E55 RID: 3669
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06000E56 RID: 3670
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06000E57 RID: 3671
		[DispId(1003)]
		string Name { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06000E58 RID: 3672
		[DispId(1004)]
		string AddressOld { [DispId(1004)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06000E59 RID: 3673
		[DispId(1005)]
		MsoHyperlinkType Type { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06000E5A RID: 3674
		[DispId(1006)]
		Range Range { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06000E5B RID: 3675
		[DispId(1007)]
		Shape Shape { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06000E5C RID: 3676
		[DispId(1008)]
		string SubAddressOld { [DispId(1008)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06000E5D RID: 3677
		[DispId(1009)]
		bool ExtraInfoRequired { [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E5E RID: 3678
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000E5F RID: 3679
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Follow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x06000E60 RID: 3680
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x06000E61 RID: 3681
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateNewDocument([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] bool EditNow, [In] bool Overwrite);

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06000E62 RID: 3682
		// (set) Token: 0x06000E63 RID: 3683
		[DispId(1100)]
		string Address { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06000E64 RID: 3684
		// (set) Token: 0x06000E65 RID: 3685
		[DispId(1101)]
		string SubAddress { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06000E66 RID: 3686
		// (set) Token: 0x06000E67 RID: 3687
		[DispId(1010)]
		string EmailSubject { [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06000E68 RID: 3688
		// (set) Token: 0x06000E69 RID: 3689
		[DispId(1011)]
		string ScreenTip { [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06000E6A RID: 3690
		// (set) Token: 0x06000E6B RID: 3691
		[DispId(1012)]
		string TextToDisplay { [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06000E6C RID: 3692
		// (set) Token: 0x06000E6D RID: 3693
		[DispId(1013)]
		string Target { [DispId(1013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1013)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
