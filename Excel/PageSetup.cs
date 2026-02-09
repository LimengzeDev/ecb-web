using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000229 RID: 553
	[TypeLibType(4096)]
	[Guid("000208B4-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface PageSetup
	{
		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x06002F86 RID: 12166
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x06002F87 RID: 12167
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x06002F88 RID: 12168
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06002F89 RID: 12169
		// (set) Token: 0x06002F8A RID: 12170
		[DispId(1009)]
		bool BlackAndWhite { [DispId(1009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x06002F8B RID: 12171
		// (set) Token: 0x06002F8C RID: 12172
		[DispId(1002)]
		double BottomMargin { [DispId(1002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x06002F8D RID: 12173
		// (set) Token: 0x06002F8E RID: 12174
		[DispId(1010)]
		string CenterFooter { [DispId(1010)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1010)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06002F8F RID: 12175
		// (set) Token: 0x06002F90 RID: 12176
		[DispId(1011)]
		string CenterHeader { [DispId(1011)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1011)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06002F91 RID: 12177
		// (set) Token: 0x06002F92 RID: 12178
		[DispId(1005)]
		bool CenterHorizontally { [DispId(1005)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1005)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x06002F93 RID: 12179
		// (set) Token: 0x06002F94 RID: 12180
		[DispId(1006)]
		bool CenterVertically { [DispId(1006)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1006)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x06002F95 RID: 12181
		// (set) Token: 0x06002F96 RID: 12182
		[DispId(1012)]
		XlObjectSize ChartSize { [DispId(1012)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1012)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06002F97 RID: 12183
		// (set) Token: 0x06002F98 RID: 12184
		[DispId(1020)]
		bool Draft { [DispId(1020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x06002F99 RID: 12185
		// (set) Token: 0x06002F9A RID: 12186
		[DispId(1008)]
		int FirstPageNumber { [DispId(1008)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x06002F9B RID: 12187
		// (set) Token: 0x06002F9C RID: 12188
		[DispId(1013)]
		object FitToPagesTall { [DispId(1013)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1013)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x06002F9D RID: 12189
		// (set) Token: 0x06002F9E RID: 12190
		[DispId(1014)]
		object FitToPagesWide { [DispId(1014)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1014)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06002F9F RID: 12191
		// (set) Token: 0x06002FA0 RID: 12192
		[DispId(1015)]
		double FooterMargin { [DispId(1015)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1015)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x06002FA1 RID: 12193
		// (set) Token: 0x06002FA2 RID: 12194
		[DispId(1016)]
		double HeaderMargin { [DispId(1016)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1016)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x06002FA3 RID: 12195
		// (set) Token: 0x06002FA4 RID: 12196
		[DispId(1017)]
		string LeftFooter { [DispId(1017)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1017)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x06002FA5 RID: 12197
		// (set) Token: 0x06002FA6 RID: 12198
		[DispId(1018)]
		string LeftHeader { [DispId(1018)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1018)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x06002FA7 RID: 12199
		// (set) Token: 0x06002FA8 RID: 12200
		[DispId(999)]
		double LeftMargin { [DispId(999)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(999)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x06002FA9 RID: 12201
		// (set) Token: 0x06002FAA RID: 12202
		[DispId(192)]
		XlOrder Order { [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x06002FAB RID: 12203
		// (set) Token: 0x06002FAC RID: 12204
		[DispId(134)]
		XlPageOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x06002FAD RID: 12205
		// (set) Token: 0x06002FAE RID: 12206
		[DispId(1007)]
		XlPaperSize PaperSize { [DispId(1007)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x06002FAF RID: 12207
		// (set) Token: 0x06002FB0 RID: 12208
		[DispId(1019)]
		string PrintArea { [DispId(1019)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1019)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x06002FB1 RID: 12209
		// (set) Token: 0x06002FB2 RID: 12210
		[DispId(1004)]
		bool PrintGridlines { [DispId(1004)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1004)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x06002FB3 RID: 12211
		// (set) Token: 0x06002FB4 RID: 12212
		[DispId(1003)]
		bool PrintHeadings { [DispId(1003)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x06002FB5 RID: 12213
		// (set) Token: 0x06002FB6 RID: 12214
		[DispId(1021)]
		bool PrintNotes { [DispId(1021)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1021)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x06002FB7 RID: 12215
		// (set) Token: 0x06002FB8 RID: 12216
		[DispId(1022)]
		object PrintQuality { [DispId(1022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x06002FB9 RID: 12217
		// (set) Token: 0x06002FBA RID: 12218
		[DispId(1023)]
		string PrintTitleColumns { [DispId(1023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x06002FBB RID: 12219
		// (set) Token: 0x06002FBC RID: 12220
		[DispId(1024)]
		string PrintTitleRows { [DispId(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x06002FBD RID: 12221
		// (set) Token: 0x06002FBE RID: 12222
		[DispId(1025)]
		string RightFooter { [DispId(1025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x06002FBF RID: 12223
		// (set) Token: 0x06002FC0 RID: 12224
		[DispId(1026)]
		string RightHeader { [DispId(1026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x06002FC1 RID: 12225
		// (set) Token: 0x06002FC2 RID: 12226
		[DispId(1000)]
		double RightMargin { [DispId(1000)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1000)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x06002FC3 RID: 12227
		// (set) Token: 0x06002FC4 RID: 12228
		[DispId(1001)]
		double TopMargin { [DispId(1001)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1001)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x06002FC5 RID: 12229
		// (set) Token: 0x06002FC6 RID: 12230
		[DispId(663)]
		object Zoom { [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x06002FC7 RID: 12231
		// (set) Token: 0x06002FC8 RID: 12232
		[DispId(1524)]
		XlPrintLocation PrintComments { [DispId(1524)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1524)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06002FC9 RID: 12233
		// (set) Token: 0x06002FCA RID: 12234
		[DispId(2149)]
		XlPrintErrors PrintErrors { [DispId(2149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06002FCB RID: 12235
		[DispId(2150)]
		Graphic CenterHeaderPicture { [DispId(2150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06002FCC RID: 12236
		[DispId(2151)]
		Graphic CenterFooterPicture { [DispId(2151)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06002FCD RID: 12237
		[DispId(2152)]
		Graphic LeftHeaderPicture { [DispId(2152)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06002FCE RID: 12238
		[DispId(2153)]
		Graphic LeftFooterPicture { [DispId(2153)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x06002FCF RID: 12239
		[DispId(2154)]
		Graphic RightHeaderPicture { [DispId(2154)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x06002FD0 RID: 12240
		[DispId(2155)]
		Graphic RightFooterPicture { [DispId(2155)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
