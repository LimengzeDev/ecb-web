using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E7 RID: 231
	[Guid("00020950-0000-0000-C000-000000000046")]
	[DefaultMember("Range")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Row
	{
		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060006D0 RID: 1744
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060006D1 RID: 1745
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060006D2 RID: 1746
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060006D3 RID: 1747
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060006D4 RID: 1748
		// (set) Token: 0x060006D5 RID: 1749
		[DispId(3)]
		int AllowBreakAcrossPages { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060006D6 RID: 1750
		// (set) Token: 0x060006D7 RID: 1751
		[DispId(4)]
		WdRowAlignment Alignment { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060006D8 RID: 1752
		// (set) Token: 0x060006D9 RID: 1753
		[DispId(5)]
		int HeadingFormat { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060006DA RID: 1754
		// (set) Token: 0x060006DB RID: 1755
		[DispId(6)]
		float SpaceBetweenColumns { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060006DC RID: 1756
		// (set) Token: 0x060006DD RID: 1757
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060006DE RID: 1758
		// (set) Token: 0x060006DF RID: 1759
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060006E0 RID: 1760
		// (set) Token: 0x060006E1 RID: 1761
		[DispId(9)]
		float LeftIndent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060006E2 RID: 1762
		[DispId(10)]
		bool IsLast { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060006E3 RID: 1763
		[DispId(11)]
		bool IsFirst { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060006E4 RID: 1764
		[DispId(12)]
		int Index { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060006E5 RID: 1765
		[DispId(100)]
		Cells Cells { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060006E6 RID: 1766
		// (set) Token: 0x060006E7 RID: 1767
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x060006E8 RID: 1768
		[DispId(103)]
		Shading Shading { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060006E9 RID: 1769
		[DispId(104)]
		Row Next { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060006EA RID: 1770
		[DispId(105)]
		Row Previous { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006EB RID: 1771
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060006EC RID: 1772
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060006ED RID: 1773
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLeftIndent([In] float LeftIndent, [In] WdRulerStyle RulerStyle);

		// Token: 0x060006EE RID: 1774
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([In] float RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x060006EF RID: 1775
		[DispId(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToTextOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator);

		// Token: 0x060006F0 RID: 1776
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NestedTables);

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060006F1 RID: 1777
		[DispId(106)]
		int NestingLevel { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060006F2 RID: 1778
		// (set) Token: 0x060006F3 RID: 1779
		[DispId(107)]
		string ID { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
