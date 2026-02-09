using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000143 RID: 323
	[Guid("000C0397-0000-0000-C000-000000000046")]
	[DefaultMember("Text")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextRange2 : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000B1D RID: 2845
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000B1E RID: 2846
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000B1F RID: 2847
		// (set) Token: 0x06000B20 RID: 2848
		[DispId(0)]
		[IndexerName("Text")]
		string Text { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000B21 RID: 2849
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B22 RID: 2850
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000B23 RID: 2851
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06000B24 RID: 2852
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06000B25 RID: 2853
		[DispId(4)]
		TextRange2 Paragraphs { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06000B26 RID: 2854
		[DispId(5)]
		TextRange2 Sentences { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000B27 RID: 2855
		[DispId(6)]
		TextRange2 Words { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06000B28 RID: 2856
		[DispId(7)]
		TextRange2 Characters { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06000B29 RID: 2857
		[DispId(8)]
		TextRange2 Lines { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06000B2A RID: 2858
		[DispId(9)]
		TextRange2 Runs { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06000B2B RID: 2859
		[DispId(10)]
		ParagraphFormat2 ParagraphFormat { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06000B2C RID: 2860
		[DispId(11)]
		Font2 Font { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06000B2D RID: 2861
		[DispId(12)]
		int Length { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06000B2E RID: 2862
		[DispId(13)]
		int Start { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06000B2F RID: 2863
		[DispId(14)]
		float BoundLeft { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06000B30 RID: 2864
		[DispId(15)]
		float BoundTop { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06000B31 RID: 2865
		[DispId(16)]
		float BoundWidth { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06000B32 RID: 2866
		[DispId(17)]
		float BoundHeight { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B33 RID: 2867
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 TrimText();

		// Token: 0x06000B34 RID: 2868
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 InsertAfter([MarshalAs(UnmanagedType.BStr)] [In] string NewText = "");

		// Token: 0x06000B35 RID: 2869
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 InsertBefore([MarshalAs(UnmanagedType.BStr)] [In] string NewText = "");

		// Token: 0x06000B36 RID: 2870
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 InsertSymbol([MarshalAs(UnmanagedType.BStr)] [In] string FontName, [In] int CharNumber, [In] MsoTriState Unicode = MsoTriState.msoFalse);

		// Token: 0x06000B37 RID: 2871
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000B38 RID: 2872
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000B39 RID: 2873
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000B3A RID: 2874
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000B3B RID: 2875
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 Paste();

		// Token: 0x06000B3C RID: 2876
		[DispId(27)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 PasteSpecial([In] MsoClipboardFormat Format);

		// Token: 0x06000B3D RID: 2877
		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeCase([In] MsoTextChangeCase Type);

		// Token: 0x06000B3E RID: 2878
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddPeriods();

		// Token: 0x06000B3F RID: 2879
		[DispId(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemovePeriods();

		// Token: 0x06000B40 RID: 2880
		[DispId(31)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 Find([MarshalAs(UnmanagedType.BStr)] [In] string FindWhat, [In] int After = 0, [In] MsoTriState MatchCase = MsoTriState.msoFalse, [In] MsoTriState WholeWords = MsoTriState.msoFalse);

		// Token: 0x06000B41 RID: 2881
		[DispId(32)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 Replace([MarshalAs(UnmanagedType.BStr)] [In] string FindWhat, [MarshalAs(UnmanagedType.BStr)] [In] string ReplaceWhat, [In] int After = 0, [In] MsoTriState MatchCase = MsoTriState.msoFalse, [In] MsoTriState WholeWords = MsoTriState.msoFalse);

		// Token: 0x06000B42 RID: 2882
		[DispId(33)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RotatedBounds(out float X1, out float Y1, out float X2, out float Y2, out float X3, out float Y3, out float x4, out float y4);

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06000B43 RID: 2883
		// (set) Token: 0x06000B44 RID: 2884
		[DispId(34)]
		MsoLanguageID LanguageID { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B45 RID: 2885
		[DispId(35)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RtlRun();

		// Token: 0x06000B46 RID: 2886
		[DispId(36)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LtrRun();

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06000B47 RID: 2887
		[DispId(37)]
		TextRange2 MathZones { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000B48 RID: 2888
		[DispId(38)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextRange2 InsertChartField([In] MsoChartFieldType ChartFieldType, [MarshalAs(UnmanagedType.BStr)] [In] string Formula = "", [In] int Position = -1);
	}
}
