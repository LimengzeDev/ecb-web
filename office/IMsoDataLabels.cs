using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B3 RID: 435
	[TypeLibType(4112)]
	[Guid("000C171F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoDataLabels : IEnumerable
	{
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06000E3F RID: 3647
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06000E40 RID: 3648
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000E41 RID: 3649
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06000E42 RID: 3650
		[DispId(128)]
		IMsoBorder Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000E43 RID: 3651
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06000E44 RID: 3652
		[DispId(129)]
		IMsoInterior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06000E45 RID: 3653
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06000E46 RID: 3654
		[DispId(1610743815)]
		IMsoCharacters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06000E47 RID: 3655
		[DispId(146)]
		ChartFont Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06000E48 RID: 3656
		// (set) Token: 0x06000E49 RID: 3657
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06000E4A RID: 3658
		// (set) Token: 0x06000E4B RID: 3659
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06000E4C RID: 3660
		// (set) Token: 0x06000E4D RID: 3661
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06000E4E RID: 3662
		// (set) Token: 0x06000E4F RID: 3663
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06000E50 RID: 3664
		// (set) Token: 0x06000E51 RID: 3665
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06000E52 RID: 3666
		// (set) Token: 0x06000E53 RID: 3667
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06000E54 RID: 3668
		// (set) Token: 0x06000E55 RID: 3669
		[DispId(135)]
		bool AutoText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06000E56 RID: 3670
		// (set) Token: 0x06000E57 RID: 3671
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06000E58 RID: 3672
		// (set) Token: 0x06000E59 RID: 3673
		[DispId(194)]
		bool NumberFormatLinked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06000E5A RID: 3674
		// (set) Token: 0x06000E5B RID: 3675
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06000E5C RID: 3676
		// (set) Token: 0x06000E5D RID: 3677
		[DispId(171)]
		bool ShowLegendKey { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06000E5E RID: 3678
		// (set) Token: 0x06000E5F RID: 3679
		[DispId(108)]
		object Type { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06000E60 RID: 3680
		// (set) Token: 0x06000E61 RID: 3681
		[DispId(133)]
		XlDataLabelPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06000E62 RID: 3682
		// (set) Token: 0x06000E63 RID: 3683
		[DispId(2022)]
		bool ShowSeriesName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06000E64 RID: 3684
		// (set) Token: 0x06000E65 RID: 3685
		[DispId(2023)]
		bool ShowCategoryName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06000E66 RID: 3686
		// (set) Token: 0x06000E67 RID: 3687
		[DispId(2024)]
		bool ShowValue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06000E68 RID: 3688
		// (set) Token: 0x06000E69 RID: 3689
		[DispId(2025)]
		bool ShowPercentage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06000E6A RID: 3690
		// (set) Token: 0x06000E6B RID: 3691
		[DispId(2026)]
		bool ShowBubbleSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06000E6C RID: 3692
		// (set) Token: 0x06000E6D RID: 3693
		[DispId(2027)]
		object Separator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06000E6E RID: 3694
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E6F RID: 3695
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoDataLabel Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000E70 RID: 3696
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06000E71 RID: 3697
		[DispId(1610743858)]
		IMsoChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06000E72 RID: 3698
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06000E73 RID: 3699
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E7 RID: 2023
		[DispId(0)]
		[IndexerName("_Default")]
		IMsoDataLabel this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E75 RID: 3701
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Propagate([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06000E76 RID: 3702
		// (set) Token: 0x06000E77 RID: 3703
		[DispId(2029)]
		bool ShowRange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
