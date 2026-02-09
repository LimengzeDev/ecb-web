using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C9 RID: 201
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("0002096A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Template
	{
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002A5 RID: 677
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002A6 RID: 678
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002A7 RID: 679
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002A8 RID: 680
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002A9 RID: 681
		[DispId(1)]
		string Path { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002AA RID: 682
		[DispId(2)]
		AutoTextEntries AutoTextEntries { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002AB RID: 683
		// (set) Token: 0x060002AC RID: 684
		[DispId(4)]
		WdLanguageID LanguageID { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002AD RID: 685
		// (set) Token: 0x060002AE RID: 686
		[DispId(5)]
		bool Saved { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002AF RID: 687
		[DispId(6)]
		WdTemplateType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002B0 RID: 688
		[DispId(7)]
		string FullName { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002B1 RID: 689
		[DispId(8)]
		object BuiltInDocumentProperties { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002B2 RID: 690
		[DispId(9)]
		object CustomDocumentProperties { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060002B3 RID: 691
		[DispId(10)]
		ListTemplates ListTemplates { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060002B4 RID: 692
		// (set) Token: 0x060002B5 RID: 693
		[DispId(11)]
		WdLanguageID LanguageIDFarEast { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060002B6 RID: 694
		[DispId(99)]
		VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060002B7 RID: 695
		// (set) Token: 0x060002B8 RID: 696
		[DispId(12)]
		bool KerningByAlgorithm { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060002B9 RID: 697
		// (set) Token: 0x060002BA RID: 698
		[DispId(13)]
		WdJustificationMode JustificationMode { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060002BB RID: 699
		// (set) Token: 0x060002BC RID: 700
		[DispId(14)]
		WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060002BD RID: 701
		// (set) Token: 0x060002BE RID: 702
		[DispId(15)]
		string NoLineBreakBefore { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060002BF RID: 703
		// (set) Token: 0x060002C0 RID: 704
		[DispId(16)]
		string NoLineBreakAfter { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060002C1 RID: 705
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document OpenAsDocument();

		// Token: 0x060002C2 RID: 706
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060002C3 RID: 707
		// (set) Token: 0x060002C4 RID: 708
		[DispId(17)]
		int NoProofing { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060002C5 RID: 709
		// (set) Token: 0x060002C6 RID: 710
		[DispId(18)]
		WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
